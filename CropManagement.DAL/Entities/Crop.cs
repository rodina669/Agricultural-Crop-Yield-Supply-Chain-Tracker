using CropManagement.DAL.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace CropManagement.DAL.Entities
{
    public class Crop : AdminConfiguration, IValidatableObject
    {
        public Crop() { }

        public Crop(CropType cropType, DateTime plantingDate, DateTime expectedHarvestDate, GrowthStage growthStage)
        {
            CropType = cropType;
            PlantingDate = plantingDate;
            ExpectedHarvestDate = expectedHarvestDate;
            GrowthStage = growthStage;
        }

        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Crop type is required")]
        public CropType CropType { get; set; }

        [Required(ErrorMessage = "Planting date is required")]
        public DateTime PlantingDate { get; set; }

        [Required(ErrorMessage = "Expected harvest date is required")]
        public DateTime ExpectedHarvestDate { get; set; }
        [Required(ErrorMessage = "Growth stage is required")]
        public GrowthStage GrowthStage { get; set; }

        [MaxLength(40)]
        public string ImageName { get; set; } = "wheat.jpg";

        [ForeignKey("Farm")]
        public int FarmId { get; set; }

        public Farm Farm { get; set; } = null!;

        public List<CareOperation>? CareOperations { get; set; }

        public List<HarvestRecord>? HarvestRecords { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (ExpectedHarvestDate <= PlantingDate)
            {
                yield return new ValidationResult(
                    "Expected harvest date must be after the planting date",
                    new[] { nameof(ExpectedHarvestDate) });
            }
        }
    }
}
