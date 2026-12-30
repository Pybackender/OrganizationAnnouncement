using MediatR;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Commands.MarkAnnouncementAsRead;

public class MarkAnnouncementAsReadCommand : IRequest
{
    public int AnnouncementId { get; set; }
}