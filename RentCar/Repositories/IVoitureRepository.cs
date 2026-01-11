using RentCar.Models;

namespace RentCar.Repositories
{
    public interface IVoitureRepository
    {
        Task<List<Voiture>> GetAllAsync();
        Task<Voiture?> GetByIdAsync(int id);
        Task AddAsync(Voiture voiture);
        Task UpdateAsync(Voiture voiture);
        Task DeleteAsync(Voiture voiture);
        Task<List<Voiture>> GetDisponiblesAsync();
    }
}