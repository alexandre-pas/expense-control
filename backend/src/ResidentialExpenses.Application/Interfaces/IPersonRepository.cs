using ResidentialExpenses.Domain.Entities;

namespace ResidentialExpenses.Application.Interfaces;

/// <summary>
/// Contrato de pessoas
/// </summary>
public interface IPersonRepository
{
    Task AddAsync(Person person);
    Task<IEnumerable<Person>> GetAllAsync();
    Task<Person?> GetByIdAsync(Guid id);
    Task DeleteAsync(Guid id);
}
