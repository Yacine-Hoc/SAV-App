using System;
using System.Drawing;
using System.Windows.Forms;

namespace sav
{
    public partial class FormInscription : Form
    {
        private TextBox txtEmail;
        private TextBox txtMotDePasse;
        private TextBox txtConfirmMdp;
        private Button btnValider;

        public FormInscription()
        {
            InitializeComponent();
            this.Controls.Clear();
            ConstruireInterface();
        }

        private void ConstruireInterface()
        {
            // --- Design général ---
            this.Text = "Création d'un compte";
            this.Size = new Size(600, 350); // Fenêtre plus petite
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 11F);
            this.StartPosition = FormStartPosition.CenterParent;

            // --- Création des champs ---
            int positionY = 30;
            int espace = 45;

            txtEmail = CreerLigne("Email :", positionY);
            positionY += espace;

            txtMotDePasse = CreerLigne("Mot de passe :", positionY, true);
            positionY += espace;

            txtConfirmMdp = CreerLigne("Confirmer le mot de passe :", positionY, true);
            positionY += espace + 20;

            // --- Bouton Valider ---
            btnValider = new Button();
            btnValider.Text = "Valider l'inscription";
            btnValider.Location = new Point(260, positionY);
            btnValider.Size = new Size(250, 42);
            btnValider.FlatStyle = FlatStyle.Flat;
            btnValider.BackColor = Color.SeaGreen;
            btnValider.ForeColor = Color.White;
            btnValider.FlatAppearance.BorderSize = 0;
            btnValider.Cursor = Cursors.Hand;

            btnValider.Click += new EventHandler(BtnValider_Click);
            this.Controls.Add(btnValider);
        }

        private TextBox CreerLigne(string texte, int y, bool estMotDePasse = false)
        {
            Label lbl = new Label();
            lbl.Text = texte;
            lbl.Location = new Point(30, y + 3);
            lbl.AutoSize = true;

            TextBox txt = new TextBox();
            txt.Location = new Point(260, y);
            txt.Size = new Size(250, 30);
            if (estMotDePasse) txt.PasswordChar = '*';

            this.Controls.Add(lbl);
            this.Controls.Add(txt);

            return txt;
        }

        private void BtnValider_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text;
            string mdp = txtMotDePasse.Text;
            string confirmMdp = txtConfirmMdp.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(mdp))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (mdp != confirmMdp)
            {
                MessageBox.Show("Les mots de passe ne correspondent pas.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var repo = new sav.Donnees.UtilisateurRepository();
            bool estInscrit = repo.InscrireUtilisateur(email, mdp);

            if (estInscrit)
            {
                MessageBox.Show("Compte créé avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Erreur lors de la création du compte. Cet email existe peut-être déjà.", "Échec", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}