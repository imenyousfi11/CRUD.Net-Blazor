using System.Net.Http.Json;
using MonAppFrontend.DTO;

namespace MonAppFrontend.Services
{
    public interface IEtablissementApiService
    {
        Task<List<EtablissementDTO>> GetAllAsync();
        Task<EtablissementDTO?> CreateAsync(CreateEtablissementDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<EtablissementDTO?> UpdateAsync(UpdateEtablissementDTO dto);
        Task<EtablissementDTO?> GetByIdAsync(int id);

    }

    public class EtablissementApiService : IEtablissementApiService
    {
        private readonly HttpClient _httpClient;

        public EtablissementApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<EtablissementDTO>> GetAllAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<ApiResponse<List<EtablissementDTO>>>("/api/Etablissement");
                return response?.Success == true ? response.Data ?? new List<EtablissementDTO>() : new List<EtablissementDTO>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur: {ex.Message}");
                return new List<EtablissementDTO>();
            }
        }

        public async Task<EtablissementDTO?> CreateAsync(CreateEtablissementDTO dto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("/api/Etablissement", dto);
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<EtablissementDTO>>();
                return result?.Success == true ? result.Data : null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur CreateAsync: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"/api/Etablissement/{id}");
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
        public async Task<EtablissementDTO?> UpdateAsync(UpdateEtablissementDTO dto)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"/api/Etablissement/{dto.Id}", dto);
                response.EnsureSuccessStatusCode();
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<EtablissementDTO>>();
                return result?.Success == true ? result.Data : null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur UpdateAsync: {ex.Message}");
                return null;
            }
        }
        public async Task<EtablissementDTO?> GetByIdAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<ApiResponse<EtablissementDTO>>($"/api/Etablissement/{id}");
                return response?.Success == true ? response.Data : null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur GetByIdAsync: {ex.Message}");
                return null;
            }
        }
    }
}