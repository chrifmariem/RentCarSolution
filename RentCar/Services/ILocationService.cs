using RentCar.DTOs;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RentCar.Services
{
    public interface ILocationService
    {
        // Locations
        Task<List<LocationDTO>> GetAllLocationsAsync();
        Task<LocationDTO?> GetLocationByIdAsync(int id);
        Task<LocationDTO> AddLocationAsync(CreateLocationDto dto);
        Task<bool> TerminerLocationAsync(int id);
        Task<bool> DeleteLocationAsync(int id);

        // Voitures
        Task<List<VoitureDTO>> GetAllVoituresAsync();
        Task<List<VoitureDTO>> GetAllAvailableVoituresAsync();

        // Clients
        Task<List<ClientDTO>> GetAllClientsAsync();

        // Disponibilité
        Task<bool> IsVoitureDisponibleAsync(int idVoiture, DateTime dateDebut, DateTime dateFin);
    }
}