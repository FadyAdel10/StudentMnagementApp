using FluentValidation;
using StudentSkillManagement.Application.Features.Skills.Commands.ChangeSkillStatus;

namespace StudentSkillManagement.Application.Common.Validators
{
    public sealed class ChangeSkillStatusCommandValidator : AbstractValidator<ChangeSkillStatusCommand>
    {
        public ChangeSkillStatusCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();
        }
    }
}
