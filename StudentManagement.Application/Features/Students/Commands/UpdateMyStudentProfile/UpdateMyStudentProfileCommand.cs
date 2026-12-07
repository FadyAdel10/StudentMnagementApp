using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Features.Students.Commands.UpdateMyStudentProfile
{
    public sealed record UpdateMyStudentProfileCommand(
        string FirstName,
        string LastName
    ) : IRequest<bool>;
}
