using FluentValidation;
using StudentSkillManagement.Application.Features.StudentSkills.Commands.DeleteMySkill;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Common.Validators
{
    public sealed class DeleteMySkillCommandValidator : AbstractValidator<DeleteMySkillCommand>
    {
        public DeleteMySkillCommandValidator()
        {
            RuleFor(x => x.SkillId)
                .NotEmpty();
        }
    }
}
