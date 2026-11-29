using MediatR;
using StudentSkillManagement.Application.Features.Students.Queries.GetStudentById;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Features.Students.Queries.GetAllStudents
{
    public sealed record GetAllStudentsQuery(string? SearchTerm = null, bool? IsActive = null): IRequest<List<StudentDetailsDto>>;

}
