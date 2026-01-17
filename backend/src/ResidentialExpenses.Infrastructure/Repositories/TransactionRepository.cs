using Microsoft.EntityFrameworkCore;
using ResidentialExpenses.Application.Interfaces;
using ResidentialExpenses.Domain.Entities;
using ResidentialExpenses.Infrastructure.Data;

namespace ResidentialExpenses.Infrastructure.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly AppDbContext _context;

    public TransactionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Transaction transaction)
    {
        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Transaction>> GetAllAsync()
    {
        return await _context.Transactions.ToListAsync();
    }
    public async Task<IEnumerable<Transaction>> GetByPersonIdAsync(Guid personId)
    {
        return await _context.Transactions
            .Where(t => t.PersonId == personId)
            .ToListAsync();
    }
}
