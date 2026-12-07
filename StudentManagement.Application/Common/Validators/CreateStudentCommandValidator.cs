using FluentValidation;
using StudentSkillManagement.Application.Features.Students;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Common.Validators
{
    public sealed class CreateStudentCommandValidator: AbstractValidator<CreateStudentCommand>
    {
        public CreateStudentCommandValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(255);
        }
    }
}
