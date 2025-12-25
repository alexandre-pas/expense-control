using Microsoft.AspNetCore.Mvc;
using ResidentialExpenses.Application.DTOs.Person;
using ResidentialExpenses.Application.UseCases.Person;

namespace ResidentialExpenses.Api.Controllers;

[ApiController]
[Route("api/persons")]
public class PersonController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromServices] CreatePersonUseCase useCase,
        [FromBody] CreatePersonDto dto)
    {
        await useCase.ExecuteAsync(dto);
        return Created(string.Empty, null);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromServices] GetAllPersonsUseCase useCase)
    {
        var result = await useCase.ExecuteAsync();
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(
        Guid id,
        [FromServices] DeletePersonUseCase useCase)
    {
        await useCase.ExecuteAsync(id);
        return NoContent();
    }
}
