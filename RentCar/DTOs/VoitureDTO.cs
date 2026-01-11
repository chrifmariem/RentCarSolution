namespace RentCar.DTOs
{
    public class VoitureDTO
    {
        public int Id { get; set; }
        public string Matricule { get; set; }
        public string Marque { get; set; }
        public string Model { get; set; }
        public int Annee { get; set; }
        public string Couleur { get; set; }
        public decimal PrixParJour { get; set; }
        public bool Disponible { get; set; }
        public int Kilometrage { get; set; }
    }
}
