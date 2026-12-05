using CropManagement.DAL.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CropManagement.DAL.Entities
{
    public class CareOperation : AdminConfiguration
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Operation type is required")]
        public CareType Type { get; set; }

        [Required(ErrorMessage = "Date is required")]
        public DateTime Date { get; set; }

        [MaxLength(500, ErrorMessage = "Notes can't exceed 500 characters")]
        [MinLength(10, ErrorMessage = "Notes must be at least 10 characters")]
        public string? Notes { get; set; }

        [ForeignKey("Crop")]
        public int CropId { get; set; }

        public Crop Crop { get; set; } = null!;
    }
}
