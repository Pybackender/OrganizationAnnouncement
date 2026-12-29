using MediatR;

namespace OrganizationAnnouncement.Application.Announcements.Commands;

public class UnpublishAnnouncementCommand : IRequest
{
    public int Id { get; set; }
}