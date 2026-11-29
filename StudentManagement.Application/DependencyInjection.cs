using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StudentSkillManagement.Application.Abstractions.Persistence;
using StudentSkillManagement.Application.Common.Behaviors;
using StudentSkillManagement.Application.Features.Authentication.Commands.Login;
using StudentSkillManagement.Application.Features.Authentication.Commands.Refresh;
using StudentSkillManagement.Application.Features.Authentication.Commands.Register;
using StudentSkillManagement.Application.Features.Authentication.Commands.RevokeRefreshToken;
using StudentSkillManagement.Application.Features.Skills.Commands.ChangeSkillStatus;
using StudentSkillManagement.Application.Features.Skills.Commands.CreateSkill;
using StudentSkillManagement.Application.Features.Skills.Commands.UpdateSkill;
using StudentSkillManagement.Application.Features.Skills.Queries.GetAllSkills;
using StudentSkillManagement.Application.Features.Skills.Queries.GetSkillById;
using StudentSkillManagement.Application.Features.Students.Commands.ChangeStudentStatus;
using StudentSkillManagement.Application.Features.Students.Commands.CreateStudent;
using StudentSkillManagement.Application.Features.Students.Commands.UpdateStudentProfile;
using StudentSkillManagement.Application.Features.Students.Queries.GetAllStudents;
using StudentSkillManagement.Application.Features.Students.Queries.GetStudentById;
using StudentSkillManagement.Application.Features.StudentSkills.Commands.AssignSkillToStudent;
using StudentSkillManagement.Application.Features.StudentSkills.Commands.DeleteStudentSkill;
using StudentSkillManagement.Application.Features.StudentSkills.Commands.UpdateProficiencyLevel;
using StudentSkillManagement.Application.Features.StudentSkills.Queries.GetAllStudentSkills;
using System;
using System.Collections.Generic;
using System.Text;


namespace StudentSkillManagement.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(
            this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(
                typeof(DependencyInjection).Assembly);

            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(
                    typeof(DependencyInjection).Assembly);
                cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });

            return services;
        }
    }
}
