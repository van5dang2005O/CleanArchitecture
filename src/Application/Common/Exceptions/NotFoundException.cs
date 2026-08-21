namespace CleanArchitecture.Application.Common.Exceptions;

/// <summary>
/// Raised when a command/query addresses an entity that does not exist.
/// Translated by the WebApi exception middleware into a 404 ProblemDetails response.
/// </summary>
public class NotFoundException : Exception
{
    public NotFoundException(string entityName, object key)
        : base($"Entity \"{entityName}\" ({key}) was not found.")
    {
    }
}
