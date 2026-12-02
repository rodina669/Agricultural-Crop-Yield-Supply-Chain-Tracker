
using CropManagement.BLL.ModelVM.Crops;
namespace CropManagement.BLL.Service.Abstraction
{
    public interface ICropService
    {
        public (bool?, string?, List<GetAllCropVM>?) GetAll();
        public (bool?, string?) Creat(CreatCropVM cropVM);
        public (bool?, string?) Edit(EditCropVM editCrop, int Id);
        public (bool?, string?, DatailsCropVM?) Details(int Id);
        public (bool?, string?) Delet(DeleteCropVM deleteCrop, int Id);
    }
}
