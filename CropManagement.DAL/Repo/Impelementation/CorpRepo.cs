
using CropManagement.DAL.Enums;
using Microsoft.EntityFrameworkCore;
namespace CropManagement.DAL.Repo.Impelementation
{
    public class CorpRepo : ICropRepo
    {
        private readonly CropManagementDbContext mang;
        public CorpRepo(CropManagementDbContext context) { mang = context; }
        public (bool?, string?) Creat(Crop crop)
        {
            try
            {
                if (crop == null ||
                crop.FarmId <= 0 ||
                crop.PlantingDate == default ||
                crop.ExpectedHarvestDate == default ||
                !Enum.IsDefined(typeof(CropType), crop.CropType) ||
                !Enum.IsDefined(typeof(GrowthStage), crop.GrowthStage))
                {
                    return (true, "Please fill in all required crop details.");
                }

                if (crop.ExpectedHarvestDate <= crop.PlantingDate)
                {
                    return (true, "Expected harvest date must be after the planting date.");
                }

                var result = mang.Crops.Add(crop);
                mang.SaveChanges();
                return (false, null);

            }
            catch (Exception ex)
            {

                return (true, ex.Message);
            }
        }

        public (bool?, string?) Delet(int Id)
        {
            try
            {
                var result = mang.Crops
                    .Include(c => c.CareOperations)
                    .Include(c => c.HarvestRecords)
                    .Where(a => a.ID == Id).FirstOrDefault();
                if (result == null)
                    return (true, "Crop not found.");

                var harvestIds = result.HarvestRecords?.Select(h => h.ID).ToList() ?? new List<int>();
                if (harvestIds.Count > 0)
                {
                    var distributions = mang.Distributions.Where(d => harvestIds.Contains(d.HarvestRecordId)).ToList();
                    if (distributions.Count > 0)
                        mang.Distributions.RemoveRange(distributions);
                }

                mang.Crops.Remove(result);
                mang.SaveChanges();
                return (false, null);
            }
            catch (Exception ex)
            {

                return (true, ex.Message);
            }
        }

        public (bool?, string?, Crop?) Details(int Id)
        {
            try
            {
                var result = mang.Crops.Include(c => c.Farm).Include(c => c.CareOperations).Include(c => c.HarvestRecords).Where(a => a.ID == Id).FirstOrDefault();
                if (result == null)
                    return (true, "Crop not found.", null);
                return (false, null, result);
            }
            catch (Exception ex)
            {

                return (true, ex.Message, null);
            }
        }

        public (bool?, string?) Edit(Crop newcrop, int Id)
        {
            try
            {
                var result = mang.Crops.Where(a => a.ID == Id).FirstOrDefault();
                if (result == null)
                    return (true, "Crop not found.");

                if (newcrop.ExpectedHarvestDate <= newcrop.PlantingDate)
                    return (true, "Expected harvest date must be after the planting date.");
                result.CropType = newcrop.CropType;
                result.PlantingDate = newcrop.PlantingDate;
                result.ExpectedHarvestDate = newcrop.ExpectedHarvestDate;
                result.GrowthStage = newcrop.GrowthStage;
                result.ImageName = newcrop.ImageName;
                mang.SaveChanges();
                return (false, null);


            }
            catch (Exception ex)
            {

                return (true, ex.Message);
            }
        }

        public (bool?, string?, List<Crop>?) GetAll()
        {
            try
            {
                var result = mang.Crops.Include(c => c.Farm).ToList();

                if (result == null || result.Count == 0)
                    return (true, "No crops found.", null);

                return (false, null, result);
            }
            catch (Exception ex)
            {

                return (true, ex.Message, null);
            }

        }
    }
}
