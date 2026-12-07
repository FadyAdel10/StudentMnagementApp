using FluentValidation;
using StudentSkillManagement.Application.Features.Skills.Commands.CreateSkill;

namespace StudentSkillManagement.Application.Common.Validators
{
    public sealed class CreateSkillCommandValidator : AbstractValidator<CreateSkillCommand>
    {
        public CreateSkillCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .MaximumLength(500);
        }
    }
}
