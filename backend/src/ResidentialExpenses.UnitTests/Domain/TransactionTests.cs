using FluentAssertions;
using ResidentialExpenses.Domain.Entities;
using ResidentialExpenses.Domain.Enums;
using ResidentialExpenses.Domain.Exceptions;
using Xunit;

namespace ResidentialExpenses.UnitTests.Domain;

public class TransactionTests
{
    [Fact]
    public void Deve_lancar_excecao_quando_menor_criar_receita()
    {
        var person = new Person("Paulo", 10);
        var category = new Category("Salário", CategoryPurpose.Receita);

        var act = () => new Transaction(
            "Salário",
            1000,
            TransactionType.Receita,
            person,
            category
        );

        act.Should()
           .Throw<InvalidTransactionException>()
           .WithMessage("Menores de idade não podem registrar receitas.");
    }

    [Fact]
    public void Deve_lancar_excecao_quando_categoria_incompativel()
    {
        var person = new Person("Alex", 20);
        var category = new Category("Salário", CategoryPurpose.Receita);

        var act = () => new Transaction(
            "Aluguel",
            800,
            TransactionType.Despesa,
            person,
            category
        );

        act.Should()
           .Throw<InvalidTransactionException>()
           .WithMessage("Categoria incompatível com o tipo da transação.");
    }

    [Fact]
    public void Deve_criar_transacao_quando_dados_validos()
    {
        var person = new Person("Alex", 20);
        var category = new Category("Alimentação", CategoryPurpose.Despesa);

        var transaction = new Transaction(
            "Mercado",
            300,
            TransactionType.Despesa,
            person,
            category
        );

        transaction.Amount.Should().Be(300);
        transaction.Type.Should().Be(TransactionType.Despesa);
        transaction.PersonId.Should().Be(person.Id);
        transaction.CategoryId.Should().Be(category.Id);
    }
}
