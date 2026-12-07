using MediatR;
using StudentSkillManagement.Application.Abstractions.Persistence;
using StudentSkillManagement.Application.Common.CurrentUser;
using StudentSkillManagement.Application.Features.StudentSkills.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Features.StudentSkills.Queries.GetMySkills
{
    public sealed class GetMySkillsQueryHandler : IRequestHandler<GetMySkillsQuery, List<StudentSkillDetailsDto>>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IStudentSkillRepository _studentSkillRepository;
        private readonly ICurrentUser _currentUser;

        public GetMySkillsQueryHandler(
            IStudentRepository studentRepository,
            IStudentSkillRepository studentSkillRepository,
            ICurrentUser currentUser)
        {
            _studentRepository = studentRepository;
            _studentSkillRepository = studentSkillRepository;
            _currentUser = currentUser;
        }
        public async Task<List<StudentSkillDetailsDto>> Handle(GetMySkillsQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId
                ?? throw new UnauthorizedAccessException(
                    "Authenticated user ID could not be retrieved.");

            var student = await _studentRepository.GetByUserIdAsync(
               userId,
               cancellationToken);

            if (student is null)
                return [];


            var studentSkills = await _studentSkillRepository.GetAllStudentSkills(student.Id, cancellationToken);

            var studentSkillDetails = new List<StudentSkillDetailsDto>();

            foreach (var studentSkill in studentSkills)
            {
                studentSkillDetails.Add(new StudentSkillDetailsDto(studentSkill.SkillId, studentSkill.Skill.Name,
                    (int)studentSkill.ProficiencyLevel, studentSkill.ProficiencyLevel.ToString()));
            }

            return studentSkillDetails;
        }
    }
}
