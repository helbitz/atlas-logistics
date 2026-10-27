using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Customers.Queries.GetCustomers;

public record GetCustomersQuery(
    int PageNumber = 1,
    int PageSize = 20,
    string? SearchTerm = null
) : IRequest<CustomerListDto>;

public record CustomerDto(
    long Id,
    string CompanyName,
    string ContactPerson,
    string Email,
    string Phone,
    bool IsActive,
    decimal CreditLimit
);

public record CustomerListDto(
    List<CustomerDto> Items,
    int TotalCount,
    int PageNumber,
    int PageSize
);

public class GetCustomersQueryHandler : IRequestHandler<GetCustomersQuery, CustomerListDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetCustomersQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<CustomerListDto> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        var query = _context.Customers.AsNoTracking()
            .Where(c => c.OrganizationId == organizationId)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var term = request.SearchTerm.ToLower();
            query = query.Where(c => c.CompanyName.Contains(term) || c.Email.Contains(term));
        }

        var (pageNumber, pageSize) = Pagination.Clamp(request.PageNumber, request.PageSize);

        var totalCount = await query.CountAsync(cancellationToken);

        var customers = await query
            .OrderByDescending(c => c.CreatedAt)
            .ApplyPaging(pageNumber, pageSize)
            .ToListAsync(cancellationToken);

        return new CustomerListDto(
            customers.Select(c => new CustomerDto(
                c.Id, c.CompanyName, c.ContactPerson ?? "", c.Email, c.Phone,
                c.IsActive, c.CreditLimit)).ToList(),
            totalCount, pageNumber, pageSize);
    }
}
