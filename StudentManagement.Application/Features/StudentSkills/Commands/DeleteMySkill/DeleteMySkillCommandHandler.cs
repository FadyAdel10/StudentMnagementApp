using MediatR;
using StudentSkillManagement.Application.Abstractions.Persistence;
using StudentSkillManagement.Application.Common.CurrentUser;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Features.StudentSkills.Commands.DeleteMySkill
{
    public sealed class DeleteMySkillCommandHandler
    : IRequestHandler<DeleteMySkillCommand, bool>
    {
        private readonly ICurrentUser _currentUser;
        private readonly IStudentRepository _studentRepository;
        private readonly IStudentSkillRepository _studentSkillRepository;

        public DeleteMySkillCommandHandler(
            ICurrentUser currentUser,
            IStudentRepository studentRepository,
            IStudentSkillRepository studentSkillRepository)
        {
            _currentUser = currentUser;
            _studentRepository = studentRepository;
            _studentSkillRepository = studentSkillRepository;
        }

        public async Task<bool> Handle(
            DeleteMySkillCommand command,
            CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId
                ?? throw new UnauthorizedAccessException("User ID not found.");

            var student = await _studentRepository.GetByUserIdAsync(
                userId, cancellationToken);

            if (student is null || !student.IsActive)
                return false;

            var studentSkill =
                await _studentSkillRepository.GetStudentSkill(
                    student.Id,
                    command.SkillId,
                    cancellationToken);

            if (studentSkill is null)
                return false;

            _studentSkillRepository.Delete(studentSkill);
            await _studentSkillRepository.SaveChangesAsync();

            return true;
        }
    }
}
