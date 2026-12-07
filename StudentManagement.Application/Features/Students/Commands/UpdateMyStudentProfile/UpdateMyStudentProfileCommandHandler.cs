using MediatR;
using StudentSkillManagement.Application.Abstractions.Persistence;
using StudentSkillManagement.Application.Common.CurrentUser;
using StudentSkillManagement.Domain.Entities.Student;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Features.Students.Commands.UpdateMyStudentProfile
{
    public sealed class UpdateMyStudentProfileCommandHandler : IRequestHandler<UpdateMyStudentProfileCommand, bool>
    {
        private readonly ICurrentUser _currentUser;
        private readonly IStudentRepository _studentRepository;
        public UpdateMyStudentProfileCommandHandler(ICurrentUser currentUser,
            IStudentRepository studentRepository)
        {
            _currentUser = currentUser;
            _studentRepository = studentRepository;
        }
        public async Task<bool> Handle(UpdateMyStudentProfileCommand command, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId
                ?? throw new UnauthorizedAccessException(
                    "Authenticated user ID could not be retrieved.");

            var student = await _studentRepository.GetByUserIdAsync(userId, cancellationToken);

            if(student == null)
            {
                return false;
            }

            student.UpdateProfile(
            command.FirstName,
            command.LastName,
            student.Email);

            await _studentRepository.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
