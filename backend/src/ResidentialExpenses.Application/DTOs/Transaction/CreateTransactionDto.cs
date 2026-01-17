using ResidentialExpenses.Domain.Enums;

namespace ResidentialExpenses.Application.DTOs.Transaction;

/// <summary>
/// DTO para criação de transações
/// </summary>
public class CreateTransactionDto
{
    public string Description { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public TransactionType Type { get; set; }
    public Guid PersonId { get; set; }
    public Guid CategoryId { get; set; }
}
