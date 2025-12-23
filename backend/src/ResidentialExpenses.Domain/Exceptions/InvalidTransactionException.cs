namespace ResidentialExpenses.Domain.Exceptions;

/// <summary>
/// Exceção lançada quando uma transação viola regras de negócio.
/// </summary>
public class InvalidTransactionException : Exception
{
    public InvalidTransactionException(string message)
        : base(message)
    {
    }
}
