using RentCar.Models;   
namespace RentCar.Repositories
{
    public interface IClientRespository
    {
        Task<List<Client>> GetAllAsync();
        Task<Client?> GetByIdAsync(int id);
        Task AddAsync(Client client);
        Task UpdateAsync(Client client);
        Task DeleteAsync(Client client);
        Task<bool> EmailExisteAsync(string email, int? id = null);

    }
}
