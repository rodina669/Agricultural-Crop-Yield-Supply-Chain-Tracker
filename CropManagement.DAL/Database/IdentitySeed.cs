using CropManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;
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
            var context = services.GetRequiredService<CropManagementDbContext>();
            var configuration = services.GetRequiredService<IConfiguration>();
            var seededUsers = new[]
            {
                (Role: "Admin", Section: "IdentitySeed:Admin"),
                (Role: "Employee", Section: "IdentitySeed:Employee")
            };
            // The seeded admin's confirmation flag marks the one-time legacy-account cleanup.
            var cleanLegacyAccounts = false;
            ApplicationUser? adminUserForCleanup = null;
            var seededUserIds = new HashSet<string>(StringComparer.Ordinal);

            foreach (var account in seededUsers)
            {
                if (!await roleManager.RoleExistsAsync(account.Role))
                {
                    var roleResult = await roleManager.CreateAsync(new IdentityRole(account.Role));
                    EnsureSucceeded(roleResult, $"Could not create the {account.Role} role.");
                }

                var section = configuration.GetSection(account.Section);
                var email = section["Email"];
                var password = section["Password"];
                var fullName = section["FullName"];
                if (string.IsNullOrWhiteSpace(email)
                    || string.IsNullOrWhiteSpace(password)
                    || string.IsNullOrWhiteSpace(fullName))
                {
                    throw new InvalidOperationException(
                        $"Identity seed configuration for {account.Role} is incomplete.");
                }

                var user = await userManager.FindByEmailAsync(email);
                if (account.Role == "Admin" && (user == null || !user.EmailConfirmed))
                    cleanLegacyAccounts = true;

                if (user == null)
                {
                    user = new ApplicationUser
                    {
                        UserName = email,
                        Email = email,
                        FullName = fullName,
                        EmailConfirmed = account.Role != "Admin"
                    };
                    var createResult = await userManager.CreateAsync(user, password);
                    EnsureSucceeded(createResult, $"Could not create the {account.Role} account.");
                }
                else
                {
                    if (!user.EmailConfirmed)
                    {
                        var resetToken = await userManager.GeneratePasswordResetTokenAsync(user);
                        var resetResult = await userManager.ResetPasswordAsync(user, resetToken, password);
                        EnsureSucceeded(resetResult, $"Could not set the {account.Role} account password.");
                    }

                    user.UserName = email;
                    user.Email = email;
                    user.FullName = fullName;
                    if (account.Role != "Admin")
                        user.EmailConfirmed = true;
                    var updateResult = await userManager.UpdateAsync(user);
                    EnsureSucceeded(updateResult, $"Could not update the {account.Role} account.");
                }

                if (account.Role == "Admin")
                    adminUserForCleanup = user;

                var currentRoles = await userManager.GetRolesAsync(user);
                var rolesToRemove = currentRoles
                    .Where(role => !string.Equals(role, account.Role, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                if (rolesToRemove.Count > 0)
                {
                    var removeRolesResult = await userManager.RemoveFromRolesAsync(user, rolesToRemove);
                    EnsureSucceeded(removeRolesResult, $"Could not update roles for {email}.");
                }

                if (!currentRoles.Contains(account.Role, StringComparer.OrdinalIgnoreCase))
                {
                    var addRoleResult = await userManager.AddToRoleAsync(user, account.Role);
                    EnsureSucceeded(addRoleResult, $"Could not assign the {account.Role} role.");
                }

                seededUserIds.Add(user.Id);
            }

            if (cleanLegacyAccounts)
            {
                var allUsers = await userManager.Users.ToListAsync();
                var additionalUsers = allUsers
                    .Where(user => !seededUserIds.Contains(user.Id))
                    .ToList();
                var removedUserIds = additionalUsers.Select(user => user.Id).ToHashSet();
                foreach (var user in additionalUsers)
                {
                    var deleteResult = await userManager.DeleteAsync(user);
                    EnsureSucceeded(deleteResult, $"Could not delete the additional account {user.Email}.");
                }

                if (removedUserIds.Count > 0)
                {
                    var orphanedNotifications = await context.Notifications
                        .Where(notification => removedUserIds.Contains(notification.RecipientUserId))
                        .ToListAsync();
                    context.Notifications.RemoveRange(orphanedNotifications);
                    await context.SaveChangesAsync();
                }

                foreach (var role in roleManager.Roles.ToList())
                {
                    if (role.Name is "Admin" or "Employee")
                        continue;

                    var deleteResult = await roleManager.DeleteAsync(role);
                    EnsureSucceeded(deleteResult, $"Could not delete the additional role {role.Name}.");
                }
            }

            if (cleanLegacyAccounts && adminUserForCleanup is { EmailConfirmed: false })
            {
                adminUserForCleanup.EmailConfirmed = true;
                var updateResult = await userManager.UpdateAsync(adminUserForCleanup);
                EnsureSucceeded(updateResult, "Could not complete the account cleanup migration.");
            }
        }

        private static void EnsureSucceeded(IdentityResult result, string message)
        {
            if (!result.Succeeded)
                throw new InvalidOperationException(
                    $"{message} {string.Join(" ", result.Errors.Select(error => error.Description))}");
        }
    }
}
