using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ResidentialExpenses.Domain.Entities;

namespace ResidentialExpenses.Infrastructure.Data.Mappings;

/// <summary>
/// Mapeamento da entidade Person
/// </summary>
public class PersonMap : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.Age)
            .IsRequired();
    }
}
