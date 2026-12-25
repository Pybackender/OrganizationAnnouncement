namespace OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Domain.Announcement.Entities;
public interface IAnnouncementRepository
{
    Task<List<Announcement>> GetAllAsync(string? title,bool? isPublished,int? OrganizationUnitId,DateTime? fromDate,DateTime? toDate);

    Task<Announcement?> GetByIdAsync(int Id);

    Task AddAsync(Announcement announcement);

    Task UpdateAsync(Announcement announcement);

    Task DeleteAsync(int Id);
}