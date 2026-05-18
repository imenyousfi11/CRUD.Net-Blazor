using System.Linq.Expressions;
using CaisstyManager.Backend.Models;

namespace CaisstyManager.Backend.Repositories
{
    public interface ISocieteRepository
    {
        Task<IEnumerable<Societe>> GetAllAsync();
        Task<IEnumerable<Societe>> GetActiveAsync();
        Task<Societe?> GetByIdAsync(int id);
        Task<Societe?> GetByEmailAsync(string email);
        Task<Societe> CreateAsync(Societe societe);
        Task<Societe> UpdateAsync(Societe societe);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(Expression<Func<Societe, bool>> predicate);
    }
}