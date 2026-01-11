using Microsoft.AspNetCore.Mvc;
using RentCar.Services;

namespace RentCar.Controllers
{
    public class VoitureController : Controller   // ✅ MUST BE Controller
    {
        private readonly IVoitureService _voitureService;

        public VoitureController(IVoitureService voitureService)
        {
            _voitureService = voitureService;
        }

        // ✅ LIST PAGE
        public async Task<IActionResult> Index()
        {
            var voitures = await _voitureService.GetAllVoituresAsync();
            return View("~/Views/Voiture/Index.cshtml", voitures);
        }

        // ✅ DETAILS PAGE
        public async Task<IActionResult> Details(int id)
        {
            var voiture = await _voitureService.GetVoitureByIdAsync(id);

            if (voiture == null)
                return NotFound();

            return View("~/Views/Voiture/Details.cshtml", voiture);
        }
    }
}
