using BibliothequeApp.Helpers;
using BibliothequeApp.Models;
using BibliothequeApp.Services;

namespace BibliothequeApp.Forms
{
    // Formulaire utilisé pour ajouter un livre ET pour le modifier.
    // Si on passe un Livre en paramètre -> mode modification, sinon -> mode ajout.
    public partial class FormAjouterLivre : Form
    {
        private readonly LivreService _livreService;
        private readonly Livre? _livreExistant;
        private byte[]? _couvertureBytes; // null si pas d'image chargée

        // constructeur mode ajout
        public FormAjouterLivre(LivreService livreService)
        {
            InitializeComponent();
            _livreService = livreService;
            _livreExistant = null;
            lblTitreFenetre.Text = "Ajouter un livre";
        }

        // constructeur mode modification - on pré-remplit les champs
        public FormAjouterLivre(LivreService livreService, Livre livre)
        {
            InitializeComponent();
            _livreService = livreService;
            _livreExistant = livre;
            lblTitreFenetre.Text = "Modifier un livre";
            PreRemplirChamps(livre);
        }

        private void PreRemplirChamps(Livre livre)
        {
            txtTitre.Text  = livre.Titre;
            txtAuteur.Text = livre.Auteur;
            txtISBN.Text   = livre.ISBN;
            txtAnnee.Text  = livre.AnneePublication > 0 ? livre.AnneePublication.ToString() : "";
            cmbGenre.Text  = livre.Genre;
            txtRayon.Text  = livre.Rayon;
            txtEtagere.Text = livre.Etagere;
            chkDisponible.Checked = livre.Disponible;

            // si une couverture est déjà en base, on l'affiche
            _couvertureBytes = livre.Couverture;
            if (_couvertureBytes != null && _couvertureBytes.Length > 0)
            {
                try
                {
                    using var ms = new MemoryStream(_couvertureBytes);
                    picCouverture.Image = Image.FromStream(ms);
                }
                catch { /* image corrompue en base, on fait rien */ }
            }
        }

        private void btnChargerImage_Click(object sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title  = "Choisir une image de couverture",
                Filter = "Images (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (dlg.ShowDialog() != DialogResult.OK) return;

            try
            {
                _couvertureBytes = File.ReadAllBytes(dlg.FileName);
                picCouverture.Image = Image.FromFile(dlg.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Impossible de charger l'image.\n\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            // on exclut l'id du livre actuel pour la vérif d'ISBN en mode modif
            int idExclu = _livreExistant?.Id ?? 0;
            bool isbnPris = _livreService.ISBNExiste(txtISBN.Text.Trim(), idExclu);

            string? erreur = ValidationHelper.ValiderLivre(
                txtTitre.Text, txtAuteur.Text, txtISBN.Text, txtAnnee.Text, isbnPris);

            if (erreur != null)
            {
                MessageBox.Show(erreur, "Saisie invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var livre = new Livre
            {
                Titre            = txtTitre.Text.Trim(),
                Auteur           = txtAuteur.Text.Trim(),
                ISBN             = txtISBN.Text.Trim(),
                AnneePublication = string.IsNullOrWhiteSpace(txtAnnee.Text) ? 0 : int.Parse(txtAnnee.Text.Trim()),
                Genre            = cmbGenre.Text.Trim(),
                Rayon            = txtRayon.Text.Trim(),
                Etagere          = txtEtagere.Text.Trim(),
                Disponible       = chkDisponible.Checked,
                Couverture       = _couvertureBytes
            };

            try
            {
                if (_livreExistant == null)
                {
                    _livreService.AjouterLivre(livre);
                    MessageBox.Show("Livre ajouté avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    livre.Id = _livreExistant.Id;
                    _livreService.ModifierLivre(livre);
                    MessageBox.Show("Livre modifié avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'enregistrement.\n\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
