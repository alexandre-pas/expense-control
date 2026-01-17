using ResidentialExpenses.Domain.Enums;

namespace ResidentialExpenses.Application.DTOs.Category;

/// <summary>
/// DTO de retorno de categoria
/// </summary>
public class CategoryResultDto
{
    public Guid Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public CategoryPurpose Purpose { get; set; }
}
