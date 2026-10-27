using MediatR;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Drivers.Commands.CreateDriver;

public record CreateDriverCommand(
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string LicenseNumber,
    string LicenseClass,
    DateTime LicenseIssuedDate,
    DateTime LicenseExpiryDate,
    DateTime DateOfBirth,
    string? EmergencyContactName = null,
    string? EmergencyContactPhone = null
) : IRequest<long>;

public class CreateDriverCommandValidator : AbstractValidator<CreateDriverCommand>
{
    public CreateDriverCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Phone).NotEmpty().MaximumLength(20);
        RuleFor(x => x.LicenseNumber).NotEmpty().MaximumLength(30);
        RuleFor(x => x.LicenseClass).NotEmpty().MaximumLength(10);
        RuleFor(x => x.LicenseExpiryDate).GreaterThan(DateTime.UtcNow);
    }
}

public class CreateDriverCommandHandler : IRequestHandler<CreateDriverCommand, long>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CreateDriverCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<long> Handle(CreateDriverCommand request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        var licenseNumber = request.LicenseNumber.Trim();
        if (await _context.Drivers.AnyAsync(
                d => d.OrganizationId == organizationId
                     && string.Equals(d.LicenseNumber, licenseNumber, StringComparison.OrdinalIgnoreCase),
                cancellationToken))
            throw new Atlas.Domain.Exceptions.DomainException(
                "DUPLICATE_LICENSE_NUMBER",
                $"A driver with license number '{licenseNumber}' already exists in this organization.");

        var driver = new Atlas.Domain.Entities.Fleet.DriverProfile
        {
            // Random.Shared: `new Random()` seeded from the clock produced identical
            // numbers for requests in the same tick, so EmployeeNumber could collide.
            EmployeeNumber = $"DRV-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(10000, 99999)}",
            Status = Atlas.Domain.Enums.DriverStatus.Available,
            LicenseNumber = request.LicenseNumber,
            LicenseClass = request.LicenseClass,
            LicenseIssuedDate = request.LicenseIssuedDate,
            LicenseExpiryDate = request.LicenseExpiryDate,
            DateOfBirth = request.DateOfBirth,
            EmergencyContactName = request.EmergencyContactName,
            EmergencyContactPhone = request.EmergencyContactPhone,
            SafetyScore = 100m,
            OrganizationId = organizationId,
        };

        _context.Drivers.Add(driver);
        await _context.SaveChangesAsync(cancellationToken);
        return driver.Id;
    }
}
