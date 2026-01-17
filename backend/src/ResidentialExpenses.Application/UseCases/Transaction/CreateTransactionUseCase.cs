using ResidentialExpenses.Application.DTOs.Transaction;
using ResidentialExpenses.Application.Interfaces;
using ResidentialExpenses.Domain.Entities;

namespace ResidentialExpenses.Application.UseCases.Transaction;

/// <summary>
/// Usecase para criação de transações financeiras
/// </summary>
public class CreateTransactionUseCase
{
    private readonly IPersonRepository _personRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ITransactionRepository _transactionRepository;

    public CreateTransactionUseCase(
        IPersonRepository personRepository,
        ICategoryRepository categoryRepository,
        ITransactionRepository transactionRepository)
    {
        _personRepository = personRepository;
        _categoryRepository = categoryRepository;
        _transactionRepository = transactionRepository;
    }

    public async Task ExecuteAsync(CreateTransactionDto dto)
    {
        var person = await _personRepository.GetByIdAsync(dto.PersonId)
            ?? throw new Exception("Pessoa não encontrada");

        var category = await _categoryRepository.GetByIdAsync(dto.CategoryId)
            ?? throw new Exception("Categoria não encontrada");

        var transaction = new Domain.Entities.Transaction(
            dto.Description,
            dto.Value,
            dto.Type,
            person,
            category
        );

        await _transactionRepository.AddAsync(transaction);
    }
}
