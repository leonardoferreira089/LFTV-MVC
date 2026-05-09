using LFTV.Application.DTOs;
using LFTV.Domain.Entities;
using LFTV.Domain.Interfaces;
using LFTV.Domain.UnitOfWork;


namespace LFTV.Application.Services.Implementations
{
    public class EmissionService : IEmissionService
    {
        private readonly IEmissionRepository _emissionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public EmissionService(IEmissionRepository emissionRepository, IUnitOfWork unitOfWork)
        {
            _emissionRepository = emissionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task AddAsync(EmissionDto emissionDto)
        {
            var emission = new Emission
            {
                Nom = emissionDto.Nom,
                Type = emissionDto.Type,
                LienEpisode = emissionDto.LienEpisode,
                ImageUrl = emissionDto.ImageUrl
            };

            await _emissionRepository.AddAsync(emission);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            await _emissionRepository.DeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<IEnumerable<EmissionDto>> GetAllAsync()
        {
            var emissions = await _emissionRepository.GetAllAsync();
            return emissions.Select(e => new EmissionDto
            {
                Id = e.Id,
                Nom = e.Nom,
                Type = e.Type,
                LienEpisode = e.LienEpisode,
                ImageUrl = e.ImageUrl
            });
        }

        public async Task<EmissionDto> GetByIdAsync(int id)
        {
            var emission = await _emissionRepository.GetByIdAsync(id);
            if (emission == null) return null;

            return new EmissionDto
            {
                Id = emission.Id,
                Nom = emission.Nom,
                Type = emission.Type,
                LienEpisode = emission.LienEpisode,
                ImageUrl = emission.ImageUrl
            };
        }

        public async Task UpdateAsync(EmissionDto emissionDto)
        {
            var emission = await _emissionRepository.GetByIdAsync(emissionDto.Id);
            if (emission == null) return;

            emission.Nom = emissionDto.Nom;
            emission.Type = emissionDto.Type;
            emission.LienEpisode = emissionDto.LienEpisode;
            emission.ImageUrl = emissionDto.ImageUrl;

            await _emissionRepository.UpdateAsync(emission);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}