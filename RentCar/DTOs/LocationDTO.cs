namespace RentCar.DTOs
{
    public class LocationDTO
    {
        public int Id { get; set; }
        public int IdClient { get; set; }
        public string NomClient { get; set; }
        public int IdVoiture { get; set; }
        public string MatriculeVoiture { get; set; }
        public string MarqueVoiture { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public decimal PrixTotal { get; set; }
        public string Statut { get; set; }
        public int NombreJours { get; set; }
    }
}
