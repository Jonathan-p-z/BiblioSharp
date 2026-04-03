namespace BibliothequeApp.Models
{
    // Classe qui représente un livre dans la biblio
    public class Livre
    {
        public int Id { get; set; }
        public string Titre { get; set; } = string.Empty;
        public string Auteur { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public int AnneePublication { get; set; }
        public string Genre { get; set; } = string.Empty;
        public string Rayon { get; set; } = string.Empty;
        public string Etagere { get; set; } = string.Empty;
        public bool Disponible { get; set; } = true;
        public byte[]? Couverture { get; set; } // image stockée en base, peut être null

        public override string ToString() => $"{Titre} — {Auteur}";
    }
}
