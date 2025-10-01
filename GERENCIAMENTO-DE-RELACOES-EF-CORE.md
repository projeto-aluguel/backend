# 🔗 Gerenciamento de Relações no EF Core - ProjetoAluguel

## 📚 Índice
- [Como o EF Core Rastreia Relações](#como-o-ef-core-rastreia-relações)
- [Salvando Entidades Relacionadas](#salvando-entidades-relacionadas)
- [Quando NÃO usar repositórios separados](#quando-não-usar-repositórios-separados)
- [Quando SIM usar repositórios separados](#quando-sim-usar-repositórios-separados)

---

## 🎯 Como o EF Core Rastreia Relações

### Change Tracker

O EF Core possui um **Change Tracker** que monitora TODAS as entidades e seus relacionamentos:

```csharp
var user = new User { Name = "João" };
user.Contacts.Add(new Contact { ContactValue = "email@test.com" });

_context.Users.Add(user);  // ← Marca User como "Added"
                           // ← TAMBÉM marca Contact como "Added" (automático!)

await _context.SaveChangesAsync();
// Salva User E Contact em UMA transação
```

**O EF Core detecta:**
- ✅ User novo → INSERT
- ✅ Contact novo na coleção → INSERT
- ✅ FK (UserId) é preenchido automaticamente
- ✅ Tudo em uma transação

---

## 💾 Salvando Entidades Relacionadas

### ✅ Abordagem CORRETA (Seu código atual)

```csharp
public async Task<Guid> Handle(CreateUserCommand request, CancellationToken ct)
{
    // 1. Criar User
    var user = new User 
    { 
        Id = Guid.NewGuid(),
        Name = request.Name 
    };

    // 2. Adicionar Contacts à coleção
    foreach (var c in request.Contacts)
    {
        user.Contacts.Add(new Contact 
        { 
            Id = Guid.NewGuid(),
            ContactValue = c.ContactValue,
            UserId = user.Id  // ← Pode definir ou deixar EF Core preencher
        });
    }

    // 3. Salvar User (EF Core salva Contacts também!)
    await _userRepository.CreateAsync(user, ct);
    
    return user.Id;
}
```

**SQL Gerado:**
```sql
BEGIN TRANSACTION;
  INSERT INTO Users (Id, Name, Document, UserType, CreatedAt, UpdatedAt)
  VALUES ('guid-1', 'João', '12345678900', 1, '2025-10-01', '2025-10-01');
  
  INSERT INTO Contacts (Id, UserId, ContactType, ContactValue, CreatedAt, UpdatedAt)
  VALUES ('guid-2', 'guid-1', 1, 'email@test.com', '2025-10-01', '2025-10-01');
  
  INSERT INTO Contacts (Id, UserId, ContactType, ContactValue, CreatedAt, UpdatedAt)
  VALUES ('guid-3', 'guid-1', 2, '11999999999', '2025-10-01', '2025-10-01');
COMMIT;
```

**Características:**
- ✅ **Atômico** - Tudo salvo junto ou nada
- ✅ **Consistente** - FK sempre correto
- ✅ **Automático** - EF Core gerencia tudo
- ✅ **Eficiente** - Uma transação só

### ❌ Abordagem ERRADA (Usar ContactRepository separadamente)

```csharp
public async Task<Guid> Handle(CreateUserCommand request, CancellationToken ct)
{
    // 1. Criar User
    var user = new User { Name = "João" };
    await _userRepository.CreateAsync(user, ct);  // ← Transação 1 (COMMIT)

    // 2. Criar Contacts separadamente
    foreach (var c in request.Contacts)
    {
        var contact = new Contact 
        { 
            UserId = user.Id,
            ContactValue = c.ContactValue 
        };
        await _contactRepository.CreateAsync(contact, ct);  // ← Transação 2, 3, 4... (COMMIT cada)
    }
    
    return user.Id;
}
```

**SQL Gerado:**
```sql
-- Transação 1
BEGIN TRANSACTION;
  INSERT INTO Users (...) VALUES (...);
COMMIT;  -- ← User JÁ FOI SALVO!

-- Transação 2
BEGIN TRANSACTION;
  INSERT INTO Contacts (...) VALUES (...);
COMMIT;

-- Transação 3
BEGIN TRANSACTION;
  INSERT INTO Contacts (...) VALUES (...);
COMMIT;  -- ← Se FALHAR aqui, User e 1º Contact já foram salvos!
```

**Problemas:**
- ❌ **Não é atômico** - User pode ser salvo sem Contacts
- ❌ **Inconsistência** - Se 2º Contact falhar, User + 1º Contact ficam órfãos
- ❌ **Ineficiente** - Múltiplas transações
- ❌ **Difícil fazer rollback** - Precisa de transação explícita

---

## 🚫 Quando NÃO usar repositórios separados

### Cenário 1: Agregado Root + Entidades Filhas

**NÃO use** repositório separado quando a entidade filha **pertence ao agregado root**:

```csharp
// ❌ ERRADO
public async Task<Guid> CreateUserWithContactsAsync(CreateUserCommand request)
{
    var user = new User { ... };
    await _userRepository.CreateAsync(user);  // Transação 1
    
    foreach (var c in request.Contacts)
    {
        await _contactRepository.CreateAsync(new Contact { UserId = user.Id });  // Transação 2, 3...
    }
    
    return user.Id;
}

// ✅ CERTO
public async Task<Guid> CreateUserWithContactsAsync(CreateUserCommand request)
{
    var user = new User { ... };
    
    foreach (var c in request.Contacts)
    {
        user.Contacts.Add(new Contact { ... });  // Apenas adiciona à coleção
    }
    
    await _userRepository.CreateAsync(user);  // Salva tudo junto!
    
    return user.Id;
}
```

### Cenário 2: Relações 1-N simples

```csharp
// Contract tem Payments
var contract = new Contract { ... };

// ❌ ERRADO
await _contractRepository.CreateAsync(contract);
foreach (var payment in GeneratePayments(contract))
{
    await _paymentRepository.CreateAsync(payment);  // Múltiplas transações
}

// ✅ CERTO (se Payments fazem parte do agregado)
contract.Payments.AddRange(GeneratePayments(contract));
await _contractRepository.CreateAsync(contract);  // Salva tudo junto
```

---

## ✅ Quando SIM usar repositórios separados

### Cenário 1: Agregados Independentes

Quando as entidades são **agregados root separados**:

```csharp
// ✅ CORRETO - Contract e Property são agregados independentes
public async Task<Guid> CreateContractAsync(CreateContractCommand request, CancellationToken ct)
{
    // 1. Buscar Property (agregado independente)
    var property = await _propertyRepository.GetByIdAsync(request.PropertyId, ct);
    if (property == null)
        throw new EntityNotFoundException("Property", request.PropertyId);

    // 2. Criar Contract (outro agregado)
    var contract = new Contract 
    { 
        PropertyId = property.Id,  // ← Apenas FK, não carrega Property inteiro
        TenantId = request.TenantId
    };

    // 3. Salvar Contract
    await _contractRepository.CreateAsync(contract, ct);
    
    return contract.Id;
}
```

**Por quê?**
- Property existe independentemente de Contract
- Contract existe independentemente de Property
- São agregados root separados

### Cenário 2: Operações CRUD diretas em entidades

```csharp
// ✅ CORRETO - Adicionar Contact a um User existente
public async Task<Guid> AddContactToUserAsync(Guid userId, ContactTypeEnum type, string value)
{
    // Opção 1: Via UserRepository (recomendado se Contact faz parte do agregado)
    var user = await _userRepository.GetByIdAsync(userId);
    if (user == null)
        throw new EntityNotFoundException("User", userId);
    
    user.Contacts.Add(new Contact 
    { 
        Id = Guid.NewGuid(),
        ContactType = type,
        ContactValue = value 
    });
    
    await _context.SaveChangesAsync();  // Salva apenas o Contact novo
    
    return user.Id;

    // Opção 2: Via ContactRepository (se Contact for independente)
    var contact = new Contact 
    { 
        UserId = userId,
        ContactType = type,
        ContactValue = value 
    };
    
    await _contactRepository.CreateAsync(contact);
    return contact.Id;
}
```

### Cenário 3: Queries Específicas

```csharp
// ✅ CORRETO - Buscar Contacts diretamente
public async Task<List<Contact>> GetEmailContactsAsync(CancellationToken ct)
{
    // Usa ContactRepository para query específica
    return await _contactRepository.GetByTypeAsync(ContactTypeEnum.Email, ct);
}

// ✅ CORRETO - Buscar Contacts de um User
public async Task<List<Contact>> GetUserContactsAsync(Guid userId, CancellationToken ct)
{
    // Pode usar UserRepository OU ContactRepository
    
    // Opção 1: Via User
    var user = await _userRepository.GetByIdAsync(userId, ct);
    return user.Contacts.ToList();
    
    // Opção 2: Via Contacts (mais eficiente se só quer Contacts)
    return await _contactRepository.GetByUserIdAsync(userId, ct);
}
```

---

## 🎓 Regras Práticas

### Use apenas o Repository do Agregado Root quando:

✅ Criar entidade pai + filhos juntos (User + Contacts)
✅ Atualizar pai e filhos juntos
✅ Deletar em cascata
✅ Entidade filha NÃO existe sem o pai

### Use Repository da entidade filha quando:

✅ Operação direta na filha (buscar, atualizar)
✅ Queries específicas (ex: buscar todos emails)
✅ Adicionar/remover filhas de um pai existente
✅ Entidade filha tem lógica independente

---

## 📊 Comparação Visual

### Criar User com Contacts

```
❌ ABORDAGEM ERRADA (múltiplos repositórios)
┌────────────────────────────────────────┐
│ 1. UserRepository.CreateAsync(user)    │ → COMMIT (Transação 1)
├────────────────────────────────────────┤
│ 2. ContactRepository.CreateAsync(c1)   │ → COMMIT (Transação 2)
├────────────────────────────────────────┤
│ 3. ContactRepository.CreateAsync(c2)   │ → COMMIT (Transação 3)
├────────────────────────────────────────┤
│ 4. ContactRepository.CreateAsync(c3)   │ → FALHA! ❌
└────────────────────────────────────────┘
Resultado: User + 2 Contacts salvos, 3º Contact perdido
```

```
✅ ABORDAGEM CORRETA (um repositório)
┌────────────────────────────────────────┐
│ user.Contacts.Add(c1)                  │
│ user.Contacts.Add(c2)                  │
│ user.Contacts.Add(c3)                  │
│ UserRepository.CreateAsync(user)       │ → COMMIT (Transação única)
└────────────────────────────────────────┘
Resultado: User + 3 Contacts salvos juntos OU nada salvo
```

---

## 🔧 Implementação Correta para ContactRepository

O `ContactRepository` deve ser usado para **operações diretas** em Contacts, NÃO para criar junto com User:

```csharp
public interface IContactRepository
{
    // ✅ Buscar Contact específico
    Task<Contact?> GetByIdAsync(Guid id, CancellationToken ct = default);
    
    // ✅ Buscar Contacts de um User
    Task<List<Contact>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    
    // ✅ Buscar por tipo
    Task<List<Contact>> GetByTypeAsync(ContactTypeEnum type, CancellationToken ct = default);
    
    // ✅ Atualizar Contact existente
    Task<Contact> UpdateAsync(Contact contact, CancellationToken ct = default);
    
    // ✅ Deletar Contact
    Task<bool> DeleteAsync(Guid id, CancellationToken ct = default);
    
    // ⚠️ CreateAsync: Só use para adicionar Contact a User EXISTENTE
    Task<Contact> CreateAsync(Contact contact, CancellationToken ct = default);
}
```

**Casos de uso válidos para `ContactRepository.CreateAsync()`:**

```csharp
// ✅ Caso 1: Adicionar Contact a User existente
public async Task<Guid> AddContactToExistingUserAsync(Guid userId, ContactDto dto)
{
    // Validar que User existe
    var userExists = await _userRepository.ExistsAsync(userId);
    if (!userExists)
        throw new EntityNotFoundException("User", userId);
    
    var contact = new Contact 
    { 
        UserId = userId,
        ContactType = dto.ContactType,
        ContactValue = dto.ContactValue 
    };
    
    await _contactRepository.CreateAsync(contact);
    return contact.Id;
}

// ✅ Caso 2: Importação/migração de dados
public async Task ImportContactsAsync(List<ContactImportDto> imports)
{
    foreach (var import in imports)
    {
        var contact = new Contact { ... };
        await _contactRepository.CreateAsync(contact);
    }
}
```

---

## 📋 Checklist

### Ao criar User com Contacts:

- [x] ✅ Adicionar Contacts à coleção `user.Contacts.Add()`
- [x] ✅ Salvar apenas via `UserRepository.CreateAsync(user)`
- [ ] ❌ NÃO usar `ContactRepository.CreateAsync()` no loop
- [ ] ❌ NÃO fazer múltiplos `SaveChangesAsync()`

### Ao adicionar Contact a User existente:

- [ ] ✅ Buscar User via `UserRepository.GetByIdAsync()`
- [ ] ✅ Adicionar à coleção `user.Contacts.Add()`
- [ ] ✅ Salvar via `_context.SaveChangesAsync()`
- [ ] ⚠️ OU usar `ContactRepository.CreateAsync()` diretamente (se preferir)

### Ao buscar Contacts:

- [ ] ✅ Use `ContactRepository` para queries específicas
- [ ] ✅ Use `UserRepository` se precisar do User também

---

## 🎯 Resumo

### Seu código ATUAL está CORRETO:

```csharp
var user = new User { ... };

// Adiciona à coleção
foreach (var c in request.Contacts)
{
    user.Contacts.Add(new Contact { ... });
}

// Salva tudo junto (User + Contacts)
await _userRepository.CreateAsync(user, cancellationToken);
```

### Por quê?

✅ **Atômico** - Tudo em uma transação
✅ **Consistente** - FK sempre correto
✅ **Eficiente** - Menos roundtrips ao banco
✅ **Simples** - Deixa EF Core gerenciar
✅ **Seguro** - Se falhar, ROLLBACK de tudo

---

## 📚 Referências

- [EF Core Change Tracking](https://learn.microsoft.com/en-us/ef/core/change-tracking/)
- [EF Core Relationships](https://learn.microsoft.com/en-us/ef/core/modeling/relationships)
- [Aggregate Pattern - DDD](https://martinfowler.com/bliki/DDD_Aggregate.html)
