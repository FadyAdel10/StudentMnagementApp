using FluentValidation;
using StudentSkillManagement.Application.Features.Students.Commands.UpdateStudentProfile;

namespace StudentSkillManagement.Application.Common.Validators
{
    public sealed class UpdateStudentProfileCommandValidator : AbstractValidator<UpdateStudentProfileCommand>
    {
        public UpdateStudentProfileCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();

            RuleFor(x => x.firstName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.lastName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(255);
        }
    }
}
