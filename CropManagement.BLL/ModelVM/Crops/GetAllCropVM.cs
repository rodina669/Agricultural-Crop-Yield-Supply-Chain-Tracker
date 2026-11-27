


namespace CropManagement.BLL.ModelVM.Crops
{
    public class GetAllCropVM
    {
        public int ID { get; set; }
        
        public CropType CropType { get; set; }
        public DateTime PlantingDate { get; set; }
        public DateTime ExpectedHarvestDate { get; set; }
        public GrowthStage GrowthStage { get; set; }
    }
}
