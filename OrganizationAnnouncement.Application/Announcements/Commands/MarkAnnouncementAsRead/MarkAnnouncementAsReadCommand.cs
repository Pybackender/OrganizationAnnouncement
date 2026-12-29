using MediatR;

namespace OrganizationAnnouncement.Application.Announcements.Commands.MarkAnnouncementAsRead;

public class MarkAnnouncementAsReadCommand : IRequest
{
    public int AnnouncementId { get; set; }
}