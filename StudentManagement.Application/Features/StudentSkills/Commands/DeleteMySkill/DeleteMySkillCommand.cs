using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Features.StudentSkills.Commands.DeleteMySkill
{
    public sealed record DeleteMySkillCommand(
        Guid SkillId
    ) : IRequest<bool>;
}
