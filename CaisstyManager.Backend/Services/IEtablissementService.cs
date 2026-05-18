using CaisstyManager.Backend.DTO;
using CaisstyManager.Backend.Responses;

namespace CaisstyManager.Backend.Services
{
    public interface IEtablissementService
    {
        Task<ApiResponse<IEnumerable<EtablissementDTO>>> GetAllAsync();
        Task<ApiResponse<IEnumerable<EtablissementDTO>>> GetActiveAsync();
        Task<ApiResponse<EtablissementDTO>> GetByIdAsync(int id);
        Task<ApiResponse<EtablissementDTO>> CreateAsync(CreateEtablissementDTO createDto);
        Task<ApiResponse<EtablissementDTO>> UpdateAsync(UpdateEtablissementDTO updateDto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
    }
}