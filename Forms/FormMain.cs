using BibliothequeApp.Models;
using BibliothequeApp.Services;

namespace BibliothequeApp.Forms
{
    // Fenêtre principale : liste les livres, permet de chercher, ajouter, modifier, supprimer
    public partial class FormMain : Form
    {
        private readonly DatabaseService _dbService;
        private readonly LivreService _livreService;
        private readonly EmpruntService _empruntService;

        public FormMain()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            _livreService = new LivreService(_dbService);
            _empruntService = new EmpruntService(_dbService);
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            ConfigurerColonnes();
            ChargerLivres();
        }

        // définit manuellement les colonnes pour éviter que le DataGridView
        // essaie d'afficher le byte[] de la couverture
        private void ConfigurerColonnes()
        {
            dgvLivres.Columns.Clear();
            dgvLivres.Columns.Add(new DataGridViewTextBoxColumn  { Name = "colId",    HeaderText = "ID",      DataPropertyName = "Id",               Width = 50 });
            dgvLivres.Columns.Add(new DataGridViewTextBoxColumn  { Name = "colTitre", HeaderText = "Titre",   DataPropertyName = "Titre",            FillWeight = 25 });
            dgvLivres.Columns.Add(new DataGridViewTextBoxColumn  { Name = "colAuteur",HeaderText = "Auteur",  DataPropertyName = "Auteur",           FillWeight = 20 });
            dgvLivres.Columns.Add(new DataGridViewTextBoxColumn  { Name = "colISBN",  HeaderText = "ISBN",    DataPropertyName = "ISBN",             Width = 130 });
            dgvLivres.Columns.Add(new DataGridViewTextBoxColumn  { Name = "colAnnee", HeaderText = "Année",   DataPropertyName = "AnneePublication", Width = 60 });
            dgvLivres.Columns.Add(new DataGridViewTextBoxColumn  { Name = "colGenre", HeaderText = "Genre",   DataPropertyName = "Genre",            FillWeight = 15 });
            dgvLivres.Columns.Add(new DataGridViewTextBoxColumn  { Name = "colRayon", HeaderText = "Rayon",   DataPropertyName = "Rayon",            Width = 60 });
            dgvLivres.Columns.Add(new DataGridViewTextBoxColumn  { Name = "colEtag",  HeaderText = "Étagère", DataPropertyName = "Etagere",          Width = 65 });
            dgvLivres.Columns.Add(new DataGridViewCheckBoxColumn { Name = "colDispo", HeaderText = "Dispo",   DataPropertyName = "Disponible",       Width = 50 });
            dgvLivres.AutoGenerateColumns = false;
        }

        // recharge la liste selon le filtre et le tri en cours
        private void ChargerLivres()
        {
            try
            {
                List<Livre> livres;
                if (chkDisponibles.Checked)
                    livres = _livreService.GetLivresDisponibles();
                else
                    livres = GetLivresTries();

                AfficherLivres(livres);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur de chargement", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<Livre> GetLivresTries()
        {
            // on mappe le texte du combobox vers le nom de colonne SQL
            string col = cmbTri.SelectedItem?.ToString() switch
            {
                "Auteur" => "auteur",
                "Année"  => "annee_publication",
                "Genre"  => "genre",
                _        => "titre"
            };
            return _livreService.GetLivresTries(col, asc: true);
        }

        private void AfficherLivres(List<Livre> livres)
        {
            // reset du DataSource pour forcer le rafraîchissement
            dgvLivres.DataSource = null;
            dgvLivres.DataSource = livres;
            lblStatut.Text = $"  {livres.Count} livre(s) affiché(s)";
            picCouverture.Image = null;
        }

        private void btnRechercher_Click(object sender, EventArgs e)
        {
            try
            {
                var resultats = _livreService.SearchLivres(txtTitre.Text, txtAuteur.Text, txtGenre.Text, txtISBN.Text);
                AfficherLivres(resultats);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReinitialiser_Click(object sender, EventArgs e)
        {
            txtTitre.Clear();
            txtAuteur.Clear();
            txtGenre.Clear();
            txtISBN.Clear();
            chkDisponibles.Checked = false;
            cmbTri.SelectedIndex = 0;
            ChargerLivres();
        }

        // quand on change le tri ou le filtre, on recharge directement
        private void cmbTri_SelectedIndexChanged(object sender, EventArgs e) => ChargerLivres();
        private void chkDisponibles_CheckedChanged(object sender, EventArgs e) => ChargerLivres();

        // affiche la couverture du livre sélectionné dans la picturebox à droite
        private void dgvLivres_SelectionChanged(object sender, EventArgs e)
        {
            var livre = GetLivreSelectionne();
            if (livre == null || livre.Couverture == null || livre.Couverture.Length == 0)
            {
                picCouverture.Image = null;
                return;
            }

            try
            {
                using var ms = new MemoryStream(livre.Couverture);
                picCouverture.Image = Image.FromStream(ms);
            }
            catch
            {
                // image corrompue ou format non supporté, on affiche rien
                picCouverture.Image = null;
            }
        }

        // double clic sur une ligne = modifier le livre
        private void dgvLivres_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                OuvrirModification();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            using var f = new FormAjouterLivre(_livreService);
            if (f.ShowDialog() == DialogResult.OK)
                ChargerLivres();
        }

        private void btnModifier_Click(object sender, EventArgs e) => OuvrirModification();

        private void OuvrirModification()
        {
            var livre = GetLivreSelectionne();
            if (livre == null)
            {
                MessageBox.Show("Veuillez sélectionner un livre.", "Aucune sélection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var f = new FormAjouterLivre(_livreService, livre);
            if (f.ShowDialog() == DialogResult.OK)
                ChargerLivres();
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            var livre = GetLivreSelectionne();
            if (livre == null)
            {
                MessageBox.Show("Veuillez sélectionner un livre.", "Aucune sélection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // demande de confirmation avant de supprimer (irréversible)
            var rep = MessageBox.Show(
                $"Supprimer « {livre.Titre} » ?\n\nCette action est irréversible.",
                "Confirmer la suppression",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (rep != DialogResult.Yes) return;

            try
            {
                _livreService.SupprimerLivre(livre.Id);
                ChargerLivres();
            }
            catch (Exception ex)
            {
                // peut arriver si le livre est lié à des emprunts en cours
                // TODO gérer ce cas proprement (cascade ou message plus précis)
                MessageBox.Show($"Impossible de supprimer ce livre.\n\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEmprunt_Click(object sender, EventArgs e)
        {
            var livre = GetLivreSelectionne();
            if (livre == null)
            {
                MessageBox.Show("Veuillez sélectionner un livre.", "Aucune sélection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var f = new FormEmprunt(_empruntService, livre);
            if (f.ShowDialog() == DialogResult.OK)
                ChargerLivres();
        }

        private void btnQuitter_Click(object sender, EventArgs e) => Application.Exit();

        // retourne le Livre correspondant à la ligne sélectionnée, ou null
        private Livre? GetLivreSelectionne()
        {
            if (dgvLivres.SelectedRows.Count == 0) return null;
            return dgvLivres.SelectedRows[0].DataBoundItem as Livre;
        }
    }
}
