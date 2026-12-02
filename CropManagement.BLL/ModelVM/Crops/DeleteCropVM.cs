

namespace CropManagement.BLL.ModelVM.Crops
{
    public class DeleteCropVM
    {
        public CropType CropType { get; set; }

        public DateTime PlantingDate { get; set; }

        public DateTime ExpectedHarvestDate { get; set; }
        public GrowthStage GrowthStage { get; set; }
    }
}
