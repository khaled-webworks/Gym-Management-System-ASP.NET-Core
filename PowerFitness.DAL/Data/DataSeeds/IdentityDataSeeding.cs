using GymSystem.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymSystem.DAL.Data.DataSeeds
{
    public class IdentityDataSeeding
    {
        public static async Task SeedAsync(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager, ILogger logger, CancellationToken ct)
        {
            try
            {
                bool HasUsers = userManager.Users.Any();
                bool HasRoles = roleManager.Roles.Any();

                if (HasUsers && HasRoles) return;

                if (!HasRoles)
                {
                    var Roles = new List<IdentityRole>()
                    {
                        new IdentityRole() {Name = "SuperAdmin"},
                        new IdentityRole() {Name = "Admin"},

                    };

                    foreach (var roleName in Roles.Select(r => r.Name))
                    {
                        if (!await roleManager.RoleExistsAsync(roleName))
                        {
                            var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));

                            if (!roleResult.Succeeded)
                                logger.LogError("Failed To Create Role...");
                        }
                    }
                }

                if (!HasUsers)
                {
                    var MainUser = new ApplicationUser()
                    {
                        FirstName = "Khaled",
                        LastName = "Ahmed",
                        UserName = "KhaledA",
                        Email = "khaledelwakeel@gmail.com",
                        PhoneNumber = "01011087021"
                    };
                     var UserResult = await userManager.CreateAsync(MainUser,"P@ssw0rd");
                     await userManager.AddToRoleAsync(MainUser, "SuperAdmin");

                    if (!UserResult.Succeeded)
                    {
                        logger.LogError("Failed To Seed Users");
                        return;
                    }


                }

                return;

            }
            catch (Exception ex)
            {
                logger.LogError("Failed To Seed Identity Data");
                throw;
            }
        }
    }
}
