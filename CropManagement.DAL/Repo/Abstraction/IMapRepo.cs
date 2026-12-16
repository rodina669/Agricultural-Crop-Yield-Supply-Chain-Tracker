using CropManagement.DAL.Entities;

namespace CropManagement.DAL.Repo.Abstraction
{
    public interface IMapRepo
    {
        Task<List<Farm>> GetFarmsWithCoordinatesAsync();
        Task<List<Distributor>> GetDistributorsWithCoordinatesAsync();
        Task<List<Distribution>> GetDistributionsForLinesAsync();
    }
}