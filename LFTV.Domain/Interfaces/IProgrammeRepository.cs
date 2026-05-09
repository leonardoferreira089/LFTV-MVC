using LFTV.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LFTV.Domain.Interfaces
{
    public interface IProgrammeRepository
    {
        Task<IEnumerable<Programme>> GetAllAsync();
        Task<Programme> GetByIdAsync(int id);
        Task AddAsync(Programme programme);
        Task UpdateAsync(Programme programme);
        Task DeleteAsync(int id);
    }
}
