using ResidentialExpenses.Application.DTOs.Category;
using ResidentialExpenses.Application.Interfaces;

namespace ResidentialExpenses.Application.UseCases.Category;

/// <summary>
/// Usecase para listagem de categorias
/// </summary>
public class GetAllCategoriesUseCase
{
    private readonly ICategoryRepository _repository;

    public GetAllCategoriesUseCase(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<CategoryResultDto>> ExecuteAsync()
    {
        var categories = await _repository.GetAllAsync();

        return categories.Select(c => new CategoryResultDto
        {
            Id = c.Id,
            Description = c.Description,
            Purpose = c.Purpose
        });
    }
}
