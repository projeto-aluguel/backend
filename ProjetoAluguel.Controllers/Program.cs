
using ProjetoAluguel.Infrastructure.Extensions;
using ProjetoAluguel.Application.Extensions;
using ProjetoAluguel.Infrastructure.Middleware;

namespace ProjetoAluguel.Controllers
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            // Registrar serviços de Infrastructure (DbContext, Repositories, etc)
            builder.Services.AddInfrastructureServices(builder.Configuration);

            // Registrar serviços de Application (Handlers, Validators, etc)
            builder.Services.AddApplicationServices(builder.Configuration);

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Middleware de tratamento global de exceções (deve ser o primeiro)
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
