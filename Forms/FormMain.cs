using BibliothequeApp.Models;
using BibliothequeApp.Services;

namespace BibliothequeApp.Forms
{
    // Fenêtre principale : grille de cartes livres avec filtres par genre et recherche
    public partial class FormMain : Form
    {
        private readonly DatabaseService    _db;
        private readonly LivreService       _livreService;
        private readonly EmpruntService     _empruntService;
        private readonly OpenLibraryService _api;

        private List<Livre> _tousLesLivres = new();
        private BookCard?   _carteSelectionnee;
        private string      _genreActif = "Tous";

        public FormMain()
        {
            InitializeComponent();
            _db             = new DatabaseService();
            _livreService   = new LivreService(_db);
            _empruntService = new EmpruntService(_db);
            _api            = new OpenLibraryService();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            ChargerLivres();
        }

        // charge tous les livres et reconstruit la grille + les boutons de genre
        private void ChargerLivres()
        {
            try
            {
                _tousLesLivres = _livreService.GetAllLivres();
                CreerBoutonsGenre(_tousLesLivres);
                AfficherCartes(_tousLesLivres);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur de chargement", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // crée les boutons de filtre par genre en haut ("Tous", "Roman", "SF", etc.)
        private void CreerBoutonsGenre(List<Livre> livres)
        {
            flpGenres.Controls.Clear();

            var genres = new List<string> { "Tous" };
            genres.AddRange(livres
                .Select(l => l.Genre)
                .Where(g => !string.IsNullOrWhiteSpace(g))
                .Distinct()
                .OrderBy(g => g));

            foreach (var genre in genres)
            {
                var btn = new Button
                {
                    Text      = genre,
                    Tag       = genre,
                    Height    = 28,
                    AutoSize  = true,
                    FlatStyle = FlatStyle.Flat,
                    Font      = new Font("Segoe UI", 8.5f),
                    Margin    = new Padding(0, 0, 6, 0),
                    Cursor    = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 1;
                btn.Click += BtnGenre_Click;

                AppliquerStyleBoutonGenre(btn, genre == _genreActif);
                flpGenres.Controls.Add(btn);
            }
        }

        private void AppliquerStyleBoutonGenre(Button btn, bool actif)
        {
            if (actif)
            {
                btn.BackColor = Color.FromArgb(41, 128, 185);
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderColor = Color.FromArgb(41, 128, 185);
            }
            else
            {
                btn.BackColor = Color.White;
                btn.ForeColor = Color.FromArgb(70, 70, 70);
                btn.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            }
        }

        private void BtnGenre_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;

            _genreActif = btn.Tag?.ToString() ?? "Tous";

            // met à jour le style de tous les boutons
            foreach (Button b in flpGenres.Controls.OfType<Button>())
                AppliquerStyleBoutonGenre(b, b.Tag?.ToString() == _genreActif);

            FiltrerEtAfficher();
        }

        private void FiltrerEtAfficher()
        {
            var filtre = _tousLesLivres.AsEnumerable();

            if (_genreActif != "Tous")
                filtre = filtre.Where(l => l.Genre == _genreActif);

            string recherche = txtRecherche.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(recherche))
            {
                filtre = filtre.Where(l =>
                    l.Titre.ToLower().Contains(recherche)  ||
                    l.Auteur.ToLower().Contains(recherche) ||
                    l.ISBN.Contains(recherche)             ||
                    l.Genre.ToLower().Contains(recherche));
            }

            AfficherCartes(filtre.ToList());
        }

        // (re)construit toutes les cartes dans le FlowLayoutPanel
        private void AfficherCartes(List<Livre> livres)
        {
            flpLivres.SuspendLayout();
            flpLivres.Controls.Clear();
            _carteSelectionnee = null;

            foreach (var livre in livres)
            {
                var carte = new BookCard(livre);
                carte.Margin = new Padding(8);

                // si une couverture est déjà en BDD on l'utilise directement
                if (livre.Couverture != null && livre.Couverture.Length > 0)
                {
                    try
                    {
                        using var ms = new MemoryStream(livre.Couverture);
                        carte.SetCouverture(Image.FromStream(ms));
                    }
                    catch { }
                }

                carte.CardClicked       += OnCardClicked;
                carte.CardDoubleClicked += OnCardDoubleClicked;
                flpLivres.Controls.Add(carte);
            }

            flpLivres.ResumeLayout();
            lblStatut.Text = $"{livres.Count} livre(s) affiché(s)";

            // charge les couvertures manquantes depuis Open Library en arrière-plan
            _ = ChargerCouverturesDepuisAPI(livres);
        }

        // télécharge les couvertures une par une sans bloquer l'UI
        private async Task ChargerCouverturesDepuisAPI(List<Livre> livres)
        {
            foreach (var livre in livres)
            {
                // déjà en BDD, pas besoin de l'API
                if (livre.Couverture != null && livre.Couverture.Length > 0) continue;

                var carte = flpLivres.Controls.OfType<BookCard>()
                    .FirstOrDefault(c => c.Livre.Id == livre.Id);

                if (carte == null) continue;

                var img = await _api.TelechargerCouverture(livre.ISBN);
                if (img != null)
                    carte.SetCouverture(img);

                // petite pause pour ne pas spammer l'API
                await Task.Delay(80);
            }
        }

        // sélectionne une carte (met en évidence + mémorise le livre)
        private void OnCardClicked(object? sender, Livre livre)
        {
            if (_carteSelectionnee != null)
                _carteSelectionnee.Selectionne = false;

            if (sender is BookCard carte)
            {
                carte.Selectionne  = true;
                _carteSelectionnee = carte;
            }
        }

        // double-clic -> popup de détail avec résumé
        private void OnCardDoubleClicked(object? sender, Livre livre)
        {
            using var f = new FormDetailLivre(livre, _api);
            f.ShowDialog();
        }

        // ── Recherche ─────────────────────────────────────────────────

        private void TxtRecherche_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                FiltrerEtAfficher();
        }

