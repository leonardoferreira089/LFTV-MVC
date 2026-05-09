using LFTV.Domain.Entities;
using LFTV.Domain.Interfaces;
using LFTV.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace LFTV.Infrastructure.Repositories
{
    public class EmissionRepository : IEmissionRepository
    {
        private readonly LFTVDbContext _context;

        public EmissionRepository(LFTVDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Emission emission)
        {
            await _context.Emissions.AddAsync(emission);
        }

        public async Task DeleteAsync(int id)
        {
            var emission = await _context.Emissions.FindAsync(id);
            if (emission != null)
            {
                _context.Emissions.Remove(emission);
            }
        }

        public async Task<IEnumerable<Emission>> GetAllAsync()
        {
            return await _context.Emissions.ToListAsync();
        }

        public async Task<Emission> GetByIdAsync(int id)
        {
            return await _context.Emissions.FindAsync(id);
        }

        public async Task UpdateAsync(Emission emission)
        {
            _context.Emissions.Update(emission);
        }
    }
}