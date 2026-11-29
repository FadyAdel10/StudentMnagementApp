using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Features.Students.Queries.GetStudentById
{
    public sealed record GetStudentByIdQuery(Guid Id): IRequest<StudentDetailsDto?>;
}
