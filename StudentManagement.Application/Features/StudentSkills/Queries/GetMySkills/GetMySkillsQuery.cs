using MediatR;
using StudentSkillManagement.Application.Features.StudentSkills.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Features.StudentSkills.Queries.GetMySkills
{
    public sealed record GetMySkillsQuery() : IRequest<List<StudentSkillDetailsDto>>;
}
