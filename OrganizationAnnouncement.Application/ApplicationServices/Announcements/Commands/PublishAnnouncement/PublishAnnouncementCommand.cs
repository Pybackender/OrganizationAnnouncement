using MediatR;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Commands;

public class PublishAnnouncementCommand : IRequest
{
    public int Id { get; set; }
}