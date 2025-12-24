using ResidentialExpenses.Application.DTOs.Category;
using ResidentialExpenses.Application.Interfaces;
using ResidentialExpenses.Domain.Entities;

namespace ResidentialExpenses.Application.UseCases.Category;

/// <summary>
/// Caso de  para criação de categorias
/// </summary>
public class CreateCategoryUseCase
{
    private readonly ICategoryRepository _repository;

    public CreateCategoryUseCase(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(CreateCategoryDto dto)
    {
        var category = new Domain.Entities.Category(
            dto.Description,
            dto.Purpose
        );

        await _repository.AddAsync(category);
    }
}
