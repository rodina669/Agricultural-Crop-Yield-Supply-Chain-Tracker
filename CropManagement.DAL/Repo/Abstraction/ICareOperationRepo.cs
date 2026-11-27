namespace CropManagement.DAL.Repo.Abstraction
{
    public interface ICareOperationRepo
    {
        (bool?, string?) Create(CareOperation operation);
        (bool?, string?) Edit(CareOperation newOperation, int id);
        (bool?, string?) Delete(int id);
        (bool?, string?, CareOperation?) Details(int id);
        (bool?, string?, List<CareOperation>?) GetAll();
        (bool?, string?, List<CareOperation>?) GetByCropId(int cropId);
    }
}