using StudentSkillManagement.Domain.Entities.StudentSkill;

namespace StudentSkillManagement.Presentation.Contracts.StudentSkills
{
    public sealed record DeleteMySkillRequest(
        ProficiencyLevel ProficiencyLevel
    );
}
