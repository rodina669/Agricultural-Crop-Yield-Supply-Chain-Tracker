
namespace CropManagement.BLL.Service.Impelementation
{
    public class FarmService : IFarmService
    {
        private readonly IFarmRepo repo;
        public FarmService(IFarmRepo repo) { this.repo = repo; }
        public (bool?, string?) Creat(CreateFarmVM farmVM)
        {
            try
            {
                if (farmVM == null)
                    return (true, "Please enter farm data.");
                if (!RecordImageCatalog.IsAllowed("Farm", farmVM.ImageName))
                    return (true, "Choose a farm image from the available options.");
                Farm farm = new Farm(farmVM.Name, farmVM.Location, farmVM.Area, farmVM.Owner)
                {
                    ImageName = farmVM.ImageName,
                    Latitude = farmVM.Latitude,
                    Longitude = farmVM.Longitude
                };
                var result = repo.Creat(farm);
                return (result);
            }
            catch (Exception ex)
            {

                return (true, ex.Message);
            }
        }

        public (bool?, string?) Delet(DeleteFarmVM deleteFarm, int Id)
        {
            try
            {

                if (deleteFarm == null || Id <= 0)
                    return (true, "Invalid farm data.");

                var result = repo.Delet(Id);
                return result;

            }
            catch (Exception ex)
            {

                return (true, ex.Message);
            }
        }

        public (bool?, string?, DatailsFarmVM?) Details(int Id)
        {
            try
            {
                if (Id <= 0)
                    return (true, "Invalid Farm ID.", null);
                var result = repo.Details(Id);
                if (result.Item1 == true || result.Item3 == null)
                    return (true, result.Item2, null);
                var farmVM = new DatailsFarmVM
                {
                    Name = result.Item3.Name,
                    Location = result.Item3.Location,
                    Area = result.Item3.Area,
                    Owner = result.Item3.Owner,
                    ImageName = result.Item3.ImageName,
                    Latitude = result.Item3.Latitude,
                    Longitude = result.Item3.Longitude
                };

                return (false, null, farmVM);
            }
            catch (Exception ex)
            {

                return (true, ex.Message, null);
            }

        }

        public (bool?, string?) Edit(EditFarmVM editFarm, int Id)
        {
            try
            {
                if (editFarm == null || Id <= 0)
                    return (true, "Invalid farm data.");
                if (!RecordImageCatalog.IsAllowed("Farm", editFarm.ImageName))
                    return (true, "Choose a farm image from the available options.");

                Farm updatedFarm = new Farm(editFarm.Name, editFarm.Location, editFarm.Area, editFarm.Owner)
                {
                    ImageName = editFarm.ImageName,
                    Latitude = editFarm.Latitude,
                    Longitude = editFarm.Longitude
                };

                var result = repo.Edit(updatedFarm, Id);
                return result;
            }
            catch (Exception ex)
            {
                return (true, ex.Message);
            }
        }

        public (bool?, string?, List<GetAllFarmVM>?) GetAll()
        {
            try
            {
                var result = repo.GetAll();

                if (result.Item1 == true || result.Item3 == null)
                    return (true, result.Item2, null);
                var farmsVM = new List<GetAllFarmVM>();
                foreach (var item in result.Item3)
                {
                    farmsVM.Add(new GetAllFarmVM
                    {
                        ID = item.ID,
                        Name = item.Name,
                        Location = item.Location,
                        Area = item.Area,
                        Owner = item.Owner,
                        ImageName = item.ImageName
                    });
                }

                return (false, null, farmsVM);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, null);
            }
        }
    }
}
