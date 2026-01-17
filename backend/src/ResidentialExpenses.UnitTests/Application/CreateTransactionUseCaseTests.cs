using FluentAssertions;
using Moq;
using ResidentialExpenses.Application.DTOs.Transaction;
using ResidentialExpenses.Application.Interfaces;
using ResidentialExpenses.Application.UseCases.Transaction;
using ResidentialExpenses.Domain.Entities;
using ResidentialExpenses.Domain.Enums;
using Xunit;

namespace ResidentialExpenses.Tests.Application;

public class CreateTransactionUseCaseTests
{
    [Fact]
    public async Task Should_create_transaction_successfully()
    {
        var person = new Person("Alex", 20);
        var category = new Category("Alimentação", CategoryPurpose.Despesa);

        var personRepo = new Mock<IPersonRepository>();
        var categoryRepo = new Mock<ICategoryRepository>();
        var transactionRepo = new Mock<ITransactionRepository>();

        personRepo.Setup(r => r.GetByIdAsync(person.Id))
                  .ReturnsAsync(person);

        categoryRepo.Setup(r => r.GetByIdAsync(category.Id))
                    .ReturnsAsync(category);

        var useCase = new CreateTransactionUseCase(
            personRepo.Object,
            categoryRepo.Object,
            transactionRepo.Object
        );

        var dto = new CreateTransactionDto
        {
            Description = "Mercado",
            Value = 150,
            Type = TransactionType.Despesa,
            PersonId = person.Id,
            CategoryId = category.Id
        };

        await useCase.ExecuteAsync(dto);

        transactionRepo.Verify(
            r => r.AddAsync(It.IsAny<Transaction>()),
            Times.Once
        );
    }
}
