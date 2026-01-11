using System;
using System.ComponentModel.DataAnnotations;

namespace RentCar.DTOs
{
    public class CreateLocationDto
    {
        [Required(ErrorMessage = "Veuillez sélectionner un client")]
        public int IdClient { get; set; }

        [Required]
        public int IdVoiture { get; set; }

        [Required(ErrorMessage = "La date de début est obligatoire")]
        [DataType(DataType.Date)]
        [Display(Name = "Date de début")]
        public DateTime DateDebut { get; set; }

        [Required(ErrorMessage = "La date de fin est obligatoire")]
        [DataType(DataType.Date)]
        [Display(Name = "Date de fin")]
        public DateTime DateFin { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Le kilométrage doit être positif")]
        public int KilometrageDepart { get; set; }
    }
}