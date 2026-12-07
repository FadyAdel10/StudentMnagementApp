using FluentValidation;
using StudentSkillManagement.Application.Features.Skills.Commands.UpdateSkill;

namespace StudentSkillManagement.Application.Common.Validators
{
    public sealed class UpdateSkillCommandValidator : AbstractValidator<UpdateSkillCommand>
    {
        public UpdateSkillCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .MaximumLength(500);
        }
    }
}
