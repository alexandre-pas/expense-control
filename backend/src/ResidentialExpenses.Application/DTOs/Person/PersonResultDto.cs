namespace ResidentialExpenses.Application.DTOs.Person;

/// <summary>
/// DTO de retorno do usuario
/// </summary>
public class PersonResultDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Age { get; set; }
}
