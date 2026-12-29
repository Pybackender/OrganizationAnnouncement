using MediatR;

namespace OrganizationAnnouncement.Application.Users.Queries;

public class LoginQuery : IRequest<global::OrganizationAnnouncement.Application.Users.DTOs.LoginResponseDto>
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
