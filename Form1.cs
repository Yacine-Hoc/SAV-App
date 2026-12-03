using System;
using System.Drawing;
using System.Windows.Forms;

namespace sav
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            AppliquerDesign();
        }

        private void AppliquerDesign()
        {
            // 1. Fenêtre générale (fond blanc et police un peu plus grande pour aérer)
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 11F);

            // 2. Espacement : on décale les éléments vers le bas pour qu'ils respirent
            label2.Top += 15;
            textBox2.Top += 15;

            button1.Top += 40;
            button2.Top += 40;

            // 3. Bouton principal : Se connecter (Fond vert, texte blanc, sans bordure)
            button1.FlatStyle = FlatStyle.Flat;
            button1.BackColor = Color.SeaGreen;
            button1.ForeColor = Color.White;
            button1.FlatAppearance.BorderSize = 0;
            button1.Cursor = Cursors.Hand;
            button1.Height = 42; // Bouton légèrement plus haut

            // 4. Bouton secondaire : S'inscrire (Fond blanc, texte et contour verts)
            button2.FlatStyle = FlatStyle.Flat;
            button2.BackColor = Color.White;
            button2.ForeColor = Color.SeaGreen;
            button2.FlatAppearance.BorderColor = Color.SeaGreen;
            button2.FlatAppearance.BorderSize = 1;
            button2.Cursor = Cursors.Hand;
            button2.Height = 42;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text;
            string mdp = textBox2.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(mdp))
            {
                MessageBox.Show("Veuillez saisir vos identifiants.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var repo = new sav.Donnees.UtilisateurRepository();
            bool estConnecte = repo.VerifierConnexion(email, mdp);

            if (estConnecte)
            {      // On cache la page de connexion
                this.Hide();

                // On ouvre le tableau de bord principal
                FormPrincipale accueil = new FormPrincipale();
                // Assure la fermeture totale du programme si on ferme le tableau de bord
                accueil.FormClosed += (s, args) => this.Close();
                accueil.Show();
            }
            else
            {
                MessageBox.Show("Email ou mot de passe incorrect.", "Échec", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormInscription fenetreInscription = new FormInscription();
            fenetreInscription.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
    }
}