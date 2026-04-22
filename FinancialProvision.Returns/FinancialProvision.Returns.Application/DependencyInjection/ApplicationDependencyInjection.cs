using FinancialProvision.Returns.Application.Interfaces.Services;
using FinancialProvision.Returns.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;

namespace FinancialProvision.Returns.Application.DependencyInjection;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configutation)
    {
        services.AddScoped<IDevolucaoService, DevolucaoService>();

        return services;
    }
}