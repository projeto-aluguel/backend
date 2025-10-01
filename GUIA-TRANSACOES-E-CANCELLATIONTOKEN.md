# 🔒 Transações e CancellationToken - ProjetoAluguel

## 📚 Índice
- [Transações Automáticas do EF Core](#transações-automáticas-do-ef-core)
- [Quando usar Transações Explícitas](#quando-usar-transações-explícitas)
- [CancellationToken](#cancellationtoken)
- [Exemplos Práticos](#exemplos-práticos)

---

## 🔄 Transações Automáticas do EF Core

### Como Funciona

O **Entity Framework Core** possui transações **IMPLÍCITAS** por padrão:

```csharp
// Este código JÁ É TRANSACIONAL automaticamente!
var user = new User { Name = "João" };
user.Contacts.Add(new Contact { ContactValue = "email@test.com" });

await _context.SaveChangesAsync();  // ← Tudo em UMA transação
```

**SQL Gerado:**
```sql
BEGIN TRANSACTION;
  INSERT INTO Users (Id, Name, ...) VALUES (...);
  INSERT INTO Contacts (Id, UserId, ...) VALUES (...);
COMMIT;
```

### ✅ Garantias Automáticas

| Cenário | Comportamento |
|---------|--------------|
| **Sucesso** | Todos os INSERTs/UPDATEs são commitados juntos |
| **Erro** | ROLLBACK automático de TUDO |
| **Exception** | Nenhuma mudança é salva no banco |
| **Constraint violation** | ROLLBACK automático |

### 📊 Exemplo Prático

```csharp
// Cenário: Criar User com 3 Contacts
var user = new User 
{ 
    Id = Guid.NewGuid(),
    Name = "Maria",
    Document = "12345678900"
};

user.Contacts.Add(new Contact { ContactValue = "email1@test.com" });
user.Contacts.Add(new Contact { ContactValue = "email2@test.com" });
user.Contacts.Add(new Contact { ContactValue = "invalid" }); // ← Vai falhar validação

await _context.SaveChangesAsync();
// Se o 3º contact falhar, NADA é salvo (nem User, nem os 2 primeiros Contacts)
```

---

## ⚠️ Quando Usar Transações Explícitas

### Cenário 1: Múltiplos SaveChanges

```csharp
// ❌ PROBLEMA: Cada SaveChanges é uma transação separada
var user = new User { Name = "João" };
await _context.SaveChangesAsync();  // ← Transação 1

var property = new Property { LandlordId = user.Id };
await _context.SaveChangesAsync();  // ← Transação 2
// Se falhar aqui, User já foi salvo (INCONSISTÊNCIA!)
```

```csharp
// ✅ SOLUÇÃO: Transação explícita
using var transaction = await _context.Database.BeginTransactionAsync();
try
{
    var user = new User { Name = "João" };
    await _context.SaveChangesAsync();

    var property = new Property { LandlordId = user.Id };
    await _context.SaveChangesAsync();

    await transaction.CommitAsync();
}
catch
{
    await transaction.RollbackAsync();
    throw;
}
```

### Cenário 2: Operações em Múltiplos Agregados

```csharp
// Criar Contract + Gerar primeiros Payments
public async Task<Guid> Handle(CreateContractCommand request, CancellationToken ct)
{
    using var transaction = await _context.Database.BeginTransactionAsync(ct);
    try
    {
        // 1. Criar contrato
        var contract = new Contract { ... };
        await _context.SaveChangesAsync(ct);

        // 2. Gerar pagamentos mensais (12 meses)
        for (int i = 0; i < 12; i++)
        {
            var payment = new Payment 
            { 
                ContractId = contract.Id,
                DueDate = contract.StartDate.AddMonths(i),
                Amount = contract.MonthlyRent
            };
            _context.Payments.Add(payment);
        }
        await _context.SaveChangesAsync(ct);

        await transaction.CommitAsync(ct);
        return contract.Id;
    }
    catch
    {
        await transaction.RollbackAsync(ct);
        throw;
    }
}
```

### Cenário 3: Operações Externas + Banco

```csharp
// Salvar arquivo + registro no banco
public async Task<Guid> UploadPropertyImageAsync(Guid propertyId, Stream image)
{
    using var transaction = await _context.Database.BeginTransactionAsync();
    try
    {
        // 1. Upload do arquivo (operação externa)
        var imageUrl = await _fileStorage.UploadAsync(image);

        // 2. Salvar URL no banco
        var property = await _context.Properties.FindAsync(propertyId);
        property.ImagesUrl.Add(imageUrl);
        await _context.SaveChangesAsync();

        await transaction.CommitAsync();
        return property.Id;
    }
    catch
    {
        // Deletar arquivo se banco falhar
        await _fileStorage.DeleteAsync(imageUrl);
        await transaction.RollbackAsync();
        throw;
    }
}
```

---

## 🛑 CancellationToken

### O que é?

`CancellationToken` permite **cancelar operações assíncronas** quando:
- Usuário cancela a requisição (fecha o navegador)
- Timeout da requisição
- Aplicação está sendo encerrada

### ❌ Problema Sem CancellationToken

```csharp
// Handler recebe token mas não usa
public async Task<Guid> Handle(CreateUserCommand request, CancellationToken ct)
{
    await _repository.CreateAsync(user);  // ← Não pode ser cancelado!
    // Se usuário fechar o navegador, a operação continua rodando no servidor
}
```

**Consequências:**
- ❌ Desperdício de recursos do servidor
- ❌ Queries longas continuam executando
- ❌ Possíveis deadlocks
- ❌ Logs de timeout enganosos

### ✅ Solução: Propagar CancellationToken

```csharp
// 1. Interface do Repository
Task<User> CreateAsync(User user, CancellationToken ct = default);

// 2. Implementação
public async Task<User> CreateAsync(User user, CancellationToken ct = default)
{
    _context.Users.Add(user);
    await _context.SaveChangesAsync(ct);  // ← Token propagado
    return user;
}

// 3. Handler
public async Task<Guid> Handle(CreateUserCommand request, CancellationToken ct)
{
    await _repository.CreateAsync(user, ct);  // ← Token passado
    return user.Id;
}
```

### 🎯 Como Funciona

```csharp
// Usuário faz requisição
POST /api/users
{
  "name": "João",
  "document": "12345678900"
}

// Servidor inicia processamento
Handler → Repository → DbContext

// Usuário CANCELA (fecha navegador)
// CancellationToken é sinalizado

// EF Core verifica o token ANTES de executar SQL
if (ct.IsCancellationRequested)
    throw new OperationCanceledException();

// Query NÃO é executada no banco
// Recursos são liberados imediatamente
```

### 📊 Benefícios Reais

```csharp
// Query pesada em uma lista grande
public async Task<List<User>> GetAllAsync(CancellationToken ct)
{
    return await _context.Users
        .Include(u => u.Contacts)
        .Include(u => u.Properties)
        .ToListAsync(ct);  // ← Se cancelar, para na hora
}

// Sem CancellationToken:
// - Query completa no banco (pode levar 10s)
// - Resultado é descartado
// - Servidor gastou recursos à toa

// Com CancellationToken:
// - Query é cancelada imediatamente
// - Banco libera recursos
// - Servidor fica disponível para outras requisições
```

---

## 💡 Exemplos Práticos

### Exemplo 1: Create com Validação

```csharp
public async Task<Guid> Handle(CreateUserCommand request, CancellationToken ct)
{
    // 1. Validar duplicidade (pode ser cancelado)
    var exists = await _repository.ExistsByDocumentAsync(request.Document, ct);
    if (exists)
        throw new DuplicateDocumentException(request.Document);

    // 2. Criar entidade
    var user = new User 
    { 
        Name = request.Name,
        Document = request.Document 
    };

    // 3. Adicionar contacts
    foreach (var c in request.Contacts)
    {
        user.Contacts.Add(new Contact { ContactValue = c.ContactValue });
    }

    // 4. Salvar (pode ser cancelado)
    await _repository.CreateAsync(user, ct);
    
    return user.Id;
}
```

**Comportamento:**
- Se cancelar durante validação → Nada é salvo
- Se cancelar durante SaveChanges → ROLLBACK automático
- Tudo é atômico e cancelável

### Exemplo 2: Update com Validação Complexa

```csharp
public async Task<bool> Handle(UpdateContractCommand request, CancellationToken ct)
{
    using var transaction = await _context.Database.BeginTransactionAsync(ct);
    try
    {
        // 1. Buscar contrato (cancelável)
        var contract = await _repository.GetByIdAsync(request.Id, ct);
        if (contract == null)
            throw new EntityNotFoundException("Contract", request.Id);

        // 2. Validar se pode atualizar (cancelável)
        var hasActivePendingPayments = await _paymentRepository
            .HasPendingPaymentsAsync(contract.Id, ct);
        if (hasActivePendingPayments)
            throw new DomainException("Não pode alterar contrato com pagamentos pendentes");

        // 3. Atualizar
        contract.MonthlyRent = request.NewMonthlyRent;
        contract.Version++;
        
        // 4. Salvar (cancelável)
        await _context.SaveChangesAsync(ct);

        await transaction.CommitAsync(ct);
        return true;
    }
    catch
    {
        await transaction.RollbackAsync(ct);
        throw;
    }
}
```

### Exemplo 3: Bulk Operation

```csharp
// Gerar pagamentos para todos os contratos ativos
public async Task GenerateMonthlyPaymentsAsync(CancellationToken ct)
{
    // 1. Buscar contratos ativos (cancelável)
    var activeContracts = await _contractRepository
        .GetActiveContractsAsync(ct);

    // 2. Processar em lote
    foreach (var contract in activeContracts)
    {
        // Verificar cancelamento a cada iteração
        ct.ThrowIfCancellationRequested();

        var payment = new Payment
        {
            ContractId = contract.Id,
            Amount = contract.MonthlyRent,
            DueDate = DateTime.Today.AddMonths(1)
        };

        _context.Payments.Add(payment);
    }

    // 3. Salvar tudo (cancelável)
    await _context.SaveChangesAsync(ct);
}
```

---

## 📋 Checklist de Boas Práticas

### ✅ Sempre fazer:

- [x] Propagar `CancellationToken` em TODOS os métodos assíncronos
- [x] Usar `= default` para tornar o token opcional
- [x] Passar token para `SaveChangesAsync(ct)`
- [x] Passar token para queries LINQ (`.ToListAsync(ct)`, `.FirstOrDefaultAsync(ct)`)
- [x] Validar duplicidade ANTES de criar entidades
- [x] Lançar exceções de domínio quando apropriado
- [x] Deixar EF Core gerenciar transações simples automaticamente

### ⚠️ Considerar transações explícitas quando:

- [ ] Múltiplos `SaveChangesAsync()` em sequência
- [ ] Operações em agregados diferentes
- [ ] Combinação de operações de banco + operações externas
- [ ] Lógica complexa que requer rollback condicional

### ❌ Evitar:

- [ ] Ignorar `CancellationToken` recebido
- [ ] Criar transações para operações simples (CRUD básico)
- [ ] Esquecer de fazer `CommitAsync()` em transações explícitas
- [ ] Não propagar exceptions em blocos try/catch

---

## 🎓 Resumo

### Transações

| Tipo | Quando Usar | Exemplo |
|------|-------------|---------|
| **Implícita (automática)** | 1 SaveChanges | `CreateUserAsync` |
| **Explícita** | Múltiplos SaveChanges | `CreateContractWithPayments` |
| **Explícita** | Operações externas + DB | `UploadImageAndSave` |

### CancellationToken

```csharp
// ✅ SEMPRE propague o token
Task<User> CreateAsync(User user, CancellationToken ct = default);

// ✅ SEMPRE passe para SaveChangesAsync
await _context.SaveChangesAsync(ct);

// ✅ SEMPRE passe para queries
await _context.Users.ToListAsync(ct);

// ✅ SEMPRE receba do MediatR Handler
public async Task<Guid> Handle(Command request, CancellationToken ct)
```

### Estrutura Atual do Projeto

```
✅ Handler recebe CancellationToken do MediatR
✅ Handler passa para Repository
✅ Repository passa para SaveChangesAsync
✅ Queries usam CancellationToken
✅ Validações antes de criar
✅ Exceptions de domínio apropriadas
✅ Transação implícita para User + Contacts
```

---

## 📚 Referências

- [EF Core Transactions](https://learn.microsoft.com/en-us/ef/core/saving/transactions)
- [CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken)
- [SaveChanges vs SaveChangesAsync](https://learn.microsoft.com/en-us/ef/core/saving/basic)
