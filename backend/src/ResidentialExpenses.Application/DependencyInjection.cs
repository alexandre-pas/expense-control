using Microsoft.Extensions.DependencyInjection;
using ResidentialExpenses.Application.UseCases.Person;
using ResidentialExpenses.Application.UseCases.Category;
using ResidentialExpenses.Application.UseCases.Transaction;

namespace ResidentialExpenses.Application;

/// <summary>
/// Registro da camada Application
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // PERSON
        services.AddScoped<CreatePersonUseCase>();
        services.AddScoped<GetAllPersonsUseCase>();
        services.AddScoped<DeletePersonUseCase>();

        // CATEGORY
        services.AddScoped<CreateCategoryUseCase>();
        services.AddScoped<GetAllCategoriesUseCase>();
       // services.AddScoped<DeleteCategoryUseCase>();

        // TRANSACTION
        services.AddScoped<CreateTransactionUseCase>();
       // services.AddScoped<GetAllTransactionsUseCase>();
        services.AddScoped<GetTotalsByPersonUseCase>();

        return services;
    }
}
