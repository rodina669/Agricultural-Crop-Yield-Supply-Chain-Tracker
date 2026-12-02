using CropManagement.BLL.ModelVM;

namespace CropManagement.BLL.Service.Abstraction
{
    public interface IUserManagementService
    {
        Task<List<UserManagementVM>> GetUsersAsync();
        Task<EditUserVM?> GetForEditAsync(string id);
        Task<(bool Success, string Error)> CreateAsync(CreateUserVM vm);
        Task<(bool Success, string Error)> UpdateAsync(EditUserVM vm);
        Task<(bool Success, string Error)> DeleteAsync(string id, string currentUserId);
        Task<(bool Success, string Error)> BlockAsync(string id, string currentUserId);
        Task<(bool Success, string Error)> UnblockAsync(string id);
        Task<(bool Success, string Error)> ResetPasswordAsync(ResetPasswordVM vm);
        Task<List<RoleVM>> GetRolesAsync();
        Task<(bool Success, string Error)> CreateRoleAsync(string name);
        Task<(bool Success, string Error)> DeleteRoleAsync(string id);
        Task<RoleVM?> GetRoleDetailsAsync(string id);
    }
}
