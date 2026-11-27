
using CropManagement.BLL.ModelVM.HarvestRecordVM;

namespace CropManagement.BLL.Service.Abstraction
{
    public interface IHarvestRecordService
    {
        (bool?, string?) Create(CreateHarvestRecordVM recordVM);
        (bool?, string?) Edit(EditHarvestRecordVM editRecord, int id);
        (bool?, string?) Delete(int id);
        (bool?, string?, DetailsHarvestRecordVM?) Details(int id);
        (bool?, string?, List<GetAllHarvestRecordVM>?) GetAll();
        (bool?, string?, List<GetAllHarvestRecordVM>?) GetByCropId(int cropId);
    }
}