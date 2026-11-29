using CropManagement.DAL.Entities;

namespace CropManagement.DAL.Repo.Abstraction
{
    public interface IHomeRepo
    {
        int FarmCount();
        int CropCount();
        int CareOperationCount();
        int HarvestCount();
        decimal HarvestTotal();
        decimal TotalArea();
        List<Farm> RecentFarms(int take);
        List<HarvestRecord> RecentHarvests(int take);
    }
}
