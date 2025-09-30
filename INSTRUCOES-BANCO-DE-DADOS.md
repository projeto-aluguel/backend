# Instruções de Configuração do Banco de Dados PostgreSQL

## ✅ Configurações Concluídas

1. **Connection String** configurada nos arquivos `appsettings.json` e `appsettings.Development.json`
2. **Serviços de Infraestrutura** registrados no `Program.cs`
3. **Migration inicial** criada com sucesso

## 🔧 Próximos Passos

### 1. Atualizar a Senha do Banco de Dados

Edite os arquivos de configuração e substitua `sua_senha_aqui` pela senha real do usuário `dev-aluguel`:

**ProjetoAluguel.Controllers/appsettings.json**
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=gestao-aluguel;Username=dev-aluguel;Password=SUA_SENHA_REAL;Port=5432"
}
```

**ProjetoAluguel.Controllers/appsettings.Development.json**
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=gestao-aluguel;Username=dev-aluguel;Password=SUA_SENHA_REAL;Port=5432"
}
```

### 2. Iniciar o PostgreSQL

Certifique-se de que o serviço PostgreSQL está rodando:

```powershell
# Verificar status do serviço
Get-Service postgresql*

# Se necessário, iniciar o serviço
Start-Service postgresql-x64-[VERSÃO]
```

### 3. Aplicar a Migration ao Banco de Dados

Execute o seguinte comando na pasta `ProjetoAluguel.Controllers`:

```powershell
cd ProjetoAluguel.Controllers
dotnet ef database update --project ..\ProjetoAluguel.Infrastructure\ProjetoAluguel.Infrastructure.csproj --startup-project .\ProjetoAluguel.Controllers.csproj
```

### 4. Verificar a Criação das Tabelas

Após executar a migration, as seguintes tabelas serão criadas no banco `gestao-aluguel`:

- **Users** - Usuários (Inquilinos e Proprietários)
- **Properties** - Propriedades/Imóveis
- **Contracts** - Contratos de Aluguel
- **Payments** - Pagamentos
- **Contacts** - Contatos dos Usuários

### 5. Executar a Aplicação

```powershell
dotnet run
```

## 📝 Comandos Úteis do Entity Framework

### Criar uma nova migration
```powershell
dotnet ef migrations add NomeDaMigration --project ..\ProjetoAluguel.Infrastructure\ProjetoAluguel.Infrastructure.csproj --startup-project .\ProjetoAluguel.Controllers.csproj
```

### Atualizar o banco de dados
```powershell
dotnet ef database update --project ..\ProjetoAluguel.Infrastructure\ProjetoAluguel.Infrastructure.csproj --startup-project .\ProjetoAluguel.Controllers.csproj
```

### Remover a última migration (se não aplicada)
```powershell
dotnet ef migrations remove --project ..\ProjetoAluguel.Infrastructure\ProjetoAluguel.Infrastructure.csproj --startup-project .\ProjetoAluguel.Controllers.csproj
```

### Listar migrations
```powershell
dotnet ef migrations list --project ..\ProjetoAluguel.Infrastructure\ProjetoAluguel.Infrastructure.csproj --startup-project .\ProjetoAluguel.Controllers.csproj
```

### Reverter para uma migration específica
```powershell
dotnet ef database update NomeDaMigration --project ..\ProjetoAluguel.Infrastructure\ProjetoAluguel.Infrastructure.csproj --startup-project .\ProjetoAluguel.Controllers.csproj
```

### Gerar script SQL da migration
```powershell
dotnet ef migrations script --project ..\ProjetoAluguel.Infrastructure\ProjetoAluguel.Infrastructure.csproj --startup-project .\ProjetoAluguel.Controllers.csproj --output migration.sql
```

## ⚠️ Notas Importantes

1. **Ambiente de Desenvolvimento**: O arquivo `appsettings.Development.json` tem `EnableSensitiveDataLogging` e `EnableDetailedErrors` habilitados para facilitar o debug. Isso NÃO deve ser usado em produção.

2. **Segurança**: Nunca commite senhas no git. Considere usar User Secrets ou variáveis de ambiente:
   ```powershell
   # Usar User Secrets
   dotnet user-secrets init
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=gestao-aluguel;Username=dev-aluguel;Password=SUA_SENHA;Port=5432"
   ```

3. **Warning do Contact.UserId**: Há um warning sobre a propriedade `Contact.UserId1` sendo criada em shadow state. Isso não afeta o funcionamento, mas pode ser corrigido ajustando o modelo no futuro se necessário.

## 🗂️ Estrutura de Migrations

As migrations ficam armazenadas em:
```
ProjetoAluguel.Infrastructure/Data/Migrations/
```

## 🔗 Connection String Alternativas

### Usando variáveis de ambiente
```json
"ConnectionStrings": {
  "DefaultConnection": "${DB_CONNECTION_STRING}"
}
```

### Com SSL habilitado
```
Host=localhost;Database=gestao-aluguel;Username=dev-aluguel;Password=SUA_SENHA;Port=5432;SSL Mode=Require;Trust Server Certificate=true
```

### Para Docker
```
Host=postgres-container;Database=gestao-aluguel;Username=dev-aluguel;Password=SUA_SENHA;Port=5432
```

## 🐛 Troubleshooting

### Erro: "Failed to connect to 127.0.0.1:5432"
- Verifique se o PostgreSQL está rodando
- Confirme se a porta 5432 está correta
- Verifique o firewall

### Erro: "password authentication failed"
- Verifique se a senha está correta
- Confirme se o usuário `dev-aluguel` tem permissões no banco `gestao-aluguel`

### Erro: "database does not exist"
- Certifique-se de que o banco `gestao-aluguel` foi criado
- Execute: `CREATE DATABASE "gestao-aluguel";` no PostgreSQL

## 📚 Documentação Adicional

- [Entity Framework Core](https://docs.microsoft.com/ef/core/)
- [Npgsql Entity Framework Core Provider](https://www.npgsql.org/efcore/)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)
