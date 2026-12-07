using Microsoft.AspNetCore.Identity;
using StudentSkillManagement.Application.Abstractions.Authentication;
using StudentSkillManagement.Application.Common.Constants;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Infrastructure.Identity
{
    public sealed class RoleSeeder
    {
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        public RoleSeeder(RoleManager<IdentityRole<Guid>> roleManager, UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task SeedAsync()
        {

            const string adminEmail = "admin@gmail.com";
            const string adminPassword = "ASD@asd123";

            var adminUser = await _userManager.FindByEmailAsync(adminEmail);

            // revise admin seeding implementation
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                var result = await _userManager.CreateAsync(adminUser, adminPassword);

                if (!result.Succeeded)
                {
                    throw new Exception("Error while seeding admin");
                }
                var roleResult = await _userManager.AddToRoleAsync(adminUser, RoleNames.Admin);
            }

            string[] roles = [RoleNames.Admin, RoleNames.Student];

            foreach(var role in roles)
            {
                if(await _roleManager.RoleExistsAsync(role))
                {
                    continue;
                }
                var result = await _roleManager.CreateAsync(new IdentityRole<Guid>(role));
                if(!result.Succeeded)
                {
                    var errors = string.Join(
                    ", ",
                    result.Errors.Select(error => error.Description));

                    throw new InvalidOperationException(
                        $"Failed to create role '{role}': {errors}");
                }
            }

        }
    }
}
