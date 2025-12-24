using ResidentialExpenses.Application.DTOs.Person;
using ResidentialExpenses.Application.Interfaces;

namespace ResidentialExpenses.Application.UseCases.Person;

/// <summary>
/// Usecase para listagem de usuarios
/// </summary>
public class GetAllPersonsUseCase
{
    private readonly IPersonRepository _repository;

    public GetAllPersonsUseCase(IPersonRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<PersonResultDto>> ExecuteAsync()
    {
        var persons = await _repository.GetAllAsync();

        return persons.Select(p => new PersonResultDto
        {
            Id = p.Id,
            Name = p.Name,
            Age = p.Age
        });
    }
}
