using System.ComponentModel.DataAnnotations;

namespace CropManagement.DAL.Entities
{
    public class Notification
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public string RecipientUserId { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string Message { get; set; } = string.Empty;

        public bool IsRead { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}
