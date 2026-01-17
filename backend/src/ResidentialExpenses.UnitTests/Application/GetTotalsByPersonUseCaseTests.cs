using FluentAssertions;
using Moq;
using ResidentialExpenses.Application.Interfaces;
using ResidentialExpenses.Application.UseCases.Transaction;
using ResidentialExpenses.Domain.Entities;
using ResidentialExpenses.Domain.Enums;
using Xunit;

namespace ResidentialExpenses.UnitTests.Application;

public class GetTotalsByPersonUseCaseTests
{
    [Fact]
    public async Task Deve_calcular_totais_corretamente()
    {
        var person = new Person("Alex", 20);

        var transactions = new List<Transaction>
        {
            new(
                "Salário",
                3000,
                TransactionType.Receita,
                person,
                new Category("Salário", CategoryPurpose.Receita)
            ),
            new(
                "Mercado",
                500,
                TransactionType.Despesa,
                person,
                new Category("Alimentação", CategoryPurpose.Despesa)
            )
        };

        var personRepo = new Mock<IPersonRepository>();
        var transactionRepo = new Mock<ITransactionRepository>();

        personRepo.Setup(r => r.GetAllAsync())
                  .ReturnsAsync(new List<Person> { person });

        transactionRepo.Setup(r => r.GetAllAsync())
                       .ReturnsAsync(transactions);

        var useCase = new GetTotalsByPersonUseCase(
            personRepo.Object,
            transactionRepo.Object
        );

        var result = (await useCase.ExecuteAsync()).First();

        result.Should().BeEquivalentTo(new
        {
            Person = "Alex",
            TotalReceitas = 3000m,
            TotalDespesas = 500m,
            Saldo = 2500m
        });
    }
}
