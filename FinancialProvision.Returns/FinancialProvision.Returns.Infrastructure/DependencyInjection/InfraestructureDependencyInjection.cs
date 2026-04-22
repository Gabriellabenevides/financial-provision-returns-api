using FinancialProvision.Returns.Application.Interfaces.Repositories;
using FinancialProvision.Returns.Infrastructure.Persistence.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FinancialProvision.Returns.Infrastructure.DependencyInjection;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddRepository(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IDevolucaoRepository, DevolucaoRepository>();

        return services;
    }
}