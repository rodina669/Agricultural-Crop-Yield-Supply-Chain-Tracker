using CropManagement.DAL.Enums;
using Microsoft.EntityFrameworkCore;

namespace CropManagement.DAL.Repo.Impelementation
{
    public class HarvestRecordRepo : IHarvestRecordRepo
    {
        private readonly CropManagementDbContext mang;
        public HarvestRecordRepo(CropManagementDbContext context) { mang = context; }

        public (bool?, string?) Create(HarvestRecord record)
        {
            try
            {
                if (record == null ||
                    record.CropId <= 0 ||
                    record.HarvestDate == default ||
                    string.IsNullOrWhiteSpace(record.Unit))
                {
                    return (true, "Please fill in all required harvest details.");
                }

                if (record.Quantity <= 0)
                    return (true, "Harvest quantity must be greater than zero.");

                var crop = mang.Crops.Where(c => c.ID == record.CropId).FirstOrDefault();
                if (crop == null)
                    return (true, "Crop not found.");

                if (record.HarvestDate < crop.PlantingDate)
                    return (true, "Harvest date cannot be before the planting date.");

                if (crop.GrowthStage == GrowthStage.Harvested)
                    return (true, "This crop has already been harvested.");

                mang.HarvestRecords.Add(record);

                crop.GrowthStage = GrowthStage.Harvested;

                mang.SaveChanges();
                return (false, null);
            }
            catch (Exception ex)
            {
                return (true, ex.Message);
            }
        }

        public (bool?, string?) Delete(int id)
        {
            try
            {
                var result = mang.HarvestRecords
                    .Include(h => h.Distributions)
                    .Where(a => a.ID == id)
                    .FirstOrDefault();

                if (result == null)
                    return (true, "Harvest record not found.");

                if (result.Distributions != null && result.Distributions.Any())
                    return (true, "Cannot delete a harvest record that has distributions.");

                mang.HarvestRecords.Remove(result);
                mang.SaveChanges();
                return (false, null);
            }
            catch (Exception ex)
            {
                return (true, ex.Message);
            }
        }

        public (bool?, string?, HarvestRecord?) Details(int id)
        {
            try
            {
                var result = mang.HarvestRecords
                    .Include(h => h.Crop)
                    .ThenInclude(f => f.Farm)
                    .Include(h => h.Distributions)
                    .Where(a => a.ID == id)
                    .FirstOrDefault();

                if (result == null)
                    return (true, "Harvest record not found.", null);

                return (false, null, result);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, null);
            }
        }

        public (bool?, string?) Edit(HarvestRecord newRecord, int id)
        {
            try
            {
                var result = mang.HarvestRecords.Where(a => a.ID == id).FirstOrDefault();
                if (result == null)
                    return (true, "Harvest record not found.");

                if (newRecord.Quantity <= 0)
                    return (true, "Harvest quantity must be greater than zero.");

                var crop = mang.Crops.Where(c => c.ID == newRecord.CropId).FirstOrDefault();
                if (crop == null)
                    return (true, "Crop not found.");

                if (newRecord.HarvestDate < crop.PlantingDate)
                    return (true, "Harvest date cannot be before the planting date.");

                result.CropId = newRecord.CropId;
                result.HarvestDate = newRecord.HarvestDate;
                result.Quantity = newRecord.Quantity;
                result.Unit = newRecord.Unit;
                result.ImageName = newRecord.ImageName;

                mang.SaveChanges();
                return (false, null);
            }
            catch (Exception ex)
            {
                return (true, ex.Message);
            }
        }

        public (bool?, string?, List<HarvestRecord>?) GetAll()
        {
            try
            {
                var result = mang.HarvestRecords
                    .Include(h => h.Crop)
                    .ThenInclude(f => f.Farm)
                    .ToList();

                if (result == null || result.Count == 0)
                    return (true, "No harvest records found.", null);

                return (false, null, result);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, null);
            }
        }

        public (bool?, string?, List<HarvestRecord>?) GetByCropId(int cropId)
        {
            try
            {
                var result = mang.HarvestRecords
                    .Include(h => h.Crop)
                    .Where(h => h.CropId == cropId)
                    .ToList();

                if (result == null || result.Count == 0)
                    return (true, "No harvest records found for this crop.", null);

                return (false, null, result);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, null);
            }
        }
    }
}