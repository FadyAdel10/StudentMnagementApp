using FluentValidation;
using StudentSkillManagement.Application.Features.StudentSkills.Commands.UpdateMySkill;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Common.Validators
{
    public sealed class UpdateMySkillCommandValidator: AbstractValidator<UpdateMySkillCommand>
    {
        public UpdateMySkillCommandValidator()
        {
            RuleFor(x => x.SkillId)
                .NotEmpty();

            RuleFor(x => x.ProficiencyLevel)
                .IsInEnum();
        }
    }
}
