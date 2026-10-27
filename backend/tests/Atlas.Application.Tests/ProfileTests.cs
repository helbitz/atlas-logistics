using Atlas.Application.Features.Users.Commands.UpdateProfile;
using Atlas.Application.Features.Users.Queries.GetProfile;
using Atlas.Domain.Entities.Identity;
using Atlas.Domain.Exceptions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Atlas.Application.Tests;

/// <summary>
/// The profile endpoints have no user id in the payload — the caller comes from the token.
/// These tests pin that: the session decides whose row is written.
/// </summary>
public class ProfileTests
{
    private static ApplicationUser NewUser(long id, string firstName = "Original", string email = "u@example.com")
        => new()
        {
            Id = id,
            FirstName = firstName,
            LastName = "Name",
            UserName = email,
            Email = email,
            OrganizationId = 1,
        };

    [Fact]
    public async Task Update_writes_the_caller_and_nobody_else()
    {
        using var ctx = TestDb.NewApplicationContext(new FakeCurrentUserService(userId: 1));
        ctx.Users.AddRange(NewUser(1, "Ada"), NewUser(2, "Grace"));
        await ctx.SaveChangesAsync();

        var handler = new UpdateProfileCommandHandler(ctx, new FakeCurrentUserService(userId: 1));

        var result = await handler.Handle(new UpdateProfileCommand("Ada", "Lovelace", PhoneNumber: "+15551234567"), CancellationToken.None);

        Assert.Equal("Ada Lovelace", result.FullName);
        Assert.Equal("+15551234567", result.PhoneNumber);
        Assert.Equal("Lovelace", ctx.Users.Single(u => u.Id == 1).LastName);
        Assert.Equal("Grace", ctx.Users.Single(u => u.Id == 2).FirstName);
    }

    [Fact]
    public async Task Update_leaves_every_other_row_untouched()
    {
        using var ctx = TestDb.NewApplicationContext();
        ctx.Users.AddRange(NewUser(1), NewUser(2, "Victim"));
        await ctx.SaveChangesAsync();

        var handler = new UpdateProfileCommandHandler(ctx, new FakeCurrentUserService(userId: 1));
        await handler.Handle(new UpdateProfileCommand("Ada", "L", PhoneNumber: "+1"), CancellationToken.None);

        Assert.Null(ctx.Users.Single(u => u.Id == 2).PhoneNumber);
    }

    [Fact]
    public async Task Update_requires_an_authenticated_user()
    {
        using var ctx = TestDb.NewApplicationContext();
        var handler = new UpdateProfileCommandHandler(ctx, new FakeCurrentUserService(userId: null));

        var error = await Assert.ThrowsAsync<DomainException>(
            () => handler.Handle(new UpdateProfileCommand("Ada", "L"), CancellationToken.None));

        Assert.Equal("NO_USER", error.Code);
    }

    [Fact]
    public async Task Get_returns_the_caller_with_role_names()
    {
        using var ctx = TestDb.NewApplicationContext();
        var role = new ApplicationRole { Id = 10, Name = "FleetManager", NormalizedName = "FLEETMANAGER" };
        var user = NewUser(1, "Ada");
        ctx.Roles.Add(role);
        ctx.Users.Add(user);
        await ctx.SaveChangesAsync();

        ctx.Set<ApplicationUserRole>().Add(new ApplicationUserRole { UserId = 1, RoleId = 10 });
        await ctx.SaveChangesAsync();

        var handler = new GetProfileQueryHandler(ctx, new FakeCurrentUserService(userId: 1));

        var profile = await handler.Handle(new GetProfileQuery(), CancellationToken.None);

        Assert.Equal("Ada", profile.FirstName);
        Assert.Equal(new[] { "FleetManager" }, profile.Roles);
    }

    [Fact]
    public async Task Update_rejects_an_empty_name()
    {
        var validator = new UpdateProfileCommandValidator();

        var result = await validator.ValidateAsync(new UpdateProfileCommand("", " ", PhoneNumber: "+1"));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UpdateProfileCommand.FirstName));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UpdateProfileCommand.LastName));
    }

    [Fact]
    public async Task Update_rejects_a_relative_picture_url()
    {
        var validator = new UpdateProfileCommandValidator();

        var result = await validator.ValidateAsync(
            new UpdateProfileCommand("Ada", "L", ProfilePictureUrl: "../../etc/passwd"));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UpdateProfileCommand.ProfilePictureUrl));
    }
}
