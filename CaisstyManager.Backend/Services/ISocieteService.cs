using CaisstyManager.Backend.DTO;
using CaisstyManager.Backend.Responses;

namespace CaisstyManager.Backend.Services
{
    public interface ISocieteService
    {
        Task<ApiResponse<IEnumerable<SocieteDTO>>> GetAllAsync();
        Task<ApiResponse<IEnumerable<SocieteDTO>>> GetActiveAsync();
        Task<ApiResponse<SocieteDTO>> GetByIdAsync(int id);
        Task<ApiResponse<SocieteDTO>> CreateAsync(CreateSocieteDTO createDto);
        Task<ApiResponse<SocieteDTO>> UpdateAsync(UpdateSocieteDTO updateDto);
        Task<ApiResponse<bool>> DeleteAsync(int id);
    }
}