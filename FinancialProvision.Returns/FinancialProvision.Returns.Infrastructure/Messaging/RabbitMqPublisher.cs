using FinancialProvision.Returns.Application.Interfaces.Messaging;
using RabbitMQ.Client;
using System.Text.Json;
using System.Text;

public class RabbitMqPublisher : IRabbitMqPublisher
{
    public Task Publicar(object mensagem)
    {
        var factory = new ConnectionFactory()
        {
            HostName = "localhost"
        };

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.QueueDeclare(
            queue: "devolucao-aprovada",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        var json = JsonSerializer.Serialize(mensagem);
        var body = Encoding.UTF8.GetBytes(json);

        channel.BasicPublish(
            exchange: "",
            routingKey: "devolucao-aprovada",
            basicProperties: null,
            body: body
        );

        return Task.CompletedTask;
    }
}