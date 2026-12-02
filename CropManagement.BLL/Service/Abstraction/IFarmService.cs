

namespace CropManagement.BLL.Service.Abstraction
{
    public interface IFarmService
    {
        public (bool?, string?, List<GetAllFarmVM>?) GetAll();
        public (bool?, string?) Creat(CreateFarmVM farmVM);
        public (bool?, string?) Edit(EditFarmVM editFarm , int Id);
        public (bool?, string?, DatailsFarmVM?) Details(int Id);
        public (bool?, string?) Delet(DeleteFarmVM deleteFarm , int Id);
    }
}
