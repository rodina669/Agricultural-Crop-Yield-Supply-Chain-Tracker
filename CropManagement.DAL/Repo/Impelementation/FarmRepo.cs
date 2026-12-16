
namespace CropManagement.DAL.Repo.Impelementation
{
    public class FarmRepo : IFarmRepo
    {
        private readonly CropManagementDbContext crop;
        public FarmRepo(CropManagementDbContext context) { crop = context; }
        public (bool?, string?) Creat(Farm farm)
        {
            try
            {
                var result = crop.Farms.Add(farm);
                if (string.IsNullOrWhiteSpace(result.Entity.Name) || string.IsNullOrWhiteSpace(result.Entity.Location) || string.IsNullOrWhiteSpace(result.Entity.Owner) || result.Entity.Area <= 0)
                    return (true, "Please fill in all required farm details correctly.");
                crop.SaveChanges();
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
                var result = crop.Farms.Where(a => a.ID == Id).FirstOrDefault();
                if (result == null)
                    return (true, "Please enter a valid Farm ID");
                if (crop.Crops.Any(c => c.FarmId == Id))
                    return (true, "Cannot delete a farm that has crops.");
                crop.Farms.Remove(result);
                crop.SaveChanges();
                return (false, null);
            }
            catch (Exception ex)
            {

                return (true, ex.Message);
            }
        }

        public (bool?, string?, Farm?) Details(int Id)
        {
            try
            {
                var result = crop.Farms.Where(a => a.ID == Id).FirstOrDefault();
                if (result == null)
                    return (true, "Farm not found.", null);
                return (false, null, result);
            }
            catch (Exception ex)
            {

                return (true, ex.Message, null);
            }
        }

        public (bool?, string?) Edit(Farm newfarm, int Id)
        {
            try
            {
                var result = crop.Farms.Where(a => a.ID == Id).FirstOrDefault();
                if (result == null)
                    return (true, "Farm not found.");
                result.Name = newfarm.Name;
                result.Owner = newfarm.Owner;
                result.Location = newfarm.Location;
                result.Area = newfarm.Area;
                result.ImageName = newfarm.ImageName;
                result.Latitude = newfarm.Latitude;
                result.Longitude = newfarm.Longitude;
                crop.SaveChanges();
                return (false, null);
            }
            catch (Exception ex)
            {

                return (true, ex.Message);
            }
        }

        public (bool?, string?, List<Farm>?) GetAll()
        {
            try
            {
                var result = crop.Farms.ToList();

                if (result == null || result.Count == 0)
                    return (true, "No farms found.", null);

                return (false, null, result);
            }
            catch (Exception ex)
            {

                return (true, ex.Message, null);
            }
        }
    }
}
