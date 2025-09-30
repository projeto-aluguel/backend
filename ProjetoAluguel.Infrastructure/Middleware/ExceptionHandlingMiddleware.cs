using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ProjetoAluguel.Domain.Exceptions;
using System.Net;
using System.Text.Json;

namespace ProjetoAluguel.Infrastructure.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
                _logger.LogError(ex, "An exception occurred: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var statusCode = HttpStatusCode.InternalServerError;
            object response;

            switch (exception)
            {
                case ValidationException validationEx:
                    statusCode = HttpStatusCode.BadRequest;
                    response = new
                    {
                        type = "ValidationError",
                        message = "Um ou mais erros de validação ocorreram",
                        errors = validationEx.Errors
                            .GroupBy(e => e.PropertyName)
                            .ToDictionary(
                                g => ToCamelCase(g.Key),
                                g => g.Select(e => e.ErrorMessage).ToArray()
                            ),
                        timestamp = DateTime.UtcNow
                    };
                    break;

                case EntityNotFoundException notFoundEx:
                    statusCode = HttpStatusCode.NotFound;
                    response = new
                    {
                        type = "NotFound",
                        message = notFoundEx.Message,
                        entityName = notFoundEx.EntityName,
                        entityId = notFoundEx.EntityId,
                        timestamp = DateTime.UtcNow
                    };
                    break;

                case DuplicateDocumentException duplicateEx:
                    statusCode = HttpStatusCode.Conflict;
                    response = new
                    {
                        type = "Conflict",
                        message = duplicateEx.Message,
                        document = duplicateEx.Document,
                        timestamp = DateTime.UtcNow
                    };
                    break;

                case DomainException domainEx:
                    statusCode = HttpStatusCode.BadRequest;
                    response = new
                    {
                        type = "BusinessRuleViolation",
                        message = domainEx.Message,
                        timestamp = DateTime.UtcNow
                    };
                    break;

                default:
                    statusCode = HttpStatusCode.InternalServerError;
                    response = new
                    {
                        type = "InternalError",
                        message = "Ocorreu um erro interno no servidor",
                        details = context.Request.Host.Host == "localhost" ? exception.Message : null,
                        timestamp = DateTime.UtcNow
                    };
                    break;
            }

            context.Response.StatusCode = (int)statusCode;

            var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            });

            await context.Response.WriteAsync(jsonResponse);
        }

        private static string ToCamelCase(string str)
        {
            if (string.IsNullOrEmpty(str) || char.IsLower(str[0]))
                return str;

            return char.ToLowerInvariant(str[0]) + str.Substring(1);
        }
    }
}
