using CropManagement.DAL.Database;
using CropManagement.DAL.Entities;
using CropManagement.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace CropManagement.DAL.Repo.Impelementation
{
    public class DistributionRepo : IDistributionRepo
    {
        private readonly CropManagementDbContext _context;

        public DistributionRepo(CropManagementDbContext context)
        {
            _context = context;
        }

        private IQueryable<Distribution> QueryWithDetails()
        {
            return _context.Distributions
                .Include(d => d.Distributor)
                .Include(d => d.HarvestRecord).ThenInclude(h => h.Crop).ThenInclude(c => c.Farm)
                .Include(d => d.HarvestRecord).ThenInclude(h => h.Distributions)
                .AsNoTrackingWithIdentityResolution();
        }

        public async Task<List<Distribution>> GetAllWithDetailsAsync()
        {
            return await QueryWithDetails().OrderByDescending(d => d.Date).ToListAsync();
        }

        public async Task<Distribution?> GetWithDetailsAsync(int id)
        {
            return await QueryWithDetails().FirstOrDefaultAsync(x => x.ID == id);
        }

        public async Task<Distribution?> GetByIdAsync(int id)
        {
            return await _context.Distributions.FindAsync(id);
        }

        public async Task<List<HarvestRecord>> GetHarvestsWithDistributionsAsync()
        {
            return await _context.HarvestRecords
                .Include(h => h.Crop)
                .Include(h => h.Distributions)
                .AsNoTracking()
                .OrderByDescending(h => h.HarvestDate)
                .ToListAsync();
        }

        public async Task<List<Distributor>> GetDistributorsAsync()
        {
            return await _context.Distributors.AsNoTracking().OrderBy(d => d.Name).ToListAsync();
        }

        public async Task<HarvestRecord?> GetHarvestAsync(int harvestId)
        {
            return await _context.HarvestRecords.AsNoTracking().FirstOrDefaultAsync(h => h.ID == harvestId);
        }

        public async Task<bool> DistributorExistsAsync(int distributorId)
        {
            return await _context.Distributors.AnyAsync(d => d.ID == distributorId);
        }

        public async Task<decimal> SumDistributedAsync(int harvestId, int? excludeDistributionId)
        {
            return await _context.Distributions
                .Where(d => d.HarvestRecordId == harvestId
                         && (excludeDistributionId == null || d.ID != excludeDistributionId))
                .SumAsync(d => (decimal?)d.Quantity) ?? 0;
        }

        public async Task AddAsync(Distribution distribution)
        {
            _context.Distributions.Add(distribution);
            await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(Distribution distribution)
        {
            _context.Distributions.Remove(distribution);
            await _context.SaveChangesAsync();
        }
    }
}
