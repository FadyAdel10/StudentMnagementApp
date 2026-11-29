using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Features.Skills.Queries.GetSkillById
{
    public sealed record GetSkillByIdQuery(Guid Id): IRequest<SkillDetailsDto?>;
}
