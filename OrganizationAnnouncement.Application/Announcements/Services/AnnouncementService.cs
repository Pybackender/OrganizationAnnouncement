using OrganizationAnnouncement.Application.Announcements.DTOs;
using OrganizationAnnouncement.Application.Common.Exceptions;
using OrganizationAnnouncement.Domain.Announcement.Entities;
using OrganizationAnnouncement.Domain.Announcement.Repositories;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;
namespace OrganizationAnnouncement.Application.Announcements.Services;

public class AnnouncementService : IAnnouncementService
{
    private readonly IAnnouncementRepository _repository;
    private readonly IOrganizationUnitRepository _organizationUnitRepository;

    public AnnouncementService(IAnnouncementRepository announcementRepository, IOrganizationUnitRepository organizationUnitRepository)
    {
        _repository = announcementRepository;
        _organizationUnitRepository = organizationUnitRepository;
    }

    public async Task<List<AnnouncementDto>> GetAllAsync(string? title, bool? isPublished, int? OrganizationUnitId, DateTime? fromDate, DateTime? toDate, int userId, string role)
    {
        var result = await _repository.GetAllAsync(title, isPublished, OrganizationUnitId, fromDate, toDate);
        if (fromDate.HasValue && toDate.HasValue &&
            fromDate.Value.Date > toDate.Value.Date)
        {
            throw new BadRequestException("Invalid date range");
        }

        if (role == "Admin")
        {
            // همه اطلاعیه‌ها
        }
        else if (role == "Manager")
        {
            var organizationUnits = await _organizationUnitRepository.GetAllAsync();

            var myUnitIds = organizationUnits
                .Where(p => p.ManagerUserId == userId)
                .Select(p => p.Id)
                .ToList();

            result = result
                .Where(p => myUnitIds.Contains(p.OrganizationUnitId))
                .ToList();
        }
        else if (role == "User")
        {
            result = result
                .Where(p => p.IsPublished)
                .ToList();
        }
        else
        {
            throw new ForbiddenException("Invalid role");
        }

        return result.Select(p => new AnnouncementDto
        {
            Id = p.Id,
            Title = p.Title,
            Content = p.Content,
            CreatedAt = p.CreatedAt,
            IsPublished = p.IsPublished,
            UserId = p.UserId,
            OrganizationUnitId = p.OrganizationUnitId
        }).ToList();
    }

    public async Task<AnnouncementDto?> GetByIdAsync(int id, int userId, string role)
    {
        var result = await _repository.GetByIdAsync(id);

        if (result == null)
            throw new NotFoundException("Announcement not found");

        if (role == "Admin")
        {
            // دسترسی کامل
        }
        else if (role == "Manager")
        {
            var organizationUnit = await _organizationUnitRepository
                .GetByIdAsync(result.OrganizationUnitId);

            if (organizationUnit == null)
                throw new NotFoundException("Organization unit not found");

            if (organizationUnit.ManagerUserId != userId)
                throw new ForbiddenException("Access denied");
        }
        else if (role == "User")
        {
            if (!result.IsPublished)
                throw new ForbiddenException("Announcement is not published");
        }
        else
        {
            throw new ForbiddenException("Invalid role");
        }

        return new AnnouncementDto
        {
            Id = result.Id,
            Title = result.Title,
            Content = result.Content,
            CreatedAt = result.CreatedAt,
            IsPublished = result.IsPublished,
            UserId = result.UserId,
            OrganizationUnitId = result.OrganizationUnitId
        };
    }

