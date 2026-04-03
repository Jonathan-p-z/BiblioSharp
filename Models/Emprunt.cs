namespace BibliothequeApp.Models
{
    public class Emprunt
    {
        public int Id { get; set; }
        public int LivreId { get; set; }
        public string EmprunteurNom { get; set; } = string.Empty;
        public DateTime DateEmprunt { get; set; }
        public DateTime DateRetourPrevue { get; set; }
        public DateTime? DateRetourReelle { get; set; } // null = pas encore rendu

        // pas stocké en BDD, juste pratique pour afficher les infos du livre associé
        public Livre? Livre { get; set; }

        // retourné = la date de retour réelle est renseignée
        public bool EstRetourne => DateRetourReelle.HasValue;
    }
}
