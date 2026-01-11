using System.ComponentModel.DataAnnotations;

namespace RentCar.DTOs
{
    public class UpdateLocationDto
    {
        public DateTime? DateDebut { get; set; }

        public DateTime? DateFin { get; set; }

        [StringLength(10, ErrorMessage = "Le statut ne peut pas dépasser 10 caractères")]
        public string? Statut { get; set; }
    }
}