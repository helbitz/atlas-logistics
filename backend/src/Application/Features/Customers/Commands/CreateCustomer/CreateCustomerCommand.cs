using MediatR;
using FluentValidation;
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
    decimal CreditLimit = 0m,
    long OrganizationId = 0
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

    public CreateCustomerCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<long> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = new Atlas.Domain.Entities.Customer.Customer
        {
            CompanyName = request.CompanyName,
            ContactPerson = request.ContactPerson,
            Email = request.Email,
            Phone = request.Phone,
            StreetAddress = request.StreetAddress,
            City = request.City,
            StateProvince = request.StateProvince,
            PostalCode = request.PostalCode,
            Country = request.Country,
            CreditLimit = request.CreditLimit,
            OrganizationId = request.OrganizationId,
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync(cancellationToken);
        return customer.Id;
    }
}
