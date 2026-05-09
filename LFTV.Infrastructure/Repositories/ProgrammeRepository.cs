using LFTV.Domain.Entities;
using LFTV.Domain.Interfaces;
using LFTV.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LFTV.Infrastructure.Repositories
{
    public class ProgrammeRepository : IProgrammeRepository
    {
        private readonly LFTVDbContext _context;

        public ProgrammeRepository(LFTVDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Programme programme)
        {
            await _context.Programmes.AddAsync(programme);
        }

        public async Task DeleteAsync(int id)
        {
            var programme = await _context.Programmes.FindAsync(id);
            if (programme != null)
            {
                _context.Programmes.Remove(programme);
            }
        }

        public async Task<IEnumerable<Programme>> GetAllAsync()
        {
            return await _context.Programmes.ToListAsync();
        }

        public async Task<Programme> GetByIdAsync(int id)
        {
            return await _context.Programmes.FindAsync(id);
        }

        public async Task UpdateAsync(Programme programme)
        {
            _context.Programmes.Update(programme);
        }
    }
}