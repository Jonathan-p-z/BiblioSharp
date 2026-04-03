namespace BibliothequeApp.Forms
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTop      = new Panel();
            lblNomApp   = new Label();
            txtRecherche= new TextBox();
            btnRechercher   = new Button();
            btnReinitialiser= new Button();

            pnlGenres   = new Panel();
            flpGenres   = new FlowLayoutPanel();

            flpLivres   = new FlowLayoutPanel();

            pnlActions  = new Panel();
            btnAjouter  = new Button();
            btnModifier = new Button();
            btnSupprimer= new Button();
            btnImporter = new Button();
            btnEmprunt  = new Button();
            btnQuitter  = new Button();
            lblStatut   = new Label();

            // ── Barre du haut ────────────────────────────────────────
            pnlTop.Dock      = DockStyle.Top;
            pnlTop.Height    = 65;
            pnlTop.BackColor = Color.White;
            pnlTop.Padding   = new Padding(15, 0, 15, 0);

            // trait séparateur en bas de la barre
            pnlTop.Paint += (s, e) =>
            {
                e.Graphics.DrawLine(
                    new Pen(Color.FromArgb(230, 230, 230), 1),
                    0, pnlTop.Height - 1, pnlTop.Width, pnlTop.Height - 1);
            };

            lblNomApp.Text      = "📚 BiblioSharp";
            lblNomApp.Location  = new Point(15, 18);
            lblNomApp.AutoSize  = true;
            lblNomApp.Font      = new Font("Segoe UI", 14f, FontStyle.Bold);
            lblNomApp.ForeColor = Color.FromArgb(44, 62, 80);

            txtRecherche.Location    = new Point(270, 20);
            txtRecherche.Width       = 380;
            txtRecherche.Height      = 28;
            txtRecherche.Font        = new Font("Segoe UI", 10f);
            txtRecherche.PlaceholderText = "Rechercher un titre, auteur, ISBN...";
            txtRecherche.KeyDown    += TxtRecherche_KeyDown;

            btnRechercher.Text      = "Rechercher";
            btnRechercher.Location  = new Point(662, 19);
            btnRechercher.Size      = new Size(105, 28);
            btnRechercher.BackColor = Color.FromArgb(41, 128, 185);
            btnRechercher.ForeColor = Color.White;
            btnRechercher.FlatStyle = FlatStyle.Flat;
            btnRechercher.FlatAppearance.BorderSize = 0;
            btnRechercher.Font      = new Font("Segoe UI", 9f);
            btnRechercher.Click    += btnRechercher_Click;

            btnReinitialiser.Text      = "✕  Tout afficher";
            btnReinitialiser.Location  = new Point(778, 19);
            btnReinitialiser.Size      = new Size(120, 28);
            btnReinitialiser.FlatStyle = FlatStyle.Flat;
            btnReinitialiser.Font      = new Font("Segoe UI", 9f);
            btnReinitialiser.ForeColor = Color.FromArgb(100, 100, 100);
            btnReinitialiser.Click    += btnReinitialiser_Click;

            pnlTop.Controls.AddRange(new Control[] {
                lblNomApp, txtRecherche, btnRechercher, btnReinitialiser
            });

            // ── Barre de filtres par genre ────────────────────────────
            pnlGenres.Dock      = DockStyle.Top;
            pnlGenres.Height    = 48;
            pnlGenres.BackColor = Color.FromArgb(245, 246, 250);
            pnlGenres.Padding   = new Padding(12, 8, 12, 0);

            flpGenres.Dock          = DockStyle.Fill;
            flpGenres.FlowDirection = FlowDirection.LeftToRight;
            flpGenres.WrapContents  = false;
            flpGenres.AutoScroll    = false;
            flpGenres.BackColor     = Color.Transparent;

            pnlGenres.Controls.Add(flpGenres);

            // ── Zone principale : grille de cartes ────────────────────
            flpLivres.Dock        = DockStyle.Fill;
            flpLivres.AutoScroll  = true;
            flpLivres.BackColor   = Color.FromArgb(245, 246, 250);
            flpLivres.Padding     = new Padding(15, 15, 5, 15);
            flpLivres.FlowDirection = FlowDirection.LeftToRight;
            flpLivres.WrapContents  = true;

            // ── Barre d'actions en bas ────────────────────────────────
            pnlActions.Dock      = DockStyle.Bottom;
            pnlActions.Height    = 52;
            pnlActions.BackColor = Color.White;
            pnlActions.Padding   = new Padding(12, 0, 12, 0);

            pnlActions.Paint += (s, e) =>
            {
                e.Graphics.DrawLine(
                    new Pen(Color.FromArgb(230, 230, 230), 1), 0, 0, pnlActions.Width, 0);
            };

            int bx = 15, by = 12, bh = 30;

            btnAjouter.Text      = "+ Ajouter";
            btnAjouter.Location  = new Point(bx, by);
            btnAjouter.Size      = new Size(100, bh);
            btnAjouter.BackColor = Color.FromArgb(39, 174, 96);
            btnAjouter.ForeColor = Color.White;
            btnAjouter.FlatStyle = FlatStyle.Flat;
            btnAjouter.FlatAppearance.BorderSize = 0;
            btnAjouter.Click    += btnAjouter_Click;

            btnModifier.Text      = "Modifier";
            btnModifier.Location  = new Point(bx + 110, by);
            btnModifier.Size      = new Size(95, bh);
            btnModifier.BackColor = Color.FromArgb(41, 128, 185);
            btnModifier.ForeColor = Color.White;
            btnModifier.FlatStyle = FlatStyle.Flat;
            btnModifier.FlatAppearance.BorderSize = 0;
            btnModifier.Click    += btnModifier_Click;

            btnSupprimer.Text      = "Supprimer";
            btnSupprimer.Location  = new Point(bx + 215, by);
            btnSupprimer.Size      = new Size(95, bh);
            btnSupprimer.BackColor = Color.FromArgb(192, 57, 43);
            btnSupprimer.ForeColor = Color.White;
            btnSupprimer.FlatStyle = FlatStyle.Flat;
            btnSupprimer.FlatAppearance.BorderSize = 0;
            btnSupprimer.Click    += btnSupprimer_Click;

            btnEmprunt.Text      = "Emprunt";
            btnEmprunt.Location  = new Point(bx + 320, by);
            btnEmprunt.Size      = new Size(95, bh);
            btnEmprunt.BackColor = Color.FromArgb(211, 84, 0);
            btnEmprunt.ForeColor = Color.White;
            btnEmprunt.FlatStyle = FlatStyle.Flat;
            btnEmprunt.FlatAppearance.BorderSize = 0;
            btnEmprunt.Click    += btnEmprunt_Click;

            btnImporter.Text      = "⬇ Importer ISBN";
            btnImporter.Location  = new Point(bx + 425, by);
            btnImporter.Size      = new Size(130, bh);
            btnImporter.BackColor = Color.FromArgb(142, 68, 173);
            btnImporter.ForeColor = Color.White;
            btnImporter.FlatStyle = FlatStyle.Flat;
            btnImporter.FlatAppearance.BorderSize = 0;
            btnImporter.Click    += btnImporter_Click;

            btnQuitter.Text      = "Quitter";
            btnQuitter.Location  = new Point(bx + 565, by);
            btnQuitter.Size      = new Size(85, bh);
            btnQuitter.FlatStyle = FlatStyle.Flat;
            btnQuitter.ForeColor = Color.FromArgb(100, 100, 100);
            btnQuitter.Click    += btnQuitter_Click;

            lblStatut.Dock      = DockStyle.Right;
            lblStatut.Width     = 220;
            lblStatut.TextAlign = ContentAlignment.MiddleRight;
            lblStatut.ForeColor = Color.Gray;
            lblStatut.Font      = new Font("Segoe UI", 8.5f);
            lblStatut.Padding   = new Padding(0, 0, 10, 0);

            pnlActions.Controls.AddRange(new Control[] {
                btnAjouter, btnModifier, btnSupprimer, btnEmprunt, btnImporter, btnQuitter, lblStatut
            });

            // ── Form ─────────────────────────────────────────────────
            this.Text         = "BiblioSharp";
            this.Size         = new Size(1150, 720);
            this.MinimumSize  = new Size(900, 600);
            this.StartPosition= FormStartPosition.CenterScreen;
            this.BackColor    = Color.FromArgb(245, 246, 250);
            this.Font         = new Font("Segoe UI", 9f);

            // ordre d'ajout important pour le docking
            this.Controls.Add(flpLivres);
            this.Controls.Add(pnlActions);
            this.Controls.Add(pnlGenres);
            this.Controls.Add(pnlTop);

            this.Load += FormMain_Load;
        }

        private Panel pnlTop, pnlGenres, pnlActions;
        private Label lblNomApp, lblStatut;
        private TextBox txtRecherche;
        private Button btnRechercher, btnReinitialiser;
        private FlowLayoutPanel flpGenres, flpLivres;
        private Button btnAjouter, btnModifier, btnSupprimer, btnEmprunt, btnImporter, btnQuitter;
    }
}
