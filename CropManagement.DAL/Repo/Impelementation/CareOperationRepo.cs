using CropManagement.DAL.Enums;
using Microsoft.EntityFrameworkCore;

namespace CropManagement.DAL.Repo.Impelementation
{
    public class CareOperationRepo : ICareOperationRepo
    {
        private readonly CropManagementDbContext mang;
        public CareOperationRepo(CropManagementDbContext context) { mang = context; }

        public (bool?, string?) Create(CareOperation operation)
        {
            try
            {
                if (operation == null ||
                    operation.CropId <= 0 ||
                    operation.Date == default ||
                    !Enum.IsDefined(typeof(CareType), operation.Type))
                {
                    return (true, "Please fill in all required care operation details.");
                }

                var crop = mang.Crops.Where(c => c.ID == operation.CropId).FirstOrDefault();
                if (crop == null)
                    return (true, "Crop not found.");

                if (operation.Date < crop.PlantingDate)
                    return (true, "Operation date cannot be before the planting date.");

                mang.CareOperations.Add(operation);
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
                var result = mang.CareOperations.Where(a => a.ID == id).FirstOrDefault();
                if (result == null)
                    return (true, "Care operation not found.");

                mang.CareOperations.Remove(result);
                mang.SaveChanges();
                return (false, null);
            }
            catch (Exception ex)
            {
                return (true, ex.Message);
            }
        }

        public (bool?, string?, CareOperation?) Details(int id)
        {
            try
            {
                var result = mang.CareOperations
                    .Include(c => c.Crop)
                    .ThenInclude(f => f.Farm)
                    .Where(a => a.ID == id)
                    .FirstOrDefault();

                if (result == null)
                    return (true, "Care operation not found.", null);

                return (false, null, result);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, null);
            }
        }

        public (bool?, string?) Edit(CareOperation newOperation, int id)
        {
            try
            {
                var result = mang.CareOperations.Where(a => a.ID == id).FirstOrDefault();
                if (result == null)
                    return (true, "Care operation not found.");

                var crop = mang.Crops.Where(c => c.ID == newOperation.CropId).FirstOrDefault();
                if (crop == null)
                    return (true, "Crop not found.");

                if (newOperation.Date < crop.PlantingDate)
                    return (true, "Operation date cannot be before the planting date.");

                result.CropId = newOperation.CropId;
                result.Type = newOperation.Type;
                result.Date = newOperation.Date;
                result.Notes = newOperation.Notes;

                mang.SaveChanges();
                return (false, null);
            }
            catch (Exception ex)
            {
                return (true, ex.Message);
            }
        }

        public (bool?, string?, List<CareOperation>?) GetAll()
        {
            try
            {
                var result = mang.CareOperations
                    .Include(c => c.Crop)
                    .ThenInclude(f => f.Farm)
                    .ToList();

                if (result == null || result.Count == 0)
                    return (true, "No care operations found.", null);

                return (false, null, result);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, null);
            }
        }

        public (bool?, string?, List<CareOperation>?) GetByCropId(int cropId)
        {
            try
            {
                var result = mang.CareOperations
                    .Include(c => c.Crop)
                    .Where(c => c.CropId == cropId)
                    .ToList();

                if (result == null || result.Count == 0)
                    return (true, "No care operations found for this crop.", null);

                return (false, null, result);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, null);
            }
        }
    }
}