using AutoMapper;
using CaisstyManager.Backend.DTO;
using CaisstyManager.Backend.Models;
using CaisstyManager.Backend.Repositories;
using CaisstyManager.Backend.Responses;

namespace CaisstyManager.Backend.Services
{
    public class EtablissementService : IEtablissementService
    {
        private readonly IEtablissementRepository _repository;
        private readonly IMapper _mapper;

        public EtablissementService(IEtablissementRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ApiResponse<IEnumerable<EtablissementDTO>>> GetAllAsync()
        {
            try
            {
                var etablissements = await _repository.GetAllAsync();
                var etablissementsDto = _mapper.Map<IEnumerable<EtablissementDTO>>(etablissements);
                return ApiResponse<IEnumerable<EtablissementDTO>>.Ok(etablissementsDto);
            }
            catch (Exception ex)
            {
                return ApiResponse<IEnumerable<EtablissementDTO>>.Error($"Erreur: {ex.Message}");
            }
        }

        public async Task<ApiResponse<IEnumerable<EtablissementDTO>>> GetActiveAsync()
        {
            try
            {
                var etablissements = await _repository.GetActiveAsync();
                var etablissementsDto = _mapper.Map<IEnumerable<EtablissementDTO>>(etablissements);
                return ApiResponse<IEnumerable<EtablissementDTO>>.Ok(etablissementsDto);
            }
            catch (Exception ex)
            {
                return ApiResponse<IEnumerable<EtablissementDTO>>.Error($"Erreur: {ex.Message}");
            }
        }

        public async Task<ApiResponse<EtablissementDTO>> GetByIdAsync(int id)
        {
            try
            {
                var etablissement = await _repository.GetByIdAsync(id);
                if (etablissement == null)
                    return ApiResponse<EtablissementDTO>.Error("Établissement non trouvé");

                var etablissementDto = _mapper.Map<EtablissementDTO>(etablissement);
                return ApiResponse<EtablissementDTO>.Ok(etablissementDto);
            }
            catch (Exception ex)
            {
                return ApiResponse<EtablissementDTO>.Error($"Erreur: {ex.Message}");
            }
        }

        public async Task<ApiResponse<EtablissementDTO>> CreateAsync(CreateEtablissementDTO createDto)
        {
            try
            {
                // Vérifier si l'email existe déjà
                var emailExists = await _repository.ExistsAsync(e => e.Email == createDto.Email);
                if (emailExists)
                    return ApiResponse<EtablissementDTO>.Error("Un établissement avec cet email existe déjà");

                var etablissement = _mapper.Map<Etablissement>(createDto);
                var created = await _repository.CreateAsync(etablissement);
                var createdDto = _mapper.Map<EtablissementDTO>(created);
                
                return ApiResponse<EtablissementDTO>.Ok(createdDto, "Établissement créé avec succès");
            }
            catch (Exception ex)
            {
                return ApiResponse<EtablissementDTO>.Error($"Erreur lors de la création: {ex.Message}");
            }
        }

        public async Task<ApiResponse<EtablissementDTO>> UpdateAsync(UpdateEtablissementDTO updateDto)
        {
            try
            {
                var existing = await _repository.GetByIdAsync(updateDto.Id);
                if (existing == null)
                    return ApiResponse<EtablissementDTO>.Error("Établissement non trouvé");

                // Vérifier si l'email est utilisé par un autre établissement
                var emailExists = await _repository.ExistsAsync(e => e.Email == updateDto.Email && e.Id != updateDto.Id);
                if (emailExists)
                    return ApiResponse<EtablissementDTO>.Error("Un autre établissement avec cet email existe déjà");

                _mapper.Map(updateDto, existing);
                var updated = await _repository.UpdateAsync(existing);
                var updatedDto = _mapper.Map<EtablissementDTO>(updated);
                
                return ApiResponse<EtablissementDTO>.Ok(updatedDto, "Établissement mis à jour avec succès");
            }
            catch (Exception ex)
            {
                return ApiResponse<EtablissementDTO>.Error($"Erreur lors de la mise à jour: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> DeleteAsync(int id)
        {
            try
            {
                var result = await _repository.DeleteAsync(id);
                if (!result)
                    return ApiResponse<bool>.Error("Établissement non trouvé");

                return ApiResponse<bool>.Ok(true, "Établissement supprimé avec succès");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.Error($"Erreur lors de la suppression: {ex.Message}");
            }
        }
    }
}