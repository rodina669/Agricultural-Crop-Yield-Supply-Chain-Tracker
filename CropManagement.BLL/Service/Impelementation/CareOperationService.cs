using CropManagement.BLL.ModelVM.CareOperationVM;
using CropManagement.BLL.Service.Abstraction;
using CropManagement.DAL.Entities;
using CropManagement.DAL.Repo.Abstraction;
using CropManagement.DAL.Repo.Impelementation;

namespace CropManagement.BLL.Service.Impelementation
{
    public class CareOperationService : ICareOperationService
    {
        private readonly ICareOperationRepo repo;
        public CareOperationService(ICareOperationRepo repo) { this.repo = repo; }

        public (bool?, string?) Create(CreateCareOperationVM operationVM)
        {
            try
            {
                if (operationVM == null)
                    return (true, "Please enter care operation data.");

                CareOperation operation = new CareOperation
                {
                    Type = operationVM.Type,
                    Date = operationVM.Date,
                    Notes = operationVM.Notes,
                    CropId = operationVM.CropId
                };

                var result = repo.Create(operation);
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
                    return (true, "Invalid care operation ID.");

                var result = repo.Delete(id);
                return result;
            }
            catch (Exception ex)
            {
                return (true, ex.Message);
            }
        }

        public (bool?, string?, DetailsCareOperationVM?) Details(int id)
        {
            try
            {
                if (id <= 0)
                    return (true, "Invalid care operation ID.", null);

                var result = repo.Details(id);
                if (result.Item1 == true || result.Item3 == null)
                    return (true, result.Item2, null);

                var operationVM = new DetailsCareOperationVM
                {
                    ID = result.Item3.ID,
                    Type = result.Item3.Type,
                    Date = result.Item3.Date,
                    Notes = result.Item3.Notes,
                    CropId = result.Item3.CropId,
                    CropType = result.Item3.Crop.CropType,
                    FarmName = result.Item3.Crop.Farm?.Name,
                    CropImageName = result.Item3.Crop.ImageName,
                    FarmImageName = result.Item3.Crop.Farm?.ImageName ?? result.Item3.Crop.ImageName
                };

                return (false, null, operationVM);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, null);
            }
        }

        public (bool?, string?) Edit(EditCareOperationVM editOperation, int id)
        {
            try
            {
                if (editOperation == null || id <= 0)
                    return (true, "Invalid care operation data.");

                CareOperation updatedOperation = new CareOperation
                {
                    ID = id,
                    Type = editOperation.Type,
                    Date = editOperation.Date,
                    Notes = editOperation.Notes,
                    CropId = editOperation.CropId
                };

                var result = repo.Edit(updatedOperation, id);
                return result;
            }
            catch (Exception ex)
            {
                return (true, ex.Message);
            }
        }

        public (bool?, string?, List<GetAllCareOperationVM>?) GetAll()
        {
            try
            {
                var result = repo.GetAll();
                if (result.Item1 == true || result.Item3 == null)
                    return (true, result.Item2, null);

                var operationsVM = new List<GetAllCareOperationVM>();
                foreach (var item in result.Item3)
                {
                    operationsVM.Add(new GetAllCareOperationVM
                    {
                        ID = item.ID,
                        Type = item.Type,
                        Date = item.Date,
                        Notes = item.Notes,
                        CropId = item.CropId,
                        CropType = item.Crop.CropType,
                        FarmName = item.Crop.Farm?.Name
                    });
                }

                return (false, null, operationsVM);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, null);
            }
        }

        public (bool?, string?, List<GetAllCareOperationVM>?) GetByCropId(int cropId)
        {
            try
            {
                if (cropId <= 0)
                    return (true, "Invalid Crop ID.", null);

                var result = repo.GetByCropId(cropId);
                if (result.Item1 == true || result.Item3 == null)
                    return (true, result.Item2, null);

                var operationsVM = new List<GetAllCareOperationVM>();
                foreach (var item in result.Item3)
                {
                    operationsVM.Add(new GetAllCareOperationVM
                    {
                        ID = item.ID,
                        Type = item.Type,
                        Date = item.Date,
                        Notes = item.Notes,
                        CropId = item.CropId,
                        CropType = item.Crop.CropType,
                        FarmName = item.Crop.Farm?.Name
                    });
                }

                return (false, null, operationsVM);
            }
            catch (Exception ex)
            {
                return (true, ex.Message, null);
            }
        }
    }
}
