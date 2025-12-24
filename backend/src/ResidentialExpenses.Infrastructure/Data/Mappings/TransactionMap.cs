using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ResidentialExpenses.Domain.Entities;

namespace ResidentialExpenses.Infrastructure.Data.Mappings;

/// <summary>
/// Mapeamento da entidade Transaction
/// </summary>
public class TransactionMap : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Description).IsRequired();
        builder.Property(t => t.Amount).IsRequired();
        builder.Property(t => t.Type).IsRequired();
        builder.Property(t => t.PersonId).IsRequired();
        builder.Property(t => t.CategoryId).IsRequired();
        builder.Property(t => t.OccurredAt).IsRequired();
    }
}
