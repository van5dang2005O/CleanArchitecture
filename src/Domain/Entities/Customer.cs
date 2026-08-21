using CleanArchitecture.Domain.Common;
using CleanArchitecture.Domain.Exceptions;
using CleanArchitecture.Domain.ValueObjects;

namespace CleanArchitecture.Domain.Entities;

public class Customer : AuditableEntity
{
    public string FullName { get; private set; } = string.Empty;
    public Email Email { get; private set; } = null!;
    public string? Phone { get; private set; }
    public string? Address { get; private set; }

    private Customer()
    {
    }

    public static Customer Create(string fullName, Email email, string? phone, string? address)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("Customer full name is required.");

        return new Customer
        {
            Id = Guid.NewGuid(),
            FullName = fullName.Trim(),
            Email = email,
            Phone = phone?.Trim(),
            Address = address?.Trim()
        };
    }

    public void UpdateDetails(string fullName, string? phone, string? address)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new DomainException("Customer full name is required.");

        FullName = fullName.Trim();
        Phone = phone?.Trim();
        Address = address?.Trim();
    }

    public void ChangeEmail(Email email) => Email = email;
}
