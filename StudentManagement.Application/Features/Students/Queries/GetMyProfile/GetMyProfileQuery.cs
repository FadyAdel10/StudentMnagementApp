using MediatR;
using StudentSkillManagement.Application.Features.Students.Queries.GetStudentById;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Features.Students.Queries.GetMyProfile
{
    public sealed record GetMyProfileQuery
    : IRequest<StudentDetailsDto?>;
}
