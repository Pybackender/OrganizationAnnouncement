using MediatR;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Commands;

public class UnpublishAnnouncementCommand : IRequest
{
    public int Id { get; set; }
}