using MediatR;
using StudentSkillManagement.Domain.Entities.StudentSkill;

namespace StudentSkillManagement.Presentation.Contracts.StudentSkills
{
    public sealed record AssignMySkillRequest(Guid SkillId, ProficiencyLevel Proficiency);
}
