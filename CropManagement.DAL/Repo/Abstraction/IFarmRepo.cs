
namespace CropManagement.DAL.Repo.Abstraction
{
    public interface IFarmRepo
    {
        public (bool?, string?,List<Farm>?) GetAll ();
        public (bool?, string?) Creat(Farm farm);
        public (bool?, string? ) Edit (Farm newfarm , int Id);
        public (bool?, string?, Farm?) Details(int Id);
        public (bool?, string?) Delet(int Id);

    }
}
