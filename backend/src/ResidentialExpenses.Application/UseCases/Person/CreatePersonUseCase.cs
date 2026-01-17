using ResidentialExpenses.Application.DTOs.Person;
using ResidentialExpenses.Application.Interfaces;
using ResidentialExpenses.Domain.Entities;

namespace ResidentialExpenses.Application.UseCases.Person;

/// <summary>
/// Usecase para criação de usuario
/// </summary>
public class CreatePersonUseCase
{
    private readonly IPersonRepository _repository;

    public CreatePersonUseCase(IPersonRepository repository)
    {
        _repository = repository;
    }

    public async Task<PersonResultDto> ExecuteAsync(CreatePersonDto dto)
    {
        var person = new Domain.Entities.Person(dto.Name, dto.Age);
        await _repository.AddAsync(person);

        return new PersonResultDto
        {
            Id = person.Id,
            Name = person.Name,
            Age = person.Age
        };
    }
}
