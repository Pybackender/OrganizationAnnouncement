using OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Commands;

namespace OrganizationAnnouncement.Api.Controllers.OrganizationUnits.Requests;

public class CreateOrganizationUnitRequest
{
    public string Name { get; set; } = string.Empty;

    public int? ParentId { get; set; }

    public int? ManagerUserId { get; set; }

    public CreateOrganizationUnitCommand ToCommand()
    {
        return new CreateOrganizationUnitCommand
        {
            Name = Name,
            ParentId = ParentId,
            ManagerUserId = ManagerUserId
        };
    }
}
