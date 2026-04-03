using MySql.Data.MySqlClient;
using System.Configuration;

namespace BibliothequeApp.Services
{
    // Gère la connexion MySQL. La chaine de connexion vient de App.config,
    // comme ça on ne met pas le mot de passe en dur dans le code.
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService()
        {
            var cs = ConfigurationManager.ConnectionStrings["BibliothequeDB"];
            if (cs == null)
                throw new InvalidOperationException("Connexion 'BibliothequeDB' introuvable dans App.config.");

            _connectionString = cs.ConnectionString;
        }

        // Ouvre et retourne une connexion. Penser à la fermer avec using !
        public MySqlConnection GetConnection()
        {
            try
            {
                var conn = new MySqlConnection(_connectionString);
                conn.Open();
                return conn;
            }
            catch (MySqlException ex)
            {
                // on reformule le message pour que ce soit lisible par l'utilisateur
                throw new Exception(
                    "Impossible de se connecter à la base de données.\n\n" +
                    "Vérifiez que MySQL est démarré et que les identifiants dans App.config sont corrects.\n\n" +
                    $"Détail : {ex.Message}", ex);
            }
        }

        // Utilisé au démarrage pour vérifier que tout est OK avant d'ouvrir l'appli
        public bool TesterConnexion(out string message)
        {
            try
            {
                using var conn = GetConnection();
                message = "OK";
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }
    }
}
