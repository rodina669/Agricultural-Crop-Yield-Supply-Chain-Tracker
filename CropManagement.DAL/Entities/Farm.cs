
using System.ComponentModel.DataAnnotations;


namespace CropManagement.DAL.Entities
{
    public class Farm : AdminConfiguration
    {
        public Farm() { }

        public Farm(string name, string location, decimal area, string owner)
        {
            Name = name;
            Location = location;
            Area = area;
            Owner = owner;
        }

        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Farm name is required")]
        [MaxLength(100, ErrorMessage = "Farm name can't exceed 100 characters")]
        [MinLength(3, ErrorMessage = "Farm name must be at least 3 characters")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Location is required")]
        [MaxLength(100, ErrorMessage = "Location can't exceed 100 characters")]
        [MinLength(3, ErrorMessage = "Location must be at least 3 characters")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Area is required")]
        [Range(0.01, 1000000.0, ErrorMessage = "Area must be greater than 0 and not exceed 1,000,000")]
        [Display(Name = "Area (feddan)")]
        public decimal Area { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        [Required(ErrorMessage = "Owner is required")]
        [MaxLength(100, ErrorMessage = "Owner name can't exceed 100 characters")]
        [MinLength(3, ErrorMessage = "Owner name must be at least 3 characters")]
        public string Owner { get; set; } = string.Empty;

        [MaxLength(40)]
        public string ImageName { get; set; } = "hero.jpg";

        public List<Crop>? Crops { get; set; }
    }
}
