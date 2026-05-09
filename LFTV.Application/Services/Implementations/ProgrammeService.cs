using LFTV.Application.DTOs;
using LFTV.Domain.Entities;
using LFTV.Domain.Interfaces;
using LFTV.Domain.UnitOfWork;


namespace LFTV.Application.Services.Implementations
{
    public class ProgrammeService : IProgrammeService
    {
        private readonly IProgrammeRepository _programmeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ProgrammeService(IProgrammeRepository programmeRepository, IUnitOfWork unitOfWork)
        {
            _programmeRepository = programmeRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task AddAsync(ProgrammeDto programmeDto)
        {
            var programme = new Programme
            {
                Nom = programmeDto.Nom,
                Jour = programmeDto.Jour,
                HeureDebut = programmeDto.HeureDebut,
                HeureFin = programmeDto.HeureFin,
                EmissionId = programmeDto.EmissionId,
                ImageUrl = programmeDto.ImageUrl
            };

            await _programmeRepository.AddAsync(programme);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _programmeRepository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<ProgrammeDto>> GetAllAsync()
        {
            var programmes = await _programmeRepository.GetAllAsync();
            return programmes.Select(p => new ProgrammeDto
            {
                Id = p.Id,
                Nom = p.Nom,
                Jour = p.Jour,
                HeureDebut = p.HeureDebut,
                HeureFin = p.HeureFin,
                EmissionId = p.EmissionId,
                ImageUrl = p.ImageUrl
            });
        }

        public async Task<ProgrammeDto> GetByIdAsync(int id)
        {
            var programme = await _programmeRepository.GetByIdAsync(id);
            if (programme == null) return null;

            return new ProgrammeDto
            {
                Id = programme.Id,
                Nom = programme.Nom,
                Jour = programme.Jour,
                HeureDebut = programme.HeureDebut,
                HeureFin = programme.HeureFin,
                EmissionId = programme.EmissionId,
                ImageUrl = programme.ImageUrl
            };
        }

        public async Task UpdateAsync(ProgrammeDto programmeDto)
        {
            var programme = await _programmeRepository.GetByIdAsync(programmeDto.Id);
            if (programme == null) return;

            programme.Nom = programmeDto.Nom;
            programme.Jour = programmeDto.Jour;
            programme.HeureDebut = programmeDto.HeureDebut;
            programme.HeureFin = programmeDto.HeureFin;
            programme.EmissionId = programmeDto.EmissionId;
            programme.ImageUrl = programme.ImageUrl;

            await _programmeRepository.UpdateAsync(programme);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}