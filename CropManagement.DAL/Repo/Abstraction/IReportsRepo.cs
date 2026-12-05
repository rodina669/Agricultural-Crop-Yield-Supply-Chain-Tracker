using CropManagement.DAL.Enums;

namespace CropManagement.DAL.Repo.Abstraction
{
    public interface IReportsRepo
    {
        DateTime? GetLatestActivity();
        decimal GetArea(int? farmId);
        List<(int Id, string Name)> GetFarmOptions();
        List<(DateTime Date, decimal Quantity, string Unit, CropType CropType)> GetHarvestRows(DateTime from, DateTime to, int? farmId, CropType? cropType);
        List<(DateTime Date, decimal Quantity, DistributorType Type)> GetDistributionRows(DateTime from, DateTime to, int? farmId, CropType? cropType);
        List<(string Farm, decimal Area, int Crops, decimal Quantity)> GetFarmPerformance(DateTime from, DateTime to, CropType? cropType);
    }
}
