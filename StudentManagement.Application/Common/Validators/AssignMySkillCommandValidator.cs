using FluentValidation;
using StudentSkillManagement.Application.Features.StudentSkills.Commands.AssignMySkill;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Common.Validators
{
    public sealed class AssignMySkillCommandValidator: AbstractValidator<AssignMySkillCommand>
    {
        public AssignMySkillCommandValidator()
        {
            RuleFor(x => x.SkillId)
                .NotEmpty();

            RuleFor(x => x.Proficiency)
                .IsInEnum();
        }
    }
}
