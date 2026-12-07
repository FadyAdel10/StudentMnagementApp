using Azure.Core;
using MediatR;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentSkillManagement.Application.Common.Constants;
using StudentSkillManagement.Application.Features.Students;
using StudentSkillManagement.Application.Features.Students.Commands.ChangeStudentStatus;
using StudentSkillManagement.Application.Features.Students.Commands.CreateStudent;
using StudentSkillManagement.Application.Features.Students.Commands.UpdateStudentProfile;
using StudentSkillManagement.Application.Features.Students.Queries.GetAllStudents;
using StudentSkillManagement.Application.Features.Students.Queries.GetStudentById;
using StudentSkillManagement.Application.Features.StudentSkills.Commands.AssignSkillToStudent;
using StudentSkillManagement.Application.Features.StudentSkills.Commands.DeleteStudentSkill;
using StudentSkillManagement.Application.Features.StudentSkills.Commands.UpdateProficiencyLevel;
using StudentSkillManagement.Application.Features.StudentSkills.Queries.GetAllStudentSkills;
using StudentSkillManagement.Presentation.Contracts.Students;
using StudentSkillManagement.Presentation.Contracts.StudentSkills;
using System.Reflection.Metadata;

namespace StudentSkillManagement.Presentation.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly ISender _sender;


        public StudentsController(ISender sender)
            {
                _sender = sender;
            }

        [HttpPost]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> Create(
        [FromBody] CreateStudentRequest request,
        CancellationToken cancellationToken)
        {
            var command = new CreateStudentCommand(
                request.FirstName,
                request.LastName,
                request.Email
            );

            var studentId = await _sender.Send(command, cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = studentId },
                new { id = studentId });
        }

        [HttpGet("{id:guid}")]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var query = new GetStudentByIdQuery(id);
            var student = await _sender.Send(query);

            if(student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }

        [HttpGet]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> GetAll([FromQuery]string? searchTerm, [FromQuery]bool? isActive)
        {
            var query = new GetAllStudentsQuery(searchTerm, isActive);
            var students = await _sender.Send(query);
 
            return Ok(students);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> Update(Guid id, [FromBody]UpdateStudentProfileRequest request, CancellationToken cancellationToken= default)
        {
            var command = new UpdateStudentProfileCommand(id, request.FirstName, request.LastName, request.Email);

            await _sender.Send(command, cancellationToken);
            return NoContent();
        }

        [HttpPatch("{id:guid}/status")]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] ChangeStatusRequest request, CancellationToken cancellationToken= default)
        {
            var command = new ChangeStudentStatusCommand(id, request.IsActive);

            await _sender.Send(command, cancellationToken);
            return NoContent();
        }

        [HttpPost("{studentId:guid}/skills")]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> AssignSkill(Guid studentId, [FromBody] AssignSkillToStudentRequest request, CancellationToken cancellationToken = default)
        {
            var command = new AssignSkillToStudentCommand(studentId, request.SkillId,request.Proficiency);

            await _sender.Send(command, cancellationToken);
            return NoContent();
        }


        [HttpGet("{studentId:guid}/skills")]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> GetSkills(Guid studentId,  CancellationToken cancellationToken = default)
        {
            var query = new GetAllStudentSkillsQuery(studentId);

            var studentSkillDetails = await _sender.Send(query, cancellationToken);
            return Ok(studentSkillDetails);
        }

        [HttpPut("{studentId:guid}/skills/{skillId:guid}")]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> UpdateSkillProficiency(Guid studentId, Guid skillId, [FromBody] UpdateProficiencyRequest request, CancellationToken cancellationToken = default)
        {
            var command = new UpdateProficiencyLevelCommand(studentId, skillId, request.Proficiency);
            
            await _sender.Send(command, cancellationToken);
            return NoContent();
        }

        [HttpDelete("{studentId:guid}/skills/{skillId:guid}")]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> DeleteSkill(Guid studentId, Guid skillId, CancellationToken cancellationToken = default)
        {
            var command = new DeleteStudentSkillCommand(studentId, skillId, cancellationToken);
            
            await _sender.Send(command, cancellationToken);
            return NoContent();
        }
    }
}
