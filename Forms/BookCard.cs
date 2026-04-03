using BibliothequeApp.Models;

namespace BibliothequeApp.Forms
{
    // Carte visuelle d'un livre : couverture + titre + auteur + indicateur de dispo
    // Double-clic -> ouvre le détail avec le résumé
    public partial class BookCard : UserControl
    {
        public Livre Livre { get; }

        public event EventHandler<Livre>? CardClicked;
        public event EventHandler<Livre>? CardDoubleClicked;

        private bool _selectionne = false;
        private bool _survol      = false;

        private static readonly Color BLEU_SELECTION = Color.FromArgb(41, 128, 185);
        private static readonly Color GRIS_BORDURE   = Color.FromArgb(220, 220, 220);
        private static readonly Color BLEU_SURVOL    = Color.FromArgb(174, 214, 241);

        public BookCard(Livre livre)
        {
            InitializeComponent();
            Livre = livre;

            lblTitre.Text  = livre.Titre;
            lblAuteur.Text = livre.Auteur;
            pnlDispo.BackColor = livre.Disponible ? Color.SeaGreen : Color.Crimson;

            // tooltip pour voir le titre entier sans avoir à cliquer
            var tip = new ToolTip();
            tip.SetToolTip(this,            $"{livre.Titre}\n{livre.Auteur}");
            tip.SetToolTip(picCouverture,   $"{livre.Titre}\n{livre.Auteur}");
            tip.SetToolTip(lblTitre,        livre.Titre);

            // double-clic sur la picturebox aussi
            picCouverture.DoubleClick += BookCard_DoubleClick;
            this.DoubleClick          += BookCard_DoubleClick;
        }

        [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
        public bool Selectionne
        {
            get => _selectionne;
            set { _selectionne = value; Invalidate(); }
        }

        // appelé depuis FormMain une fois la couverture téléchargée en async
        public void SetCouverture(Image? img)
        {
            if (InvokeRequired)
                Invoke(() => SetCouverture(img));
            else
                picCouverture.Image = img;
        }

        private void BookCard_Click(object? sender, EventArgs e)
        {
            CardClicked?.Invoke(this, Livre);
        }

        private void BookCard_DoubleClick(object? sender, EventArgs e)
        {
            CardDoubleClicked?.Invoke(this, Livre);
        }

        // effet de survol : bordure bleue claire
        private void BookCard_MouseEnter(object? sender, EventArgs e)
        {
            _survol = true;
            Invalidate();
        }

        private void BookCard_MouseLeave(object? sender, EventArgs e)
        {
            _survol = false;
            Invalidate();
        }

        // bordure bleue si sélectionné, bleue claire au survol, grise sinon
        private void BookCard_Paint(object? sender, PaintEventArgs e)
        {
            Color couleur;
            int epaisseur;

            if (_selectionne)
            {
                couleur   = BLEU_SELECTION;
                epaisseur = 2;
            }
            else if (_survol)
            {
                couleur   = BLEU_SURVOL;
                epaisseur = 2;
            }
            else
            {
                couleur   = GRIS_BORDURE;
                epaisseur = 1;
            }

            using var pen = new Pen(couleur, epaisseur);
            e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
        }
    }
}
