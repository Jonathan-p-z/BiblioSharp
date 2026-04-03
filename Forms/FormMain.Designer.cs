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
            this.components = new System.ComponentModel.Container();

            //  Déclarations
            this.pnlRecherche    = new Panel();
            this.lblTitre        = new Label();
            this.txtTitre        = new TextBox();
            this.lblAuteur       = new Label();
            this.txtAuteur       = new TextBox();
            this.lblGenre        = new Label();
            this.txtGenre        = new TextBox();
            this.lblISBN         = new Label();
            this.txtISBN         = new TextBox();
            this.btnRechercher   = new Button();
            this.btnReinitialiser = new Button();

            this.pnlFiltre       = new Panel();
            this.lblTri          = new Label();
            this.cmbTri          = new ComboBox();
            this.chkDisponibles  = new CheckBox();

            this.dgvLivres       = new DataGridView();
            this.pnlCouverture   = new Panel();
            this.picCouverture   = new PictureBox();
            this.lblTitreCouverture = new Label();

            this.pnlBoutons      = new Panel();
            this.btnAjouter      = new Button();
            this.btnModifier     = new Button();
            this.btnSupprimer    = new Button();
            this.btnEmprunt      = new Button();
            this.btnQuitter      = new Button();

            this.lblStatut       = new Label();

            // Panel Recherche
            this.pnlRecherche.SuspendLayout();
            this.pnlRecherche.BackColor = Color.WhiteSmoke;
            this.pnlRecherche.BorderStyle = BorderStyle.FixedSingle;
            this.pnlRecherche.Dock = DockStyle.Top;
            this.pnlRecherche.Height = 60;
            this.pnlRecherche.Padding = new Padding(8, 8, 8, 4);

            // Titre
            this.lblTitre.Text = "Titre :";
            this.lblTitre.Location = new Point(10, 20);
            this.lblTitre.AutoSize = true;

            this.txtTitre.Location = new Point(50, 16);
            this.txtTitre.Width = 160;

            // Auteur
            this.lblAuteur.Text = "Auteur :";
            this.lblAuteur.Location = new Point(225, 20);
            this.lblAuteur.AutoSize = true;

            this.txtAuteur.Location = new Point(275, 16);
            this.txtAuteur.Width = 160;

            // Genre
            this.lblGenre.Text = "Genre :";
            this.lblGenre.Location = new Point(445, 20);
            this.lblGenre.AutoSize = true;

            this.txtGenre.Location = new Point(493, 16);
            this.txtGenre.Width = 120;

            // ISBN
            this.lblISBN.Text = "ISBN :";
            this.lblISBN.Location = new Point(625, 20);
            this.lblISBN.AutoSize = true;

            this.txtISBN.Location = new Point(665, 16);
            this.txtISBN.Width = 130;

            // Boutons recherche
            this.btnRechercher.Text = "Rechercher";
            this.btnRechercher.Location = new Point(810, 14);
            this.btnRechercher.Width = 100;
            this.btnRechercher.BackColor = Color.SteelBlue;
            this.btnRechercher.ForeColor = Color.White;
            this.btnRechercher.FlatStyle = FlatStyle.Flat;
            this.btnRechercher.Click += new EventHandler(this.btnRechercher_Click);

            this.btnReinitialiser.Text = "Réinitialiser";
            this.btnReinitialiser.Location = new Point(920, 14);
            this.btnReinitialiser.Width = 100;
            this.btnReinitialiser.FlatStyle = FlatStyle.Flat;
            this.btnReinitialiser.Click += new EventHandler(this.btnReinitialiser_Click);

            this.pnlRecherche.Controls.AddRange(new Control[] {
                lblTitre, txtTitre, lblAuteur, txtAuteur,
                lblGenre, txtGenre, lblISBN, txtISBN,
                btnRechercher, btnReinitialiser
            });

            // Panel Filtre/Tri
            this.pnlFiltre.BackColor = Color.FromArgb(240, 240, 240);
            this.pnlFiltre.BorderStyle = BorderStyle.FixedSingle;
            this.pnlFiltre.Dock = DockStyle.Top;
            this.pnlFiltre.Height = 38;
            this.pnlFiltre.Padding = new Padding(8, 6, 8, 4);

            this.lblTri.Text = "Trier par :";
            this.lblTri.Location = new Point(10, 10);
            this.lblTri.AutoSize = true;

            this.cmbTri.Location = new Point(75, 7);
            this.cmbTri.Width = 150;
            this.cmbTri.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTri.Items.AddRange(new object[] { "Titre", "Auteur", "Année", "Genre" });
            this.cmbTri.SelectedIndex = 0;
            this.cmbTri.SelectedIndexChanged += new EventHandler(this.cmbTri_SelectedIndexChanged);

            this.chkDisponibles.Text = "Disponibles uniquement";
            this.chkDisponibles.Location = new Point(240, 9);
            this.chkDisponibles.AutoSize = true;
            this.chkDisponibles.CheckedChanged += new EventHandler(this.chkDisponibles_CheckedChanged);

            this.pnlFiltre.Controls.AddRange(new Control[] { lblTri, cmbTri, chkDisponibles });

            // DataGridView
            this.dgvLivres.Dock = DockStyle.Fill;
            this.dgvLivres.ReadOnly = true;
            this.dgvLivres.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvLivres.MultiSelect = false;
            this.dgvLivres.AllowUserToAddRows = false;
            this.dgvLivres.AllowUserToDeleteRows = false;
            this.dgvLivres.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLivres.BackgroundColor = Color.White;
            this.dgvLivres.BorderStyle = BorderStyle.None;
            this.dgvLivres.RowHeadersVisible = false;
            this.dgvLivres.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            this.dgvLivres.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
            this.dgvLivres.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvLivres.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.dgvLivres.CellDoubleClick += new DataGridViewCellEventHandler(this.dgvLivres_CellDoubleClick);
            this.dgvLivres.SelectionChanged += new EventHandler(this.dgvLivres_SelectionChanged);

            // Panel Couverture (droite) 
            this.pnlCouverture.Dock = DockStyle.Right;
            this.pnlCouverture.Width = 160;
            this.pnlCouverture.BorderStyle = BorderStyle.FixedSingle;
            this.pnlCouverture.BackColor = Color.WhiteSmoke;
            this.pnlCouverture.Padding = new Padding(8);

            this.lblTitreCouverture.Text = "Couverture";
            this.lblTitreCouverture.Dock = DockStyle.Top;
            this.lblTitreCouverture.TextAlign = ContentAlignment.MiddleCenter;
            this.lblTitreCouverture.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.lblTitreCouverture.Height = 24;

            this.picCouverture.Dock = DockStyle.Fill;
            this.picCouverture.SizeMode = PictureBoxSizeMode.Zoom;
            this.picCouverture.BackColor = Color.White;
            this.picCouverture.BorderStyle = BorderStyle.FixedSingle;

            this.pnlCouverture.Controls.Add(picCouverture);
            this.pnlCouverture.Controls.Add(lblTitreCouverture);

            // Panel Boutons (bas)
            this.pnlBoutons.BackColor = Color.WhiteSmoke;
            this.pnlBoutons.BorderStyle = BorderStyle.FixedSingle;
            this.pnlBoutons.Dock = DockStyle.Bottom;
            this.pnlBoutons.Height = 50;

            this.btnAjouter.Text = "Ajouter";
            this.btnAjouter.Location = new Point(10, 11);
            this.btnAjouter.Width = 100;
            this.btnAjouter.BackColor = Color.SeaGreen;
            this.btnAjouter.ForeColor = Color.White;
            this.btnAjouter.FlatStyle = FlatStyle.Flat;
            this.btnAjouter.Click += new EventHandler(this.btnAjouter_Click);

            this.btnModifier.Text = "Modifier";
            this.btnModifier.Location = new Point(120, 11);
            this.btnModifier.Width = 100;
            this.btnModifier.BackColor = Color.SteelBlue;
            this.btnModifier.ForeColor = Color.White;
            this.btnModifier.FlatStyle = FlatStyle.Flat;
            this.btnModifier.Click += new EventHandler(this.btnModifier_Click);

            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.Location = new Point(230, 11);
            this.btnSupprimer.Width = 100;
            this.btnSupprimer.BackColor = Color.Crimson;
            this.btnSupprimer.ForeColor = Color.White;
            this.btnSupprimer.FlatStyle = FlatStyle.Flat;
            this.btnSupprimer.Click += new EventHandler(this.btnSupprimer_Click);

            this.btnEmprunt.Text = "Gérer l'emprunt";
            this.btnEmprunt.Location = new Point(340, 11);
            this.btnEmprunt.Width = 130;
            this.btnEmprunt.BackColor = Color.DarkOrange;
            this.btnEmprunt.ForeColor = Color.White;
            this.btnEmprunt.FlatStyle = FlatStyle.Flat;
            this.btnEmprunt.Click += new EventHandler(this.btnEmprunt_Click);

            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.Location = new Point(480, 11);
            this.btnQuitter.Width = 90;
            this.btnQuitter.FlatStyle = FlatStyle.Flat;
            this.btnQuitter.Click += new EventHandler(this.btnQuitter_Click);

            this.pnlBoutons.Controls.AddRange(new Control[] {
                btnAjouter, btnModifier, btnSupprimer, btnEmprunt, btnQuitter
            });

            // Label statut 
            this.lblStatut.Dock = DockStyle.Bottom;
            this.lblStatut.Height = 22;
            this.lblStatut.BackColor = Color.FromArgb(220, 220, 220);
            this.lblStatut.TextAlign = ContentAlignment.MiddleLeft;
            this.lblStatut.Padding = new Padding(5, 0, 0, 0);
            this.lblStatut.Font = new Font("Segoe UI", 8.5f);

            // Panel central (grille + couverture) 
            var pnlCentre = new Panel();
            pnlCentre.Dock = DockStyle.Fill;
            pnlCentre.Controls.Add(dgvLivres);
            pnlCentre.Controls.Add(pnlCouverture);

            //Formulaire principal
            this.Text = "BiblioSharp — Gestion de bibliothèque";
            this.Size = new Size(1100, 680);
            this.MinimumSize = new Size(900, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9f);

            this.Controls.Add(pnlCentre);
            this.Controls.Add(pnlBoutons);
            this.Controls.Add(lblStatut);
            this.Controls.Add(pnlFiltre);
            this.Controls.Add(pnlRecherche);

            this.pnlRecherche.ResumeLayout(false);
            this.Load += new EventHandler(this.FormMain_Load);
        }

        // Champs
        private Panel pnlRecherche;
        private Panel pnlFiltre;
        private Panel pnlBoutons;
        private Panel pnlCouverture;
        private Label lblTitre, lblAuteur, lblGenre, lblISBN;
        private TextBox txtTitre, txtAuteur, txtGenre, txtISBN;
        private Button btnRechercher, btnReinitialiser;
        private Label lblTri;
        private ComboBox cmbTri;
        private CheckBox chkDisponibles;
        private DataGridView dgvLivres;
        private PictureBox picCouverture;
        private Label lblTitreCouverture;
        private Button btnAjouter, btnModifier, btnSupprimer, btnEmprunt, btnQuitter;
        private Label lblStatut;
    }
}
