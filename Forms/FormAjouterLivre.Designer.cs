namespace BibliothequeApp.Forms
{
    partial class FormAjouterLivre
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

            // Déclarations
            this.lblTitre       = new Label();
            this.txtTitre       = new TextBox();
            this.lblAuteur      = new Label();
            this.txtAuteur      = new TextBox();
            this.lblISBN        = new Label();
            this.txtISBN        = new TextBox();
            this.lblAnnee       = new Label();
            this.txtAnnee       = new TextBox();
            this.lblGenre       = new Label();
            this.cmbGenre       = new ComboBox();
            this.lblRayon       = new Label();
            this.txtRayon       = new TextBox();
            this.lblEtagere     = new Label();
            this.txtEtagere     = new TextBox();
            this.chkDisponible  = new CheckBox();
            this.picCouverture  = new PictureBox();
            this.btnChargerImage= new Button();
            this.btnEnregistrer = new Button();
            this.btnAnnuler     = new Button();
            this.lblTitreFenetre= new Label();

            // ── Titre fenêtre ─────────────────────────────────────────
            this.lblTitreFenetre.Dock      = DockStyle.Top;
            this.lblTitreFenetre.Height    = 40;
            this.lblTitreFenetre.Font      = new Font("Segoe UI", 12f, FontStyle.Bold);
            this.lblTitreFenetre.TextAlign = ContentAlignment.MiddleCenter;
            this.lblTitreFenetre.BackColor = Color.SteelBlue;
            this.lblTitreFenetre.ForeColor = Color.White;

            // ── Champ Titre ───────────────────────────────────────────
            this.lblTitre.Text     = "Titre *";
            this.lblTitre.Location = new Point(20, 60);
            this.lblTitre.AutoSize = true;
            this.txtTitre.Location = new Point(140, 57);
            this.txtTitre.Width    = 280;

            // ── Champ Auteur ──────────────────────────────────────────
            this.lblAuteur.Text     = "Auteur *";
            this.lblAuteur.Location = new Point(20, 95);
            this.lblAuteur.AutoSize = true;
            this.txtAuteur.Location = new Point(140, 92);
            this.txtAuteur.Width    = 280;

            // ── Champ ISBN ────────────────────────────────────────────
            this.lblISBN.Text     = "ISBN * (10 ou 13 chiffres)";
            this.lblISBN.Location = new Point(20, 130);
            this.lblISBN.AutoSize = true;
            this.txtISBN.Location = new Point(220, 127);
            this.txtISBN.Width    = 200;

            // ── Champ Année ───────────────────────────────────────────
            this.lblAnnee.Text     = "Année de publication";
            this.lblAnnee.Location = new Point(20, 165);
            this.lblAnnee.AutoSize = true;
            this.txtAnnee.Location = new Point(220, 162);
            this.txtAnnee.Width    = 80;

            // ── Champ Genre ───────────────────────────────────────────
            this.lblGenre.Text     = "Genre";
            this.lblGenre.Location = new Point(20, 200);
            this.lblGenre.AutoSize = true;
            this.cmbGenre.Location = new Point(140, 197);
            this.cmbGenre.Width    = 200;
            this.cmbGenre.DropDownStyle = ComboBoxStyle.DropDown;
            this.cmbGenre.Items.AddRange(new object[] {
                "Roman", "Science-fiction", "Fantastique", "Policier",
                "Histoire", "Biographie", "BD", "Manga",
                "Informatique", "Sciences", "Art", "Philosophie",
                "Jeunesse", "Poésie", "Théâtre", "Autre"
            });

            // ── Champ Rayon ───────────────────────────────────────────
            this.lblRayon.Text     = "Rayon";
            this.lblRayon.Location = new Point(20, 235);
            this.lblRayon.AutoSize = true;
            this.txtRayon.Location = new Point(140, 232);
            this.txtRayon.Width    = 80;

            // ── Champ Étagère ─────────────────────────────────────────
            this.lblEtagere.Text     = "Étagère";
            this.lblEtagere.Location = new Point(240, 235);
            this.lblEtagere.AutoSize = true;
            this.txtEtagere.Location = new Point(295, 232);
            this.txtEtagere.Width    = 80;

            // ── CheckBox Disponible ───────────────────────────────────
            this.chkDisponible.Text     = "Disponible";
            this.chkDisponible.Location = new Point(20, 270);
            this.chkDisponible.AutoSize = true;
            this.chkDisponible.Checked  = true;

            // ── PictureBox Couverture ─────────────────────────────────
            this.picCouverture.Location    = new Point(460, 57);
            this.picCouverture.Size        = new Size(130, 170);
            this.picCouverture.SizeMode    = PictureBoxSizeMode.Zoom;
            this.picCouverture.BorderStyle = BorderStyle.FixedSingle;
            this.picCouverture.BackColor   = Color.White;

            // ── Bouton Charger Image ──────────────────────────────────
            this.btnChargerImage.Text     = "Charger une image...";
            this.btnChargerImage.Location = new Point(460, 237);
            this.btnChargerImage.Width    = 130;
            this.btnChargerImage.FlatStyle = FlatStyle.Flat;
            this.btnChargerImage.Click   += new EventHandler(this.btnChargerImage_Click);

            // ── Boutons Enregistrer / Annuler ─────────────────────────
            this.btnEnregistrer.Text      = "Enregistrer";
            this.btnEnregistrer.Location  = new Point(140, 310);
            this.btnEnregistrer.Width     = 120;
            this.btnEnregistrer.Height    = 32;
            this.btnEnregistrer.BackColor = Color.SeaGreen;
            this.btnEnregistrer.ForeColor = Color.White;
            this.btnEnregistrer.FlatStyle = FlatStyle.Flat;
            this.btnEnregistrer.Click    += new EventHandler(this.btnEnregistrer_Click);

            this.btnAnnuler.Text      = "Annuler";
            this.btnAnnuler.Location  = new Point(275, 310);
            this.btnAnnuler.Width     = 100;
            this.btnAnnuler.Height    = 32;
            this.btnAnnuler.FlatStyle = FlatStyle.Flat;
            this.btnAnnuler.Click    += new EventHandler(this.btnAnnuler_Click);

            // ── Formulaire ────────────────────────────────────────────
            this.Text            = "Livre";
            this.Size            = new Size(630, 400);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.StartPosition   = FormStartPosition.CenterParent;
            this.Font            = new Font("Segoe UI", 9f);

            this.Controls.AddRange(new Control[] {
                lblTitreFenetre,
                lblTitre, txtTitre,
                lblAuteur, txtAuteur,
                lblISBN, txtISBN,
                lblAnnee, txtAnnee,
                lblGenre, cmbGenre,
                lblRayon, txtRayon,
                lblEtagere, txtEtagere,
                chkDisponible,
                picCouverture, btnChargerImage,
                btnEnregistrer, btnAnnuler
            });
        }

        // Champs
        private Label    lblTitreFenetre;
        private Label    lblTitre, lblAuteur, lblISBN, lblAnnee, lblGenre, lblRayon, lblEtagere;
        private TextBox  txtTitre, txtAuteur, txtISBN, txtAnnee, txtRayon, txtEtagere;
        private ComboBox cmbGenre;
        private CheckBox chkDisponible;
        private PictureBox picCouverture;
        private Button   btnChargerImage, btnEnregistrer, btnAnnuler;
    }
}
