using MediatR;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;
using Atlas.Domain.Exceptions;

namespace Atlas.Application.Features.Warehouses.Commands.CreateWarehouse;

public record CreateWarehouseCommand(
    string Name,
    string Code,
    string StreetAddress,
    string City,
    string StateProvince,
    string PostalCode,
    double Latitude,
    double Longitude,
    decimal TotalSquareMeters,
    int DockCount = 1,
    string? ContactPhone = null,
    string? ManagerName = null
) : IRequest<long>;

public class CreateWarehouseCommandValidator : AbstractValidator<CreateWarehouseCommand>
{
    public CreateWarehouseCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(20);
        RuleFor(x => x.TotalSquareMeters).GreaterThan(0);
        RuleFor(x => x.DockCount).GreaterThanOrEqualTo(1);
    }
}

public class CreateWarehouseCommandHandler : IRequestHandler<CreateWarehouseCommand, long>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public CreateWarehouseCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<long> Handle(CreateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUser.RequireOrganizationId();

        // Codes are unique per organization, not globally: another tenant's code
        // must neither block creation here nor leak that the code exists.
        var code = request.Code;
        var duplicate = await _context.Warehouses
            .AnyAsync(w => w.OrganizationId == organizationId
                           && w.Code.ToLower() == code.ToLower(),
                cancellationToken);

        if (duplicate)
            throw new DomainException("DUPLICATE_CODE", "Warehouse code already exists in your organization.");

        var warehouse = new Atlas.Domain.Entities.Warehouse.Warehouse
        {
            Name = request.Name,
            Code = code,
            StreetAddress = request.StreetAddress,
            City = request.City,
            StateProvince = request.StateProvince,
            PostalCode = request.PostalCode,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            TotalSquareMeters = request.TotalSquareMeters,
            DockCount = request.DockCount,
            ContactPhone = request.ContactPhone,
            ManagerName = request.ManagerName,
            OrganizationId = organizationId,
        };

        _context.Warehouses.Add(warehouse);
        await _context.SaveChangesAsync(cancellationToken);
        return warehouse.Id;
    }
}
