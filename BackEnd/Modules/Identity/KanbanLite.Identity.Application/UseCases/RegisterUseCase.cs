

using KanbanLite.Identity.Application.Constants.ErrorCodes.UseCasesErrorCodes;
using KanbanLite.Identity.Application.DTOs;
using KanbanLite.Identity.Application.DTOs.Response;
using KanbanLite.Identity.Application.Interfaces.Repository;
using KanbanLite.Identity.Application.Interfaces.Security;
using KanbanLite.Identity.Application.Mappers;
using KanbanLite.Identity.Domain.Entity;
using KanbanLite.Identity.Domain.Enums;
using KanbanLite.SharedKernel.Exceptions;
using KanbanLite.SharedKernel.ValueObjects;

namespace KanbanLite.Identity.Application.UseCases;

public sealed class RegisterUseCase(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IUnitOfWork unitOfWork
    )
{
    public async Task<UserResponse> ExecuteAsync(
        RegisterRequest request,
        CancellationToken cancellation)
    {
        var email = Email.Create(request.Email);
        var userExist = await userRepository.FindByEmailAsync(email);

        if (userExist != null)
        {
            throw new BusinessRuleException("User already registered", 
                code: RegisterErrorCodes.Email
            );
            //Adicionar caso para o usuário for reativado (status == Deleted || Inactive)
        }

        string passwordHash = passwordHasher.GenerateHash(request.Password);

        var user = User.Create(
            request.Name, 
            request.Email,
            request.Role, 
            passwordHash);

        await userRepository.AddAsync(user);

        await unitOfWork.CommitAsync(cancellation);

        return user.ToResponse();
    }
}
