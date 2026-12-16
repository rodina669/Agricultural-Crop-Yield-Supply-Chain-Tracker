using CropManagement.DAL.Database;
using CropManagement.DAL.Entities;
using CropManagement.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace CropManagement.DAL.Repo.Impelementation
{
    public class MapRepo : IMapRepo
    {
        private readonly CropManagementDbContext _context;

        public MapRepo(CropManagementDbContext context)
        {
            _context = context;
        }

        public async Task<List<Farm>> GetFarmsWithCoordinatesAsync()
            => await _context.Farms
                .Include(f => f.Crops)
                .AsNoTracking()
                .Where(f => f.Latitude != null && f.Longitude != null)
                .ToListAsync();

        public async Task<List<Distributor>> GetDistributorsWithCoordinatesAsync()
            => await _context.Distributors
                .AsNoTracking()
                .Where(d => d.Latitude != null && d.Longitude != null)
                .ToListAsync();
        public async Task<List<Distribution>> GetDistributionsForLinesAsync()
    => await _context.Distributions
        .Include(d => d.Distributor)
        .Include(d => d.HarvestRecord).ThenInclude(h => h.Crop).ThenInclude(c => c.Farm)
        .AsNoTracking()
        .Where(d => d.Distributor.Latitude != null && d.Distributor.Longitude != null
                 && d.HarvestRecord.Crop.Farm.Latitude != null
                 && d.HarvestRecord.Crop.Farm.Longitude != null)
        .ToListAsync();
    }
}
