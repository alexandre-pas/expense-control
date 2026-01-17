namespace ResidentialExpenses.Infrastructure.Messaging;

/// <summary>
/// Interface de publicação de eventos
/// </summary>
public interface IRabbitPublisher
{
    Task PublishAsync(string message);
}

