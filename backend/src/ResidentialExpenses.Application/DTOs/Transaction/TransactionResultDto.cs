using ResidentialExpenses.Domain.Enums;

namespace ResidentialExpenses.Application.DTOs.Transaction;

/// <summary>
/// DTO de retorno de transação
/// </summary>
public class TransactionResultDto
{
    public Guid Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public TransactionType Type { get; set; }
    public DateTime CreatedAt { get; set; }
}
