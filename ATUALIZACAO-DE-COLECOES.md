# 🔄 Atualização de Coleções - ProjetoAluguel

## 📚 Índice
- [Abordagens para Atualizar Coleções](#abordagens-para-atualizar-coleções)
- [Abordagem 1: Substituição Completa](#abordagem-1-substituição-completa-simples)
- [Abordagem 2: Merge Inteligente](#abordagem-2-merge-inteligente-recomendado)
- [Abordagem 3: Patch com IDs](#abordagem-3-patch-com-ids-mais-complexo)
- [Comparação](#comparação)

---

## 🎯 Abordagens para Atualizar Coleções

Quando você atualiza um User com Contacts, precisa decidir como lidar com os Contacts existentes:

### Cenário:
```
User no banco:
- Id: user-123
- Name: "João"
- Contacts:
  - Contact 1: Email - joao@email.com
  - Contact 2: Phone - 11999999999

Requisição UPDATE:
- Name: "João Silva"
- Contacts:
  - Email - joao.silva@email.com  (novo email)
  - Phone - 11988888888          (novo telefone)
```

**O que fazer com os Contacts antigos?**

---

## 🔄 Abordagem 1: Substituição Completa (Simples)

### Estratégia
**"Deleta TODOS os contacts antigos e cria TODOS os novos"**

### Implementação

```csharp
public async Task<bool> Handle(UpdateUserCommand request, CancellationToken ct)
{
    // 1. Buscar User com Contacts
    var user = await _userRepository.GetByIdAsync(request.Id, ct);
    if (user == null)
        throw new EntityNotFoundException("User", request.Id);

    // 2. Atualizar dados do User
    user.Name = request.Name;
    user.Document = request.Document;
    user.UpdatedAt = DateTime.UtcNow;

    // 3. REMOVER TODOS os Contacts antigos
    user.Contacts.Clear();  // ← EF Core vai deletar todos!

    // 4. ADICIONAR TODOS os Contacts novos
    if (request.Contacts != null && request.Contacts.Count > 0)
    {
        foreach (var c in request.Contacts)
        {
            user.Contacts.Add(new Contact
            {
                Id = Guid.NewGuid(),
                ContactType = c.ContactType,
                ContactValue = c.ContactValue,
                UserId = user.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
        }
    }

    // 5. Salvar (User + deleta Contacts antigos + cria Contacts novos)
    await _userRepository.UpdateAsync(user, ct);
    
    return true;
}
```

### SQL Gerado

```sql
BEGIN TRANSACTION;

  -- 1. Deletar Contacts antigos
  DELETE FROM Contacts WHERE UserId = 'user-123';

  -- 2. Atualizar User
  UPDATE Users 
  SET Name = 'João Silva', UpdatedAt = '2025-10-01'
  WHERE Id = 'user-123';

  -- 3. Inserir Contacts novos
  INSERT INTO Contacts (Id, UserId, ContactType, ContactValue, ...)
  VALUES ('new-guid-1', 'user-123', 1, 'joao.silva@email.com', ...);

  INSERT INTO Contacts (Id, UserId, ContactType, ContactValue, ...)
  VALUES ('new-guid-2', 'user-123', 2, '11988888888', ...);

COMMIT;
```

### ✅ Vantagens

- ✅ **Simples** - Código fácil de entender
- ✅ **Garantia** - Sempre fica exatamente como no request
- ✅ **Performático** - Para poucas entidades (< 10)
- ✅ **Sem bugs** - Não tem como ficar inconsistente

### ❌ Desvantagens

- ❌ **Perde histórico** - IDs dos Contacts mudam (podem quebrar referências)
- ❌ **Ineficiente** - Para muitos Contacts (> 50), faz muitos DELETEs/INSERTs
- ❌ **Triggers** - Se tiver triggers no DELETE, vão executar sempre
- ❌ **Logs** - Perde auditoria dos Contacts antigos

### 📊 Quando usar

- ✅ Poucas entidades na coleção (< 20)
- ✅ Não precisa manter IDs dos filhos
- ✅ Simplicidade é prioridade
- ✅ Não tem triggers ou auditoria complexa

---

## 🧠 Abordagem 2: Merge Inteligente (Recomendado)

### Estratégia
**"Compara os Contacts e faz apenas o necessário: ADD/UPDATE/DELETE"**

### Implementação

```csharp
public async Task<bool> Handle(UpdateUserCommand request, CancellationToken ct)
{
    // 1. Buscar User com Contacts
    var user = await _userRepository.GetByIdAsync(request.Id, ct);
    if (user == null)
        throw new EntityNotFoundException("User", request.Id);

    // 2. Atualizar dados do User
    user.Name = request.Name;
    user.Document = request.Document;
    user.UpdatedAt = DateTime.UtcNow;

    // 3. MERGE INTELIGENTE dos Contacts
    if (request.Contacts != null)
    {
        // Contacts que vieram no request
        var requestContactTypes = request.Contacts
            .Select(c => c.ContactType)
            .ToHashSet();

        // 3.1. DELETAR Contacts que NÃO vieram no request
        var contactsToRemove = user.Contacts
            .Where(c => !requestContactTypes.Contains(c.ContactType))
            .ToList();

        foreach (var contact in contactsToRemove)
        {
            user.Contacts.Remove(contact);  // EF Core vai deletar
        }

        // 3.2. ATUALIZAR ou ADICIONAR Contacts
        foreach (var c in request.Contacts)
        {
            // Verifica se Contact desse tipo já existe
            var existingContact = user.Contacts
                .FirstOrDefault(x => x.ContactType == c.ContactType);

            if (existingContact != null)
            {
                // ATUALIZAR Contact existente
                existingContact.ContactValue = c.ContactValue;
                existingContact.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                // ADICIONAR Contact novo
                user.Contacts.Add(new Contact
                {
                    Id = Guid.NewGuid(),
                    ContactType = c.ContactType,
                    ContactValue = c.ContactValue,
                    UserId = user.Id,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }
        }
    }

    // 4. Salvar todas as mudanças
    await _userRepository.UpdateAsync(user, ct);
    
    return true;
}
```

### SQL Gerado

```sql
BEGIN TRANSACTION;

  -- 1. Atualizar User
  UPDATE Users 
  SET Name = 'João Silva', UpdatedAt = '2025-10-01'
  WHERE Id = 'user-123';

  -- 2. ATUALIZAR Contact existente (se valor mudou)
  UPDATE Contacts 
  SET ContactValue = 'joao.silva@email.com', UpdatedAt = '2025-10-01'
  WHERE Id = 'contact-1';

  UPDATE Contacts 
  SET ContactValue = '11988888888', UpdatedAt = '2025-10-01'
  WHERE Id = 'contact-2';

  -- 3. INSERIR apenas Contacts novos (se houver tipo novo)
  -- (neste exemplo, não há tipos novos)

  -- 4. DELETAR apenas Contacts removidos (se houver)
  -- (neste exemplo, não há remoções)

COMMIT;
```

### ✅ Vantagens

- ✅ **Eficiente** - Faz apenas UPDATEs quando valor muda
- ✅ **Mantém IDs** - Contacts existentes mantêm seus IDs
- ✅ **Auditável** - Preserva histórico (CreatedAt inalterado)
- ✅ **Escalável** - Funciona bem com muitos Contacts
- ✅ **Flexível** - Adiciona/Remove/Atualiza conforme necessário

### ❌ Desvantagens

- ⚠️ **Complexidade** - Mais código para manter
- ⚠️ **Lógica** - Precisa definir critério de "mesmo Contact" (aqui usamos `ContactType`)

### 📊 Quando usar

- ✅ **RECOMENDADO para a maioria dos casos**
- ✅ Precisa manter IDs (referências externas)
- ✅ Tem auditoria/logs
- ✅ Muitas entidades na coleção
- ✅ Performance é importante

---

## 🎯 Abordagem 3: Patch com IDs (Mais Complexo)

### Estratégia
**"Cliente envia IDs dos Contacts existentes para atualizar"**

### DTO Modificado

```csharp
public class ContactDTO
{
    public Guid? Id { get; set; }        // ← NULL = criar novo, com valor = atualizar
    public ContactTypeEnum ContactType { get; set; }
    public string ContactValue { get; set; }
}

public class UpdateUserCommand
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Document { get; set; }
    public List<ContactDTO> Contacts { get; set; }  // Pode ter IDs
}
```

### Implementação

```csharp
public async Task<bool> Handle(UpdateUserCommand request, CancellationToken ct)
{
    // 1. Buscar User com Contacts
    var user = await _userRepository.GetByIdAsync(request.Id, ct);
    if (user == null)
        throw new EntityNotFoundException("User", request.Id);

    // 2. Atualizar User
    user.Name = request.Name;
    user.Document = request.Document;
    user.UpdatedAt = DateTime.UtcNow;

    // 3. PATCH dos Contacts
    if (request.Contacts != null)
    {
        // IDs que vieram no request
        var requestContactIds = request.Contacts
            .Where(c => c.Id.HasValue)
            .Select(c => c.Id.Value)
            .ToHashSet();

        // 3.1. DELETAR Contacts que NÃO vieram no request
        var contactsToRemove = user.Contacts
            .Where(c => !requestContactIds.Contains(c.Id))
            .ToList();

        foreach (var contact in contactsToRemove)
        {
            user.Contacts.Remove(contact);
        }

        // 3.2. ATUALIZAR ou ADICIONAR
        foreach (var c in request.Contacts)
        {
            if (c.Id.HasValue)
            {
                // ATUALIZAR Contact existente
                var existingContact = user.Contacts
                    .FirstOrDefault(x => x.Id == c.Id.Value);

                if (existingContact != null)
                {
                    existingContact.ContactType = c.ContactType;
                    existingContact.ContactValue = c.ContactValue;
                    existingContact.UpdatedAt = DateTime.UtcNow;
                }
                else
                {
                    throw new EntityNotFoundException("Contact", c.Id.Value);
                }
            }
            else
            {
                // ADICIONAR Contact novo
                user.Contacts.Add(new Contact
                {
                    Id = Guid.NewGuid(),
                    ContactType = c.ContactType,
                    ContactValue = c.ContactValue,
                    UserId = user.Id,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }
        }
    }

    // 4. Salvar
    await _userRepository.UpdateAsync(user, ct);
    
    return true;
}
```

### Exemplo de Request

```json
{
  "id": "user-123",
  "name": "João Silva",
  "document": "12345678900",
  "contacts": [
    {
      "id": "contact-1",              // ← TEM ID = atualizar
      "contactType": 1,
      "contactValue": "joao.silva@email.com"
    },
    {
      "id": null,                     // ← SEM ID = criar novo
      "contactType": 3,
      "contactValue": "@joaosilva"
    }
  ]
}
// Contact-2 NÃO veio na lista → será DELETADO
```

### ✅ Vantagens

- ✅ **Controle total** - Cliente decide o que ADD/UPDATE/DELETE
- ✅ **Flexível** - Pode atualizar qualquer combinação
- ✅ **Preciso** - Atualiza exatamente o que precisa
- ✅ **API RESTful** - Segue padrões de PATCH

### ❌ Desvantagens

- ❌ **Complexidade no cliente** - Frontend precisa gerenciar IDs
- ❌ **Segurança** - Cliente pode tentar atualizar IDs de outros users
- ❌ **Validação** - Precisa validar que ID pertence ao User
- ❌ **Erro** - Se ID não existe, pode dar erro

### 📊 Quando usar

- ✅ API pública com controle fino
- ✅ Frontend sofisticado (React/Vue com state management)
- ✅ Necessita de operações granulares
- ⚠️ **Só use se realmente precisar desse nível de controle**

---

## 📊 Comparação

| Aspecto | Substituição | Merge Inteligente | Patch com IDs |
|---------|--------------|-------------------|---------------|
| **Complexidade** | 🟢 Simples | 🟡 Médio | 🔴 Complexo |
| **Performance** | 🟡 DELETE+INSERT | 🟢 Apenas UPDATE | 🟢 Apenas UPDATE |
| **Mantém IDs** | ❌ Não | ✅ Sim | ✅ Sim |
| **Auditoria** | ❌ Perde histórico | ✅ Mantém | ✅ Mantém |
| **Cliente** | 🟢 Simples | 🟢 Simples | 🔴 Complexo |
| **Validação** | 🟢 Mínima | 🟡 Média | 🔴 Precisa validar IDs |
| **Uso comum** | APIs internas | **RECOMENDADO** | APIs avançadas |

---

## 🎯 Recomendação

### Para o seu projeto, recomendo: **Abordagem 2 (Merge Inteligente)**

**Por quê?**

1. ✅ **Balanceado** - Bom compromisso entre simplicidade e eficiência
2. ✅ **Performático** - Faz apenas UPDATEs necessários
3. ✅ **Mantém IDs** - Contacts não mudam de ID desnecessariamente
4. ✅ **Simples para o cliente** - Frontend não precisa gerenciar IDs
5. ✅ **Auditável** - Mantém `CreatedAt` original

### Critério de "mesmo Contact"

No exemplo, usei `ContactType` como critério:
- **1 Email por User**
- **1 Telefone por User**
- **1 WhatsApp por User**

Se precisar de **múltiplos Contacts do mesmo tipo**, use **Abordagem 3 (Patch com IDs)**.

---

## 🔧 Implementação Final (Recomendada)

```csharp
public class UpdateUserCommandHandler : ICommandHandler<UpdateUserCommand, bool>
{
    private readonly IUserRepository _userRepository;

    public UpdateUserCommandHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<bool> Handle(UpdateUserCommand request, CancellationToken ct)
    {
        // 1. Buscar User com Contacts
        var user = await _userRepository.GetByIdAsync(request.Id, ct);
        if (user == null)
            throw new Domain.Exceptions.EntityNotFoundException("User", request.Id);

        // 2. Atualizar dados do User
        user.Name = request.Name;
        user.Document = request.Document;
        user.UpdatedAt = DateTime.UtcNow;

        // 3. Merge Inteligente dos Contacts
        if (request.Contacts != null)
        {
            var requestContactTypes = request.Contacts
                .Select(c => c.ContactType)
                .ToHashSet();

            // Deletar Contacts que não vieram
            var contactsToRemove = user.Contacts
                .Where(c => !requestContactTypes.Contains(c.ContactType))
                .ToList();

            foreach (var contact in contactsToRemove)
            {
                user.Contacts.Remove(contact);
            }

            // Atualizar ou Adicionar Contacts
            foreach (var c in request.Contacts)
            {
                var existingContact = user.Contacts
                    .FirstOrDefault(x => x.ContactType == c.ContactType);

                if (existingContact != null)
                {
                    // Atualizar apenas se o valor mudou
                    if (existingContact.ContactValue != c.ContactValue)
                    {
                        existingContact.ContactValue = c.ContactValue;
                        existingContact.UpdatedAt = DateTime.UtcNow;
                    }
                }
                else
                {
                    // Adicionar novo
                    user.Contacts.Add(new Domain.ValueObjects.Contact
                    {
                        Id = Guid.NewGuid(),
                        ContactType = c.ContactType,
                        ContactValue = c.ContactValue,
                        UserId = user.Id,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    });
                }
            }
        }

        // 4. Salvar tudo em uma transação
        await _userRepository.UpdateAsync(user, ct);
        
        return true;
    }
}
```

---

## 📚 Referências

- [EF Core Change Tracking](https://learn.microsoft.com/en-us/ef/core/change-tracking/)
- [Update Related Data](https://learn.microsoft.com/en-us/ef/core/saving/related-data)
- [Collection Navigation Properties](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/navigations)
