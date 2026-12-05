


namespace CropManagement.BLL.ModelVM.Crops
{
    public class CreatCropVM
    {
        [Required(ErrorMessage = "Crop type is required")]
        public CropType CropType { get; set; }

        [Required(ErrorMessage = "Planting date is required")]
        public DateTime PlantingDate { get; set; }

        [Required(ErrorMessage = "Expected harvest date is required")]
        public DateTime ExpectedHarvestDate { get; set; }
        [Required(ErrorMessage = "Growth stage is required")]
        public GrowthStage GrowthStage { get; set; }

        [Required(ErrorMessage = "Farm is required")]
        public int FarmId { get; set; }

        public string ImageName { get; set; } = "wheat.jpg";
    }
}
