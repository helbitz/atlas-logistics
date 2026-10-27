using FluentValidation;

namespace Atlas.Application.Features.Deliveries.Commands.CreateDelivery;

public class CreateDeliveryCommandValidator : AbstractValidator<CreateDeliveryCommand>
{
    public CreateDeliveryCommandValidator()
    {
        RuleFor(x => x.CustomerId).NotEmpty();
        RuleFor(x => x.Priority).InclusiveBetween(0, 2);
        RuleFor(x => x.TotalWeightKg).GreaterThan(0);
        RuleFor(x => x.TotalPackages).GreaterThan(0);

        RuleFor(x => x.ScheduledPickupDate)
            .GreaterThanOrEqualTo(DateTime.UtcNow.Date)
            .WithMessage("Scheduled pickup date cannot be in the past.");

        RuleFor(x => x.ScheduledDeliveryDate)
            .GreaterThan(x => x.ScheduledPickupDate)
            .WithMessage("Scheduled delivery date must be later than the scheduled pickup date.");

        RuleForEach(x => x.Stops).SetValidator(new CreateStopDtoValidator());
    }
}

public class CreateStopDtoValidator : AbstractValidator<CreateStopDto>
{
    public CreateStopDtoValidator()
    {
        RuleFor(stop => stop.AddressLine1).NotEmpty();
        RuleFor(stop => stop.City).NotEmpty();
        RuleFor(stop => stop.StateProvince).NotEmpty();
        RuleFor(stop => stop.PostalCode).NotEmpty();
    }
}
