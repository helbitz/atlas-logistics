using MediatR;
using FluentValidation;
using Atlas.Application.Interfaces;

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
    string? ManagerName = null,
    long OrganizationId = 0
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

    public CreateWarehouseCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<long> Handle(CreateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = new Atlas.Domain.Entities.Warehouse.Warehouse
        {
            Name = request.Name,
            Code = request.Code,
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
            OrganizationId = request.OrganizationId,
        };

        _context.Warehouses.Add(warehouse);
        await _context.SaveChangesAsync(cancellationToken);
        return warehouse.Id;
    }
}
