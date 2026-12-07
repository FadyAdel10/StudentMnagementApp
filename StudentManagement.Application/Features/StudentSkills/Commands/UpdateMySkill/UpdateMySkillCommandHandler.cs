using MediatR;
using StudentSkillManagement.Application.Abstractions.Persistence;
using StudentSkillManagement.Application.Common.CurrentUser;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Features.StudentSkills.Commands.UpdateMySkill
{
    public sealed class UpdateMySkillCommandHandler: IRequestHandler<UpdateMySkillCommand, bool>
    {
        private IStudentRepository _studentRepository;
        private ISkillRepository _skillRepository;
        private IStudentSkillRepository _studentSkillRepository;
        private ICurrentUser _currentUser;

        public UpdateMySkillCommandHandler(IStudentRepository studentRepository,
            ISkillRepository skillRepository, IStudentSkillRepository studentSkillRepository,
            ICurrentUser currentUser)
        {
            _studentRepository = studentRepository;
            _skillRepository = skillRepository;
            _studentSkillRepository = studentSkillRepository;
            _currentUser = currentUser;
        }

        public async Task<bool> Handle(UpdateMySkillCommand request, CancellationToken cancellationToken)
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
                    request.SkillId,
                    cancellationToken);

            if (studentSkill is null)
                return false;

            studentSkill.UpdateProficiency(request.ProficiencyLevel);

            await _studentSkillRepository.SaveChangesAsync();

            return true;
        }
    }
}
