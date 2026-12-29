using MediatR;

namespace OrganizationAnnouncement.Application.Announcements.Commands;

public class DeleteAnnouncementCommand : IRequest
{
    public int Id { get; set; }
}