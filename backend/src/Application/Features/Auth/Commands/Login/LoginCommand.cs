using MediatR;

namespace Atlas.Application.Features.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<AuthResult>;

public record AuthResult(
    string Token,
    string RefreshToken,
    long UserId,
    string UserName,
    string Role,
    DateTime ExpiresAt
);

// Handler is implemented in Infrastructure layer where Identity services are available
// This file just defines the command and result types.
