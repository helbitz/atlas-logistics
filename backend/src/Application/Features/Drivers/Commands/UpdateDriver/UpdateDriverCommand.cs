using MediatR;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;

namespace Atlas.Application.Features.Drivers.Commands.UpdateDriver;

/// <summary>
/// Partial update of a driver: contact details, licence data and availability. Null means
/// "leave unchanged" for every field, so a form can submit only what it edited.
/// </summary>
public record UpdateDriverCommand(
    long Id,
    string? FirstName = null,
    string? LastName = null,
    string? Email = null,
    string? Phone = null,
    string? LicenseNumber = null,
    string? LicenseClass = null,
    DateTime? LicenseIssuedDate = null,
    DateTime? LicenseExpiryDate = null,
    DateTime? DateOfBirth = null,
    string? Status = null
) : IRequest<bool>;

public class UpdateDriverCommandValidator : AbstractValidator<UpdateDriverCommand>
{
    public UpdateDriverCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50).When(x => x.FirstName != null);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50).When(x => x.LastName != null);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().When(x => !string.IsNullOrEmpty(x.Email));
        RuleFor(x => x.Phone).MaximumLength(20).When(x => x.Phone != null);
        RuleFor(x => x.LicenseNumber).MaximumLength(30).When(x => x.LicenseNumber != null);
        RuleFor(x => x.LicenseClass).MaximumLength(10).When(x => x.LicenseClass != null);
        RuleFor(x => x.LicenseExpiryDate)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage("License expiry date must be in the future.")
            .When(x => x.LicenseExpiryDate.HasValue);
        RuleFor(x => x.Status)
            .Must(BeValidEnum<Atlas.Domain.Enums.DriverStatus>)
            .WithMessage("'{PropertyName}' must be a valid driver status.")
            .When(x => !string.IsNullOrEmpty(x.Status));
    }

    private static bool BeValidEnum<TEnum>(string? value) where TEnum : struct, Enum
        => !string.IsNullOrEmpty(value) && Enum.TryParse<TEnum>(value, ignoreCase: true, out _);
}

public class UpdateDriverCommandHandler : IRequestHandler<UpdateDriverCommand, bool>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public UpdateDriverCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<bool> Handle(UpdateDriverCommand request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        var driver = await _context.Drivers
            .FirstOrDefaultAsync(d => d.Id == request.Id && d.OrganizationId == organizationId, cancellationToken);

        if (driver == null || driver.IsDeleted)
            throw new Atlas.Domain.Exceptions.NotFoundException("Driver", request.Id);

        if (!string.IsNullOrWhiteSpace(request.FirstName)) driver.FirstName = request.FirstName.Trim();
        if (!string.IsNullOrWhiteSpace(request.LastName)) driver.LastName = request.LastName.Trim();
        if (!string.IsNullOrWhiteSpace(request.Email)) driver.Email = request.Email.Trim();
        if (request.Phone is not null)
            driver.Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();

        // Licence number is unique per organization in the database; checking here gives the
        // operator "that number belongs to another driver" instead of a constraint violation.
        // ToLower() because EF Core cannot translate string.Equals(…, StringComparison).
        if (!string.IsNullOrWhiteSpace(request.LicenseNumber))
        {
            var licenseNumber = request.LicenseNumber.Trim();
            if (!string.Equals(licenseNumber, driver.LicenseNumber, StringComparison.OrdinalIgnoreCase) &&
                await _context.Drivers.AnyAsync(
                    d => d.Id != driver.Id
                         && d.OrganizationId == organizationId
                         && d.LicenseNumber.ToLower() == licenseNumber.ToLower(),
                    cancellationToken))
                throw new Atlas.Domain.Exceptions.DomainException(
                    "DUPLICATE_LICENSE_NUMBER",
                    $"A driver with license number '{licenseNumber}' already exists in this organization.");

            driver.LicenseNumber = licenseNumber;
        }

        if (!string.IsNullOrEmpty(request.LicenseClass)) driver.LicenseClass = request.LicenseClass;
        if (request.LicenseIssuedDate.HasValue) driver.LicenseIssuedDate = request.LicenseIssuedDate.Value;
        if (request.LicenseExpiryDate.HasValue) driver.LicenseExpiryDate = request.LicenseExpiryDate.Value;
        if (request.DateOfBirth.HasValue) driver.DateOfBirth = request.DateOfBirth.Value;

        if (!string.IsNullOrEmpty(request.Status) &&
            Enum.TryParse<Atlas.Domain.Enums.DriverStatus>(request.Status, ignoreCase: true, out var status))
            driver.Status = status;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
