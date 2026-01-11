using RentCar.Models;

namespace RentCar.Repositories
{
    public interface ILocationResporitory
    {
        Task<List<Location>> GetAllAsync();
        Task<Location?> GetByIdAsync(int id);
        Task AddAsync(Location location);
        Task UpdateAsync(Location location);
        Task DeleteAsync(Location location);
        Task<List<Location>> GetLocationsByClientAsync(int clientId);
        Task<List<Location>> GetLocationsByVoitureAsync(int voitureId);
    }
}