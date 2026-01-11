using Microsoft.EntityFrameworkCore;
using RentCar.Data;
using RentCar.Models;

namespace RentCar.Repositories
{
    public class LocationResporitory : ILocationResporitory
    {
        private readonly ApplicationDbContext _context;

        public LocationResporitory(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Location>> GetAllAsync()
        {
            return await _context.Locations
                .Include(l => l.Client)
                .Include(l => l.Voiture)
                .ToListAsync();
        }

        public async Task<Location?> GetByIdAsync(int id)
        {
            return await _context.Locations
                .Include(l => l.Client)
                .Include(l => l.Voiture)
                .FirstOrDefaultAsync(l => l.Idlocal == id);
        }

        public async Task AddAsync(Location location)
        {
            _context.Locations.Add(location);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Location location)
        {
            _context.Locations.Update(location);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Location location)
        {
            _context.Locations.Remove(location);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Location>> GetLocationsByClientAsync(int clientId)
        {
            return await _context.Locations
                .Include(l => l.Voiture)
                .Where(l => l.IdClient == clientId)
                .ToListAsync();
        }

        public async Task<List<Location>> GetLocationsByVoitureAsync(int voitureId)
        {
            return await _context.Locations
                .Include(l => l.Client)
                .Where(l => l.IdVoiture == voitureId)
                .ToListAsync();
        }
    }
}