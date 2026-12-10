

using KanbanLite.Identity.Application.DTOs;
using KanbanLite.Identity.Application.Interfaces.Repository;
using KanbanLite.Identity.Domain.Entity;
using KanbanLite.SharedKernel.Exceptions;

namespace KanbanLite.Identity.Application.UseCases;

public sealed class RegisterUseCase(
    IUserRepository userRepository
    )
{
    public async Task ExecuteAsync(
        RegisterRequest request,
        CancellationToken cancellation)
    {
        var userExist = await userRepository.FindByEmailAsync(request.Email);

        if (userExist != null)
        {
            throw new BusinessRuleException("User already registered", code: "identity.User.Exist");
            //Adicionar caso para o usuário for reativado (status == Deleted || Inactive)
        }

        var user = User.Create(
            request.Name, 
            request.Email, 
            request.Role, 
            request.Password);

        await userRepository.AddAsync(user);

        //Criar o response de user
        //Adicionar o mapper de user 
    }
}
