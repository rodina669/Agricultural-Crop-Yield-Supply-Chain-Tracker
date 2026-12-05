using System.ComponentModel.DataAnnotations;

namespace CropManagement.BLL.ModelVM
{
    public class ProfileVM
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(120, MinimumLength = 3, ErrorMessage = "Full name must be between 3 and 120 characters.")]
        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime MemberSince { get; set; }
    }
}
