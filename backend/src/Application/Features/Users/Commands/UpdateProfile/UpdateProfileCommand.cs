using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Atlas.Application.Interfaces;
using Atlas.Domain.Exceptions;

namespace Atlas.Application.Features.Users.Commands.UpdateProfile;

/// <summary>
/// Updates the caller's own profile. There is no user id in the payload: it is taken from
/// the access token, so a valid session cannot edit somebody else's details. Roles, email,
/// IsActive and OrganizationId are all absent on purpose — those are administrative
/// changes with their own (still unbuilt) endpoints.
/// </summary>
public record UpdateProfileCommand(
    string FirstName,
    string LastName,
    string? PhoneNumber = null,
    string? ProfilePictureUrl = null,
    string? PreferredLanguage = null,
    string? TimeZone = null) : IRequest<UserProfileDto>;

public class UpdateProfileCommandValidator : AbstractValidator<UpdateProfileCommand>
{
    public UpdateProfileCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.PhoneNumber).MaximumLength(30);
        RuleFor(x => x.ProfilePictureUrl).MaximumLength(2048)
            .Must(BeHttpUrl).When(x => !string.IsNullOrEmpty(x.ProfilePictureUrl))
            .WithMessage("'ProfilePictureUrl' must be an absolute http(s) URL.");
        RuleFor(x => x.PreferredLanguage).MaximumLength(10);
        // Not validated against TimeZoneInfo: the server runs on IANA ids (Linux) while a
        // Windows developer machine only knows Windows time zones, so a strict check would
        // reject valid values depending on the host.
        RuleFor(x => x.TimeZone).MaximumLength(64);
    }

    private static bool BeHttpUrl(string? url)
        => Uri.TryCreate(url, UriKind.Absolute, out var parsed)
           && (parsed.Scheme == Uri.UriSchemeHttp || parsed.Scheme == Uri.UriSchemeHttps);
}

public class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand, UserProfileDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUser;

    public UpdateProfileCommandHandler(IApplicationDbContext context, ICurrentUserService currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<UserProfileDto> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUser.RequireUserId();

        var user = await _context.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

        if (user is null)
            throw new NotFoundException("User", userId);

        user.FirstName = request.FirstName.Trim();
        user.LastName = request.LastName.Trim();

        if (request.PhoneNumber is not null)
            user.PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber) ? null : request.PhoneNumber.Trim();
        if (request.ProfilePictureUrl is not null)
            user.ProfilePictureUrl = string.IsNullOrWhiteSpace(request.ProfilePictureUrl) ? null : request.ProfilePictureUrl.Trim();
        if (!string.IsNullOrWhiteSpace(request.PreferredLanguage))
            user.PreferredLanguage = request.PreferredLanguage.Trim();
        if (!string.IsNullOrWhiteSpace(request.TimeZone))
            user.TimeZone = request.TimeZone.Trim();

        await _context.SaveChangesAsync(cancellationToken);

        return UserProfileMapper.ToDto(user);
    }
}
