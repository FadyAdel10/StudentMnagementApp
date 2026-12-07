using MediatR;
using StudentSkillManagement.Domain.Entities.StudentSkill;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Features.StudentSkills.Commands.UpdateMySkill
{
    public sealed record UpdateMySkillCommand(
        Guid SkillId,
        ProficiencyLevel ProficiencyLevel
    ) : IRequest<bool>;
}
