using MediatR;
using StudentSkillManagement.Application.Features.Authentication.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Features.Authentication.Commands.Register
{
    public sealed record RegisterCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password
    ): IRequest<RegisterResultDto>;
}
