namespace CleanArchitecture.Application.Common.Interfaces;

/// <summary>
/// Publishes integration events onto the message broker (RabbitMQ via MassTransit).
/// </summary>
public interface IMessagePublisher
{
    Task PublishAsync<TMessage>(TMessage message, CancellationToken cancellationToken = default)
        where TMessage : class;
}
