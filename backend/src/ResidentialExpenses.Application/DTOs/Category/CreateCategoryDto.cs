using ResidentialExpenses.Domain.Enums;

namespace ResidentialExpenses.Application.DTOs.Category;

/// <summary>
/// DTO para criação de categorias
/// </summary>
public class CreateCategoryDto
{
    public string Description { get; set; } = string.Empty;
    public CategoryPurpose Purpose { get; set; }
}
