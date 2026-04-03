namespace BibliothequeApp.Forms
{
    partial class FormImportMasse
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
            lblTitreFenetre  = new Label();
            lblInstruction   = new Label();
            txtISBNs         = new TextBox();
            btnImporter      = new Button();
            btnVider         = new Button();
            lvResultats      = new ListView();
            colISBN          = new ColumnHeader();
            colTitre         = new ColumnHeader();
            colStatut        = new ColumnHeader();
            lblProgression   = new Label();
            progressBar      = new ProgressBar();
            btnFermer        = new Button();
            lblResultatsFenetre = new Label();

            // titre en haut
            lblTitreFenetre.Text      = "Import en masse depuis Open Library";
            lblTitreFenetre.Dock      = DockStyle.Top;
            lblTitreFenetre.Height    = 45;
            lblTitreFenetre.Font      = new Font("Segoe UI", 12f, FontStyle.Bold);
            lblTitreFenetre.TextAlign = ContentAlignment.MiddleCenter;
            lblTitreFenetre.BackColor = Color.FromArgb(41, 128, 185);
            lblTitreFenetre.ForeColor = Color.White;

            // instructions
            lblInstruction.Text      = "Colle tes ISBN ici (un par ligne, ou séparés par des virgules) :";
            lblInstruction.Location  = new Point(20, 58);
            lblInstruction.AutoSize  = true;
            lblInstruction.Font      = new Font("Segoe UI", 9f);

            // zone de saisie des ISBN
            txtISBNs.Location    = new Point(20, 80);
            txtISBNs.Size        = new Size(310, 340);
            txtISBNs.Multiline   = true;
            txtISBNs.ScrollBars  = ScrollBars.Vertical;
            txtISBNs.Font        = new Font("Consolas", 9.5f);
            txtISBNs.PlaceholderText = "9782070408504\n9782070368228\n9782266320481\n...";

            // bouton importer
            btnImporter.Text      = "Importer";
            btnImporter.Location  = new Point(20, 430);
            btnImporter.Size      = new Size(150, 34);
            btnImporter.BackColor = Color.FromArgb(41, 128, 185);
            btnImporter.ForeColor = Color.White;
            btnImporter.FlatStyle = FlatStyle.Flat;
            btnImporter.FlatAppearance.BorderSize = 0;
            btnImporter.Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnImporter.Click    += btnImporter_Click;

            // bouton vider la liste
            btnVider.Text      = "Vider";
            btnVider.Location  = new Point(180, 430);
            btnVider.Size      = new Size(80, 34);
            btnVider.FlatStyle = FlatStyle.Flat;
            btnVider.ForeColor = Color.FromArgb(100, 100, 100);
            btnVider.Click    += (s, e) => { txtISBNs.Clear(); lvResultats.Items.Clear(); lblProgression.Text = ""; };

            // titre section résultats
            lblResultatsFenetre.Text     = "Résultats :";
            lblResultatsFenetre.Location = new Point(350, 58);
            lblResultatsFenetre.AutoSize = true;
            lblResultatsFenetre.Font     = new Font("Segoe UI", 9f, FontStyle.Bold);

            // liste des résultats
            lvResultats.Location      = new Point(350, 80);
            lvResultats.Size          = new Size(430, 340);
            lvResultats.View          = View.Details;
            lvResultats.FullRowSelect = true;
            lvResultats.GridLines     = true;
            lvResultats.Font          = new Font("Segoe UI", 8.5f);

            colISBN.Text  = "ISBN";
            colISBN.Width = 130;
            colTitre.Text = "Titre trouvé";
            colTitre.Width = 200;
            colStatut.Text = "Statut";
            colStatut.Width = 95;

            lvResultats.Columns.AddRange(new ColumnHeader[] { colISBN, colTitre, colStatut });

            // barre de progression
            progressBar.Location = new Point(350, 430);
            progressBar.Size     = new Size(430, 14);
            progressBar.Style    = ProgressBarStyle.Continuous;

            // label de progression
            lblProgression.Location  = new Point(350, 449);
            lblProgression.Size      = new Size(430, 20);
            lblProgression.Font      = new Font("Segoe UI", 8.5f, FontStyle.Italic);
            lblProgression.ForeColor = Color.Gray;

            // bouton fermer
            btnFermer.Text      = "Fermer";
            btnFermer.Location  = new Point(660, 487);
            btnFermer.Size      = new Size(120, 32);
            btnFermer.FlatStyle = FlatStyle.Flat;
            btnFermer.Click    += (s, e) => Close();

            // form
            this.Text            = "Import en masse";
            this.Size            = new Size(812, 568);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.StartPosition   = FormStartPosition.CenterParent;
            this.BackColor       = Color.White;
            this.Font            = new Font("Segoe UI", 9f);

            this.Controls.AddRange(new Control[] {
                lblTitreFenetre, lblInstruction, txtISBNs, btnImporter, btnVider,
                lblResultatsFenetre, lvResultats, progressBar, lblProgression, btnFermer
            });
        }

        private Label      lblTitreFenetre, lblInstruction, lblProgression, lblResultatsFenetre;
        private TextBox    txtISBNs;
        private Button     btnImporter, btnVider, btnFermer;
        private ListView   lvResultats;
        private ColumnHeader colISBN, colTitre, colStatut;
        private ProgressBar progressBar;
    }
}
