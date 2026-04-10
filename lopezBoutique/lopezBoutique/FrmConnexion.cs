using GestionBD.MySQL;
using lopezBoutique;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AutoEcole34
{
    public partial class FrmConnexion : Form
    {
        public FrmConnexion()
        {
            InitializeComponent();
        }

        private void btnConnexion_Click(object sender, EventArgs e)
        {
            try
            {
                //string serveur = txtBoxServeur.Text;
                //string bdd = txtBoxBDD.Text;
                //string login = txtBoxLogin.Text;
                //string mdp = txtBoxMDP.Text;
                //GestionBD.MySQL.GestionBoutique.seConnecter(serveur, bdd, login, mdp);

                GestionBoutique.seConnecter("localhost", "lopezerine_boutique", "root", "");
                Form frmAccueil = new FrmAccueil();
                this.Hide();
                frmAccueil.ShowDialog();
                this.Close();
            }
            catch
            {
                MessageBox.Show("La base de Données saisie est inconnue", " Erreur de connexion",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
