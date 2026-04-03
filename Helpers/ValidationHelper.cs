using System.Text.RegularExpressions;

namespace BibliothequeApp.Helpers
{
    // Toutes les validations des formulaires sont ici pour pas les éparpiller partout
    public static class ValidationHelper
    {
        private const int ANNEE_MIN = 1000;
        private const int ANNEE_MAX = 2025;

        // Valide les champs principaux d'un livre avant de sauvegarder.
        // Retourne null si tout va bien, sinon le message à afficher à l'utilisateur.
        public static string? ValiderLivre(
            string titre,
            string auteur,
            string isbn,
            string anneeTexte,
            bool isbnExisteDeja = false)
        {
            if (string.IsNullOrWhiteSpace(titre))
                return "Le titre est obligatoire.";

            if (string.IsNullOrWhiteSpace(auteur))
                return "L'auteur est obligatoire.";

            if (string.IsNullOrWhiteSpace(isbn))
                return "L'ISBN est obligatoire.";

            string? erreurIsbn = ValiderFormatISBN(isbn);
            if (erreurIsbn != null)
                return erreurIsbn;

            // on vérifie l'unicité de l'ISBN seulement si le format est bon
            if (isbnExisteDeja)
                return $"L'ISBN « {isbn} » existe déjà dans la base de données.";

            if (!string.IsNullOrWhiteSpace(anneeTexte))
            {
                string? erreurAnnee = ValiderAnnee(anneeTexte);
                if (erreurAnnee != null)
                    return erreurAnnee;
            }

            return null;
        }

        // ISBN = 10 ou 13 chiffres, les tirets sont tolérés (ex: 978-2-07-036822-8)
        public static string? ValiderFormatISBN(string isbn)
        {
            string isbnNettoye = isbn.Replace("-", "").Replace(" ", "");

            if (!Regex.IsMatch(isbnNettoye, @"^\d{10}$") && !Regex.IsMatch(isbnNettoye, @"^\d{13}$"))
                return "L'ISBN doit contenir exactement 10 ou 13 chiffres (tirets tolérés).";

            return null;
        }

        public static string? ValiderAnnee(string anneeTexte)
        {
            if (!int.TryParse(anneeTexte, out int annee))
                return "L'année de publication doit être un nombre entier.";

            if (annee < ANNEE_MIN || annee > ANNEE_MAX)
                return $"L'année doit être comprise entre {ANNEE_MIN} et {ANNEE_MAX}.";

            return null;
        }

        // pour les emprunts : nom requis et date dans le futur
        public static string? ValiderEmprunt(string emprunteurNom, DateTime dateRetour)
        {
            if (string.IsNullOrWhiteSpace(emprunteurNom))
                return "Le nom de l'emprunteur est obligatoire.";

            if (dateRetour.Date <= DateTime.Today)
                return "La date de retour prévue doit être dans le futur.";

            return null;
        }
    }
}
