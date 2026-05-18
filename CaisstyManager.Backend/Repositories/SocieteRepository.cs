using Microsoft.EntityFrameworkCore;
using CaisstyManager.Backend.Data;
using CaisstyManager.Backend.Models;
using System.Linq.Expressions;

namespace CaisstyManager.Backend.Repositories
{
    public class SocieteRepository : ISocieteRepository
    {
        private readonly ApplicationDbContext _context;

        public SocieteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Societe>> GetAllAsync()
        {
            return await _context.Societes.OrderBy(s => s.Nom).ToListAsync();
        }

        public async Task<IEnumerable<Societe>> GetActiveAsync()
        {
            return await _context.Societes.Where(s => s.IsActive).OrderBy(s => s.Nom).ToListAsync();
        }

        public async Task<Societe?> GetByIdAsync(int id)
        {
            return await _context.Societes.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<Societe?> GetByEmailAsync(string email)
        {
            return await _context.Societes.FirstOrDefaultAsync(s => s.Email == email);
        }

        public async Task<Societe> CreateAsync(Societe societe)
        {
            societe.DateCreation = DateTime.UtcNow;
            _context.Societes.Add(societe);
            await _context.SaveChangesAsync();
            return societe;
        }

        public async Task<Societe> UpdateAsync(Societe societe)
        {
            _context.Entry(societe).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return societe;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var societe = await GetByIdAsync(id);
            if (societe == null) return false;

            _context.Societes.Remove(societe);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(Expression<Func<Societe, bool>> predicate)
        {
            return await _context.Societes.AnyAsync(predicate);
        }
    }
}