namespace ResidentialExpenses.Domain.Entities;

/// <summary>
/// Representação de uma pessoa usando o sistema.
/// </summary>
public class Person
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; }
    public int Age { get; private set; }

    /// <summary>
    /// Data e hora em que a pessoa foi cadastrada.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    public Person(string name, int age)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("O nome é obrigatório.");

        if (age <= 0)
            throw new ArgumentException("A idade deve ser maior que zero.");

        Name = name;
        Age = age;
        CreatedAt = DateTime.UtcNow;
    }

    public bool IsMinor() => Age < 18;
}
