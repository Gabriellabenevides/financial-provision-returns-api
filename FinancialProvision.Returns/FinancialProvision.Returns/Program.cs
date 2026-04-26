using FinancialProvision.Returns.Application.DependencyInjection;
using FinancialProvision.Returns.Infrastructure.DependencyInjection;
using FinancialProvision.Returns.Infrastructure.Messaging.Consumers;
using FinancialProvision.Returns.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

public partial class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        var connectionString =
            builder.Configuration.GetConnectionString("FinancialProvisionReturnsConnection");

        if (string.IsNullOrEmpty(connectionString))
            throw new Exception("Connection string não encontrada");

        // Controllers
        builder.Services.AddControllers();

        // Swagger
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // Dependency Injection
        builder.Services.AddApplication(builder.Configuration);
        builder.Services.AddRepository(builder.Configuration);

        // DbContext
        if (!builder.Environment.IsEnvironment("Testing"))
        {
            builder.Services.AddDbContext<ReturnsDbContext>(options =>
                options.UseMySql(
                    connectionString,
                    ServerVersion.AutoDetect(connectionString)
                ));
        }

        var app = builder.Build();

        //INICIA O CONSUMER EM BACKGROUND
        var consumer = new DevolucaoAprovadaConsumer();
        Task.Run(() => consumer.Consumir());

        // Swagger
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Returns API v1");
            c.RoutePrefix = string.Empty;
        });

        app.UseAuthorization();

        app.MapControllers();

        await app.RunAsync();
    }
}