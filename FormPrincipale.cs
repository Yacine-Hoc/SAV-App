using System;
using System.Drawing;
using System.Windows.Forms;

namespace sav
{
    public partial class FormPrincipale : Form
    {
        public FormPrincipale()
        {
            InitializeComponent();
            this.Controls.Clear(); // Nettoie la fenêtre visuelle par sécurité
            ConstruireInterface();
        }

        private void ConstruireInterface()
        {
            // --- Design général ---
            this.Text = "Tableau de bord - SAV";
            this.Size = new Size(600, 480);
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 11F);
            this.StartPosition = FormStartPosition.CenterScreen;

            // --- Titre ---
            Label titre = new Label();
            titre.Text = "Espace Support Client";
            titre.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            titre.ForeColor = Color.SeaGreen;
            titre.AutoSize = true;
            titre.Location = new Point(175, 40); // Centré approximativement
            this.Controls.Add(titre);

            // --- Ajout des boutons ---
            // On espace les boutons de 70 pixels en hauteur (120, 190, 260)
            this.Controls.Add(CreerBouton("Nouveau ticket", 120, true));
            this.Controls.Add(CreerBouton("Mes tickets", 190, true));

            // Le bouton FAQ est défini sur "false" pour avoir un design secondaire (contour vert, fond blanc)
            this.Controls.Add(CreerBouton("FAQ", 260, false));
        }

        // Méthode outil pour dessiner rapidement un bouton avec ton thème
        private Button CreerBouton(string texte, int positionY, bool estPrincipal)
        {
            Button btn = new Button();
            btn.Text = texte;
            btn.Size = new Size(250, 45);
            btn.Location = new Point(165, positionY); // Centré sur une fenêtre de 600px
            btn.Cursor = Cursors.Hand;
            btn.FlatStyle = FlatStyle.Flat;

            if (estPrincipal)
            {
                // Style principal : Fond vert, texte blanc
                btn.BackColor = Color.SeaGreen;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 0;
            }
            else
            {
                // Style secondaire : Fond blanc, texte et bordure verts
                btn.BackColor = Color.White;
                btn.ForeColor = Color.SeaGreen;
                btn.FlatAppearance.BorderColor = Color.SeaGreen;
                btn.FlatAppearance.BorderSize = 1;
            }

            // Action au clic temporaire
            // Action au clic selon le bouton
            // Action au clic temporaire
            btn.Click += (s, e) => MessageBox.Show("Ouverture de la section : " + texte, "Navigation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return btn;
        }
    }
}