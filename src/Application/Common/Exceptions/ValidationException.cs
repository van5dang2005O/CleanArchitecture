using FluentValidation.Results;

namespace CleanArchitecture.Application.Common.Exceptions;

/// <summary>
/// Raised by ValidationBehaviour when a command/query fails FluentValidation rules.
/// Translated by the WebApi exception middleware into a 400 ProblemDetails response.
/// </summary>
public class ValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException()
        : base("One or more validation failures have occurred.")
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(IEnumerable<ValidationFailure> failures) : this()
    {
        Errors = failures
            .GroupBy(f => f.PropertyName, f => f.ErrorMessage)
            .ToDictionary(g => g.Key, g => g.ToArray());
    }
}
