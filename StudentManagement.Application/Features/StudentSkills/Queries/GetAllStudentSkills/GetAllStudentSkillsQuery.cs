using MediatR;
using StudentSkillManagement.Application.Features.StudentSkills.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Features.StudentSkills.Queries.GetAllStudentSkills
{
    public sealed record GetAllStudentSkillsQuery(Guid StudentId): IRequest<List<StudentSkillDetailsDto>>;
}
