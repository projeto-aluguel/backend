# 🔍 Troubleshooting - EF Core Change Tracking

## 🐛 Erro: "Expected to affect 1 row(s), but actually affected 0 row(s)"

### O que significa?

Este erro ocorre quando o EF Core tenta fazer um UPDATE/DELETE mas **nenhuma linha** foi afetada no banco.

### Causas Comuns

| Causa | Descrição | Solução |
|-------|-----------|---------|
| **Entidade não existe** | ID não encontrado no banco | Validar antes com GetByIdAsync |
| **Tracking incorreto** | Entidade não está rastreada | Attach ou Update |
| **Concorrência Otimista** | Versão/RowVersion mudou | Reload e retry |
| **Estado Detached** | Entidade desconectada do contexto | Anexar ao contexto |

---

## 🔄 Estados do Change Tracker

O EF Core rastreia entidades em 5 estados:

```
┌─────────────┬──────────────────────────────────────┐
│   Estado    │            O que acontece            │
├─────────────┼──────────────────────────────────────┤
│  Detached   │ NÃO rastreado - nada acontece        │
│  Unchanged  │ Rastreado - sem mudanças             │
│  Modified   │ Rastreado - será UPDATE              │
│  Added      │ Rastreado - será INSERT              │
│  Deleted    │ Rastreado - será DELETE              │
└─────────────┴──────────────────────────────────────┘
```

### Como Verificar o Estado

```csharp
var entry = _context.Entry(user);
Console.WriteLine($"Estado: {entry.State}");

// Possíveis valores:
// - EntityState.Detached
// - EntityState.Unchanged
// - EntityState.Modified
// - EntityState.Added
// - EntityState.Deleted
```

---

## 🔧 Soluções Implementadas

### Problema no seu projeto

Quando fazíamos:
1. `GetByIdAsync` → User fica rastreado (Unchanged)
2. Modificar propriedades → Deveria ficar Modified
3. `UpdateAsync` → Chamava SaveChanges sem marcar como Modified
4. EF Core não detectava mudanças → **0 rows affected**

### ✅ Solução Implementada

```csharp
public async Task<User> UpdateAsync(User user, CancellationToken ct = default)
{
    user.UpdatedAt = DateTime.UtcNow;
    
    var entry = _context.Entry(user);
    
    if (entry.State == EntityState.Detached)
    {
        // Entidade não rastreada → Anexar e marcar como Modified
        _context.Users.Attach(user);
        entry.State = EntityState.Modified;
    }
    // Se já rastreada → EF Core detecta mudanças automaticamente
    
    await _context.SaveChangesAsync(ct);
    return user;
}
```

**Comportamento:**
- Se `Detached` → Anexa e marca como Modified → UPDATE
- Se `Unchanged/Modified` → Apenas salva → UPDATE se houver mudanças
- Contacts são rastreados automaticamente (cascade)

---

## 📊 Padrões de Update no EF Core

### Padrão 1: Disconnected Scenario (API REST típico)

```csharp
// Cliente envia User completo
[HttpPut("{id}")]
public async Task<IActionResult> Update(Guid id, UserDto dto)
{
    // User NÃO está rastreado (veio do JSON)
    var user = new User 
    { 
        Id = id,
        Name = dto.Name,
        Document = dto.Document 
    };
    
    // Precisa anexar e marcar como Modified
    _context.Users.Attach(user);
    _context.Entry(user).State = EntityState.Modified;
    
    await _context.SaveChangesAsync();
    return Ok();
}
```

### Padrão 2: Connected Scenario (seu caso)

```csharp
// Buscar primeiro (fica rastreado)
var user = await _repository.GetByIdAsync(id);  // ← Rastreado (Unchanged)

// Modificar
user.Name = "Novo Nome";  // ← Automático para Modified

// Modificar coleções
user.Contacts.Clear();  // ← Marca Contacts como Deleted
user.Contacts.Add(new Contact { ... });  // ← Marca como Added

// Salvar
await _context.SaveChangesAsync();  // ← UPDATE User, DELETE+INSERT Contacts
```

### Padrão 3: Híbrido (mais seguro)

