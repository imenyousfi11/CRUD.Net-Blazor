using System.Net.Http.Json;
using MonAppFrontend.DTO;

namespace MonAppFrontend.Services
{
    public interface ISocieteApiService
    {
        Task<List<SocieteDTO>> GetAllAsync();
        Task<SocieteDTO?> GetByIdAsync(int id);
        Task<SocieteDTO?> CreateAsync(CreateSocieteDTO dto);
        Task<SocieteDTO?> UpdateAsync(UpdateSocieteDTO dto);
        Task<bool> DeleteAsync(int id);
    }

    public class SocieteApiService : ISocieteApiService
    {
        private readonly HttpClient _httpClient;

        public SocieteApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<SocieteDTO>> GetAllAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<SocieteDTO>>>("/api/Societe");
                return response?.Success == true ? response.Data ?? new List<SocieteDTO>() : new List<SocieteDTO>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur GetAllAsync: {ex.Message}");
                return new List<SocieteDTO>();
            }
        }

        public async Task<SocieteDTO?> GetByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<ApiResponse<SocieteDTO>>($"/api/Societe/{id}");
                return response?.Success == true ? response.Data : null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur GetByIdAsync: {ex.Message}");
                return null;
            }
        }

        public async Task<SocieteDTO?> CreateAsync(CreateSocieteDTO dto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/Societe", dto);
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<SocieteDTO>>();
                return result?.Success == true ? result.Data : null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur CreateAsync: {ex.Message}");
                return null;
            }
        }

        public async Task<SocieteDTO?> UpdateAsync(UpdateSocieteDTO dto)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"/api/Societe/{dto.Id}", dto);
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<SocieteDTO>>();
                return result?.Success == true ? result.Data : null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur UpdateAsync: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/Societe/{id}");
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
                return result?.Success == true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur DeleteAsync: {ex.Message}");
                return false;
            }
        }
    }
}