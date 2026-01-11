using RentCar.DTOs;
using RentCar.Models;

namespace RentCar.Services
{
    public interface IVoitureService
    {
        Task<List<VoitureDTO>> GetAllVoituresAsync();
        Task<List<VoitureDTO>> GetDisponiblesAsync();
        Task<VoitureDTO?> GetVoitureByIdAsync(int id);
        Task<VoitureDTO> AddVoitureAsync(CreateVoitureDto dto);
        Task<bool> UpdateVoitureAsync(int id, UpdateVoitureDto dto);
        Task<bool> DeleteVoitureAsync(int id);
    }
}
