# 🧪 Teste do UPDATE de User

## 🔍 Diagnóstico do Erro

O erro **"expected to affect 1 row(s), but actually affected 0 row(s)"** pode ter várias causas:

### Possíveis Causas:

1. ✅ **Configuração do relacionamento** - CORRIGIDO (`.WithMany(u => u.Contacts)`)
2. ✅ **Migration aplicada** - FEITO
3. ⚠️ **Aplicação com código antigo** - PRECISA REINICIAR
4. ⚠️ **EF Core não detectando mudanças** - Vamos verificar

---

## 🚀 Passos para Testar

### 1. **PARE a aplicação completamente** (Ctrl+C)

### 2. **Compile novamente**
```powershell
dotnet build
```

### 3. **Execute a aplicação**
```powershell
dotnet run --project ProjetoAluguel.Controllers
```

### 4. **Teste o UPDATE**
```bash
curl -X 'PUT' \
  'https://localhost:7000/api/User/update' \
  -H 'Content-Type: application/json' \
  -d '{
  "id": "e384cc38-2326-4469-b42f-5cf5a971971f",
  "name": "Usuario ATUALIZADO",
  "document": "607.915.190-15",
  "contacts": [
    {
      "contactType": 1,
      "contactValue": "email@teste.com"
    },
    {
      "contactType": 2,
      "contactValue": "11987654321"
    }
  ]
}'
```

---

## 🔍 Se ainda der erro, teste isso:

### Teste 1: Verificar se o User existe
```bash
curl -X 'GET' 'https://localhost:7000/api/User/e384cc38-2326-4469-b42f-5cf5a971971f'
```

### Teste 2: Atualizar SEM contacts
```bash
curl -X 'PUT' \
  'https://localhost:7000/api/User/update' \
  -H 'Content-Type: application/json' \
  -d '{
  "id": "e384cc38-2326-4469-b42f-5cf5a971971f",
  "name": "Nome Novo Simples",
  "document": "607.915.190-15",
  "contacts": []
}'
```

### Teste 3: Criar um user novo e tentar atualizar
```bash
# 1. Criar
curl -X 'POST' \
  'https://localhost:7000/api/User/create' \
  -H 'Content-Type: application/json' \
  -d '{
  "name": "Teste Update",
  "document": "123.456.789-00",
  "userType": 1,
  "contacts": []
}'

# 2. Copie o ID retornado e use no UPDATE
curl -X 'PUT' \
  'https://localhost:7000/api/User/update' \
  -H 'Content-Type: application/json' \
  -d '{
  "id": "COLE_O_ID_AQUI",
  "name": "Teste Update MODIFICADO",
  "document": "123.456.789-00",
  "contacts": [
    {
      "contactType": 1,
      "contactValue": "teste@email.com"
    }
  ]
}'
```

---

## 🐛 Se AINDA der erro:

O problema pode ser que o `UpdatedAt` sozinho não é suficiente para o EF Core detectar mudança.

### Solução Alternativa:

Adicionar um log para ver qual SQL está sendo executado:

1. Em `appsettings.Development.json`:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning",
      "Microsoft.EntityFrameworkCore.Database.Command": "Information"
    }
  },
  "EnableSensitiveDataLogging": true,
  "EnableDetailedErrors": true
}
```

2. Reiniciar e olhar o console para ver qual SQL está sendo executado.

---

## 📝 Checklist

- [ ] Parou a aplicação completamente
- [ ] Compilou novamente (`dotnet build`)
- [ ] Executou novamente (`dotnet run`)
- [ ] Testou o UPDATE
- [ ] Se deu erro, habilitou logging do SQL
- [ ] Verificou qual SQL está sendo executado

---

## 🎯 Resultado Esperado

Com as correções, você deve ver no console algo como:

```
info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      Executed DbCommand (5ms)
      UPDATE "Users" SET "Name" = @p0, "Document" = @p1, "UpdatedAt" = @p2
      WHERE "Id" = @p3;

info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      DELETE FROM "Contacts" WHERE "Id" = @p0;
      DELETE FROM "Contacts" WHERE "Id" = @p1;

info: Microsoft.EntityFrameworkCore.Database.Command[20101]
      INSERT INTO "Contacts" (...)
      VALUES (...);
```
