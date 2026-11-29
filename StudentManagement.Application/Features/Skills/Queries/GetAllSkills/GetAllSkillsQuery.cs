using MediatR;
using StudentSkillManagement.Application.Features.Skills.Queries.GetSkillById;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Features.Skills.Queries.GetAllSkills
{
    public sealed record GetAllSkillsQuery(): IRequest<List<SkillDetailsDto>>;
}
