using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Drivers.Queries.GetDriverById;

public record GetDriverByIdQuery(long Id) : IRequest<DriverDetailDto>;

public record DriverDetailDto(
    long Id,
    string EmployeeNumber,
    string FirstName,
    string LastName,
    string FullName,
    string Email,
    string? Phone,
    string Status,
    string LicenseNumber,
    string LicenseClass,
    DateTime LicenseIssuedDate,
    DateTime LicenseExpiryDate,
    DateTime DateOfBirth,
    string? EmergencyContactName,
    string? EmergencyContactPhone,
    decimal SafetyScore,
    int TotalDeliveriesCompleted,
    int TotalViolations,
    long OrganizationId
);

public class GetDriverByIdQueryHandler : IRequestHandler<GetDriverByIdQuery, DriverDetailDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public GetDriverByIdQueryHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<DriverDetailDto> Handle(GetDriverByIdQuery request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        var driver = await _context.Drivers.AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == request.Id && d.OrganizationId == organizationId, cancellationToken);

        if (driver == null)
            throw new Atlas.Domain.Exceptions.NotFoundException("Driver", request.Id);

        return new DriverDetailDto(
            driver.Id, driver.EmployeeNumber,
            driver.FirstName, driver.LastName, driver.FullName, driver.Email, driver.Phone,
            driver.Status.ToString(),
            driver.LicenseNumber, driver.LicenseClass,
            driver.LicenseIssuedDate, driver.LicenseExpiryDate,
            driver.DateOfBirth, driver.EmergencyContactName, driver.EmergencyContactPhone,
            driver.SafetyScore, driver.TotalDeliveriesCompleted, driver.TotalViolations,
            driver.OrganizationId);
    }
}
