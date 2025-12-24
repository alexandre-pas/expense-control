using ResidentialExpenses.Application.Interfaces;

namespace ResidentialExpenses.Application.UseCases.Person;

/// <summary>
/// Usecase para remoção do usuario
/// </summary>
public class DeletePersonUseCase
{
    private readonly IPersonRepository _repository;

    public DeletePersonUseCase(IPersonRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(Guid personId)
    {
        await _repository.DeleteAsync(personId);
    }
}
