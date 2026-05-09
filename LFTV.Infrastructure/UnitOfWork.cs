using LFTV.Domain.Interfaces;
using LFTV.Domain.UnitOfWork;
using LFTV.Infrastructure.Data;
using LFTV.Infrastructure.Repositories;

namespace LFTV.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly LFTVDbContext _context;

        public UnitOfWork(LFTVDbContext context)
        {
            _context = context;
            Programmes = new ProgrammeRepository(context);
            Emissions = new EmissionRepository(context);
        }

        public IProgrammeRepository Programmes { get; }
        public IEmissionRepository Emissions { get; }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}