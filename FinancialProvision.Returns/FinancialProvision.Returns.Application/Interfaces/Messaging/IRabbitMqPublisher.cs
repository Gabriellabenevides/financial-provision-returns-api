namespace FinancialProvision.Returns.Application.Interfaces.Messaging
{
    public interface IRabbitMqPublisher
    {
        Task Publicar(object mensagem);
    }
}
