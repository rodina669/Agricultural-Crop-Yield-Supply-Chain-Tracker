using CropManagement.DAL.Enums;
using System.ComponentModel.DataAnnotations;


namespace CropManagement.DAL.Entities
{
    public class Distributor : AdminConfiguration
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Distributor name is required")]
        [MaxLength(100, ErrorMessage = "Distributor name can't exceed 100 characters")]
        [MinLength(5, ErrorMessage = "Distributor name must be at least 5 characters")]

        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Distributor type is required")]
        public DistributorType Type { get; set; }

        [Required(ErrorMessage = "Contact is required")]
        [MaxLength(100, ErrorMessage = "Contact can't exceed 100 characters")]
        [MinLength(5, ErrorMessage = "Contact must be at least 5 characters")]
        public string Contact { get; set; } = string.Empty;

        [MaxLength(40)]
        public string ImageName { get; set; } = "market.jpg";

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public List<Distribution>? Distributions { get; set; }
    }
}
