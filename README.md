# 🏠 ProjetoAluguel - Sistema de Gestão de Aluguéis

[![.NET 8.0](https://img.shields.io/badge/.NET-8.0-purple.svg)](https://dotnet.microsoft.com/download)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-13+-blue.svg)](https://www.postgresql.org/)
[![License](https://img.shields.io/badge/license-MIT-green.svg)](LICENSE)

Sistema completo de gestão de aluguéis de imóveis desenvolvido com arquitetura limpa, CQRS e Domain-Driven Design (DDD).

## 📋 Índice

- [Visão Geral](#-visão-geral)
- [Arquitetura](#-arquitetura)
- [Tecnologias](#-tecnologias)
- [Estrutura do Projeto](#-estrutura-do-projeto)
- [Começando](#-começando)
- [Configuração](#-configuração)
- [Endpoints da API](#-endpoints-da-api)
- [Padrões e Práticas](#-padrões-e-práticas)
- [Contribuindo](#-contribuindo)

## 🎯 Visão Geral

O **ProjetoAluguel** é uma solução robusta e escalável para gerenciar aluguéis de imóveis, incluindo:

- 👥 **Gestão de Usuários** - Proprietários e inquilinos
- 🏢 **Gestão de Imóveis** - Cadastro e controle de propriedades
- 📝 **Gestão de Contratos** - Contratos de aluguel com versionamento
- 💰 **Gestão de Pagamentos** - Controle de pagamentos e inadimplência
- 📍 **Gestão de Endereços** - Endereços como entidades separadas para reutilização

### Características Principais

- ✅ **Arquitetura Limpa** - Separação clara de responsabilidades
- ✅ **CQRS** - Command Query Responsibility Segregation
- ✅ **DDD** - Domain-Driven Design com agregados e entidades
- ✅ **Repository Pattern** - Abstração do acesso a dados
- ✅ **Unit of Work** - Gerenciamento de transações
- ✅ **Dependency Injection** - Injeção de dependência nativa do .NET
- ✅ **API RESTful** - Endpoints bem estruturados
- ✅ **Swagger/OpenAPI** - Documentação automática da API

## 🏗️ Arquitetura

O projeto segue os princípios de **Clean Architecture** e **CQRS**, organizado em camadas:

```
┌─────────────────────────────────────────────────────┐
│                  API Layer                          │
│            (ProjetoAluguel.Controllers)             │
│  - Controllers                                      │
│  - DTOs                                             │
│  - Middleware                                       │
└─────────────────────┬───────────────────────────────┘
                      │
┌─────────────────────▼───────────────────────────────┐
│              Application Layer                      │
│          (ProjetoAluguel.Application)               │
│  - Commands & Handlers                              │
│  - Queries & Handlers                               │
│  - Validators                                       │
│  - Interfaces                                       │
└─────────────────────┬───────────────────────────────┘
                      │
┌─────────────────────▼───────────────────────────────┐
│               Domain Layer                          │
│            (ProjetoAluguel.Domain)                  │
│  - Entities                                         │
│  - Value Objects                                    │
│  - Domain Events                                    │
│  - Enums                                            │
└─────────────────────┬───────────────────────────────┘
                      │
┌─────────────────────▼───────────────────────────────┐
│           Infrastructure Layer                      │
│        (ProjetoAluguel.Infrastructure)              │
│  - DbContext (EF Core)                              │
│  - Repositories                                     │
│  - External Services                                │
│  - Persistence                                      │
└─────────────────────────────────────────────────────┘
```

### Fluxo de Dados (CQRS)

```
┌──────────┐         ┌──────────┐         ┌────────────┐
│ Cliente  │ ──────> │   API    │ ──────> │  LiteBus   │
└──────────┘         └──────────┘         └────────────┘
                                                  │
                         ┌────────────────────────┴────────────────────────┐
                         │                                                 │
                    ┌────▼─────┐                                    ┌──────▼──────┐
                    │ Command  │                                    │    Query    │
                    │ Handler  │                                    │   Handler   │
                    └────┬─────┘                                    └──────┬──────┘
                         │                                                 │
                    ┌────▼─────┐                                    ┌──────▼──────┐
                    │Repository│                                    │ Repository  │
                    │  Write   │                                    │    Read     │
                    └────┬─────┘                                    └──────┬──────┘
                         │                                                 │
                         └────────────────────┬────────────────────────────┘
                                              │
                                         ┌────▼─────┐
                                         │ Database │
                                         └──────────┘
```

## 🚀 Tecnologias

### Backend
- **.NET 8.0** - Framework principal
- **C# 12** - Linguagem de programação
- **ASP.NET Core** - Web API
- **Entity Framework Core 8.0** - ORM
- **PostgreSQL** - Banco de dados
- **LiteBus** - Implementação de CQRS
- **FluentValidation** - Validação de dados
- **Swashbuckle** - Documentação Swagger/OpenAPI

### Arquitetura e Padrões
- **Clean Architecture**
- **CQRS** (Command Query Responsibility Segregation)
- **DDD** (Domain-Driven Design)
- **Repository Pattern**
- **Unit of Work Pattern**
- **Dependency Injection**

## 📁 Estrutura do Projeto

```
ProjetoAluguel/
├── 📁 ProjetoAluguel.Domain/              # Camada de Domínio
│   ├── Entities/                          # Entidades do domínio
│   │   ├── User.cs
│   │   ├── Address.cs                     # Entidade separada
│   │   ├── Property.cs
│   │   ├── Contract.cs
│   │   └── Payment.cs
│   ├── ValueObjects/                      # Objetos de valor
│   │   ├── Document.cs
│   │   └── Contact.cs
│   ├── Enums/                             # Enumerações
│   │   ├── UserTypeEnum.cs
│   │   └── ContactTypeEnum.cs
│   └── README.md                          # Documentação da camada
│
├── 📁 ProjetoAluguel.Application/         # Camada de Aplicação
│   ├── Commands/                          # Comandos (escrita)
│   │   ├── User/
│   │   ├── Property/
│   │   └── Contract/
│   ├── Queries/                           # Consultas (leitura)
│   │   ├── User/
│   │   ├── Property/
│   │   └── Contract/
│   ├── Handlers/                          # Manipuladores CQRS
│   ├── Validators/                        # Validadores FluentValidation
│   ├── Interfaces/                        # Interfaces de repositórios
│   ├── Common/                            # Interfaces base (ICommand, IQuery)
│   └── README.md                          # Documentação da camada
│
├── 📁 ProjetoAluguel.Infrastructure/      # Camada de Infraestrutura
│   ├── Data/                              # DbContext
│   │   └── ApplicationDbContext.cs
│   ├── Persistence/                       # Implementações de repositórios
│   │   ├── Repositories/
│   │   │   ├── AddressRepository.cs       # Repositório de endereços
│   │   │   ├── UserRepository.cs
│   │   │   └── PropertyRepository.cs
│   │   └── UnitOfWork.cs
│   ├── Services/                          # Serviços de infraestrutura
│   │   ├── EmailService.cs
│   │   ├── CacheService.cs
│   │   └── FileStorageService.cs
│   ├── Middleware/                        # Middleware customizado
│   │   ├── ExceptionHandlingMiddleware.cs
│   │   └── RequestLoggingMiddleware.cs
│   ├── Extensions/                        # Extensions para DI
│   │   └── InfrastructureServiceRegistration.cs
│   └── README.md                          # Documentação da camada
│
├── 📁 ProjetoAluguel.Controllers/         # Camada de API
│   ├── Controllers/                       # Controllers da API
│   │   ├── Base/
│   │   ├── UserController.cs
│   │   ├── PropertyController.cs
│   │   └── ContractController.cs
│   ├── DTOs/                              # Data Transfer Objects
│   ├── Program.cs                         # Configuração da aplicação
│   └── README.md                          # Documentação da camada
│
├── 📄 README.md                           # Este arquivo
├── 📄 .gitignore
└── 📄 ProjetoAluguel.sln                  # Solution
```

## 🚀 Começando

### Pré-requisitos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL 13+](https://www.postgresql.org/download/)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) ou [VS Code](https://code.visualstudio.com/)
- [Git](https://git-scm.com/)

### Instalação

1. **Clone o repositório**
   ```bash
   git clone https://github.com/seu-usuario/ProjetoAluguel.git
   cd ProjetoAluguel
   ```

2. **Restaure os pacotes NuGet**
   ```bash
   dotnet restore
   ```

3. **Configure o banco de dados**
   
   Edite o arquivo `ProjetoAluguel.Controllers/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=ProjetoAluguelDB;Username=postgres;Password=sua_senha;Port=5432;"
     }
   }
   ```

4. **Execute as migrations**
   ```bash
   dotnet ef migrations add InitialCreate --project ProjetoAluguel.Infrastructure --startup-project ProjetoAluguel.Controllers
   dotnet ef database update --project ProjetoAluguel.Infrastructure --startup-project ProjetoAluguel.Controllers
   ```

5. **Execute a aplicação**
   ```bash
   dotnet run --project ProjetoAluguel.Controllers
   ```

6. **Acesse a documentação Swagger**
   
   Abra o navegador em: `https://localhost:7000` ou `http://localhost:5139`

## ⚙️ Configuração

### Configurações Disponíveis (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Sua connection string do PostgreSQL"
  },
  "FileStorage": {
    "Path": "wwwroot/uploads",
    "MaxFileSize": 10485760,
    "AllowedExtensions": [".jpg", ".jpeg", ".png", ".pdf"]
  },
  "Email": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SmtpUsername": "seu_email@gmail.com",
    "SmtpPassword": "sua_senha_app"
  },
  "Cache": {
    "DefaultExpirationMinutes": 30,
    "MaxSize": 100
  },
  "EnableSensitiveDataLogging": false,
  "EnableDetailedErrors": false
}
```

### Variáveis de Ambiente

Para ambientes de produção, é recomendado usar variáveis de ambiente:

```bash
export ConnectionStrings__DefaultConnection="sua_connection_string"
export Email__SmtpPassword="sua_senha"
```

## 📡 Endpoints da API

### Usuários (`/api/user`)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/user/getAll` | Lista todos os usuários |
| GET | `/api/user/{id}` | Busca usuário por ID |
| GET | `/api/user/document/{document}` | Busca usuário por documento |
| POST | `/api/user` | Cria novo usuário |
| PUT | `/api/user/{id}` | Atualiza usuário |
| DELETE | `/api/user/{id}` | Remove usuário |

### Imóveis (`/api/propriety`)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/propriety/{id}` | Busca imóvel por ID |
| GET | `/api/propriety/landlord/{landlordId}` | Lista imóveis por proprietário |
| GET | `/api/propriety/contract/{contractId}` | Busca imóvel por contrato |
| POST | `/api/propriety` | Cadastra novo imóvel |
| PUT | `/api/propriety/{id}` | Atualiza imóvel |
| DELETE | `/api/propriety/{id}` | Remove imóvel |

### Contratos (`/api/contract`)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/contract/{id}` | Busca contrato por ID |
| GET | `/api/contract/tenant/{tenantId}/active` | Lista contratos ativos por inquilino |
| POST | `/api/contract` | Cria novo contrato |
| PUT | `/api/contract/{id}/status` | Atualiza status do contrato |
| DELETE | `/api/contract/{id}` | Cancela contrato |

### Exemplo de Request

**POST /api/user**
```json
{
  "name": "João Silva",
  "document": "12345678901",
  "userType": 1
}
```

**Response (201 Created)**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "João Silva",
  "document": "12345678901",
  "userType": 1,
  "contacts": [],
  "createdAt": "2025-01-01T10:00:00Z",
  "updatedAt": "2025-01-01T10:00:00Z"
}
```

## 🎯 Padrões e Práticas

### CQRS com LiteBus

O projeto separa completamente operações de leitura (Queries) e escrita (Commands) usando **LiteBus**:

**Command (Escrita)**
```csharp
public class CreateUserCommand : ICommand<Guid>
{
    public string Name { get; set; }
    public string Document { get; set; }
    public UserTypeEnum UserType { get; set; }
}
```

**Query (Leitura)**
```csharp
public class GetUserByIdQuery : IQuery<Domain.Entities.User>
{
    public Guid Id { get; set; }
}
```

### Repository Pattern

```csharp
public interface IUserRepository
{
    Task<User> GetByIdAsync(Guid id);
    Task<User> CreateAsync(User user);
    Task<User> UpdateAsync(User user);
    Task<bool> DeleteAsync(Guid id);
}
```

### Unit of Work

```csharp
await _unitOfWork.BeginTransactionAsync();
try
{
    await _unitOfWork.Users.CreateAsync(user);
    await _unitOfWork.SaveChangesAsync();
    await _unitOfWork.CommitTransactionAsync();
}
catch
{
    await _unitOfWork.RollbackTransactionAsync();
    throw;
}
```

### Dependency Injection

A injeção de dependência é configurada de forma centralizada:

```csharp
// Program.cs
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApplicationServices(builder.Configuration);
```

### Modelo de Dados - Address como Entidade

O projeto utiliza **Address** como uma entidade separada no banco de dados, permitindo:

- ✅ **Reutilização** - Um endereço pode ser referenciado por múltiplas entidades
- ✅ **Normalização** - Evita duplicação de dados de endereço
- ✅ **Rastreabilidade** - Histórico de alterações independente
- ✅ **Relacionamentos** - `User` e `Property` referenciam `Address` via `AddressId`

**Estrutura:**
```csharp
// Address é uma entidade separada
public class Address
{
    public Guid Id { get; set; }
    public string Street { get; set; }
    public int? Number { get; set; }
    public string District { get; set; }
    public string City { get; set; }
    public string State { get; set; }
    public string ZipCode { get; set; }
    public string Complement { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

// User referencia Address
public class User
{
    public Guid Id { get; set; }
    public Guid? AddressId { get; set; } // Opcional para Landlords
    // ... outras propriedades
}

// Property referencia Address
public class Property
{
    public Guid Id { get; set; }
    public Guid AddressId { get; set; } // Obrigatório
    // ... outras propriedades
}
```

## 📚 Documentação das Camadas

Cada camada possui sua própria documentação detalhada:

- [📘 Domain Layer](ProjetoAluguel.Domain/README.md) - Entidades, Value Objects e regras de negócio
- [📗 Application Layer](ProjetoAluguel.Application/README.md) - Commands, Queries e Handlers
- [📙 Infrastructure Layer](ProjetoAluguel.Infrastructure/README.md) - Persistência e serviços externos
- [📕 API Layer](ProjetoAluguel.Controllers/README.md) - Controllers e configuração da API

## 🧪 Testes

```bash
# Executar todos os testes
dotnet test

# Executar testes com cobertura
dotnet test /p:CollectCoverage=true
```

## 🔒 Segurança

- ✅ Validação de dados com FluentValidation
- ✅ Tratamento global de exceções
- ✅ Logging de requisições
- ✅ Proteção contra SQL Injection (EF Core)
- ⚠️ Autenticação/Autorização (a ser implementado)

## 📈 Performance

- ✅ Cache em memória configurado
- ✅ Queries otimizadas com EF Core
- ✅ Compressão de resposta
- ✅ Async/Await em todas as operações I/O
- ✅ Índices no banco de dados para melhor performance

## 🤝 Contribuindo

1. Faça um Fork do projeto
2. Crie uma branch para sua feature (`git checkout -b feature/AmazingFeature`)
3. Commit suas mudanças (`git commit -m 'Add some AmazingFeature'`)
4. Push para a branch (`git push origin feature/AmazingFeature`)
5. Abra um Pull Request

### Convenções de Código

- Use **PascalCase** para classes, métodos e propriedades públicas
- Use **camelCase** para variáveis locais e parâmetros
- Siga os princípios **SOLID**
- Escreva **testes unitários** para novas funcionalidades

## 📝 Licença

Este projeto está sob a licença MIT. Veja o arquivo [LICENSE](LICENSE) para mais detalhes.

## 👥 Autores

- **Seu Nome** - *Desenvolvimento Inicial* - [GitHub](https://github.com/seu-usuario)

## 🙏 Agradecimentos

- Comunidade .NET
- Clean Architecture by Robert C. Martin
- Domain-Driven Design by Eric Evans
- LiteBus - Implementação CQRS moderna e performática

---

**Desenvolvido com ❤️ e C#**
