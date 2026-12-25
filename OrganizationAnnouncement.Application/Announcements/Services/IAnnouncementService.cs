using OrganizationAnnouncement.Application.Announcements.DTOs;

namespace OrganizationAnnouncement.Application.Announcements.Services;

public interface IAnnouncementService
{
    Task<List<AnnouncementDto>> GetAllAsync(string? title,bool? isPublished,int? OrganizationUnitId,DateTime? fromDate,DateTime? toDate,int userId,string role);

    Task<AnnouncementDto?> GetByIdAsync(int id,int userId,string role);

    Task<AnnouncementDto> AddAsync(CreateAnnouncementDto createAnnouncementDto,int userId,string role);

    Task UpdateAsync(int id, UpdateAnnouncementDto updateAnnouncementDto,int userId,string role);

    Task DeleteAsync(int id,int userId,string role);

    Task PublishAsync(int id, int userId,string role);

    Task UnpublishAsync(int Id,int userId,string role);

}