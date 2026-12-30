using MediatR;

namespace OrganizationAnnouncement.Application.ApplicationServices.Users.Queries;

public class LoginQuery : IRequest<global::OrganizationAnnouncement.Application.ApplicationServices.Users.DTOs.LoginResponseDto>
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
