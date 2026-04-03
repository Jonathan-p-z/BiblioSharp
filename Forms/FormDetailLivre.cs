using BibliothequeApp.Models;
using BibliothequeApp.Services;

namespace BibliothequeApp.Forms
{
    // Popup de détail d'un livre : infos complètes + résumé récupéré depuis Open Library
    public partial class FormDetailLivre : Form
    {
        private readonly Livre _livre;
        private readonly OpenLibraryService _api;

        public FormDetailLivre(Livre livre, OpenLibraryService api)
        {
            InitializeComponent();
            _livre = livre;
            _api   = api;
        }

        private async void FormDetailLivre_Load(object sender, EventArgs e)
        {
            lblTitre.Text  = _livre.Titre;
            lblAuteur.Text = _livre.Auteur;

            string annee = _livre.AnneePublication > 0 ? _livre.AnneePublication.ToString() : "Année inconnue";
            lblInfos.Text = $"{annee}  •  {_livre.Genre}\nRayon {_livre.Rayon}  —  Étagère {_livre.Etagere}\nISBN : {_livre.ISBN}";

            lblDisponibilite.Text      = _livre.Disponible ? "● Disponible" : "● Actuellement emprunté";
            lblDisponibilite.ForeColor = _livre.Disponible ? Color.SeaGreen : Color.Crimson;

            // couverture : depuis la BDD si stockée, sinon depuis l'API
            if (_livre.Couverture != null && _livre.Couverture.Length > 0)
            {
                try
                {
                    using var ms = new MemoryStream(_livre.Couverture);
                    picCouverture.Image = Image.FromStream(ms);
                }
                catch { }
            }
            else
            {
                var img = await _api.TelechargerCouverture(_livre.ISBN);
                if (img != null) picCouverture.Image = img;
            }

            // résumé en async, on affiche le texte quand c'est prêt
            string resume = await _api.GetResume(_livre.ISBN);
            lblChargement.Visible = false;
            txtResume.Text        = resume;
            txtResume.Visible     = true;
        }
    }
}
