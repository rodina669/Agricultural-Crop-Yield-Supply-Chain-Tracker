


namespace CropManagement.BLL.ModelVM.Crops
{
    public class GetAllCropVM
    {
        public int ID { get; set; }
        public int FarmId { get; set; }
        public string FarmName { get; set; } = string.Empty;

        public CropType CropType { get; set; }
        public DateTime PlantingDate { get; set; }
        public DateTime ExpectedHarvestDate { get; set; }
        public GrowthStage GrowthStage { get; set; }
        public string ImageName { get; set; } = "wheat.jpg";
    }
}
