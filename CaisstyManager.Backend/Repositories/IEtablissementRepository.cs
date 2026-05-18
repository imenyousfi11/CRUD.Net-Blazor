using System.Linq.Expressions;
using CaisstyManager.Backend.Models;

namespace CaisstyManager.Backend.Repositories
{
    public interface IEtablissementRepository
    {
        Task<IEnumerable<Etablissement>> GetAllAsync();
        Task<IEnumerable<Etablissement>> GetActiveAsync();
        Task<Etablissement?> GetByIdAsync(int id);
        Task<Etablissement?> GetByEmailAsync(string email);
        Task<Etablissement> CreateAsync(Etablissement etablissement);
        Task<Etablissement> UpdateAsync(Etablissement etablissement);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(Expression<Func<Etablissement, bool>> predicate);
        Task<int> CountAsync();
        Task<bool> HardDeleteAsync(int id);

    }
}