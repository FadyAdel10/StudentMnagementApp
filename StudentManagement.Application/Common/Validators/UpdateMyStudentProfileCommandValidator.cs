using FluentValidation;
using StudentSkillManagement.Application.Features.Students.Commands.UpdateMyStudentProfile;

namespace StudentSkillManagement.Application.Common.Validators
{
    public sealed class UpdateMyStudentProfileCommandValidator : AbstractValidator<UpdateMyStudentProfileCommand>
    {
        public UpdateMyStudentProfileCommandValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.LastName)
                .NotEmpty()
                .MaximumLength(100);
        }
    }
}
