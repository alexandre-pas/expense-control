using Microsoft.AspNetCore.Mvc;
using ResidentialExpenses.Application.DTOs.Transaction;
using ResidentialExpenses.Application.UseCases.Transaction;

namespace ResidentialExpenses.Api.Controllers;

[ApiController]
[Route("api/transactions")]
public class TransactionController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromServices] CreateTransactionUseCase useCase,
        [FromBody] CreateTransactionDto dto)
    {
        await useCase.ExecuteAsync(dto);
        return Created(string.Empty, null);
    }

    [HttpGet("totals-by-person")]
    public async Task<IActionResult> GetTotalsByPerson(
        [FromServices] GetTotalsByPersonUseCase useCase)
    {
        var result = await useCase.ExecuteAsync();
        return Ok(result);
    }
}
