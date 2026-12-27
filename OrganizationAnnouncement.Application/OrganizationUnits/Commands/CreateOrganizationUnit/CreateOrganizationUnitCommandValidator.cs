using FluentValidation;
using OrganizationAnnouncement.Application.OrganizationUnits.Commands;

namespace OrganizationAnnouncement.Application.OrganizationUnits.Commands.CreateOrganizationUnit;

public class CreateOrganizationUnitCommandValidator
    : AbstractValidator<CreateOrganizationUnitCommand>
{
    public CreateOrganizationUnitCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.ParentId)
            .GreaterThan(0)
            .When(x => x.ParentId.HasValue);

        RuleFor(x => x.ManagerUserId)
            .GreaterThan(0)
            .When(x => x.ManagerUserId.HasValue);
    }
}
