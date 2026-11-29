using Microsoft.AspNetCore.Identity;
using StudentSkillManagement.Application.Abstractions.Authentication;
using StudentSkillManagement.Application.Common.Constants;
using StudentSkillManagement.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Infrastructure.Identity
{
    public class IdentityService : IIdentityService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        public IdentityService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }



        public async Task<IdentityOperationResult> RegisterAsync(
           string email,
           string password)
        {
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email
            };

            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                var errors = result.Errors
                    .Select(error => error.Description)
                    .ToList();

                return new IdentityOperationResult(
                    false,
                    null,
                    errors);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, RoleNames.Student);

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                var errors = roleResult.Errors
                    .Select(error => error.Description)
                    .ToList();
                return new IdentityOperationResult(
                    false,
                    null,
                    errors);
            }

            return new IdentityOperationResult(
                true,
                user.Id,
                Array.Empty<string>());
        }

        async public Task<IList<string>> GetRolesAsync(Guid UserId)
        {
            var applicationUser = await _userManager.FindByIdAsync(UserId.ToString());

            if(applicationUser == null)
            {
                return Array.Empty<string>();
            }
            var roles = await _userManager.GetRolesAsync(applicationUser);
            return roles;
        }

        async public Task<Guid?> ValidateCredentialsAsync(string Email, string Password)
        {
            var applicationUser = await _userManager.FindByEmailAsync(Email);
            if(applicationUser == null)
            {
                return null;
            }
            var result =  await _userManager.CheckPasswordAsync(applicationUser,Password);
            if(result == false)
            {
                return null;
            }
            return applicationUser.Id;
        }

        async public Task<string?> GetEmailAsync(Guid userId)
        {
            var applicationUser = await _userManager.FindByIdAsync(userId.ToString());
            if(applicationUser == null)
            {
                return null;
            }
            return applicationUser.Email;
        }
    }
}
