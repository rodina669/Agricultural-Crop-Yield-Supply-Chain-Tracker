using CropManagement.DAL.Database;
using CropManagement.DAL.Entities;
using CropManagement.DAL.Repo.Abstraction;
using Microsoft.EntityFrameworkCore;

namespace CropManagement.DAL.Repo.Impelementation
{
    public class DistributorRepo : IDistributorRepo
    {
        private readonly CropManagementDbContext _context;

        public DistributorRepo(CropManagementDbContext context)
        {
            _context = context;
        }

        public async Task<List<Distributor>> GetAllAsync()
        {
            return await _context.Distributors.AsNoTracking().ToListAsync();
        }

        public async Task<Distributor?> GetByIdAsync(int id, bool includeDistributions = false)
        {
            IQueryable<Distributor> query = _context.Distributors;
            if (includeDistributions)
                query = query.Include(d => d.Distributions);
            return await query.FirstOrDefaultAsync(d => d.ID == id);
        }

        public async Task<Distributor?> GetDetailsAsync(int id)
        {
            return await _context.Distributors
                .Include(x => x.Distributions!)
                    .ThenInclude(y => y.HarvestRecord)
                        .ThenInclude(h => h.Crop)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.ID == id);
        }

        public async Task AddAsync(Distributor distributor)
        {
            _context.Distributors.Add(distributor);
            await _context.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(Distributor distributor)
        {
            _context.Distributors.Remove(distributor);
            await _context.SaveChangesAsync();
        }
    }
}