        private void btnRechercher_Click(object sender, EventArgs e) => FiltrerEtAfficher();

        private void btnReinitialiser_Click(object sender, EventArgs e)
        {
            txtRecherche.Clear();
            _genreActif = "Tous";
            ChargerLivres(); // recharge depuis la BDD
        }

        // ── Boutons CRUD ──────────────────────────────────────────────

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            using var f = new FormAjouterLivre(_livreService);
            if (f.ShowDialog() == DialogResult.OK)
                ChargerLivres();
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            var livre = _carteSelectionnee?.Livre;
            if (livre == null)
            {
                MessageBox.Show("Sélectionnez un livre d'abord (un seul clic).", "Aucune sélection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var f = new FormAjouterLivre(_livreService, livre);
            if (f.ShowDialog() == DialogResult.OK)
                ChargerLivres();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            var livre = _carteSelectionnee?.Livre;
            if (livre == null)
            {
                MessageBox.Show("Sélectionnez un livre d'abord.", "Aucune sélection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var rep = MessageBox.Show(
                $"Supprimer « {livre.Titre} » ?\nCette action est irréversible.",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (rep != DialogResult.Yes) return;

            try
            {
                _livreService.SupprimerLivre(livre.Id);
                ChargerLivres();
            }
            catch (Exception ex)
            {
                // peut arriver si le livre a des emprunts liés
                // TODO gérer la suppression en cascade ou avertir plus précisément
                MessageBox.Show($"Impossible de supprimer ce livre.\n\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEmprunt_Click(object sender, EventArgs e)
        {
            var livre = _carteSelectionnee?.Livre;
            if (livre == null)
            {
                MessageBox.Show("Sélectionnez un livre d'abord.", "Aucune sélection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var f = new FormEmprunt(_empruntService, livre);
            if (f.ShowDialog() == DialogResult.OK)
                ChargerLivres();
        }

        private void btnImporter_Click(object sender, EventArgs e)
        {
            using var f = new FormImportMasse(_livreService, _api);
            if (f.ShowDialog() == DialogResult.OK)
                ChargerLivres(); // recharge la grille si des livres ont été ajoutés
        }

        private void btnQuitter_Click(object sender, EventArgs e) => Application.Exit();
    }
}
