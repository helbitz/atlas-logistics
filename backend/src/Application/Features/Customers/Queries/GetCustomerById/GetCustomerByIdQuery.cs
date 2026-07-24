using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Customers.Queries.GetCustomerById;

public record GetCustomerByIdQuery(long Id) : IRequest<CustomerDetailDto>;

public record CustomerDetailDto(
    long Id,
    string CompanyName,
    string ContactPerson,
    string Email,
    string Phone,
    string StreetAddress,
    string City,
    string StateProvince,
    string PostalCode,
    string Country,
    bool IsActive,
    decimal CreditLimit,
    long OrganizationId
);

public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, CustomerDetailDto>
{
    private readonly IApplicationDbContext _context;

    public GetCustomerByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CustomerDetailDto> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var customer = await _context.Customers.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);

        if (customer == null)
            throw new Atlas.Domain.Exceptions.NotFoundException("Customer", request.Id);

        return new CustomerDetailDto(
            customer.Id, customer.CompanyName, customer.ContactPerson ?? "",
            customer.Email, customer.Phone, customer.StreetAddress,
            customer.City, customer.StateProvince, customer.PostalCode,
            customer.Country, customer.IsActive, customer.CreditLimit,
            customer.OrganizationId);
    }
}
