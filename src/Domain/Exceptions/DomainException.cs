namespace CleanArchitecture.Domain.Exceptions;

/// <summary>
/// Thrown when a domain invariant is violated. Reserved for truly exceptional,
/// programmer-facing situations - expected business failures should use Result instead.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }
}
