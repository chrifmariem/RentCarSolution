using System.ComponentModel.DataAnnotations;

namespace RentCar.DTOs
{
    public class UpdateVoitureDto
    {
        [MaxLength(10)]
        public string Matricule { get; set; }

        [MaxLength(10)]
        public string Marque { get; set; }

        [MaxLength(10)]
        public string Model { get; set; }

        [Range(1900, 2100)]
        public int? Annee { get; set; }

        [MaxLength(10)]
        public string Couleur { get; set; }

        [Range(0, 10000)]
        public decimal? PrixParJour { get; set; }

        public bool? Disponible { get; set; }

        public int? Kilometrage { get; set; }
    }
}