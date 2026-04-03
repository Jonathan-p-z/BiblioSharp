using BibliothequeApp.Models;
using BibliothequeApp.Services;

namespace BibliothequeApp.Forms
{
    // Import en masse de livres depuis Open Library.
    // Tu colles une liste d'ISBN → l'app fetch les infos et insère en base tout seul.
    public partial class FormImportMasse : Form
    {
        private readonly LivreService       _livreService;
        private readonly OpenLibraryService _api;

        // true pendant l'import pour éviter de lancer deux imports en même temps
        private bool _importEnCours = false;

        public FormImportMasse(LivreService livreService, OpenLibraryService api)
        {
            InitializeComponent();
            _livreService = livreService;
            _api          = api;
        }

        private async void btnImporter_Click(object sender, EventArgs e)
        {
            if (_importEnCours) return;

            var lignes = txtISBNs.Text
                .Replace(",", "\n").Replace(";", "\n")
                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(l => l.Trim().Replace("-", "").Replace(" ", ""))
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Distinct()
                .ToList();

            if (lignes.Count == 0)
            {
                MessageBox.Show("Aucun ISBN saisi.", "Vide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _importEnCours       = true;
            btnImporter.Enabled  = false;
            btnImporter.Text     = "Import en cours...";
            lvResultats.Items.Clear();
            progressBar.Maximum  = lignes.Count;
            progressBar.Value    = 0;

            int ok = 0, dejaPresent = 0, introuvable = 0, erreur = 0;

            foreach (var isbn in lignes)
            {
                lblProgression.Text = $"Traitement de {isbn}...";
                Application.DoEvents(); // pour rafraîchir l'UI pendant l'async

                var item = new ListViewItem(isbn);

                try
                {
                    // déjà dans la base ?
                    if (_livreService.ISBNExiste(isbn))
                    {
                        item.SubItems.Add("Déjà en base");
                        item.SubItems.Add("Ignoré");
                        item.ForeColor = Color.Gray;
                        dejaPresent++;
                    }
                    else
                    {
                        var livre = await _api.GetInfosLivre(isbn);

                        if (livre == null || string.IsNullOrWhiteSpace(livre.Titre))
                        {
                            item.SubItems.Add("Introuvable");
                            item.SubItems.Add("Échec");
                            item.ForeColor = Color.Crimson;
                            introuvable++;
                        }
                        else
                        {
                            _livreService.AjouterLivre(livre);
                            item.SubItems.Add(livre.Titre);
                            item.SubItems.Add("✓ Importé");
                            item.ForeColor = Color.SeaGreen;
                            ok++;
                        }
                    }
                }
                catch (Exception ex)
                {
                    item.SubItems.Add("Erreur");
                    item.SubItems.Add(ex.Message[..Math.Min(30, ex.Message.Length)]);
                    item.ForeColor = Color.Crimson;
                    erreur++;
                }

                lvResultats.Items.Add(item);
                lvResultats.EnsureVisible(lvResultats.Items.Count - 1);
                progressBar.Value++;

                // petite pause pour pas spammer l'API
                await Task.Delay(200);
            }

            lblProgression.Text = $"Terminé — {ok} importé(s), {dejaPresent} déjà présent(s), {introuvable} introuvable(s), {erreur} erreur(s)";
            lblProgression.ForeColor = Color.FromArgb(44, 62, 80);

            btnImporter.Enabled = true;
            btnImporter.Text    = "Importer";
            _importEnCours      = false;

            // on signale au FormMain de recharger la liste
            if (ok > 0)
                DialogResult = DialogResult.OK;
        }
    }
}
