using ResidentialExpenses.Domain.Enums;
using ResidentialExpenses.Domain.Exceptions;

namespace ResidentialExpenses.Domain.Entities;

/// <summary>
/// Representaçao de uma transação financeira.
/// Regras de negócio.
/// </summary>
public class Transaction
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Description { get; private set; }
    public decimal Amount { get; private set; }
    public TransactionType Type { get; private set; }

    public Guid PersonId { get; private set; }
    public Guid CategoryId { get; private set; }

    /// <summary>
    /// Data e hora em que a transação ocorreu.
    /// </summary>
    public DateTime OccurredAt { get; private set; }

    public Transaction(
        string description,
        decimal amount,
        TransactionType type,
        Person person,
        Category category,
        DateTime? occurredAt = null)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new InvalidTransactionException("A descrição é obrigatória.");

        if (amount <= 0)
            throw new InvalidTransactionException("O valor deve ser maior que zero.");

        if (person.IsMinor() && type == TransactionType.Receita)
            throw new InvalidTransactionException(
                "Menores de idade não podem registrar receitas."
            );

        if (category.Purpose != CategoryPurpose.Ambas &&
            (int)category.Purpose != (int)type)
            throw new InvalidTransactionException(
                "Categoria incompatível com o tipo da transação."
            );

        Description = description;
        Amount = amount;
        Type = type;
        PersonId = person.Id;
        CategoryId = category.Id;
        OccurredAt = occurredAt ?? DateTime.UtcNow;
    }
}
