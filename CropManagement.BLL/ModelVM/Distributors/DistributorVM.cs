using CropManagement.DAL.Enums;
using System.ComponentModel.DataAnnotations;

namespace CropManagement.BLL.ModelVM
{
    public class DistributorVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Distributor name is required")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Name must be between 5 and 100 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Distributor type is required")]
        public DistributorType? Type { get; set; }

        [Required(ErrorMessage = "Contact is required")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "Contact must be between 5 and 100 characters")]
        public string Contact { get; set; } = string.Empty;

        public string ImageName { get; set; } = "market.jpg";

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }
    }
}
