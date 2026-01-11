using RentCar.DTOs;
using RentCar.Models;
using RentCar.Repositories;

namespace RentCar.Services
{
    public class VoitureService : IVoitureService
    {
        private readonly IVoitureRepository _voitureRepo;

        public VoitureService(IVoitureRepository voitureRepo)
        {
            _voitureRepo = voitureRepo;
        }

        public async Task<List<VoitureDTO>> GetAllVoituresAsync()
        {
            var voitures = await _voitureRepo.GetAllAsync();
            return voitures.Select(v => new VoitureDTO
            {
                Id = v.IdVoiture,
                Matricule = v.Matricule,
                Marque = v.Marque,
                Model = v.Model,
                Annee = v.Annee,
                Couleur = v.Couleur,
                PrixParJour = v.PrixParJour,
                Disponible = v.Dispo,
                Kilometrage = v.Kilometrage
            }).ToList();
        }

        public async Task<List<VoitureDTO>> GetDisponiblesAsync()
        {
            var voitures = await _voitureRepo.GetAllAsync();
            return voitures.Where(v => v.Dispo)
                           .Select(v => new VoitureDTO
                           {
                               Id = v.IdVoiture,
                               Matricule = v.Matricule,
                               Marque = v.Marque,
                               Model = v.Model,
                               Annee = v.Annee,
                               Couleur = v.Couleur,
                               PrixParJour = v.PrixParJour,
                               Disponible = v.Dispo,
                               Kilometrage = v.Kilometrage
                           }).ToList();
        }

        public async Task<VoitureDTO?> GetVoitureByIdAsync(int id)
        {
            var v = await _voitureRepo.GetByIdAsync(id);
            if (v == null) return null;

            return new VoitureDTO
            {
                Id = v.IdVoiture,
                Matricule = v.Matricule,
                Marque = v.Marque,
                Model = v.Model,
                Annee = v.Annee,
                Couleur = v.Couleur,
                PrixParJour = v.PrixParJour,
                Disponible = v.Dispo,
                Kilometrage = v.Kilometrage
            };
        }

        public async Task<VoitureDTO> AddVoitureAsync(CreateVoitureDto dto)
        {
            var voiture = new Voiture
            {
                Matricule = dto.Matricule,
                Marque = dto.Marque,
                Model = dto.Model,
                Annee = dto.Annee,
                Couleur = dto.Couleur ?? "",
                PrixParJour = dto.PrixParJour,
                Kilometrage = dto.Kilometrage,
                Dispo = true
            };
            await _voitureRepo.AddAsync(voiture);

            return new VoitureDTO
            {
                Id = voiture.IdVoiture,
                Matricule = voiture.Matricule,
                Marque = voiture.Marque,
                Model = voiture.Model,
                Annee = voiture.Annee,
                Couleur = voiture.Couleur,
                PrixParJour = voiture.PrixParJour,
                Disponible = voiture.Dispo,
                Kilometrage = voiture.Kilometrage
            };
        }

        public async Task<bool> UpdateVoitureAsync(int id, UpdateVoitureDto dto)
        {
            var voiture = await _voitureRepo.GetByIdAsync(id);
            if (voiture == null) return false;

            voiture.Matricule = dto.Matricule ?? voiture.Matricule;
            voiture.Marque = dto.Marque ?? voiture.Marque;
            voiture.Model = dto.Model ?? voiture.Model;
            voiture.Annee = dto.Annee ?? voiture.Annee;
            voiture.Couleur = dto.Couleur ?? voiture.Couleur;
            voiture.PrixParJour = dto.PrixParJour ?? voiture.PrixParJour;
            voiture.Kilometrage = dto.Kilometrage ?? voiture.Kilometrage;
            voiture.Dispo = dto.Disponible ?? voiture.Dispo;

            await _voitureRepo.UpdateAsync(voiture);
            return true;
        }

        public async Task<bool> DeleteVoitureAsync(int id)
        {
            var voiture = await _voitureRepo.GetByIdAsync(id);
            if (voiture == null) return false;

            await _voitureRepo.DeleteAsync(voiture);
            return true;
        }
    }
}
