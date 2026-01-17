using ResidentialExpenses.Application.Interfaces;
using ResidentialExpenses.Domain.Enums;

namespace ResidentialExpenses.Application.UseCases.Transaction;

/// <summary>
/// Usecase para cálculo de totais por pessoa
/// </summary>
public class GetTotalsByPersonUseCase
{
    private readonly IPersonRepository _personRepository;
    private readonly ITransactionRepository _transactionRepository;

    public GetTotalsByPersonUseCase(
        IPersonRepository personRepository,
        ITransactionRepository transactionRepository)
    {
        _personRepository = personRepository;
        _transactionRepository = transactionRepository;
    }

    public async Task<IEnumerable<object>> ExecuteAsync()
    {
        var persons = await _personRepository.GetAllAsync();
        var transactions = await _transactionRepository.GetAllAsync();

        return persons.Select(p =>
        {
            var personTransactions = transactions
                .Where(t => t.PersonId == p.Id);

            var income = personTransactions
                .Where(t => t.Type == TransactionType.Receita)
                .Sum(t => t.Amount);

            var expense = personTransactions
                .Where(t => t.Type == TransactionType.Despesa)
                .Sum(t => t.Amount);

            return new
            {
                Person = p.Name,
                TotalReceitas = income,
                TotalDespesas = expense,
                Saldo = income - expense
            };
        });
    }
}
