using CropManagement.DAL.Database;
using CropManagement.DAL.Entities;
using CropManagement.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace CropManagement.DAL.Repo.Impelementation
{
    public class TraceabilityRepo : ITraceabilityRepo
    {
        private readonly CropManagementDbContext _context;

        public TraceabilityRepo(CropManagementDbContext context)
        {
            _context = context;
        }

        public async Task<List<HarvestRecord>> GetAllHarvestsAsync()
        {
            return await _context.HarvestRecords
                .Include(h => h.Crop).ThenInclude(c => c.Farm)
                .AsNoTracking()
                .OrderByDescending(h => h.HarvestDate)
                .ToListAsync();
        }

        public async Task<HarvestRecord?> GetHarvestTraceAsync(int harvestId)
        {
            return await _context.HarvestRecords
                .Include(h => h.Crop).ThenInclude(c => c.Farm)
                .Include(h => h.Crop).ThenInclude(c => c.CareOperations)
                .Include(h => h.Distributions!).ThenInclude(d => d.Distributor)
                .AsSplitQuery()
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.ID == harvestId);
        }
    }
}
