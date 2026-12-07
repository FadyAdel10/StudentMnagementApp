using FluentValidation;
using StudentSkillManagement.Application.Features.Students.Queries.GetStudentById;

namespace StudentSkillManagement.Application.Common.Validators
{
    public sealed class GetStudentByIdQueryValidator : AbstractValidator<GetStudentByIdQuery>
    {
        public GetStudentByIdQueryValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();
        }
    }
}
