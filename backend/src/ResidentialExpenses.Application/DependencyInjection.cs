using Microsoft.Extensions.DependencyInjection;

namespace ResidentialExpenses.Application;

/// <summary>
/// Registro da camada Application
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Os UseCases serão registrados na API
        return services;
    }
}
