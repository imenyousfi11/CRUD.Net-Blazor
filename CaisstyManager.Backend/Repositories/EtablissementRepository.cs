using Microsoft.EntityFrameworkCore;
using CaisstyManager.Backend.Data;
using CaisstyManager.Backend.Models;
using System.Linq.Expressions;

namespace CaisstyManager.Backend.Repositories
{
    public class EtablissementRepository : IEtablissementRepository
    {
        private readonly ApplicationDbContext _context;

        public EtablissementRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Etablissement>> GetAllAsync()
        {
            return await _context.Etablissements
                .OrderBy(e => e.Nom)
                .ToListAsync();
        }

        public async Task<IEnumerable<Etablissement>> GetActiveAsync()
        {
            return await _context.Etablissements
                .Where(e => e.IsActive)
                .OrderBy(e => e.Nom)
                .ToListAsync();
        }

        public async Task<Etablissement?> GetByIdAsync(int id)
        {
            return await _context.Etablissements
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<Etablissement?> GetByEmailAsync(string email)
        {
            return await _context.Etablissements
                .FirstOrDefaultAsync(e => e.Email == email);
        }

        public async Task<Etablissement> CreateAsync(Etablissement etablissement)
        {
            etablissement.DateCreation = DateTime.UtcNow;
            etablissement.DateModification = DateTime.UtcNow;
            
            _context.Etablissements.Add(etablissement);
            await _context.SaveChangesAsync();
            return etablissement;
        }

        public async Task<Etablissement> UpdateAsync(Etablissement etablissement)
        {
            etablissement.DateModification = DateTime.UtcNow;
            _context.Entry(etablissement).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return etablissement;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var etablissement = await GetByIdAsync(id);
            if (etablissement == null)
                return false;
            _context.Etablissements.Remove(etablissement);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> HardDeleteAsync(int id)
        {
            var etablissement = await GetByIdAsync(id);
            if (etablissement == null)
                return false;

            _context.Etablissements.Remove(etablissement);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(Expression<Func<Etablissement, bool>> predicate)
        {
            return await _context.Etablissements.AnyAsync(predicate);
        }

        public async Task<int> CountAsync()
        {
            return await _context.Etablissements.CountAsync();
        }
    }
}