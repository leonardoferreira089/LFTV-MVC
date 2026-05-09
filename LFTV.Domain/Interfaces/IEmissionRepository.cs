using LFTV.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LFTV.Domain.Interfaces
{
    public interface IEmissionRepository
    {
        Task<IEnumerable<Emission>> GetAllAsync();
        Task<Emission> GetByIdAsync(int id);
        Task AddAsync(Emission emission);
        Task UpdateAsync(Emission emission);
        Task DeleteAsync(int id);
    }
}
