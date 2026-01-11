using System.ComponentModel.DataAnnotations;

namespace RentCar.DTOs
{
    public class UpdateClientDto
    {
        [StringLength(50, ErrorMessage = "Le nom ne peut pas dépasser 50 caractères")]
        public string? Nom { get; set; }

        [StringLength(50, ErrorMessage = "Le prénom ne peut pas dépasser 50 caractères")]
        public string? Prenom { get; set; }

        [StringLength(20, ErrorMessage = "Le téléphone ne peut pas dépasser 20 caractères")]
        [Phone(ErrorMessage = "Format de téléphone invalide")]
        public string? Telephone { get; set; }

        [StringLength(100, ErrorMessage = "L'email ne peut pas dépasser 100 caractères")]
        [EmailAddress(ErrorMessage = "Format d'email invalide")]
        public string? Email { get; set; }

        [StringLength(200, ErrorMessage = "L'adresse ne peut pas dépasser 200 caractères")]
        public string? Adresse { get; set; }

        [StringLength(20, ErrorMessage = "Le CIN ne peut pas dépasser 20 caractères")]
        public string? CIN { get; set; }

    }
}