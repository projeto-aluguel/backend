# 🛡️ Guia de Exceções e Validações - ProjetoAluguel

## 📚 Índice
- [Estrutura de Exceções](#estrutura-de-exceções)
- [Validações com FluentValidation](#validações-com-fluentvalidation)
- [Middleware de Tratamento de Erros](#middleware-de-tratamento-de-erros)
- [Exemplos Práticos](#exemplos-práticos)

---

## 🎯 Estrutura de Exceções

### Onde cada tipo de exceção deve ficar?

```
ProjetoAluguel.Domain/
└── Exceptions/                    ← Exceções de REGRAS DE NEGÓCIO
    ├── DomainException.cs        (base para todas)
    ├── EntityNotFoundException.cs
    ├── InvalidDocumentException.cs
    ├── ContractAlreadyActiveException.cs
    └── InvalidContractPeriodException.cs

ProjetoAluguel.Application/
└── Exceptions/                    ← Exceções de CASOS DE USO/APLICAÇÃO
    ├── ApplicationException.cs   (base)
    ├── ValidationException.cs    (FluentValidation)
    └── UnauthorizedException.cs

ProjetoAluguel.Infrastructure/
└── Middleware/
    └── ExceptionHandlingMiddleware.cs  ← Trata TODAS exceções
```

### 📋 Regra de Decisão

| Tipo de Exceção | Camada | Exemplo |
|----------------|--------|---------|
| **Regra de Negócio violada** | `Domain/Exceptions` | "Contrato não pode ter período menor que 6 meses" |
| **Entidade não encontrada** | `Domain/Exceptions` | "Usuário com ID X não existe" |
| **Validação de dados** | `Application/Exceptions` | "Nome é obrigatório" |
| **Autorização** | `Application/Exceptions` | "Usuário não tem permissão" |
| **Infraestrutura** | `Infrastructure/Exceptions` | "Falha ao conectar ao banco" |

---

## ✅ Validações com FluentValidation

### Estrutura de Validadores

```
ProjetoAluguel.Application/
└── Validators/
    ├── Contract/
    │   ├── CreateContractCommandValidator.cs
    │   └── UpdateContractStatusCommandValidator.cs
    ├── Property/
    │   └── CreatePropertyCommandValidator.cs
    └── User/
        ├── CreateUserCommandValidator.cs
        └── UpdateUserCommandValidator.cs
```

### Como Funcionam as Validações?

1. **Validadores são executados ANTES do Handler**
2. **MediatR Pipeline Behavior** intercepta e valida
3. **Se inválido** → Lança `ValidationException` com erros
4. **Se válido** → Continua para o Handler

### Pipeline de Validação

```
Request → [Validator] → [Handler] → Response
            ↓ (se inválido)
        ValidationException
            ↓
    ExceptionHandlingMiddleware
            ↓
        400 Bad Request
```

---

## 🔧 Middleware de Tratamento de Erros

O `ExceptionHandlingMiddleware` captura TODAS as exceções e retorna respostas HTTP apropriadas:

| Exceção | HTTP Status | Exemplo Response |
|---------|-------------|------------------|
| `ValidationException` | 400 Bad Request | `{ "errors": { "Name": ["Nome é obrigatório"] } }` |
| `EntityNotFoundException` | 404 Not Found | `{ "message": "Usuário não encontrado" }` |
| `DomainException` | 400 Bad Request | `{ "message": "Regra de negócio violada" }` |
| `UnauthorizedException` | 401 Unauthorized | `{ "message": "Não autorizado" }` |
| `Exception` (genérica) | 500 Internal Server Error | `{ "message": "Erro interno" }` |

---

## 📝 Exemplos Práticos

### Exemplo 1: Exceção de Domínio

```csharp
// Domain/Exceptions/DomainException.cs
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}

// Domain/Exceptions/InvalidContractPeriodException.cs
public class InvalidContractPeriodException : DomainException
{
    public InvalidContractPeriodException() 
        : base("O contrato deve ter período mínimo de 6 meses.") { }
}

// Uso na Entidade
public class Contract
{
    public void SetContractPeriod(int months)
    {
        if (months < 6)
            throw new InvalidContractPeriodException();
            
        ContractTime = months;
    }
}
```

### Exemplo 2: Validação com FluentValidation

```csharp
// Application/Validators/User/CreateUserCommandValidator.cs
public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome é obrigatório")
            .MaximumLength(200).WithMessage("Nome deve ter no máximo 200 caracteres");

        RuleFor(x => x.Document)
            .NotEmpty().WithMessage("Documento é obrigatório")
            .Must(BeValidCpfOrCnpj).WithMessage("Documento inválido");

        RuleFor(x => x.UserType)
            .IsInEnum().WithMessage("Tipo de usuário inválido");
    }

    private bool BeValidCpfOrCnpj(string document)
    {
        // Lógica de validação de CPF/CNPJ
        return !string.IsNullOrWhiteSpace(document);
    }
}
```

### Exemplo 3: MediatR Pipeline Behavior para Validação

```csharp
// Application/Behaviors/ValidationBehavior.cs
public class ValidationBehavior<TRequest, TResponse> 
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request, 
        RequestHandlerDelegate<TResponse> next, 
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f != null)
            .ToList();

        if (failures.Any())
            throw new ValidationException(failures);

        return await next();
    }
}
```

### Exemplo 4: Middleware de Tratamento de Erros

```csharp
// Infrastructure/Middleware/ExceptionHandlingMiddleware.cs
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        _logger.LogError(exception, "An error occurred: {Message}", exception.Message);

        var response = exception switch
        {
            ValidationException validationEx => new
            {
                StatusCode = StatusCodes.Status400BadRequest,
                Message = "Validation failed",
                Errors = validationEx.Errors.GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    )
            },
            EntityNotFoundException notFoundEx => new
            {
                StatusCode = StatusCodes.Status404NotFound,
                Message = notFoundEx.Message
            },
            DomainException domainEx => new
            {
                StatusCode = StatusCodes.Status400BadRequest,
                Message = domainEx.Message
            },
            UnauthorizedException unauthorizedEx => new
            {
                StatusCode = StatusCodes.Status401Unauthorized,
                Message = unauthorizedEx.Message
            },
            _ => new
            {
                StatusCode = StatusCodes.Status500InternalServerError,
                Message = "An internal error occurred"
            }
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = response.StatusCode;

        await context.Response.WriteAsJsonAsync(response);
    }
}
```

---

## 🚀 Implementação Passo a Passo

### Passo 1: Criar Exceções Base

```bash
# Domain/Exceptions/
DomainException.cs
EntityNotFoundException.cs
```

### Passo 2: Criar Validadores

```bash
# Application/Validators/User/
CreateUserCommandValidator.cs
UpdateUserCommandValidator.cs
```

### Passo 3: Registrar ValidationBehavior no MediatR

```csharp
// Application/Extensions/ApplicationServiceRegistration.cs
services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
});
```

### Passo 4: Registrar Middleware

```csharp
// Controllers/Program.cs
app.UseMiddleware<ExceptionHandlingMiddleware>();
```

---

## 📊 Fluxo Completo

```
┌─────────────────┐
│  HTTP Request   │
└────────┬────────┘
         │
         ▼
┌─────────────────────────┐
│   Controller recebe     │
│   CreateUserCommand     │
└────────┬────────────────┘
         │
         ▼
┌─────────────────────────────────┐
│  MediatR Pipeline               │
│  1. ValidationBehavior          │ ← FluentValidation aqui
│     ├─ Valida Command           │
│     └─ Se inválido → Exception  │
└────────┬────────────────────────┘
         │ (se válido)
         ▼
┌─────────────────────────────────┐
│  Handler executa                │
│  ├─ Verifica regras de negócio  │ ← Domain Exceptions aqui
│  └─ Chama Repository            │
└────────┬────────────────────────┘
         │
         ▼
┌─────────────────────────────────┐
│  Se Exception foi lançada       │
│  ExceptionHandlingMiddleware    │ ← Converte em HTTP Response
│  captura e retorna HTTP Status  │
└────────┬────────────────────────┘
         │
         ▼
┌─────────────────┐
│  HTTP Response  │
│  (200/400/404)  │
└─────────────────┘
```

---

## 🎯 Resumo das Responsabilidades

### Domain/Exceptions
- ✅ Regras de negócio violadas
- ✅ Invariantes do domínio
- ✅ Validações que fazem parte da entidade

### Application/Validators
- ✅ Validação de entrada (Commands/Queries)
- ✅ Formato de dados
- ✅ Campos obrigatórios
- ✅ Comprimento, range, regex

### Application/Exceptions
- ✅ Problemas de orquestração
- ✅ Autorização/Autenticação
- ✅ Validação agregada (ValidationException)

### Infrastructure/Middleware
- ✅ Captura TODAS exceções
- ✅ Converte em HTTP Status
- ✅ Loga erros
- ✅ Formata resposta JSON

---

## 📚 Referências

- [FluentValidation Documentation](https://docs.fluentvalidation.net/)
- [MediatR Pipeline Behaviors](https://github.com/jbogard/MediatR/wiki/Behaviors)
- [ASP.NET Core Middleware](https://docs.microsoft.com/aspnet/core/fundamentals/middleware/)
- [Clean Architecture - Exception Handling](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
