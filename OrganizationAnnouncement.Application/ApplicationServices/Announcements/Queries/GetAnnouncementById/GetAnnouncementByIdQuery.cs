using MediatR;

namespace OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries;

public class GetAnnouncementByIdQuery : IRequest<global::OrganizationAnnouncement.Application.ApplicationServices.Announcements.Queries.GetAnnouncementById.GetAnnouncementByIdQueryResponse>
{
    public int Id { get; set; }
}