using BibliothequeApp.Models;
using MySql.Data.MySqlClient;

namespace BibliothequeApp.Services
{
    // Toutes les opérations sur la table livres passent par ici.
    // Requêtes paramétrées partout pour éviter les injections SQL.
    public class LivreService
    {
        private readonly DatabaseService _db;

        public LivreService(DatabaseService db)
        {
            _db = db;
        }

        // récupère tous les livres, triés par titre par défaut
        public List<Livre> GetAllLivres()
        {
            const string sql = @"SELECT id, titre, auteur, isbn, annee_publication,
                                        genre, rayon, etagere, disponible, couverture
                                 FROM livres ORDER BY titre";

            return ExecuterRequeteListe(sql);
        }

        // recherche multicritères - tous les paramètres sont optionnels
        public List<Livre> SearchLivres(string titre, string auteur, string genre, string isbn)
        {
            var conditions = new List<string>();
            var parametres = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(titre))
            {
                conditions.Add("titre LIKE @titre");
                parametres["@titre"] = $"%{titre.Trim()}%";
            }
            if (!string.IsNullOrWhiteSpace(auteur))
            {
                conditions.Add("auteur LIKE @auteur");
                parametres["@auteur"] = $"%{auteur.Trim()}%";
            }
            if (!string.IsNullOrWhiteSpace(genre))
            {
                conditions.Add("genre LIKE @genre");
                parametres["@genre"] = $"%{genre.Trim()}%";
            }
            if (!string.IsNullOrWhiteSpace(isbn))
            {
                conditions.Add("isbn LIKE @isbn");
                parametres["@isbn"] = $"%{isbn.Trim()}%";
            }

            string sql = @"SELECT id, titre, auteur, isbn, annee_publication,
                                  genre, rayon, etagere, disponible, couverture
                           FROM livres";

            if (conditions.Count > 0)
                sql += " WHERE " + string.Join(" AND ", conditions);

            sql += " ORDER BY titre";

            return ExecuterRequeteListe(sql, parametres);
        }

        public Livre? GetLivreById(int id)
        {
            const string sql = @"SELECT id, titre, auteur, isbn, annee_publication,
                                        genre, rayon, etagere, disponible, couverture
                                 FROM livres WHERE id = @id";

            var p = new Dictionary<string, object> { ["@id"] = id };
            return ExecuterRequeteListe(sql, p).FirstOrDefault();
        }

        public List<Livre> GetLivresDisponibles()
        {
            const string sql = @"SELECT id, titre, auteur, isbn, annee_publication,
                                        genre, rayon, etagere, disponible, couverture
                                 FROM livres WHERE disponible = 1 ORDER BY titre";

            return ExecuterRequeteListe(sql);
        }

        // tri dynamique - on utilise une whitelist pour le nom de colonne
        // pour éviter les injections (on ne peut pas paramétrer un ORDER BY)
        public List<Livre> GetLivresTries(string colonne, bool asc)
        {
            var colonnesOk = new HashSet<string> { "titre", "auteur", "annee_publication", "genre", "rayon" };

            if (!colonnesOk.Contains(colonne.ToLower()))
                colonne = "titre"; // fallback si valeur inattendue

            string sens = asc ? "ASC" : "DESC";
            string sql = $@"SELECT id, titre, auteur, isbn, annee_publication,
                                   genre, rayon, etagere, disponible, couverture
                            FROM livres ORDER BY {colonne} {sens}";

            return ExecuterRequeteListe(sql);
        }

        // vérifie si un ISBN est déjà pris, en excluant l'id du livre en cours de modif
        public bool ISBNExiste(string isbn, int idExclu = 0)
        {
            const string sql = "SELECT COUNT(*) FROM livres WHERE isbn = @isbn AND id != @id";

            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@isbn", isbn);
            cmd.Parameters.AddWithValue("@id", idExclu);
            return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
        }

        public bool AjouterLivre(Livre livre)
        {
            const string sql = @"INSERT INTO livres
                (titre, auteur, isbn, annee_publication, genre, rayon, etagere, disponible, couverture)
                VALUES
                (@titre, @auteur, @isbn, @annee, @genre, @rayon, @etagere, @disponible, @couverture)";

            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            BindParams(cmd, livre);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool ModifierLivre(Livre livre)
        {
            const string sql = @"UPDATE livres SET
                titre = @titre, auteur = @auteur, isbn = @isbn,
                annee_publication = @annee, genre = @genre, rayon = @rayon,
                etagere = @etagere, disponible = @disponible, couverture = @couverture
                WHERE id = @id";

            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            BindParams(cmd, livre);
            cmd.Parameters.AddWithValue("@id", livre.Id);
            return cmd.ExecuteNonQuery() > 0;
        }

        public bool SupprimerLivre(int id)
        {
            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand("DELETE FROM livres WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        // -- méthodes privées --

        private List<Livre> ExecuterRequeteListe(string sql, Dictionary<string, object>? parametres = null)
        {
            var liste = new List<Livre>();

            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);

            if (parametres != null)
                foreach (var kv in parametres)
                    cmd.Parameters.AddWithValue(kv.Key, kv.Value);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                liste.Add(MapperLivre(reader));

            return liste;
        }

        // transforme une ligne du reader en objet Livre
        private static Livre MapperLivre(MySqlDataReader reader)
        {
            return new Livre
            {
                Id               = reader.GetInt32("id"),
                Titre            = reader.GetString("titre"),
                Auteur           = reader.GetString("auteur"),
                ISBN             = reader.GetString("isbn"),
                AnneePublication = reader.IsDBNull(reader.GetOrdinal("annee_publication")) ? 0 : reader.GetInt32("annee_publication"),
                Genre            = reader.IsDBNull(reader.GetOrdinal("genre")) ? "" : reader.GetString("genre"),
                Rayon            = reader.IsDBNull(reader.GetOrdinal("rayon")) ? "" : reader.GetString("rayon"),
                Etagere          = reader.IsDBNull(reader.GetOrdinal("etagere")) ? "" : reader.GetString("etagere"),
                Disponible       = reader.GetBoolean("disponible"),
                Couverture       = reader.IsDBNull(reader.GetOrdinal("couverture")) ? null : (byte[])reader["couverture"]
            };
        }

        // mutualisé pour AjouterLivre et ModifierLivre
        private static void BindParams(MySqlCommand cmd, Livre l)
        {
            cmd.Parameters.AddWithValue("@titre",      l.Titre);
            cmd.Parameters.AddWithValue("@auteur",     l.Auteur);
            cmd.Parameters.AddWithValue("@isbn",       l.ISBN);
            cmd.Parameters.AddWithValue("@annee",      l.AnneePublication == 0 ? DBNull.Value : (object)l.AnneePublication);
            cmd.Parameters.AddWithValue("@genre",      l.Genre);
            cmd.Parameters.AddWithValue("@rayon",      l.Rayon);
            cmd.Parameters.AddWithValue("@etagere",    l.Etagere);
            cmd.Parameters.AddWithValue("@disponible", l.Disponible ? 1 : 0);
            cmd.Parameters.AddWithValue("@couverture", (object?)l.Couverture ?? DBNull.Value);
        }
    }
}
