using BibliothequeApp.Helpers;
using BibliothequeApp.Models;
using BibliothequeApp.Services;

namespace BibliothequeApp.Forms
{
    // Gestion des emprunts pour un livre donné.
    // Si le livre est dispo -> formulaire d'emprunt
    // Si le livre est déjà emprunté -> infos + bouton retour
    public partial class FormEmprunt : Form
    {
        private readonly EmpruntService _empruntService;
        private readonly Livre _livre;
        private Emprunt? _empruntActif; // l'emprunt en cours, chargé depuis la BDD

        public FormEmprunt(EmpruntService empruntService, Livre livre)
        {
            InitializeComponent();
            _empruntService = empruntService;
            _livre = livre;
        }

        private void FormEmprunt_Load(object sender, EventArgs e)
        {
            lblValTitre.Text  = _livre.Titre;
            lblValAuteur.Text = _livre.Auteur;

            if (_livre.Disponible)
            {
                lblValStatut.Text = "Disponible";
                lblValStatut.ForeColor = Color.SeaGreen;
                grpEmprunt.Visible = true;
                grpRetour.Visible  = false;
            }
            else
            {
                lblValStatut.Text = "Emprunté";
                lblValStatut.ForeColor = Color.Crimson;
                grpEmprunt.Visible = false;
                grpRetour.Visible  = true;
                ChargerEmpruntActif();
            }
        }

        private void ChargerEmpruntActif()
        {
            try
            {
                _empruntActif = _empruntService.GetEmpruntActif(_livre.Id);

                if (_empruntActif == null)
                {
                    // cas bizarre : livre marqué indisponible mais pas d'emprunt en base
                    // TODO peut-être afficher un avertissement plus visible ici
                    lblValEmprunteur.Text = "Inconnu";
                    lblValDatePrevue.Text = "Inconnue";
                    return;
                }

                lblValEmprunteur.Text = _empruntActif.EmprunteurNom;
                lblValDatePrevue.Text = _empruntActif.DateRetourPrevue.ToString("dd/MM/yyyy");

                if (_empruntActif.DateRetourPrevue.Date < DateTime.Today)
                {
                    lblValDatePrevue.ForeColor = Color.Crimson;
                    lblValDatePrevue.Text += "  ⚠ En retard !";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement de l'emprunt.\n\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEnregistrerEmprunt_Click(object sender, EventArgs e)
        {
            string? erreur = ValidationHelper.ValiderEmprunt(txtEmprunteur.Text, dtpDateRetour.Value);
            if (erreur != null)
            {
                MessageBox.Show(erreur, "Saisie invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var emprunt = new Emprunt
            {
                LivreId          = _livre.Id,
                EmprunteurNom    = txtEmprunteur.Text.Trim(),
                DateEmprunt      = DateTime.Today,
                DateRetourPrevue = dtpDateRetour.Value.Date
            };

            try
            {
                _empruntService.EnregistrerEmprunt(emprunt);
                MessageBox.Show(
                    $"Emprunt enregistré pour {emprunt.EmprunteurNom}.\nRetour prévu le {emprunt.DateRetourPrevue:dd/MM/yyyy}.",
                    "Emprunt enregistré", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'enregistrement.\n\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEnregistrerRetour_Click(object sender, EventArgs e)
        {
            if (_empruntActif == null)
            {
                MessageBox.Show("Aucun emprunt actif trouvé pour ce livre.", "Hmm...",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var rep = MessageBox.Show(
                $"Confirmer le retour de « {_livre.Titre} » par {_empruntActif.EmprunteurNom} ?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (rep != DialogResult.Yes) return;

            try
            {
                _empruntService.EnregistrerRetour(_empruntActif.Id, _livre.Id);
                MessageBox.Show("Retour enregistré.", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du retour.\n\n{ex.Message}",
                    "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
