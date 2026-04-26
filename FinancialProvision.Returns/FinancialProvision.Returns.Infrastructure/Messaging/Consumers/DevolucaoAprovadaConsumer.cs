using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace FinancialProvision.Returns.Infrastructure.Messaging.Consumers;

public class DevolucaoAprovadaConsumer
{
    public void Consumir()
    {
        var factory = new ConnectionFactory()
        {
            HostName = "localhost"
        };

        var connection = factory.CreateConnection();
        var channel = connection.CreateModel();

        channel.QueueDeclare(
            queue: "devolucao-aprovada",
            durable: false,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        var consumer = new EventingBasicConsumer(channel);

        consumer.Received += (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var mensagem = Encoding.UTF8.GetString(body);

            Console.WriteLine("Mensagem recebida:");
            Console.WriteLine(mensagem);
        };

        channel.BasicConsume(
            queue: "devolucao-aprovada",
            autoAck: true,
            consumer: consumer
        );

        Console.WriteLine("Consumer rodando...");
    }
}
