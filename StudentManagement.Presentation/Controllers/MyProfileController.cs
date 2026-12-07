using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentSkillManagement.Application.Common.Constants;
using StudentSkillManagement.Application.Features.Students.Commands.UpdateMyStudentProfile;
using StudentSkillManagement.Application.Features.Students.Queries.GetMyProfile;
using StudentSkillManagement.Application.Features.Students.Queries.GetStudentById;
using StudentSkillManagement.Application.Features.StudentSkills.Commands.AssignMySkill;
using StudentSkillManagement.Application.Features.StudentSkills.Commands.DeleteMySkill;
using StudentSkillManagement.Application.Features.StudentSkills.Commands.UpdateMySkill;
using StudentSkillManagement.Application.Features.StudentSkills.Queries.GetMySkills;
using StudentSkillManagement.Presentation.Contracts.Students;
using StudentSkillManagement.Presentation.Contracts.StudentSkills;

namespace StudentSkillManagement.Presentation.Controllers
{
    [Route("api/me")]
    [Authorize(Roles = RoleNames.Student)]
    [ApiController]
    public class MyProfileController : ControllerBase
    {
        private readonly ISender _sender;

        public MyProfileController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyProfile(CancellationToken cancellationToken= default)
        {
            var query = new GetMyProfileQuery();
            var student = await _sender.Send(query, cancellationToken);

            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateMyProfile(
            UpdateMyStudentProfileRequest request,
            CancellationToken cancellationToken= default)
        {
            var command = new UpdateMyStudentProfileCommand(request.FirstName, request.LastName);
            var updated = await _sender.Send(command, cancellationToken);
            if(updated == false)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpGet("skills")]
        public async Task<IActionResult> GetMySkills(
            CancellationToken cancellationToken= default)
        {
            var query = new GetMySkillsQuery();
            var skills = await _sender.Send(query, cancellationToken);

            return Ok(skills);
        }

        [HttpPost("skills")]
        public async Task<IActionResult> AssignMySkill([FromBody]AssignMySkillRequest request,
            CancellationToken cancellationToken = default)
        {
            var command = new AssignMySkillCommand(request.SkillId, request.Proficiency);
            var result = await _sender.Send(command, cancellationToken);

            if(!result)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPut("skills/{skillId:guid}")]
        public async Task<IActionResult> UpdateSkill(
        Guid skillId,
        UpdateMySkillRequest request,
        CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                new UpdateMySkillCommand(
                    skillId,
                    request.ProficiencyLevel),
                cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("skills/{skillId:guid}")]
        public async Task<IActionResult> DeleteSkill(
            Guid skillId,
            CancellationToken cancellationToken)
        {
            var result = await _sender.Send(
                new DeleteMySkillCommand(skillId),
                cancellationToken);

            if (!result)
                return NotFound();

            return NoContent();
        }
    }
}
