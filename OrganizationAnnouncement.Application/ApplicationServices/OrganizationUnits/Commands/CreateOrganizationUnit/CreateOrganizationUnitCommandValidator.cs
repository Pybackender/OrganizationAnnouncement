using FluentValidation;
using OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Commands;

namespace OrganizationAnnouncement.Application.ApplicationServices.OrganizationUnits.Commands.CreateOrganizationUnit;

public class CreateOrganizationUnitCommandValidator
    : AbstractValidator<CreateOrganizationUnitCommand>
{
    public CreateOrganizationUnitCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Organization unit name is required.")
            .MaximumLength(150).WithMessage("Name must not exceed 150 characters.");

        RuleFor(x => x.ParentId)
            .GreaterThan(0).WithMessage("Invalid parent ID.")
            .When(x => x.ParentId.HasValue);

        RuleFor(x => x.ManagerUserId)
            .GreaterThan(0).WithMessage("Invalid manager user ID.")
            .When(x => x.ManagerUserId.HasValue);
    }
}
