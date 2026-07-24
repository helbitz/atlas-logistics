using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Drivers.Queries.GetDriverById;

public record GetDriverByIdQuery(long Id) : IRequest<DriverDetailDto>;

public record DriverDetailDto(
    long Id,
    string EmployeeNumber,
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

    public GetDriverByIdQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DriverDetailDto> Handle(GetDriverByIdQuery request, CancellationToken cancellationToken)
    {
        var driver = await _context.Drivers.AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);

        if (driver == null)
            throw new Atlas.Domain.Exceptions.NotFoundException("Driver", request.Id);

        return new DriverDetailDto(
            driver.Id, driver.EmployeeNumber, driver.Status.ToString(),
            driver.LicenseNumber, driver.LicenseClass,
            driver.LicenseIssuedDate, driver.LicenseExpiryDate,
            driver.DateOfBirth, driver.EmergencyContactName, driver.EmergencyContactPhone,
            driver.SafetyScore, driver.TotalDeliveriesCompleted, driver.TotalViolations,
            driver.OrganizationId);
    }
}
