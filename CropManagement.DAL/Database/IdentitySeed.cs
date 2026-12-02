using CropManagement.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CropManagement.DAL.Database
{
    public static class IdentitySeed
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var configuration = services.GetRequiredService<IConfiguration>();

            foreach (var roleName in new[] { "Admin", "Checker", "Maker", "Viewer" })
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                    await roleManager.CreateAsync(new IdentityRole(roleName));
            }

            foreach (var roleName in new[] { "Admin", "Checker", "Maker", "Viewer" })
            {
                var section = configuration.GetSection($"IdentitySeed:{roleName}");
                var email = section["Email"];
                var password = section["Password"];
                var fullName = section["FullName"];
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)
                    || string.IsNullOrWhiteSpace(fullName))
                    continue;

                var user = await userManager.FindByEmailAsync(email);
                if (user == null)
                {
                    user = new ApplicationUser
                    {
                        UserName = email,
                        Email = email,
                        FullName = fullName
                    };
                    var result = await userManager.CreateAsync(user, password);
                    if (!result.Succeeded)
                        throw new InvalidOperationException(
                            string.Join(" ", result.Errors.Select(x => x.Description)));
                }

                if (!await userManager.IsInRoleAsync(user, roleName))
                {
                    var roleResult = await userManager.AddToRoleAsync(user, roleName);
                    if (!roleResult.Succeeded)
                        throw new InvalidOperationException(
                            string.Join(" ", roleResult.Errors.Select(x => x.Description)));
                }
            }
        }
    }
}
