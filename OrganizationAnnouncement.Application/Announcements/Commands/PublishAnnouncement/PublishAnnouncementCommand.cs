using MediatR;

namespace OrganizationAnnouncement.Application.Announcements.Commands;

public class PublishAnnouncementCommand : IRequest
{
    public int Id { get; set; }
}