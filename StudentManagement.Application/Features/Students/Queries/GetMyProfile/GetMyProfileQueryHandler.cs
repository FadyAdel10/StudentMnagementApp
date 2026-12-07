using MediatR;
using StudentSkillManagement.Application.Abstractions.Persistence;
using StudentSkillManagement.Application.Common.CurrentUser;
using StudentSkillManagement.Application.Features.Students.Queries.GetStudentById;
using StudentSkillManagement.Application.Features.StudentSkills.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Features.Students.Queries.GetMyProfile
{
    public sealed class GetMyProfileQueryHandler
    : IRequestHandler<GetMyProfileQuery, StudentDetailsDto?>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IStudentSkillRepository _studentSkillRepository;
        private readonly ICurrentUser _currentUser;

        public GetMyProfileQueryHandler(
            IStudentRepository studentRepository,
            IStudentSkillRepository studentSkillRepository,
            ICurrentUser currentUser)
        {
            _studentRepository = studentRepository;
            _studentSkillRepository = studentSkillRepository;
            _currentUser = currentUser;
        }

        public async Task<StudentDetailsDto?> Handle(
            GetMyProfileQuery request,
            CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId
                ?? throw new UnauthorizedAccessException(
                    "Authenticated user ID could not be retrieved.");

            var student = await _studentRepository.GetByUserIdAsync(
                userId,
                cancellationToken);

            if (student is null)
                return null;

            var studentSkills = await _studentSkillRepository.GetAllStudentSkills(student.Id, cancellationToken);

            var skills = studentSkills.Select(ss => new StudentSkillDetailsDto(
                ss.SkillId,
                ss.Skill.Name,
                (int)ss.ProficiencyLevel,
                ss.ProficiencyLevel.ToString()
            )).ToList();

            var studentDetailsDto = new StudentDetailsDto(
                student.Id,
                student.FirstName,
                student.LastName,
                student.Email,
                student.IsActive,
                skills
            );
            return studentDetailsDto;
        }
    }
}
