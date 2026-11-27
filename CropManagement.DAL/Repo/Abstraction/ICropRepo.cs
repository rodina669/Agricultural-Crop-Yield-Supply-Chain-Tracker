
namespace CropManagement.DAL.Repo.Abstraction
{
    public interface ICropRepo
    {
        public (bool?, string?, List<Crop>?) GetAll();
        public (bool?, string?) Creat(Crop crop);
        public (bool?, string?) Edit(Crop newcrop, int Id);
        public (bool?, string?, Crop?) Details(int Id);
        public (bool?, string?) Delet(int Id);
    }
}
