using CropManagement.BLL.ModelVM;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CropManagement.BLL.Service.Impelementation
{
    public class UserManagementService : IUserManagementService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IEmailService _emailService;

        public UserManagementService(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IEmailService emailService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _emailService = emailService;
        }

        public async Task<List<UserManagementVM>> GetUsersAsync()
        {
            var users = await _userManager.Users.AsNoTracking().ToListAsync();
            var result = new List<UserManagementVM>();
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                result.Add(new UserManagementVM
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email ?? "",
                    Role = roles.FirstOrDefault() ?? "",
                    IsLockedOut = await _userManager.IsLockedOutAsync(user)
                });
            }
            return result;
        }

        public async Task<EditUserVM?> GetForEditAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return null;
            var roles = await _userManager.GetRolesAsync(user);
            return new EditUserVM
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? "",
                Role = roles.FirstOrDefault() ?? ""
            };
        }

        public async Task<(bool Success, string Error)> CreateAsync(CreateUserVM vm)
        {
            var existing = await _userManager.FindByEmailAsync(vm.Email);
            if (existing != null) return (false, "A user with this email already exists.");
            if (vm.Role is not ("Admin" or "Employee"))
                return (false, "Only Admin and Employee accounts are allowed.");
            if (await _roleManager.FindByNameAsync(vm.Role) == null)
                return (false, "The selected role does not exist.");

            var user = new ApplicationUser
            {
                UserName = vm.Email.Trim(),
                Email = vm.Email.Trim(),
                FullName = vm.FullName.Trim()
            };
            var result = await _userManager.CreateAsync(user, vm.TemporaryPassword);
            if (!result.Succeeded)
                return (false, string.Join(" ", result.Errors.Select(x => x.Description)));

            result = await _userManager.AddToRoleAsync(user, vm.Role);
            if (!result.Succeeded)
                return (false, string.Join(" ", result.Errors.Select(x => x.Description)));

            await _emailService.SendAsync(
                user.Email,
                "Welcome to AgriChain",
                $"<p>Hello <b>{System.Net.WebUtility.HtmlEncode(user.FullName)}</b>,</p>" +
                EmailTemplate.Callout($"Your account has been created with the role <b>{System.Net.WebUtility.HtmlEncode(vm.Role)}</b>.") +
                "<p>You can now sign in to AgriChain with your email address.</p>");
            return (true, "");
        }

        public async Task<(bool Success, string Error)> UpdateAsync(EditUserVM vm)
        {
            if (vm.Role is not ("Admin" or "Employee"))
                return (false, "Only Admin and Employee accounts are allowed.");

            var user = await _userManager.FindByIdAsync(vm.Id);
            if (user == null) return (false, "User not found.");

            user.FullName = vm.FullName.Trim();
            user.Email = vm.Email.Trim();
            user.UserName = vm.Email.Trim();
            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
                return (false, string.Join(" ", updateResult.Errors.Select(x => x.Description)));

            var currentRoles = await _userManager.GetRolesAsync(user);
            if (currentRoles.Any())
            {
                var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
                if (!removeResult.Succeeded)
                    return (false, string.Join(" ", removeResult.Errors.Select(x => x.Description)));
            }
            var roleResult = await _userManager.AddToRoleAsync(user, vm.Role);
            if (!roleResult.Succeeded)
                return (false, string.Join(" ", roleResult.Errors.Select(x => x.Description)));

            return (true, "");
        }

        public async Task<(bool Success, string Error)> DeleteAsync(string id, string currentUserId)
        {
            if (id == currentUserId) return (false, "You cannot delete your own account.");
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return (false, "User not found.");
            var result = await _userManager.DeleteAsync(user);
            return result.Succeeded
                ? (true, "")
                : (false, string.Join(" ", result.Errors.Select(x => x.Description)));
        }

        public async Task<(bool Success, string Error)> BlockAsync(string id, string currentUserId)
        {
            if (id == currentUserId) return (false, "You cannot block your own account.");
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return (false, "User not found.");
            await _userManager.SetLockoutEnabledAsync(user, true);
            var result = await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            if (result.Succeeded)
            {
                await _emailService.SendAsync(
                    user.Email ?? "",
                    "AgriChain account blocked",
                    $"<p>Hello <b>{System.Net.WebUtility.HtmlEncode(user.FullName)}</b>,</p>" +
                    EmailTemplate.Callout("Your account has been blocked by an administrator.", "#d64545") +
                    "<p>If you think this is a mistake, please contact your administrator.</p>");
            }
            return result.Succeeded
                ? (true, "")
                : (false, string.Join(" ", result.Errors.Select(x => x.Description)));
        }

        public async Task<(bool Success, string Error)> UnblockAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return (false, "User not found.");
            var result = await _userManager.SetLockoutEndDateAsync(user, null);
            return result.Succeeded
                ? (true, "")
                : (false, string.Join(" ", result.Errors.Select(x => x.Description)));
        }

        public async Task<(bool Success, string Error)> ResetPasswordAsync(ResetPasswordVM vm)
        {
            var user = await _userManager.FindByIdAsync(vm.Id);
            if (user == null) return (false, "User not found.");
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, vm.NewPassword);
            return result.Succeeded
                ? (true, "")
                : (false, string.Join(" ", result.Errors.Select(x => x.Description)));
        }

        public async Task<List<RoleVM>> GetRolesAsync()
        {
            var roles = await _roleManager.Roles.AsNoTracking().ToListAsync();
            return roles.Select(x => new RoleVM { Id = x.Id, Name = x.Name ?? "" }).ToList();
        }

        public async Task<(bool Success, string Error)> CreateRoleAsync(string name)
        {
            if (name.Trim() is not ("Admin" or "Employee"))
                return (false, "Only the Admin and Employee roles are allowed.");
            if (await _roleManager.FindByNameAsync(name) != null)
                return (false, "A role with this name already exists.");
            var result = await _roleManager.CreateAsync(new IdentityRole(name.Trim()));
            return result.Succeeded
                ? (true, "")
                : (false, string.Join(" ", result.Errors.Select(x => x.Description)));
        }

        public async Task<(bool Success, string Error)> DeleteRoleAsync(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null) return (false, "Role not found.");
            if (role.Name is "Admin" or "Employee")
                return (false, "The Admin and Employee roles are required.");
            var users = await _userManager.GetUsersInRoleAsync(role.Name!);
            if (users.Any()) return (false, "Cannot delete a role that has users.");
            var result = await _roleManager.DeleteAsync(role);
            return result.Succeeded
                ? (true, "")
                : (false, string.Join(" ", result.Errors.Select(x => x.Description)));
        }

        public async Task<RoleVM?> GetRoleDetailsAsync(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);
            if (role == null) return null;
            var users = await _userManager.GetUsersInRoleAsync(role.Name!);
            var result = new RoleVM { Id = role.Id, Name = role.Name ?? "" };
            foreach (var user in users)
            {
                result.Users.Add(new UserManagementVM
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email ?? "",
                    Role = role.Name ?? ""
                });
            }
            return result;
        }
    }
}
