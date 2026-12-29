using MediatR;
using OrganizationAnnouncement.Application.Users.DTOs;

namespace OrganizationAnnouncement.Application.Users.Queries;

public class GetUserByIdQuery : IRequest<UserDto>
{
    public int Id { get; set; }
}
