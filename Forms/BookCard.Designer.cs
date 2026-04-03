namespace BibliothequeApp.Forms
{
    partial class BookCard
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
            picCouverture = new PictureBox();
            lblTitre      = new Label();
            lblAuteur     = new Label();
            pnlDispo      = new Panel();

            // couverture
            picCouverture.Location  = new Point(17, 12);
            picCouverture.Size      = new Size(131, 172);
            picCouverture.SizeMode  = PictureBoxSizeMode.Zoom;
            picCouverture.BackColor = Color.FromArgb(236, 240, 241);
            picCouverture.Cursor    = Cursors.Hand;
            picCouverture.Click    += BookCard_Click;

            // petit indicateur de dispo (point coloré en haut à droite)
            pnlDispo.Size      = new Size(11, 11);
            pnlDispo.Location  = new Point(147, 12);
            pnlDispo.BackColor = Color.SeaGreen;

            // titre du livre
            lblTitre.Location  = new Point(5, 192);
            lblTitre.Size      = new Size(155, 36);
            lblTitre.Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            lblTitre.TextAlign = ContentAlignment.TopCenter;

            // auteur en gris en dessous
            lblAuteur.Location  = new Point(5, 230);
            lblAuteur.Size      = new Size(155, 18);
            lblAuteur.Font      = new Font("Segoe UI", 8f);
            lblAuteur.ForeColor = Color.Gray;
            lblAuteur.TextAlign = ContentAlignment.TopCenter;

            // la carte elle-même
            this.Size      = new Size(165, 255);
            this.BackColor = Color.White;
            this.Cursor    = Cursors.Hand;

            this.Controls.AddRange(new Control[] { picCouverture, pnlDispo, lblTitre, lblAuteur });

            this.Click       += BookCard_Click;
            this.Paint       += BookCard_Paint;
            this.MouseEnter  += BookCard_MouseEnter;
            this.MouseLeave  += BookCard_MouseLeave;
        }

        private PictureBox picCouverture;
        private Label lblTitre;
        private Label lblAuteur;
        private Panel pnlDispo;
    }
}
