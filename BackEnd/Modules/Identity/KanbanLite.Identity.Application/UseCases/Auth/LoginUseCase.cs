

using KanbanLite.Identity.Application.DTOs.Request;
using KanbanLite.Identity.Application.DTOs.Response;
using KanbanLite.Identity.Application.Interfaces.Repository;
using KanbanLite.Identity.Application.Interfaces.Security;
using KanbanLite.Identity.Application.Mappers;
using KanbanLite.SharedKernel.Exceptions;
using KanbanLite.SharedKernel.ValueObjects;

namespace KanbanLite.Identity.Application.UseCases.Auth;

public sealed class LoginUseCase(
    IUserRepository userRepository,
    ITokenService tokenService,
    IPasswordHasher passwordHasher
    )
{
    public async Task<LoginResponse> ExecuteAsync(
        LoginRequest request,
        CancellationToken cancellation)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            throw new InvalidStateException("Email cannot be null or empty.", code: "Identity.User.Login.Email");

        var emailVO = Email.Create(request.Email);
        var user = await userRepository.FindByEmailAsync(emailVO, Domain.Enums.Status.Active)
            ?? throw new NotFoundException("User not found.", code: "Identity.User.Login.User");

        if (!passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
            throw new InvalidStateException("Password do not match", code: "Identity.User.Login.Password");

        var token = tokenService.GenerateToken(user);

        return new LoginResponse
        {
            Token = token,
            User = user.ToResponse()
        };
    }
}
