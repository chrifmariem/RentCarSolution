using RentCar.DTOs;
using RentCar.Models;
using RentCar.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RentCar.Services
{
    public class LocationService : ILocationService
    {
        private readonly ILocationResporitory _locationRepo;
        private readonly IVoitureRepository _voitureRepo;
        private readonly IClientRespository _clientRepo;

        public LocationService(
            ILocationResporitory locationRepo,
            IVoitureRepository voitureRepo,
            IClientRespository clientRepo)
        {
            _locationRepo = locationRepo;
            _voitureRepo = voitureRepo;
            _clientRepo = clientRepo;
        }

        // ------------------ Locations ------------------
        public async Task<List<LocationDTO>> GetAllLocationsAsync()
        {
            var locations = await _locationRepo.GetAllAsync();
            return locations.Select(l => new LocationDTO
            {
                Id = l.Idlocal,
                IdClient = l.IdClient ?? 0,
                NomClient = l.Client != null ? $"{l.Client.Nom} {l.Client.Prenom}" : "N/A",
                IdVoiture = l.IdVoiture ?? 0,
                MatriculeVoiture = l.Voiture?.Matricule ?? "N/A",
                MarqueVoiture = l.Voiture?.Marque ?? "N/A",
                DateDebut = l.DateDebut ?? DateTime.MinValue,
                DateFin = l.DateFin ?? DateTime.MinValue,
                PrixTotal = l.PrixTot ?? 0,
                Statut = l.Statut ?? "N/A",
                NombreJours = l.DateDebut.HasValue && l.DateFin.HasValue
                    ? (l.DateFin.Value - l.DateDebut.Value).Days
                    : 0
            }).ToList();
        }

        public async Task<LocationDTO?> GetLocationByIdAsync(int id)
        {
            var l = await _locationRepo.GetByIdAsync(id);
            if (l == null) return null;

            return new LocationDTO
            {
                Id = l.Idlocal,
                IdClient = l.IdClient ?? 0,
                NomClient = l.Client != null ? $"{l.Client.Nom} {l.Client.Prenom}" : "N/A",
                IdVoiture = l.IdVoiture ?? 0,
                MatriculeVoiture = l.Voiture?.Matricule ?? "N/A",
                MarqueVoiture = l.Voiture?.Marque ?? "N/A",
                DateDebut = l.DateDebut ?? DateTime.MinValue,
                DateFin = l.DateFin ?? DateTime.MinValue,
                PrixTotal = l.PrixTot ?? 0,
                Statut = l.Statut ?? "N/A",
                NombreJours = l.DateDebut.HasValue && l.DateFin.HasValue
                    ? (l.DateFin.Value - l.DateDebut.Value).Days
                    : 0
            };
        }

        public async Task<LocationDTO> AddLocationAsync(CreateLocationDto dto)
        {
            // Validation du client
            var client = await _clientRepo.GetByIdAsync(dto.IdClient);
            if (client == null)
                throw new Exception("Client introuvable");

            // Validation de la voiture
            var voiture = await _voitureRepo.GetByIdAsync(dto.IdVoiture);
            if (voiture == null)
                throw new Exception("Voiture introuvable");

            if (!voiture.Dispo)
                throw new Exception("Voiture non disponible");

            // Validation des dates
            if (dto.DateDebut < DateTime.Today)
                throw new Exception("La date de début ne peut pas être dans le passé");

            if (dto.DateFin <= dto.DateDebut)
                throw new Exception("La date de fin doit être après la date de début");

            int jours = (dto.DateFin - dto.DateDebut).Days;
            if (jours <= 0) jours = 1;

            decimal prixTotal = jours * voiture.PrixParJour;

            // Créer la location
            var location = new Location
            {
                IdClient = dto.IdClient,
                IdVoiture = dto.IdVoiture,
                DateDebut = dto.DateDebut,
                DateFin = dto.DateFin,
                PrixTot = prixTotal,
                Statut = "En cours"
            };

            // Marquer la voiture comme non disponible
            voiture.Dispo = false;

            await _locationRepo.AddAsync(location);
            await _voitureRepo.UpdateAsync(voiture);

            return new LocationDTO
            {
                Id = location.Idlocal,
                IdClient = location.IdClient ?? 0,
                NomClient = $"{client.Nom} {client.Prenom}",
                IdVoiture = location.IdVoiture ?? 0,
                MatriculeVoiture = voiture.Matricule,
                MarqueVoiture = voiture.Marque,
                DateDebut = location.DateDebut ?? DateTime.MinValue,
                DateFin = location.DateFin ?? DateTime.MinValue,
                PrixTotal = location.PrixTot ?? 0,
                Statut = location.Statut ?? "En cours",
                NombreJours = jours
            };
        }

        public async Task<bool> TerminerLocationAsync(int id)
        {
            var location = await _locationRepo.GetByIdAsync(id);
            if (location == null) return false;

            location.Statut = "Terminée";

            if (location.IdVoiture.HasValue)
            {
                var voiture = await _voitureRepo.GetByIdAsync(location.IdVoiture.Value);
                if (voiture != null)
                {
                    voiture.Dispo = true;
                    await _voitureRepo.UpdateAsync(voiture);
                }
            }

            await _locationRepo.UpdateAsync(location);
            return true;
        }

        public async Task<bool> DeleteLocationAsync(int id)
        {
            var location = await _locationRepo.GetByIdAsync(id);
            if (location == null) return false;

            // Si la location est en cours, rendre la voiture disponible
            if (location.Statut == "En cours" && location.IdVoiture.HasValue)
            {
                var voiture = await _voitureRepo.GetByIdAsync(location.IdVoiture.Value);
                if (voiture != null)
                {
                    voiture.Dispo = true;
                    await _voitureRepo.UpdateAsync(voiture);
                }
            }

            await _locationRepo.DeleteAsync(location);
            return true;
        }

        // ------------------ Voitures ------------------
        public async Task<List<VoitureDTO>> GetAllVoituresAsync()
        {
            var voitures = await _voitureRepo.GetAllAsync();
            return voitures.Select(v => new VoitureDTO
            {
                Id = v.IdVoiture,
                Marque = v.Marque,
                Model = v.Model,
                Matricule = v.Matricule,
                PrixParJour = v.PrixParJour,
                Couleur = v.Couleur,
                Kilometrage = v.Kilometrage,
                Annee = v.Annee,
                Disponible = v.Dispo
            }).ToList();
        }

        public async Task<List<VoitureDTO>> GetAllAvailableVoituresAsync()
        {
            var voitures = await _voitureRepo.GetAllAsync();
            return voitures
                .Where(v => v.Dispo)
                .Select(v => new VoitureDTO
                {
                    Id = v.IdVoiture,
                    Marque = v.Marque,
                    Model = v.Model,
                    Matricule = v.Matricule,
                    PrixParJour = v.PrixParJour,
                    Couleur = v.Couleur,
                    Kilometrage = v.Kilometrage,
                    Annee = v.Annee,
                    Disponible = v.Dispo
                }).ToList();
        }

        // ------------------ Clients ------------------
        public async Task<List<ClientDTO>> GetAllClientsAsync()
        {
            var clients = await _clientRepo.GetAllAsync();
            return clients.Select(c => new ClientDTO
            {
                Id = c.IdClient,
                Nom = c.Nom,
                Prenom = c.Prenom,
                Email = c.Email,
                Telephone = c.Telephone
            }).ToList();
        }

        // ------------------ Disponibilité ------------------
        public async Task<bool> IsVoitureDisponibleAsync(int idVoiture, DateTime dateDebut, DateTime dateFin)
        {
            var locations = await _locationRepo.GetAllAsync();

            var overlapping = locations.Any(l =>
                l.IdVoiture == idVoiture &&
                l.Statut == "En cours" &&
                l.DateDebut.HasValue &&
                l.DateFin.HasValue &&
                l.DateDebut.Value < dateFin &&
                l.DateFin.Value > dateDebut);

            return !overlapping;
        }
    }
}