using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentCar.Models
{
    [Table("Location")]
    public class Location
    {
        [Key]
        [Column("Idlocal")]
        public int Idlocal { get; set; }

        [Column("idClient")]
        public int? IdClient { get; set; }  // Nullable

        [Column("idVoiture")]
        public int? IdVoiture { get; set; }  // Nullable

        [Column("dateDebut", TypeName = "datetime")]
        public DateTime? DateDebut { get; set; }  // ✅ Nullable

        [Column("dateFin", TypeName = "datetime")]
        public DateTime? DateFin { get; set; }  // ✅ Nullable

        [Column("prixTot", TypeName = "decimal(18,0)")]
        public decimal? PrixTot { get; set; }  // Nullable

        [Column("statut", TypeName = "varchar(50)")]
        [MaxLength(50)]
        public string? Statut { get; set; }

        // Navigation properties
        [ForeignKey("IdClient")]
        public virtual Client? Client { get; set; }

        [ForeignKey("IdVoiture")]
        public virtual Voiture? Voiture { get; set; }
    }
}