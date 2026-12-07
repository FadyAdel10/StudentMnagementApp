using FluentValidation;
using StudentSkillManagement.Application.Features.Authentication.Commands.Login;

namespace StudentSkillManagement.Application.Common.Validators
{
    public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(255);

            RuleFor(x => x.Password)
                .NotEmpty();
        }
    }
}
