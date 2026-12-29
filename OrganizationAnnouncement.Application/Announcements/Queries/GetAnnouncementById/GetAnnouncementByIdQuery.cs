using MediatR;

namespace OrganizationAnnouncement.Application.Announcements.Queries;

public class GetAnnouncementByIdQuery : IRequest<global::OrganizationAnnouncement.Application.Announcements.Queries.GetAnnouncementById.GetAnnouncementByIdQueryResponse>
{
    public int Id { get; set; }
}