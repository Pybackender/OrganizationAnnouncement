namespace OrganizationAnnouncement.Application.OrganizationUnits.Services;

using OrganizationAnnouncement.Application.OrganizationUnits.DTOs;
using OrganizationAnnouncement.Domain.OrganizationUnits.Repositories;
using OrganizationAnnouncement.Domain.OrganizationUnits.Entities;
using OrganizationAnnouncement.Application.Common.Exceptions;

public class OrganizationUnitService
{
    private readonly IOrganizationUnitRepository _repository;

    public OrganizationUnitService(IOrganizationUnitRepository organizationUnitRepository)
    {
        _repository = organizationUnitRepository;
    }

    public async Task<List<OrganizationUnit>> GetAllAsync()
    {
        var util = await _repository.GetAllAsync();
        return util;
    }

    public async Task<OrganizationUnit?> GetByIdAsync(int Id)
    {
        var util = await _repository.GetByIdAsync(Id);

        return util;
    }

    public async Task<List<OrganizationUnit>> GetDescendantsAsync(int parentId)
    {
        var util = await _repository.GetDescendantsAsync(parentId);
        return util;
    }
    public async Task<CreateOrganizationUnitDto> AddAsync(CreateOrganizationUnitDto createOrganizationUnitsDto)
    {
        if (string.IsNullOrWhiteSpace(createOrganizationUnitsDto.Name))
            throw new BadRequestException("Name is required");

        if (createOrganizationUnitsDto.ParentId.HasValue)
        {
            var parent = await _repository.GetByIdAsync(createOrganizationUnitsDto.ParentId.Value);

            if (parent == null)
                throw new NotFoundException("Parent unit not found");
        }

        var util = new OrganizationUnit
        {
            Name = createOrganizationUnitsDto.Name,
            ParentId = createOrganizationUnitsDto.ParentId,
            ManagerUserId = createOrganizationUnitsDto.ManagerUserId,
        };
        await _repository.AddAsync(util);

        return new CreateOrganizationUnitDto
        {
            Name = util.Name,
            ParentId = util.ParentId,
            ManagerUserId = util.ManagerUserId,
        };
    }

    public async Task<List<OrganizationUnit>> GetByManagerIdAsync(int managerUserId)
    {
        return await _repository.GetByManagerIdAsync(managerUserId);
    }

    public async Task<bool> IsUnitManagedByUserAsync(int Id, int managerUserId)
{
    return await _repository.IsUnitManagedByUserAsync(Id, managerUserId);
}
}