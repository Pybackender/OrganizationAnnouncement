using MediatR;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Commands;

public class DeleteAnnouncementCommand : IRequest
{
    public int Id { get; set; }
}