using LFTV.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LFTV.Application.Services
{
    public interface IEmissionService
    {
        Task<IEnumerable<EmissionDto>> GetAllAsync();
        Task<EmissionDto> GetByIdAsync(int id);
        Task AddAsync(EmissionDto emissionDto);
        Task UpdateAsync(EmissionDto emissionDto);
        Task DeleteAsync(int id);
    }
}
