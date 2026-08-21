using CleanArchitecture.Domain.Common;

namespace CleanArchitecture.Domain.Entities;

/// <summary>
/// Persisted by the Worker when it consumes an integration event, so state changes
/// have a durable trail independent of the RabbitMQ broker.
/// </summary>
public class AuditLog : BaseEntity
{
    public string EventType { get; private set; } = string.Empty;
    public string Payload { get; private set; } = string.Empty;
    public DateTimeOffset OccurredAt { get; private set; }

    private AuditLog()
    {
    }

    public static AuditLog Create(string eventType, string payload)
        => new()
        {
            Id = Guid.NewGuid(),
            EventType = eventType,
            Payload = payload,
            OccurredAt = DateTimeOffset.UtcNow
        };
}
