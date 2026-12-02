
using CropManagement.BLL.ModelVM.CareOperationVM;

namespace CropManagement.BLL.Service.Abstraction
{
    public interface ICareOperationService
    {
        (bool?, string?) Create(CreateCareOperationVM operationVM);
        (bool?, string?) Edit(EditCareOperationVM editOperation, int id);
        (bool?, string?) Delete(int id);
        (bool?, string?, DetailsCareOperationVM?) Details(int id);
        (bool?, string?, List<GetAllCareOperationVM>?) GetAll();
        (bool?, string?, List<GetAllCareOperationVM>?) GetByCropId(int cropId);
    }
}