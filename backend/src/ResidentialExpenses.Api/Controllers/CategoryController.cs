using Microsoft.AspNetCore.Mvc;
using ResidentialExpenses.Application.DTOs.Category;
using ResidentialExpenses.Application.UseCases.Category;

namespace ResidentialExpenses.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoryController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromServices] CreateCategoryUseCase useCase,
        [FromBody] CreateCategoryDto dto)
    {
        await useCase.ExecuteAsync(dto);
        return Created(string.Empty, null);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromServices] GetAllCategoriesUseCase useCase)
    {
        var result = await useCase.ExecuteAsync();
        return Ok(result);
    }
}
