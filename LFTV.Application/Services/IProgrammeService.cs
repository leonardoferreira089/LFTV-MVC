using LFTV.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LFTV.Application.Services
{
    public interface IProgrammeService
    {
        Task<IEnumerable<ProgrammeDto>> GetAllAsync();
        Task<ProgrammeDto> GetByIdAsync(int id);
        Task AddAsync(ProgrammeDto programmeDto);
        Task UpdateAsync(ProgrammeDto programmeDto);
        Task DeleteAsync(int id);
    }
}
