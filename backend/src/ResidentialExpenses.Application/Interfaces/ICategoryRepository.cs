using ResidentialExpenses.Domain.Entities;

namespace ResidentialExpenses.Application.Interfaces;

/// <summary>
/// Contrato de categorias
/// </summary>
public interface ICategoryRepository
{
    Task AddAsync(Category category);
    Task<IEnumerable<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(Guid id);
}
