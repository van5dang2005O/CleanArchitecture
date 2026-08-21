using CleanArchitecture.Domain.Common;
using MediatR;

namespace CleanArchitecture.Application.Common.Events;

/// <summary>
/// Adapts a persistence-ignorant <see cref="IDomainEvent"/> raised inside the Domain
/// layer into a MediatR notification, so Infrastructure's UnitOfWork can dispatch it
/// through IPublisher after SaveChanges without Domain ever referencing MediatR.
/// </summary>
public sealed class DomainEventNotification<TDomainEvent> : INotification
    where TDomainEvent : IDomainEvent
{
    public TDomainEvent DomainEvent { get; }

    public DomainEventNotification(TDomainEvent domainEvent)
    {
        DomainEvent = domainEvent;
    }
}
