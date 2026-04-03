namespace BibliothequeApp.Forms
{
    partial class FormDetailLivre
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            picCouverture   = new PictureBox();
            lblTitre        = new Label();
            lblAuteur       = new Label();
            lblInfos        = new Label();
            lblDisponibilite= new Label();
            lblResumeTitre  = new Label();
            lblChargement   = new Label();
            txtResume       = new RichTextBox();
            btnFermer       = new Button();
            pnlSeparateur   = new Panel();

            // couverture à gauche
            picCouverture.Location    = new Point(20, 20);
            picCouverture.Size        = new Size(170, 230);
            picCouverture.SizeMode    = PictureBoxSizeMode.Zoom;
            picCouverture.BackColor   = Color.FromArgb(236, 240, 241);
            picCouverture.BorderStyle = BorderStyle.FixedSingle;

            // titre
            lblTitre.Location = new Point(210, 20);
            lblTitre.Size     = new Size(380, 55);
            lblTitre.Font     = new Font("Segoe UI", 13f, FontStyle.Bold);

            // auteur
            lblAuteur.Location  = new Point(212, 78);
            lblAuteur.Size      = new Size(378, 24);
            lblAuteur.Font      = new Font("Segoe UI", 10f);
            lblAuteur.ForeColor = Color.FromArgb(100, 100, 100);

            // année, genre, rayon, étagère
            lblInfos.Location  = new Point(212, 108);
            lblInfos.Size      = new Size(378, 55);
            lblInfos.Font      = new Font("Segoe UI", 9f);
            lblInfos.ForeColor = Color.FromArgb(130, 130, 130);

            // badge disponible / emprunté
            lblDisponibilite.Location = new Point(212, 168);
            lblDisponibilite.AutoSize = true;
            lblDisponibilite.Font     = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            // séparateur horizontal
            pnlSeparateur.Location  = new Point(20, 265);
            pnlSeparateur.Size      = new Size(572, 1);
            pnlSeparateur.BackColor = Color.FromArgb(220, 220, 220);

            // titre section résumé
            lblResumeTitre.Text     = "Résumé";
            lblResumeTitre.Location = new Point(20, 278);
            lblResumeTitre.AutoSize = true;
            lblResumeTitre.Font     = new Font("Segoe UI", 10f, FontStyle.Bold);

            // label pendant le chargement du résumé
            lblChargement.Text      = "Récupération du résumé en cours...";
            lblChargement.Location  = new Point(20, 305);
            lblChargement.AutoSize  = true;
            lblChargement.ForeColor = Color.Gray;
            lblChargement.Font      = new Font("Segoe UI", 9f, FontStyle.Italic);

            // zone de texte résumé (cachée jusqu'au chargement)
            txtResume.Location    = new Point(20, 305);
            txtResume.Size        = new Size(572, 140);
            txtResume.ReadOnly    = true;
            txtResume.BackColor   = Color.White;
            txtResume.BorderStyle = BorderStyle.None;
            txtResume.Font        = new Font("Segoe UI", 9.5f);
            txtResume.ScrollBars  = RichTextBoxScrollBars.Vertical;
            txtResume.Visible     = false;

            // bouton fermer
            btnFermer.Text      = "Fermer";
            btnFermer.Location  = new Point(472, 460);
            btnFermer.Size      = new Size(120, 32);
            btnFermer.FlatStyle = FlatStyle.Flat;
            btnFermer.FlatAppearance.BorderColor = Color.FromArgb(41, 128, 185);
            btnFermer.ForeColor = Color.FromArgb(41, 128, 185);
            btnFermer.Click    += (s, e) => Close();

            // form
            this.Text            = "Détail du livre";
            this.Size            = new Size(632, 532);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.StartPosition   = FormStartPosition.CenterParent;
            this.BackColor       = Color.White;
            this.Font            = new Font("Segoe UI", 9f);

            this.Controls.AddRange(new Control[] {
                picCouverture, lblTitre, lblAuteur, lblInfos, lblDisponibilite,
                pnlSeparateur, lblResumeTitre, lblChargement, txtResume, btnFermer
            });

            this.Load += FormDetailLivre_Load;
        }

        private PictureBox picCouverture;
        private Label      lblTitre, lblAuteur, lblInfos, lblDisponibilite;
        private Label      lblResumeTitre, lblChargement;
        private RichTextBox txtResume;
        private Button     btnFermer;
        private Panel      pnlSeparateur;
    }
}