    public async Task<AnnouncementDto> AddAsync(
    CreateAnnouncementDto dto,
    int userId,
    string role)
    {
        var organizationUnit = await _organizationUnitRepository
            .GetByIdAsync(dto.OrganizationUnitId);

        if (organizationUnit == null)
            throw new NotFoundException("Organization unit not found");

        if (role == "Admin")
        {
            // Admin can create announcement for any unit
        }
        else if (role == "Manager")
        {
            if (organizationUnit.ManagerUserId != userId)
                throw new ForbiddenException("Access denied");
        }
        else
        {
            throw new ForbiddenException(
                "You are not allowed to create announcements");
        }

        var announcement = new Announcement
        {
            Title = dto.Title,
            Content = dto.Content,
            UserId = userId,
            OrganizationUnitId = dto.OrganizationUnitId,
            CreatedAt = DateTime.UtcNow,
            IsPublished = false
        };

        await _repository.AddAsync(announcement);

        return new AnnouncementDto
        {
            Id = announcement.Id,
            Title = announcement.Title,
            Content = announcement.Content,
            CreatedAt = announcement.CreatedAt,
            IsPublished = announcement.IsPublished,
            UserId = announcement.UserId,
            OrganizationUnitId = announcement.OrganizationUnitId
        };
    }

    public async Task UpdateAsync(int id, UpdateAnnouncementDto dto, int userId, string role)
    {
        var announcement = await _repository.GetByIdAsync(id);

        if (announcement == null)
            throw new NotFoundException("Announcement not found");

        var organizationUnit = await _organizationUnitRepository
            .GetByIdAsync(announcement.OrganizationUnitId);

        if (organizationUnit == null)
            throw new NotFoundException("Organization unit not found");

        if (role == "Admin")
        {

        }
        else if (role == "Manager")
        {
            if (organizationUnit.ManagerUserId != userId)
                throw new  ForbiddenException("Access denied");

        }
        else
        {
            throw new  ForbiddenException("You are not eligible");
        }

        announcement.Title = dto.Title;
        announcement.Content = dto.Content;

        await _repository.UpdateAsync(announcement);
    }

    public async Task DeleteAsync(int Id, int userId, string role)
    {
        var announcement = await _repository.GetByIdAsync(Id);
        if (announcement == null)
            throw new  NotFoundException("Announcement not found");

        var organizationUnit = await _organizationUnitRepository.GetByIdAsync(announcement.OrganizationUnitId);
        if (organizationUnit == null)
            throw new NotFoundException("Organization unit not found");

        if (role == "Admin")
        {

        }
        else if (role == "Manager")
        {
            if (organizationUnit.ManagerUserId != userId)
                throw new ForbiddenException("Access denied");

        }
        else
        {
            throw new  ForbiddenException("You are not eligible");
        }

        await _repository.DeleteAsync(Id);
    }

    public async Task PublishAsync(int Id, int userId, string role)
    {
        var announcement = await _repository.GetByIdAsync(Id);
        if (announcement == null)
        {
            throw new NotFoundException("Announcement not found");
        }

        var organizationUnit = await _organizationUnitRepository.GetByIdAsync(announcement.OrganizationUnitId);
        if (organizationUnit == null)
        {
            throw new  NotFoundException("Organization unit not found");
        }
        if (role == "Admin")
        {

        }
        else if (role == "Manager")
        {
            if (organizationUnit.ManagerUserId != userId)
                throw new ForbiddenException("Access denied");

        }
        else
        {
            throw new ForbiddenException("You are not eligible");
        }


        announcement.IsPublished = true;
        await _repository.UpdateAsync(announcement);

    }

    public async Task UnpublishAsync(int Id, int userId, string role)
    {
        var announcement = await _repository.GetByIdAsync(Id);
        if (announcement == null)
        {
            throw new NotFoundException("Announcement not found");
        }
        var organizationUnit = await _organizationUnitRepository.GetByIdAsync(announcement.OrganizationUnitId);
        if (organizationUnit == null)
        {
            throw new NotFoundException("Organization unit not found");

        }
        if (role == "Admin")
        {

        }
        else if (role == "Manager")
        {
            if (organizationUnit.ManagerUserId != userId)
                throw new  ForbiddenException("Access denied");

        }
        else
        {
            throw new ForbiddenException("You are not eligible");
        }

        announcement.IsPublished = false;
        await _repository.UpdateAsync(announcement);
    }


}
