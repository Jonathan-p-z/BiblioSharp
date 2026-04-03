using BibliothequeApp.Forms;
using BibliothequeApp.Services;

namespace BibliothequeApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // on teste la connexion avant d'ouvrir quoi que ce soit,
            // comme ça l'utilisateur a un message clair si MySQL est pas lancé
            var db = new DatabaseService();
            if (!db.TesterConnexion(out string msg))
            {
                MessageBox.Show(
                    $"Impossible de se connecter à la base de données.\n\n{msg}\n\n" +
                    "Vérifiez que MySQL est démarré et que App.config est bien configuré.",
                    "Erreur de connexion",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new FormMain());
        }
    }
}
