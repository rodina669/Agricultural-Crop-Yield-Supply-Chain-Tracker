
namespace CropManagement.BLL.ModelVM.Crops
{
    public class DatailsCropVM
    {

        public CropType CropType { get; set; }
        public DateTime PlantingDate { get; set; }
        public DateTime ExpectedHarvestDate { get; set; }
        public GrowthStage GrowthStage { get; set; }
        public string ImageName { get; set; } = "wheat.jpg";
    }
}
