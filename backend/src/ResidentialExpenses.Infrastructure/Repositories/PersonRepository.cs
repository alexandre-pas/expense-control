using Microsoft.EntityFrameworkCore;
using ResidentialExpenses.Application.Interfaces;
using ResidentialExpenses.Domain.Entities;
using ResidentialExpenses.Infrastructure.Data;

namespace ResidentialExpenses.Infrastructure.Repositories;

/// <summary>
/// Repositório de pessoas
/// </summary>
public class PersonRepository : IPersonRepository
{
    private readonly AppDbContext _context;

    public PersonRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Person person)
    {
        _context.Persons.Add(person);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var person = await _context.Persons.FindAsync(id);
        if (person == null) return;

        _context.Persons.Remove(person);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<Person>> GetAllAsync()
    {
        return await _context.Persons.ToListAsync();
    }
    public async Task<Person?> GetByIdAsync(Guid id)
    {
        return await _context.Persons
            .FirstOrDefaultAsync(p => p.Id == id);
    }
}
