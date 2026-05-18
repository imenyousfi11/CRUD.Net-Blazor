using AutoMapper;
using CaisstyManager.Backend.DTO;
using CaisstyManager.Backend.Models;
using CaisstyManager.Backend.Repositories;
using CaisstyManager.Backend.Responses;

namespace CaisstyManager.Backend.Services
{
    public class SocieteService : ISocieteService
    {
        private readonly ISocieteRepository _repository;
        private readonly IMapper _mapper;

        public SocieteService(ISocieteRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ApiResponse<IEnumerable<SocieteDTO>>> GetAllAsync()
        {
            try
            {
                var societes = await _repository.GetAllAsync();
                var societesDto = _mapper.Map<IEnumerable<SocieteDTO>>(societes);
                return ApiResponse<IEnumerable<SocieteDTO>>.Ok(societesDto);
            }
            catch (Exception ex)
            {
                return ApiResponse<IEnumerable<SocieteDTO>>.Error($"Erreur: {ex.Message}");
            }
        }

        public async Task<ApiResponse<IEnumerable<SocieteDTO>>> GetActiveAsync()
        {
            try
            {
                var societes = await _repository.GetActiveAsync();
                var societesDto = _mapper.Map<IEnumerable<SocieteDTO>>(societes);
                return ApiResponse<IEnumerable<SocieteDTO>>.Ok(societesDto);
            }
            catch (Exception ex)
            {
                return ApiResponse<IEnumerable<SocieteDTO>>.Error($"Erreur: {ex.Message}");
            }
        }

        public async Task<ApiResponse<SocieteDTO>> GetByIdAsync(int id)
        {
            try
            {
                var societe = await _repository.GetByIdAsync(id);
                if (societe == null)
                    return ApiResponse<SocieteDTO>.Error("Société non trouvée");

                var societeDto = _mapper.Map<SocieteDTO>(societe);
                return ApiResponse<SocieteDTO>.Ok(societeDto);
            }
            catch (Exception ex)
            {
                return ApiResponse<SocieteDTO>.Error($"Erreur: {ex.Message}");
            }
        }

        public async Task<ApiResponse<SocieteDTO>> CreateAsync(CreateSocieteDTO createDto)
        {
            try
            {
                var emailExists = await _repository.ExistsAsync(s => s.Email == createDto.Email);
                if (emailExists)
                    return ApiResponse<SocieteDTO>.Error("Une société avec cet email existe déjà");

                var societe = _mapper.Map<Societe>(createDto);
                var created = await _repository.CreateAsync(societe);
                var createdDto = _mapper.Map<SocieteDTO>(created);

                return ApiResponse<SocieteDTO>.Ok(createdDto, "Société créée avec succès");
            }
            catch (Exception ex)
            {
                return ApiResponse<SocieteDTO>.Error($"Erreur: {ex.Message}");
            }
        }

        public async Task<ApiResponse<SocieteDTO>> UpdateAsync(UpdateSocieteDTO updateDto)
        {
            try
            {
                var existing = await _repository.GetByIdAsync(updateDto.Id);
                if (existing == null)
                    return ApiResponse<SocieteDTO>.Error("Société non trouvée");

                var emailExists = await _repository.ExistsAsync(s => s.Email == updateDto.Email && s.Id != updateDto.Id);
                if (emailExists)
                    return ApiResponse<SocieteDTO>.Error("Une autre société avec cet email existe déjà");

                _mapper.Map(updateDto, existing);
                var updated = await _repository.UpdateAsync(existing);
                var updatedDto = _mapper.Map<SocieteDTO>(updated);

                return ApiResponse<SocieteDTO>.Ok(updatedDto, "Société mise à jour avec succès");
            }
            catch (Exception ex)
            {
                return ApiResponse<SocieteDTO>.Error($"Erreur: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            try
            {
                var result = await _repository.DeleteAsync(id);
                if (!result)
                    return ApiResponse<bool>.Error("Société non trouvée");

                return ApiResponse<bool>.Ok(true, "Société supprimée avec succès");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.Error($"Erreur: {ex.Message}");
            }
        }
    }
}