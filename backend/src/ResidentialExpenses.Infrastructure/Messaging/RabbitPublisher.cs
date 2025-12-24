using RabbitMQ.Client;
using System.Text;

namespace ResidentialExpenses.Infrastructure.Messaging;

public class RabbitPublisher : IRabbitPublisher
{
    public async Task PublishAsync(string message)
    {
        var factory = new ConnectionFactory
        {
            HostName = "rabbitmq"
        };

        await using var connection = await factory.CreateConnectionAsync();
        await using var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: "transactions",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        var body = Encoding.UTF8.GetBytes(message);

        await channel.BasicPublishAsync(
            exchange: "",
            routingKey: "transactions",
            body: body
        );
    }
}
