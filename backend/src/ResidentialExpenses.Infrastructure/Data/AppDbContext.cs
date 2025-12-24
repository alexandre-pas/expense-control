using Microsoft.EntityFrameworkCore;
using ResidentialExpenses.Domain.Entities;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace ResidentialExpenses.Infrastructure.Data;

/// <summary>
/// Responsável por mapear entidades do domínio para tabelas
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<Person> Persons => Set<Person>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Aplica automaticamente todos os mappings desta assembly
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
