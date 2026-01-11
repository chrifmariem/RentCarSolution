using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentCar.Models
{
    [Table("client")]
    public class Client
    {
        [Key]
        [Column("IdClient")]
        public int IdClient { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("nom")]
        public string Nom { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("prenom")]
        public string Prenom { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("CIN")]
        public string CIN { get; set; }

        [MaxLength(20)]
        [Column("telephone")]
        public string? Telephone { get; set; }

        [MaxLength(100)]
        [Column("Email")]
        public string? Email { get; set; }

        [MaxLength(200)]
        [Column("adresse")]
        public string? Adresse { get; set; }

        [Column("DateInscription")]
        public DateTime? DateInscription { get; set; }
    }
}