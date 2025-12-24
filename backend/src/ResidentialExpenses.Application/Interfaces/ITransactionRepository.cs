using ResidentialExpenses.Domain.Entities;

namespace ResidentialExpenses.Application.Interfaces;

/// <summary>
/// Contrato de transações
/// </summary>
public interface ITransactionRepository
{
    Task AddAsync(Transaction transaction);
    Task<IEnumerable<Transaction>> GetAllAsync();
    Task<IEnumerable<Transaction>> GetByPersonIdAsync(Guid personId);
}
