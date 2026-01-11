using System.ComponentModel.DataAnnotations;

namespace RentCar.DTOs
{
    public class CreateVoitureDto
    {
        [Required(ErrorMessage = "Le matricule est obligatoire")]
        [MaxLength(10)]
        public string Matricule { get; set; }

        [Required(ErrorMessage = "La marque est obligatoire")]
        [MaxLength(10)]
        public string Marque { get; set; }

        [Required(ErrorMessage = "Le modèle est obligatoire")]
        [MaxLength(10)]
        public string Model { get; set; }

        [Range(1900, 2100, ErrorMessage = "Année invalide")]
        public int Annee { get; set; }

        [MaxLength(10)]
        public string Couleur { get; set; }

        [Range(0, 10000, ErrorMessage = "Le prix doit être positif")]
        public decimal PrixParJour { get; set; }

        public int Kilometrage { get; set; }
    }
}