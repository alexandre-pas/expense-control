namespace ResidentialExpenses.Application.DTOs.Person;

/// <summary>
/// DTO para criar um novo usurio
/// </summary>
public class CreatePersonDto
{
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
}
