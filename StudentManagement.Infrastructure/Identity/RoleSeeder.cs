using Microsoft.AspNetCore.Identity;
using StudentSkillManagement.Application.Common.Constants;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentSkillManagement.Infrastructure.Identity
{
    public sealed class RoleSeeder
    {
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        public RoleSeeder(RoleManager<IdentityRole<Guid>> roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task SeedAsync()
        {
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
