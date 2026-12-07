using FluentValidation;
using StudentSkillManagement.Application.Features.Students.Commands.ChangeStudentStatus;

namespace StudentSkillManagement.Application.Common.Validators
{
    public sealed class ChangeStudentStatusCommandValidator : AbstractValidator<ChangeStudentStatusCommand>
    {
        public ChangeStudentStatusCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();
        }
    }
}
