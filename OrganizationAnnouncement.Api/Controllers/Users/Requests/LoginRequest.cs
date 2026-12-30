using OrganizationAnnouncement.Application.ApplicationServices.Users.Queries;

namespace OrganizationAnnouncement.Api.Controllers.Users.Requests;

public class LoginRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    public LoginQuery ToQuery()
    {
        return new LoginQuery
        {
            Username = Username,
            Password = Password
        };
    }
}
