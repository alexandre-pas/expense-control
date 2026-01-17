using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ResidentialExpenses.Application.Interfaces;
using ResidentialExpenses.Infrastructure.Data;
using ResidentialExpenses.Infrastructure.Repositories;
using ResidentialExpenses.Infrastructure.Messaging;

namespace ResidentialExpenses.Infrastructure;

/// <summary>
/// Registro de dependências da camada Infrastructure
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IPersonRepository, PersonRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();

        services.AddSingleton<IRabbitPublisher, RabbitPublisher>();

        return services;
    }
}
