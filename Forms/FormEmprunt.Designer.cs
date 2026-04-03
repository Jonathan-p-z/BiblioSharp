namespace BibliothequeApp.Forms
{
    partial class FormEmprunt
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

            this.lblTitreFenetre     = new Label();
            this.grpInfoLivre        = new GroupBox();
            this.lblTitreLivre       = new Label();
            this.lblValTitre         = new Label();
            this.lblAuteurLivre      = new Label();
            this.lblValAuteur        = new Label();
            this.lblStatutLivre      = new Label();
            this.lblValStatut        = new Label();

            this.grpEmprunt          = new GroupBox();
            this.lblEmprunteur       = new Label();
            this.txtEmprunteur       = new TextBox();
            this.lblDateRetour       = new Label();
            this.dtpDateRetour       = new DateTimePicker();
            this.btnEnregistrerEmprunt = new Button();

            this.grpRetour           = new GroupBox();
            this.lblInfoEmprunteur   = new Label();
            this.lblValEmprunteur    = new Label();
            this.lblInfoDatePrevue   = new Label();
            this.lblValDatePrevue    = new Label();
            this.btnEnregistrerRetour = new Button();

            this.btnFermer           = new Button();

            // ── Titre fenêtre ─────────────────────────────────────────
            this.lblTitreFenetre.Dock      = DockStyle.Top;
            this.lblTitreFenetre.Height    = 40;
            this.lblTitreFenetre.Text      = "Gestion de l'emprunt";
            this.lblTitreFenetre.Font      = new Font("Segoe UI", 12f, FontStyle.Bold);
            this.lblTitreFenetre.TextAlign = ContentAlignment.MiddleCenter;
            this.lblTitreFenetre.BackColor = Color.DarkOrange;
            this.lblTitreFenetre.ForeColor = Color.White;

            // ── GroupBox infos livre ──────────────────────────────────
            this.grpInfoLivre.Text     = "Informations du livre";
            this.grpInfoLivre.Location = new Point(15, 55);
            this.grpInfoLivre.Size     = new Size(450, 100);

            this.lblTitreLivre.Text     = "Titre :";
            this.lblTitreLivre.Location = new Point(10, 25);
            this.lblTitreLivre.AutoSize = true;
            this.lblValTitre.Location   = new Point(80, 25);
            this.lblValTitre.AutoSize   = true;
            this.lblValTitre.Font       = new Font("Segoe UI", 9f, FontStyle.Bold);
            this.lblValTitre.MaximumSize = new Size(350, 0);
            this.lblValTitre.AutoEllipsis = true;

            this.lblAuteurLivre.Text     = "Auteur :";
            this.lblAuteurLivre.Location = new Point(10, 55);
            this.lblAuteurLivre.AutoSize = true;
            this.lblValAuteur.Location   = new Point(80, 55);
            this.lblValAuteur.AutoSize   = true;

            this.lblStatutLivre.Text     = "Statut :";
            this.lblStatutLivre.Location = new Point(10, 75);
            this.lblStatutLivre.AutoSize = true;
            this.lblValStatut.Location   = new Point(80, 75);
            this.lblValStatut.AutoSize   = true;
            this.lblValStatut.Font       = new Font("Segoe UI", 9f, FontStyle.Bold);

            this.grpInfoLivre.Controls.AddRange(new Control[] {
                lblTitreLivre, lblValTitre,
                lblAuteurLivre, lblValAuteur,
                lblStatutLivre, lblValStatut
            });

            // ── GroupBox Emprunt (visible si disponible) ──────────────
            this.grpEmprunt.Text     = "Enregistrer un emprunt";
            this.grpEmprunt.Location = new Point(15, 165);
            this.grpEmprunt.Size     = new Size(450, 110);

            this.lblEmprunteur.Text     = "Nom de l'emprunteur :";
            this.lblEmprunteur.Location = new Point(10, 30);
            this.lblEmprunteur.AutoSize = true;
            this.txtEmprunteur.Location = new Point(170, 27);
            this.txtEmprunteur.Width    = 260;

            this.lblDateRetour.Text     = "Date de retour prévue :";
            this.lblDateRetour.Location = new Point(10, 65);
            this.lblDateRetour.AutoSize = true;
            this.dtpDateRetour.Location = new Point(170, 62);
            this.dtpDateRetour.Width    = 200;
            this.dtpDateRetour.MinDate  = DateTime.Today.AddDays(1);
            this.dtpDateRetour.Value    = DateTime.Today.AddDays(14);
            this.dtpDateRetour.Format   = DateTimePickerFormat.Short;

            this.btnEnregistrerEmprunt.Text      = "Enregistrer l'emprunt";
            this.btnEnregistrerEmprunt.Location  = new Point(10, 90);
            this.btnEnregistrerEmprunt.Width     = 160;
            this.btnEnregistrerEmprunt.Height    = 28;
            this.btnEnregistrerEmprunt.BackColor = Color.DarkOrange;
            this.btnEnregistrerEmprunt.ForeColor = Color.White;
            this.btnEnregistrerEmprunt.FlatStyle = FlatStyle.Flat;
            this.btnEnregistrerEmprunt.Click    += new EventHandler(this.btnEnregistrerEmprunt_Click);

            this.grpEmprunt.Controls.AddRange(new Control[] {
                lblEmprunteur, txtEmprunteur,
                lblDateRetour, dtpDateRetour,
                btnEnregistrerEmprunt
            });

            // ── GroupBox Retour (visible si non disponible) ───────────
            this.grpRetour.Text     = "Retour du livre";
            this.grpRetour.Location = new Point(15, 165);
            this.grpRetour.Size     = new Size(450, 110);

            this.lblInfoEmprunteur.Text     = "Emprunté par :";
            this.lblInfoEmprunteur.Location = new Point(10, 30);
            this.lblInfoEmprunteur.AutoSize = true;
            this.lblValEmprunteur.Location   = new Point(120, 30);
            this.lblValEmprunteur.AutoSize   = true;
            this.lblValEmprunteur.Font       = new Font("Segoe UI", 9f, FontStyle.Bold);

            this.lblInfoDatePrevue.Text     = "Retour prévu le :";
            this.lblInfoDatePrevue.Location = new Point(10, 60);
            this.lblInfoDatePrevue.AutoSize = true;
            this.lblValDatePrevue.Location   = new Point(120, 60);
            this.lblValDatePrevue.AutoSize   = true;

            this.btnEnregistrerRetour.Text      = "Retour du livre";
            this.btnEnregistrerRetour.Location  = new Point(10, 85);
            this.btnEnregistrerRetour.Width     = 140;
            this.btnEnregistrerRetour.Height    = 28;
            this.btnEnregistrerRetour.BackColor = Color.SeaGreen;
            this.btnEnregistrerRetour.ForeColor = Color.White;
            this.btnEnregistrerRetour.FlatStyle = FlatStyle.Flat;
            this.btnEnregistrerRetour.Click    += new EventHandler(this.btnEnregistrerRetour_Click);

            this.grpRetour.Controls.AddRange(new Control[] {
                lblInfoEmprunteur, lblValEmprunteur,
                lblInfoDatePrevue, lblValDatePrevue,
                btnEnregistrerRetour
            });

            // ── Bouton Fermer ─────────────────────────────────────────
            this.btnFermer.Text      = "Fermer";
            this.btnFermer.Location  = new Point(350, 290);
            this.btnFermer.Width     = 115;
            this.btnFermer.Height    = 30;
            this.btnFermer.FlatStyle = FlatStyle.Flat;
            this.btnFermer.Click    += new EventHandler(this.btnFermer_Click);

            // ── Formulaire ────────────────────────────────────────────
            this.Text            = "Emprunt";
            this.Size            = new Size(500, 370);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.StartPosition   = FormStartPosition.CenterParent;
            this.Font            = new Font("Segoe UI", 9f);

            this.Controls.AddRange(new Control[] {
                lblTitreFenetre,
                grpInfoLivre,
                grpEmprunt,
                grpRetour,
                btnFermer
            });

            this.Load += new EventHandler(this.FormEmprunt_Load);
        }

        // Champs
        private Label        lblTitreFenetre;
        private GroupBox     grpInfoLivre;
        private Label        lblTitreLivre, lblValTitre;
        private Label        lblAuteurLivre, lblValAuteur;
        private Label        lblStatutLivre, lblValStatut;
        private GroupBox     grpEmprunt;
        private Label        lblEmprunteur, lblDateRetour;
        private TextBox      txtEmprunteur;
        private DateTimePicker dtpDateRetour;
        private Button       btnEnregistrerEmprunt;
        private GroupBox     grpRetour;
        private Label        lblInfoEmprunteur, lblValEmprunteur;
        private Label        lblInfoDatePrevue, lblValDatePrevue;
        private Button       btnEnregistrerRetour;
        private Button       btnFermer;
    }
}
