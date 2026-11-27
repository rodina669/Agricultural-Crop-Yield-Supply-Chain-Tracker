namespace CropManagement.DAL.Repo.Abstraction
{
    public interface IHarvestRecordRepo
    {
        (bool?, string?) Create(HarvestRecord record);
        (bool?, string?) Edit(HarvestRecord newRecord, int id);
        (bool?, string?) Delete(int id);
        (bool?, string?, HarvestRecord?) Details(int id);
        (bool?, string?, List<HarvestRecord>?) GetAll();
        (bool?, string?, List<HarvestRecord>?) GetByCropId(int cropId);
    }
}
