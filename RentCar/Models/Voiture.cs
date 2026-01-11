using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentCar.Models
{
    [Table("voiture")]
    public class Voiture
    {
        [Key]
        [Column("IdVoiture")]
        public int IdVoiture { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("Matricule")]
        public string Matricule { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("marque")]
        public string Marque { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("model")]
        public string Model { get; set; }

        [Required]
        [Column("année")]
        public int Annee { get; set; }

        [MaxLength(30)]
        [Column("couleur")]
        public string? Couleur { get; set; }

        [Required]
        [Column("prixParjour", TypeName = "decimal(18,2)")]
        public decimal PrixParJour { get; set; }

        [Required]
        [Column("dispo")]
        public bool Dispo { get; set; }

        [Column("kilometrage")]
        public int Kilometrage { get; set; }
    }
}