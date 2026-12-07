using MediatR;
using StudentSkillManagement.Application.Abstractions.Authentication;
using StudentSkillManagement.Application.Abstractions.Persistence;
using StudentSkillManagement.Application.Common.Transactions;
using StudentSkillManagement.Application.Features.Authentication.DTOs;
using StudentSkillManagement.Domain.Entities.RefreshToken;
using StudentSkillManagement.Domain.Entities.Student;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Application.Features.Authentication.Commands.Register
{
    public sealed class RegisterCommandHandler: IRequestHandler<RegisterCommand, RegisterResultDto>
    {
        private readonly IIdentityService _identityService;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IRefreshTokenService _refreshTokenService;
        private readonly IStudentRepository _studentRepository;
        private readonly ITransactionManager _transactionManager;

        public RegisterCommandHandler(IIdentityService identityService, IJwtTokenService jwtTokenService,
            IRefreshTokenRepository refreshTokenRepository, IRefreshTokenService refreshTokenService,
            IStudentRepository studentRepository, ITransactionManager transactionManager)
        {
            _identityService = identityService;
            _jwtTokenService = jwtTokenService;
            _refreshTokenRepository = refreshTokenRepository;
            _refreshTokenService = refreshTokenService;
            _studentRepository = studentRepository;
            _transactionManager = transactionManager;
        }

        async public Task<RegisterResultDto> Handle(RegisterCommand command, CancellationToken cancellationToken = default)
        {
            await using var transaction =
                await _transactionManager.BeginTransactionAsync(cancellationToken);

            var result =  await _identityService.RegisterAsync(command.Email, command.Password);

            // case error in registeration
            if(!result.Succeeded)
            {
                return new RegisterResultDto(false, null, result.Errors);
            }

            var userId = result.UserId!.Value;

            var student = Student.Create(command.FirstName, command.LastName, command.Email);
            try
            {
                student.LinkToUser(userId);
            }
            catch(Exception ex)
            {

                return new RegisterResultDto(false, null, ["error"]);
            }

            await _studentRepository.AddAsync(student, cancellationToken);

            await _studentRepository.SaveChangesAsync(cancellationToken);

            var roles =  await _identityService.GetRolesAsync(userId);

            var accessToken =   _jwtTokenService.GenerateToken(userId, command.Email, roles);

            var rawRefreshToken = _refreshTokenService.GenerateToken();

            var refreshToken =  RefreshToken.Create(userId, Guid.NewGuid(), _refreshTokenService.HashToken(rawRefreshToken), _refreshTokenService.GetExpirationDate());

            await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);

            await _refreshTokenRepository.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return new RegisterResultDto(true, new AuthResponseDto(userId, command.Email, accessToken, rawRefreshToken, refreshToken.ExpiresAtUtc), Array.Empty<string>());

        }
    }
}
