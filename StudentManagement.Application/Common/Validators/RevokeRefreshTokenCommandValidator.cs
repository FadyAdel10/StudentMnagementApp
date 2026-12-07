using FluentValidation;
using StudentSkillManagement.Application.Features.Authentication.Commands.RevokeRefreshToken;

namespace StudentSkillManagement.Application.Common.Validators
{
    public sealed class RevokeRefreshTokenCommandValidator : AbstractValidator<RevokeRefreshTokenCommand>
    {
        public RevokeRefreshTokenCommandValidator()
        {
            RuleFor(x => x.RefreshToken)
                .NotEmpty();
        }
    }
}
