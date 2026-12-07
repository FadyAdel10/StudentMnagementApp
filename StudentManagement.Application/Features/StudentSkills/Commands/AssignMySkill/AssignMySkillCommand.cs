using MediatR;
using StudentSkillManagement.Domain.Entities.StudentSkill;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Features.StudentSkills.Commands.AssignMySkill
{
    public sealed record AssignMySkillCommand(Guid SkillId, ProficiencyLevel Proficiency) : IRequest<bool>;
}
