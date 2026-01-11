using Microsoft.AspNetCore.Mvc;
using RentCar.Services;

namespace RentCar.Controllers
{
    public class HomeController : Controller
    {
        private readonly IVoitureService _voitureService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IVoitureService voitureService, ILogger<HomeController> logger)
        {
            _voitureService = voitureService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var voitures = await _voitureService.GetAllVoituresAsync();
                return View(voitures);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération des voitures");
                TempData["Error"] = "Impossible de charger les voitures. Veuillez réessayer.";
                return View(new List<RentCar.DTOs.VoitureDTO>());
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}