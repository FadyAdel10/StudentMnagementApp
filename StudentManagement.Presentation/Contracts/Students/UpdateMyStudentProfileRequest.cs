using System.ComponentModel.DataAnnotations;

namespace StudentSkillManagement.Presentation.Contracts.Students
{
    public sealed record UpdateMyStudentProfileRequest
    (
        [Required]
        [MaxLength(100)]
        string FirstName,

        [Required]
        [MaxLength(100)]
        string LastName
    );
}
