
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CropManagement.DAL.Entities
{
    public class HarvestRecord : AdminConfiguration
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Harvest date is required")]
        public DateTime HarvestDate { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(0.01, 100000000, ErrorMessage = "Quantity must be greater than zero")]
        public decimal Quantity { get; set; }

        [Required(ErrorMessage = "Unit is required")]
        [MaxLength(20, ErrorMessage = "Unit can't exceed 20 characters")]
        [MinLength(1, ErrorMessage = "Unit must be at least 1 characters")]
        public string Unit { get; set; } = string.Empty;

        [MaxLength(40)]
        public string ImageName { get; set; } = "wheat.jpg";

        [ForeignKey("Crop")]
        public int CropId { get; set; }

        public Crop Crop { get; set; } = null!;

        public List<Distribution>? Distributions { get; set; }
    }
}
