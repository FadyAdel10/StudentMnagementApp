using FluentValidation;
using StudentSkillManagement.Application.Features.Students.Queries.GetAllStudents;

namespace StudentSkillManagement.Application.Common.Validators
{
    public sealed class GetAllStudentsQueryValidator : AbstractValidator<GetAllStudentsQuery>
    {
        public GetAllStudentsQueryValidator()
        {
            RuleFor(x => x.SearchTerm)
                .MaximumLength(255);
        }
    }
}
