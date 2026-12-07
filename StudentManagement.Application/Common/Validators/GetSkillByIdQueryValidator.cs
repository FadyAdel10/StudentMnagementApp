using FluentValidation;
using StudentSkillManagement.Application.Features.Skills.Queries.GetSkillById;

namespace StudentSkillManagement.Application.Common.Validators
{
    public sealed class GetSkillByIdQueryValidator : AbstractValidator<GetSkillByIdQuery>
    {
        public GetSkillByIdQueryValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();
        }
    }
}
