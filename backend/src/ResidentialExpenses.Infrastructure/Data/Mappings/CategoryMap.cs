using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ResidentialExpenses.Domain.Entities;

namespace ResidentialExpenses.Infrastructure.Data.Mappings;

/// <summary>
/// Mapeamento da entidade Category
/// </summary>
public class CategoryMap : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Description)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(c => c.Purpose)
            .IsRequired();
    }
}
