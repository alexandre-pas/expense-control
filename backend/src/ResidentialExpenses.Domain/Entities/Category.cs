using ResidentialExpenses.Domain.Enums;

namespace ResidentialExpenses.Domain.Entities;

/// <summary>
/// Representaçao de uma categoria financeira.
/// </summary>
public class Category
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Description { get; private set; }
    public CategoryPurpose Purpose { get; private set; }

    /// <summary>
    /// Data e hora de criação da categoria.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    public Category(string description, CategoryPurpose purpose)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("A descrição é obrigatória.");

        Description = description;
        Purpose = purpose;
        CreatedAt = DateTime.UtcNow;
    }
}
