using Microsoft.AspNetCore.Mvc;
using RentCar.DTOs;
using RentCar.Models;
using RentCar.Repositories;

namespace RentCar.Controllers
{
    public class LocationController : Controller
    {
        private readonly IClientRespository _clientRepo;
        private readonly IVoitureRepository _voitureRepo;
        private readonly ILocationResporitory _locationRepo;

        public LocationController(
            IClientRespository clientRepo,
            IVoitureRepository voitureRepo,
            ILocationResporitory locationRepo)
        {
            _clientRepo = clientRepo;
            _voitureRepo = voitureRepo;
            _locationRepo = locationRepo;
        }

        // GET: Location/Create?voitureId=1
        [HttpGet]
        public async Task<IActionResult> Create(int voitureId)
        {
            try
            {
                var voiture = await _voitureRepo.GetByIdAsync(voitureId);

                if (voiture == null)
                {
                    TempData["Error"] = "Voiture introuvable.";
                    return RedirectToAction("Index", "Home");
                }

                if (!voiture.Dispo)
                {
                    TempData["Error"] = "Cette voiture n'est pas disponible.";
                    return RedirectToAction("Index", "Home");
                }

                // Mapper la voiture vers VoitureDTO
                var voitureDto = new VoitureDTO
                {
                    Id = voiture.IdVoiture,
                    Matricule = voiture.Matricule,
                    Marque = voiture.Marque,
                    Model = voiture.Model,
                    Annee = voiture.Annee,
                    Couleur = voiture.Couleur,
                    Kilometrage = voiture.Kilometrage,
                    PrixParJour = voiture.PrixParJour,
                    Disponible = voiture.Dispo     
                };

                ViewBag.Voiture = voitureDto;
                ViewBag.Clients = await _clientRepo.GetAllAsync();

                // Initialiser avec des dates par défaut
                var model = new CreateLocationDto
                {
                    IdVoiture = voitureId,
                    DateDebut = DateTime.Today,
                    DateFin = DateTime.Today.AddDays(1),
                    KilometrageDepart = voiture.Kilometrage
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Erreur lors du chargement : {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }

        // POST: Location/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateLocationDto dto)
        {
            if (!ModelState.IsValid)
            {
                var voiture = await _voitureRepo.GetByIdAsync(dto.IdVoiture);
                if (voiture != null)
                {
                    ViewBag.Voiture = new VoitureDTO
                    {
                        Id = voiture.IdVoiture,
                        Matricule = voiture.Matricule,
                        Marque = voiture.Marque,
                        Model = voiture.Model,
                        Annee = voiture.Annee,
                        Couleur = voiture.Couleur,
                        Kilometrage = voiture.Kilometrage,
                        PrixParJour = voiture.PrixParJour,
                        Disponible = voiture.Dispo
                    };
                }
                ViewBag.Clients = await _clientRepo.GetAllAsync();
                return View(dto);
            }

            try
            {
                // Vérifier que la voiture existe et est disponible
                var voiture = await _voitureRepo.GetByIdAsync(dto.IdVoiture);
                if (voiture == null)
                {
                    TempData["Error"] = "Voiture introuvable.";
                    return RedirectToAction("Index", "Home");
                }

                if (!voiture.Dispo)
                {
                    TempData["Error"] = "Cette voiture n'est plus disponible.";
                    return RedirectToAction("Index", "Home");
                }

                // Vérifier que le client existe
                var client = await _clientRepo.GetByIdAsync(dto.IdClient);
                if (client == null)
                {
                    TempData["Error"] = "Client introuvable.";
                    return RedirectToAction("Index", "Home");
                }

                // Valider les dates
                if (dto.DateDebut < DateTime.Today)
                {
                    ModelState.AddModelError("DateDebut", "La date de début ne peut pas être dans le passé.");
                    ViewBag.Voiture = voiture;
                    ViewBag.Clients = await _clientRepo.GetAllAsync();
                    return View(dto);
                }

                if (dto.DateFin <= dto.DateDebut)
                {
                    ModelState.AddModelError("DateFin", "La date de fin doit être après la date de début.");
                    ViewBag.Voiture = voiture;
                    ViewBag.Clients = await _clientRepo.GetAllAsync();
                    return View(dto);
                }

                // Calculer le nombre de jours et le montant
                int nombreJours = (dto.DateFin - dto.DateDebut).Days;
                if (nombreJours < 1) nombreJours = 1;
                decimal montantTotal = nombreJours * voiture.PrixParJour;

                // Créer la location
                var location = new Location
                {
                    IdClient = dto.IdClient,
                    IdVoiture = dto.IdVoiture,
                    DateDebut = dto.DateDebut,
                    DateFin = dto.DateFin,
                    PrixTot = montantTotal,
                    Statut = "En cours"
                };

                await _locationRepo.AddAsync(location);

                // Marquer la voiture comme non disponible
                voiture.Dispo = false;
                await _voitureRepo.UpdateAsync(voiture);

                TempData["Success"] = $"Location créée avec succès ! Montant total: {montantTotal:F2} DT pour {nombreJours} jour(s).";
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Erreur lors de la création de la location : {ex.Message}";

                var voiture = await _voitureRepo.GetByIdAsync(dto.IdVoiture);
                if (voiture != null)
                {
                    ViewBag.Voiture = new VoitureDTO
                    {
                        Id = voiture.IdVoiture,
                        Matricule = voiture.Matricule,
                        Marque = voiture.Marque,
                        Model = voiture.Model,
                        Annee = voiture.Annee,
                        Couleur = voiture.Couleur,
                        Kilometrage = voiture.Kilometrage,
                        PrixParJour = voiture.PrixParJour,
                        Disponible = voiture.Dispo
                    };
                }
                ViewBag.Clients = await _clientRepo.GetAllAsync();
                return View(dto);
            }
        }
    }
}