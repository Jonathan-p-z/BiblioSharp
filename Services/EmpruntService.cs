using BibliothequeApp.Models;
using MySql.Data.MySqlClient;

namespace BibliothequeApp.Services
{
    public class EmpruntService
    {
        private readonly DatabaseService _db;

        public EmpruntService(DatabaseService db)
        {
            _db = db;
        }

        // cherche l'emprunt en cours pour un livre (date_retour_reelle à null = pas encore rendu)
        public Emprunt? GetEmpruntActif(int livreId)
        {
            const string sql = @"SELECT id, livre_id, emprunteur_nom,
                                        date_emprunt, date_retour_prevue, date_retour_reelle
                                 FROM emprunts
                                 WHERE livre_id = @livreId AND date_retour_reelle IS NULL
                                 ORDER BY date_emprunt DESC LIMIT 1";

            using var conn = _db.GetConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@livreId", livreId);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
                return MapperEmprunt(reader);

            return null;
        }

        // Enregistre un emprunt + met le livre comme indisponible.
        // Tout dans une transaction pour garder la cohérence entre les deux tables.
        public bool EnregistrerEmprunt(Emprunt emprunt)
        {
            using var conn = _db.GetConnection();
            using var transaction = conn.BeginTransaction();
            try
            {
                const string insertSql = @"INSERT INTO emprunts (livre_id, emprunteur_nom, date_emprunt, date_retour_prevue)
                                           VALUES (@livreId, @nom, @dateEmprunt, @dateRetour)";

                using (var cmd = new MySqlCommand(insertSql, conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@livreId",     emprunt.LivreId);
                    cmd.Parameters.AddWithValue("@nom",         emprunt.EmprunteurNom);
                    cmd.Parameters.AddWithValue("@dateEmprunt", emprunt.DateEmprunt.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@dateRetour",  emprunt.DateRetourPrevue.ToString("yyyy-MM-dd"));
                    cmd.ExecuteNonQuery();
                }

                // on marque le livre comme emprunté
                using (var cmd = new MySqlCommand("UPDATE livres SET disponible = 0 WHERE id = @id", conn, transaction))
                {
                    cmd.Parameters.AddWithValue("@id", emprunt.LivreId);
                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw; // on laisse remonter l'exception pour l'afficher dans le form
            }
        }

        // Enregistre le retour : date_retour_reelle = aujourd'hui + livre redevient dispo
        public bool EnregistrerRetour(int empruntId, int livreId)
        {
            using var conn = _db.GetConnection();
            using var tx = conn.BeginTransaction();
            try
            {
                using (var cmd = new MySqlCommand("UPDATE emprunts SET date_retour_reelle = @d WHERE id = @id", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@d",  DateTime.Now.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@id", empruntId);
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new MySqlCommand("UPDATE livres SET disponible = 1 WHERE id = @id", conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", livreId);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
                return true;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        private static Emprunt MapperEmprunt(MySqlDataReader reader)
        {
            return new Emprunt
            {
                Id               = reader.GetInt32("id"),
                LivreId          = reader.GetInt32("livre_id"),
                EmprunteurNom    = reader.GetString("emprunteur_nom"),
                DateEmprunt      = reader.GetDateTime("date_emprunt"),
                DateRetourPrevue = reader.GetDateTime("date_retour_prevue"),
                DateRetourReelle = reader.IsDBNull(reader.GetOrdinal("date_retour_reelle"))
                                    ? null
                                    : reader.GetDateTime("date_retour_reelle")
            };
        }
    }
}
