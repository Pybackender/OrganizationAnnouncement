using OrganizationAnnouncement.Application.ApplicationServices.Users.Commands;

namespace OrganizationAnnouncement.Api.Controllers.Users.Requests;

public class CreateUserRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    public CreateUserCommand ToCommand()
    {
        return new CreateUserCommand
        {
            FullName = FullName,
            Username = Username,
            Password = Password
        };
    }
}
