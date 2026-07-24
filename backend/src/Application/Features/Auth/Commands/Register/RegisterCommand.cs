using MediatR;

namespace Atlas.Application.Features.Auth.Commands.Register;

public record RegisterCommand(string FirstName, string LastName, string Email, string Password) : IRequest<long>;

// Handler is implemented in Infrastructure layer where Identity services are available
