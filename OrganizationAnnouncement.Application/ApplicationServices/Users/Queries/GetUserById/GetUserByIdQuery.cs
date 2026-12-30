using MediatR;
using OrganizationAnnouncement.Application.ApplicationServices.Users.DTOs;

namespace OrganizationAnnouncement.Application.ApplicationServices.Users.Queries;

public class GetUserByIdQuery : IRequest<UserDto>
{
    public int Id { get; set; }
}
