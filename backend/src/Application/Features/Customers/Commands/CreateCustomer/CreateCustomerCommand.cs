using MediatR;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Customers.Commands.CreateCustomer;

public record CreateCustomerCommand(
    string CompanyName,
    string ContactPerson,
    string Email,
    string Phone,
    string StreetAddress,
    string City,
    string StateProvince,
    string PostalCode,
    string Country = "US",
    decimal CreditLimit = 0m
) : IRequest<long>;

public class CreateCustomerCommandValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerCommandValidator()
    {
        RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(20);
    }
}

public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, long>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CreateCustomerCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<long> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        var email = request.Email.Trim();
        // ToLower() rather than string.Equals(…, StringComparison.OrdinalIgnoreCase): the
        // three-argument overload has no SQL translation, so it works under the InMemory test
        // provider and throws at runtime on PostgreSQL.
        if (await _context.Customers.AnyAsync(
                c => c.OrganizationId == organizationId
                     && c.Email.ToLower() == email.ToLower(),
                cancellationToken))
            throw new Atlas.Domain.Exceptions.DomainException(
                "DUPLICATE_EMAIL",
                $"A customer with email '{email}' already exists in this organization.");

        var customer = new Atlas.Domain.Entities.Customer.Customer
        {
            CompanyName = request.CompanyName,
            ContactPerson = request.ContactPerson,
            Email = email,
            Phone = request.Phone,
            StreetAddress = request.StreetAddress,
            City = request.City,
            StateProvince = request.StateProvince,
            PostalCode = request.PostalCode,
            Country = request.Country,
            CreditLimit = request.CreditLimit,
            OrganizationId = organizationId,
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync(cancellationToken);
        return customer.Id;
    }
}
