
using KanbanLite.Identity.Application.DTOs;
using KanbanLite.Identity.Domain.Enums;

namespace KanbanLite.Identity.UnitTests.Fixtures;

public class UserFixture
{
    public static RegisterRequest CreateRequestRegister(
        string name,
        string email,
        string password,
        SystemRole role
        )
    {
        return new RegisterRequest
        {
            Email = email,
            Password = password,
            Name = name,
            Role = role
        };
    }
}
