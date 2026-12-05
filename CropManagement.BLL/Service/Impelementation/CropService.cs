
using CropManagement.BLL.ModelVM.Crops;
namespace CropManagement.BLL.Service.Impelementation
{
    public class CropService : ICropService
    {
        private readonly ICropRepo repo;
        public CropService(ICropRepo repo) { this.repo = repo; }
        public (bool?, string?) Creat(CreatCropVM cropVM)
        {
            try
            {
                if (cropVM == null)
                    return (true, "Please enter farm data.");
                if (!RecordImageCatalog.IsAllowed("Crop", cropVM.ImageName))
                    return (true, "Choose a crop image from the available options.");
                Crop crop = new Crop(cropVM.CropType, cropVM.PlantingDate, cropVM.ExpectedHarvestDate, cropVM.GrowthStage)
                {
                    FarmId = cropVM.FarmId,
                    ImageName = cropVM.ImageName
                };
                var result = repo.Creat(crop);
                return (result);
            }
            catch (Exception ex)
            {

                return (true, ex.Message);
            }

        }

        public (bool?, string?) Delet(DeleteCropVM deleteCrop, int Id)
        {
            try
            {
                if (deleteCrop == null || Id <= 0)
                    return (true, "Invalid farm data.");
                var result = repo.Delet(Id);
                return (result);
            }
            catch (Exception ex)
            {

                return (true, ex.Message);
            }
        }

        public (bool?, string?, DatailsCropVM?) Details(int Id)
        {
            try
            {
                if (Id <= 0)
                    return (true, "Invalid Crop ID.", null);
                var result = repo.Details(Id);
                if (result.Item1 == true || result.Item3 == null)
                    return (true, result.Item2, null);
                var cropVM = new DatailsCropVM
                {
                    CropType = result.Item3.CropType,
                    ExpectedHarvestDate = result.Item3.ExpectedHarvestDate,
                    PlantingDate = result.Item3.PlantingDate,
                    GrowthStage = result.Item3.GrowthStage,
                    ImageName = result.Item3.ImageName
                };

                return (false, null, cropVM);
            }
            catch (Exception ex)
            {

                return (true, ex.Message, null);
            }
        }

        public (bool?, string?) Edit(EditCropVM editCrop, int Id)
        {
            try
            {
                if (editCrop == null || Id <= 0)
                    return (true, "Invalid Crop data.");
                if (!RecordImageCatalog.IsAllowed("Crop", editCrop.ImageName))
                    return (true, "Choose a crop image from the available options.");

                Crop updatedCrop = new Crop(editCrop.CropType, editCrop.PlantingDate, editCrop.ExpectedHarvestDate, editCrop.GrowthStage)
                {
                    ImageName = editCrop.ImageName
                };

                var result = repo.Edit(updatedCrop, Id);
                return result;
            }
            catch (Exception ex)
            {
                return (true, ex.Message);
            }
        }

        public (bool?, string?, List<GetAllCropVM>?) GetAll()
        {
            try
            {
                var result = repo.GetAll();

                if (result.Item1 == true || result.Item3 == null)
                    return (true, result.Item2, null);
                var CropsVM = new List<GetAllCropVM>();
                foreach (var item in result.Item3)
                {
                    CropsVM.Add(new GetAllCropVM
                    {
                        ID = item.ID,
                        FarmId = item.FarmId,
                        FarmName = item.Farm?.Name ?? string.Empty,
                        CropType = item.CropType,
                        ExpectedHarvestDate = item.ExpectedHarvestDate,
                        PlantingDate = item.PlantingDate,
                        GrowthStage = item.GrowthStage,
                        ImageName = item.ImageName
                    });
                }

                return (false, null, CropsVM);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, null);
            }
        }
    }
}
