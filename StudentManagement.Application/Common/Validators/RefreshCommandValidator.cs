using FluentValidation;
using StudentSkillManagement.Application.Features.Authentication.Commands.Refresh;

namespace StudentSkillManagement.Application.Common.Validators
{
    public sealed class RefreshCommandValidator : AbstractValidator<RefreshCommand>
    {
        public RefreshCommandValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty();
        }
    }
}
