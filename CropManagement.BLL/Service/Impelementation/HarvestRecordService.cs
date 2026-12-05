
using CropManagement.BLL.ModelVM.HarvestRecordVM;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Entities;
using CropManagement.DAL.Repo.Abstraction;
using CropManagement.DAL.Repo.Impelementation;

namespace CropManagement.BLL.Service.Impelementation
{
    public class HarvestRecordService : IHarvestRecordService
    {
        private readonly IHarvestRecordRepo repo;
        public HarvestRecordService(IHarvestRecordRepo repo) { this.repo = repo; }

        public (bool?, string?) Create(CreateHarvestRecordVM recordVM)
        {
            try
            {
                if (recordVM == null)
                    return (true, "Please enter harvest record data.");
                if (!RecordImageCatalog.IsAllowed("Harvest", recordVM.ImageName))
                    return (true, "Choose a harvest image from the available options.");

                HarvestRecord record = new HarvestRecord
                {
                    HarvestDate = recordVM.HarvestDate,
                    Quantity = recordVM.Quantity,
                    Unit = recordVM.Unit,
                    CropId = recordVM.CropId,
                    ImageName = recordVM.ImageName
                };

                var result = repo.Create(record);
                return result;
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
                if (id <= 0)
                    return (true, "Invalid harvest record ID.");

                var result = repo.Delete(id);
                return result;
            }
            catch (Exception ex)
            {
                return (true, ex.Message);
            }
        }

        public (bool?, string?, DetailsHarvestRecordVM?) Details(int id)
        {
            try
            {
                if (id <= 0)
                    return (true, "Invalid harvest record ID.", null);

                var result = repo.Details(id);
                if (result.Item1 == true || result.Item3 == null)
                    return (true, result.Item2, null);

                var recordVM = new DetailsHarvestRecordVM
                {
                    ID = result.Item3.ID,
                    HarvestDate = result.Item3.HarvestDate,
                    Quantity = result.Item3.Quantity,
                    Unit = result.Item3.Unit,
                    CropId = result.Item3.CropId,
                    CropType = result.Item3.Crop.CropType,
                    FarmName = result.Item3.Crop.Farm?.Name,
                    ImageName = result.Item3.ImageName
                };

                return (false, null, recordVM);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, null);
            }
        }

        public (bool?, string?) Edit(EditHarvestRecordVM editRecord, int id)
        {
            try
            {
                if (editRecord == null || id <= 0)
                    return (true, "Invalid harvest record data.");
                if (!RecordImageCatalog.IsAllowed("Harvest", editRecord.ImageName))
                    return (true, "Choose a harvest image from the available options.");

                HarvestRecord updatedRecord = new HarvestRecord
                {
                    ID = id,
                    HarvestDate = editRecord.HarvestDate,
                    Quantity = editRecord.Quantity,
                    Unit = editRecord.Unit,
                    CropId = editRecord.CropId,
                    ImageName = editRecord.ImageName
                };

                var result = repo.Edit(updatedRecord, id);
                return result;
            }
            catch (Exception ex)
            {
                return (true, ex.Message);
            }
        }

        public (bool?, string?, List<GetAllHarvestRecordVM>?) GetAll()
        {
            try
            {
                var result = repo.GetAll();
                if (result.Item1 == true || result.Item3 == null)
                    return (true, result.Item2, null);

                var recordsVM = new List<GetAllHarvestRecordVM>();
                foreach (var item in result.Item3)
                {
                    recordsVM.Add(new GetAllHarvestRecordVM
                    {
                        ID = item.ID,
                        HarvestDate = item.HarvestDate,
                        Quantity = item.Quantity,
                        Unit = item.Unit,
                        CropId = item.CropId,
                        CropType = item.Crop.CropType,
                        FarmName = item.Crop.Farm?.Name,
                        ImageName = item.ImageName
                    });
                }

                return (false, null, recordsVM);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, null);
            }
        }

        public (bool?, string?, List<GetAllHarvestRecordVM>?) GetByCropId(int cropId)
        {
            try
            {
                if (cropId <= 0)
                    return (true, "Invalid Crop ID.", null);

                var result = repo.GetByCropId(cropId);
                if (result.Item1 == true || result.Item3 == null)
                    return (true, result.Item2, null);

                var recordsVM = new List<GetAllHarvestRecordVM>();
                foreach (var item in result.Item3)
                {
                    recordsVM.Add(new GetAllHarvestRecordVM
                    {
                        ID = item.ID,
                        HarvestDate = item.HarvestDate,
                        Quantity = item.Quantity,
                        Unit = item.Unit,
                        CropId = item.CropId,
                        CropType = item.Crop.CropType,
                        FarmName = item.Crop.Farm?.Name,
                        ImageName = item.ImageName
                    });
                }

                return (false, null, recordsVM);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, null);
            }
        }
    }
}