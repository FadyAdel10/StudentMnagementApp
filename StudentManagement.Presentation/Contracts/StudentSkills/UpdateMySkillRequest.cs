using StudentSkillManagement.Domain.Entities.StudentSkill;

namespace StudentSkillManagement.Presentation.Contracts.StudentSkills
{
    public sealed record UpdateMySkillRequest(
        ProficiencyLevel ProficiencyLevel
    );
}
