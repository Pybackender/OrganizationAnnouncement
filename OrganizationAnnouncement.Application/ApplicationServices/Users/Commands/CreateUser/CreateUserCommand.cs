using MediatR;

namespace OrganizationAnnouncement.Application.ApplicationServices.Users.Commands;

public class CreateUserCommand : IRequest<global::OrganizationAnnouncement.Application.ApplicationServices.Users.DTOs.UserDto>
{
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
