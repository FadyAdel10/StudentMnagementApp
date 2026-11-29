using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentSkillManagement.Application.Common.Constants;
using StudentSkillManagement.Application.Features.Skills.Commands.ChangeSkillStatus;
using StudentSkillManagement.Application.Features.Skills.Commands.CreateSkill;
using StudentSkillManagement.Application.Features.Skills.Commands.UpdateSkill;
using StudentSkillManagement.Application.Features.Skills.Queries.GetAllSkills;
using StudentSkillManagement.Application.Features.Skills.Queries.GetSkillById;
using StudentSkillManagement.Presentation.Contracts.Skills;

namespace StudentSkillManagement.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SkillsController : ControllerBase
    {
        private ISender _sender;

        public SkillsController(ISender sender)
        {
            _sender = sender;
        }

        [HttpGet]
        public async Task<IActionResult>GetAll(CancellationToken cancellationToken= default)
        {
            var query = new GetAllSkillsQuery();

            var skillDetailsDtos = await _sender.Send(query, cancellationToken);

            return Ok(skillDetailsDtos);
        }

        [HttpPost]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> Create([FromBody] CreateSkillRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateSkillCommand(
                request.Name,
                request.Description);

            var skillId = await _sender.Send(
                command,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = skillId },
                new { id = skillId });
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
        {
            var query = new GetSkillByIdQuery(id);

            var skill = await _sender.Send(
                query,
                cancellationToken);

            if (skill == null)
                return NotFound();

            return Ok(skill);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSkillRequest request,
            CancellationToken cancellationToken= default)
        {
            var command = new UpdateSkillCommand(id, request.Name, request.Description);

            await _sender.Send(command, cancellationToken);
            return NoContent();
        }

        [HttpPatch("{id:guid}/status")]
        [Authorize(Roles = RoleNames.Admin)]
        public async Task<IActionResult> ChangeStatus(Guid id, [FromBody] ChangeSkillStatusRequest request, CancellationToken cancellationToken=default)
        {
            var command = new ChangeSkillStatusCommand(id, request.IsActive);

            await _sender.Send(command, cancellationToken);
            return NoContent();
        }
    }
}
