using MediatR;
using StudentSkillManagement.Application.Abstractions.Persistence;
using StudentSkillManagement.Application.Common.CurrentUser;
using StudentSkillManagement.Domain.Entities.StudentSkill;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Features.StudentSkills.Commands.AssignMySkill
{
    public sealed class AssignMySkillCommandHandler : IRequestHandler<AssignMySkillCommand, bool>
    {
        private readonly ICurrentUser _currentUser;
        private readonly IStudentRepository _studentRepository;
        private readonly ISkillRepository _skillRepository;
        private readonly IStudentSkillRepository _studentSkillRepository;
        public AssignMySkillCommandHandler(ICurrentUser currentUser, IStudentRepository studentRepository,
            ISkillRepository skillRepository, IStudentSkillRepository studentSkillRepository)
        {
            _currentUser = currentUser;
            _studentRepository = studentRepository;
            _studentSkillRepository = studentSkillRepository;
            _skillRepository = skillRepository;
        }
        public async Task<bool> Handle(AssignMySkillCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId
                ?? throw new UnauthorizedAccessException(
                    "Authenticated user ID could not be retrieved.");

            var student = await _studentRepository.GetByUserIdAsync(userId, cancellationToken);
            if (student is null || !student.IsActive)
            {
                return false;
            }
                

            var skill = await _skillRepository.GetById(request.SkillId, cancellationToken);

            if (skill is null || !skill.IsActive)
            {
                return false;
            }
                
            if (await _studentSkillRepository.ExistsAsync(student.Id, request.SkillId, cancellationToken))
            {
                return false;
            }

            var studentSkill = StudentSkill.Create(student.Id, request.SkillId, request.Proficiency);

            await _studentSkillRepository.AddAsync(studentSkill, cancellationToken);
            await _studentSkillRepository.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
