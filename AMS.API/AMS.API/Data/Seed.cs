using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Collections.Generic;
using AMS.Model.Entities;
using AMS.Model.Entities.IdentityTables;

namespace AMS.API.Data
{
    public class Seed
    {
        public static async Task SeedUsers(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
        {
            if (await userManager.Users.AnyAsync()) return;

            try
            {
                // Read user seed data
                var userData = await System.IO.File.ReadAllBytesAsync("Data/UserSeedData.json");
                var users = JsonSerializer.Deserialize<List<AppUser>>(userData);

                if (users == null || users.Count == 0)
                {
                    Console.WriteLine("No user data found in the seed file.");
                    return;
                }

                // Define roles
                var roles = new List<AppRole>
                {
                    new () { Name = "SystemAdmin" },
                    new () { Name = "Admin" },
                    new () { Name = "EndUser" },
                    new () { Name = "Viewer" },
                };

                // Create roles
                foreach (var role in roles)
                {
                    if (!await roleManager.RoleExistsAsync(role.Name))
                    {
                        var result = await roleManager.CreateAsync(role);
                        if (!result.Succeeded)
                        {
                            Console.WriteLine($"Error creating role {role.Name}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                        }
                    }
                }

                // Create system admin user
                var systemAdmin = new AppUser
                {
                    EmployeeCode = "0001",
                    WorkdayId = "00001",
                    FirstName = "System",
                    LastName = "Admin",
                    UserName = "systemadmin@yopmail.com",
                    Email = "SystemAdmin@yopmail.com",
                    IsActive = true,
                    EmailConfirmed = true
                };

                systemAdmin.UserName = systemAdmin.UserName.ToLower();

                var adminCreationResult = await userManager.CreateAsync(systemAdmin, "Haier,123");
                if (adminCreationResult.Succeeded)
                {
                    await userManager.AddToRolesAsync(systemAdmin, new[] { "SystemAdmin" });
                }
                else
                {
                    Console.WriteLine($"Error creating SystemAdmin user: {string.Join(", ", adminCreationResult.Errors.Select(e => e.Description))}");
                }

                // Assign users to roles
                for (int i = 0; i < users.Count; i++)
                {
                    var user = users[i];
                    user.UserName = user.UserName.ToLower();
                    var userCreationResult = await userManager.CreateAsync(user, "Haier,123");

                    if (userCreationResult.Succeeded)
                    {
                        var role = roles[Math.Min(i + 1, roles.Count - 1)].Name; // Prevent index out of bounds
                        var roleAssignmentResult = await userManager.AddToRoleAsync(user, role);

                        if (!roleAssignmentResult.Succeeded)
                        {
                            Console.WriteLine($"Error assigning role {role} to user {user.UserName}: {string.Join(", ", roleAssignmentResult.Errors.Select(e => e.Description))}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Error creating user {user.UserName}: {string.Join(", ", userCreationResult.Errors.Select(e => e.Description))}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred during seeding: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }
    }
}
