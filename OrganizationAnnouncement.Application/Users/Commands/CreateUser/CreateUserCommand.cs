namespace OrganizationAnnouncement.Application.Users.Commands;

public class CreateUserCommand
{
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