```csharp
public async Task<User> UpdateAsync(User user, CancellationToken ct)
{
    // Funciona em ambos os cenários
    var trackedEntity = _context.Users.Local.FirstOrDefault(u => u.Id == user.Id);
    
    if (trackedEntity != null && trackedEntity != user)
    {
        // Há outra instância rastreada
        _context.Entry(trackedEntity).State = EntityState.Detached;
    }
    
    _context.Users.Update(user);  // Sempre funciona
    await _context.SaveChangesAsync(ct);
    return user;
}
```

---

## 🎯 Como Funciona no Seu Projeto Agora

### Handler

```csharp
// 1. BUSCAR (User fica rastreado)
var user = await _repository.GetByIdAsync(id, ct);

// 2. MODIFICAR (EF Core detecta)
user.Name = "Novo Nome";
user.Contacts.Clear();  // ← Deleta
user.Contacts.Add(...); // ← Insere

// 3. SALVAR
await _repository.UpdateAsync(user, ct);
```

### Repository

```csharp
public async Task<User> UpdateAsync(User user, CancellationToken ct)
{
    // Verifica se há outra instância rastreada
    var tracked = _context.Users.Local.FirstOrDefault(u => u.Id == user.Id);
    
    if (tracked != null && tracked != user)
    {
        _context.Entry(tracked).State = EntityState.Detached;
    }
    
    // Atualiza (funciona rastreado ou não)
    _context.Users.Update(user);
    await _context.SaveChangesAsync(ct);
    return user;
}
```

### SQL Gerado

```sql
BEGIN TRANSACTION;

  -- DELETE Contacts antigos
  DELETE FROM Contacts WHERE UserId = 'xxx';

  -- UPDATE User
  UPDATE Users 
  SET Name = 'Novo Nome', UpdatedAt = '2025-10-01'
  WHERE Id = 'xxx';

  -- INSERT Contacts novos
  INSERT INTO Contacts (...) VALUES (...);

COMMIT;
```

---

## 📋 Checklist de Debug

Se você ainda tiver problemas de tracking:

### 1. Verificar estado da entidade
```csharp
var state = _context.Entry(user).State;
Console.WriteLine($"User state: {state}");
```

### 2. Verificar se está no Local cache
```csharp
var inCache = _context.Users.Local.Any(u => u.Id == userId);
Console.WriteLine($"In local cache: {inCache}");
```

### 3. Listar todas as entidades rastreadas
```csharp
var tracked = _context.ChangeTracker.Entries<User>()
    .Select(e => new { e.Entity.Id, e.State })
    .ToList();
```

### 4. Forçar detecção de mudanças
```csharp
_context.ChangeTracker.DetectChanges();
var modified = _context.ChangeTracker.Entries()
    .Where(e => e.State == EntityState.Modified)
    .ToList();
```

---

## 🎓 Boas Práticas

### ✅ SEMPRE fazer:

```csharp
// 1. Buscar entidade antes de modificar (Connected Scenario)
var user = await _repository.GetByIdAsync(id);
user.Name = "Novo";
await _context.SaveChangesAsync();

// 2. OU usar Update() para Disconnected Scenario
var user = new User { Id = id, Name = "Novo" };
_context.Users.Update(user);
await _context.SaveChangesAsync();

// 3. Para coleções, sempre via entidade rastreada
var user = await _repository.GetByIdAsync(id);
user.Contacts.Clear();
user.Contacts.Add(new Contact { ... });
await _context.SaveChangesAsync();
```

### ❌ EVITAR:

```csharp
// ❌ Modificar entidade não rastreada sem Update()
var user = new User { Id = id };  // Detached
user.Name = "Novo";
await _context.SaveChangesAsync();  // Não faz nada!

// ❌ Chamar Update() em entidade já rastreada com outro estado
var user = await _repository.GetByIdAsync(id);  // Tracked
_context.Users.Update(user);  // Erro se já rastreado!
```

---

## 📚 Referências

- [EF Core Change Tracking](https://learn.microsoft.com/en-us/ef/core/change-tracking/)
- [DbContext.Entry](https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.dbcontext.entry)
- [Entity States](https://learn.microsoft.com/en-us/ef/core/change-tracking/entity-entries)
