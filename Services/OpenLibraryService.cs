using System.Text.Json;
using BibliothequeApp.Models;

namespace BibliothequeApp.Services
{
    // Récupère les couvertures et résumés depuis Open Library (API gratuite, sans clé)
    // https://openlibrary.org/developers/api
    public class OpenLibraryService
    {
        // un seul HttpClient pour toute l'appli, c'est la bonne pratique
        private static readonly HttpClient _http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(8)
        };

        // cache pour pas retélécharger la même couverture à chaque fois
        private readonly Dictionary<string, Image?> _cache = new();

        public async Task<Image?> TelechargerCouverture(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn)) return null;

            if (_cache.TryGetValue(isbn, out var imgCachee))
                return imgCachee;

            try
            {
                string url = $"https://covers.openlibrary.org/b/isbn/{isbn}-M.jpg";
                var bytes = await _http.GetByteArrayAsync(url);

                // Open Library renvoie une toute petite image "no cover" si rien trouvé (~807 bytes)
                if (bytes.Length < 1500)
                {
                    _cache[isbn] = null;
                    return null;
                }

                using var ms = new MemoryStream(bytes);
                var img = Image.FromStream(ms);
                _cache[isbn] = img;
                return img;
            }
            catch
            {
                _cache[isbn] = null;
                return null;
            }
        }

        // récupère les infos d'un livre depuis son ISBN (titre, auteur, année, genre)
        // retourne null si l'ISBN n'est pas trouvé sur Open Library
        public async Task<Livre?> GetInfosLivre(string isbn)
        {
            try
            {
                string url = $"https://openlibrary.org/api/books?bibkeys=ISBN:{isbn}&format=json&jscmd=data";
                var json = await _http.GetStringAsync(url);

                if (string.IsNullOrWhiteSpace(json) || json.Trim() == "{}")
                    return null;

                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (!root.TryGetProperty($"ISBN:{isbn}", out var data))
                    return null;

                var livre = new Livre { ISBN = isbn, Disponible = true };

                // titre
                if (data.TryGetProperty("title", out var titre))
                    livre.Titre = titre.GetString() ?? "";

                // auteur (on prend le premier)
                if (data.TryGetProperty("authors", out var auteurs) && auteurs.GetArrayLength() > 0)
                    if (auteurs[0].TryGetProperty("name", out var nom))
                        livre.Auteur = nom.GetString() ?? "";

                // année de publication (format variable : "2018", "March 2018", etc.)
                if (data.TryGetProperty("publish_date", out var date))
                {
                    var dateStr = date.GetString() ?? "";
                    var match = System.Text.RegularExpressions.Regex.Match(dateStr, @"\d{4}");
                    if (match.Success)
                        livre.AnneePublication = int.Parse(match.Value);
                }

                // genre : on prend le premier sujet s'il y en a
                if (data.TryGetProperty("subjects", out var sujets) && sujets.GetArrayLength() > 0)
                    if (sujets[0].TryGetProperty("name", out var sujet))
                        livre.Genre = sujet.GetString() ?? "";

                return livre;
            }
            catch
            {
                return null;
            }
        }

        // récupère le résumé/description depuis l'API Open Library
        public async Task<string> GetResume(string isbn)
        {
            try
            {
                string url = $"https://openlibrary.org/api/books?bibkeys=ISBN:{isbn}&format=json&jscmd=data";
                var json = await _http.GetStringAsync(url);

                if (string.IsNullOrWhiteSpace(json) || json.Trim() == "{}")
                    return "Aucun résumé disponible pour ce livre.";

                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (!root.TryGetProperty($"ISBN:{isbn}", out var livre))
                    return "Aucun résumé disponible pour ce livre.";

                // on essaie d'abord les extraits, puis les notes
                if (livre.TryGetProperty("excerpts", out var extraits) && extraits.GetArrayLength() > 0)
                {
                    if (extraits[0].TryGetProperty("text", out var texte))
                        return texte.GetString() ?? "Aucun résumé disponible.";
                }

                if (livre.TryGetProperty("notes", out var notes))
                    return notes.GetString() ?? "Aucun résumé disponible.";

                return "Aucun résumé disponible pour ce livre.";
            }
            catch
            {
                return "Impossible de récupérer le résumé (vérifiez votre connexion internet).";
            }
        }
    }
}
