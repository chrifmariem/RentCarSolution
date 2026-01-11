using Microsoft.EntityFrameworkCore;
using RentCar.Data;
using RentCar.Models;

namespace RentCar.Repositories
{
    public class VoitureRepository : IVoitureRepository
    {
        private readonly ApplicationDbContext _context;

        public VoitureRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Voiture>> GetAllAsync()
        {
            return await _context.Voitures.ToListAsync();
        }

        public async Task<Voiture?> GetByIdAsync(int id)
        {
            return await _context.Voitures.FindAsync(id);
        }

        public async Task AddAsync(Voiture voiture)
        {
            _context.Voitures.Add(voiture);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Voiture voiture)
        {
            _context.Voitures.Update(voiture);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Voiture voiture)
        {
            _context.Voitures.Remove(voiture);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Voiture>> GetDisponiblesAsync()
        {
            return await _context.Voitures
                .Where(v => v.Dispo)
                .ToListAsync();
        }
    }
}