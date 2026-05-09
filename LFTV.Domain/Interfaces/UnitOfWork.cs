using LFTV.Domain.Interfaces;


namespace LFTV.Domain.UnitOfWork
{
    public interface IUnitOfWork
    {
        IProgrammeRepository Programmes { get; }
        IEmissionRepository Emissions { get; }
        Task<int> SaveChangesAsync();
    }
}