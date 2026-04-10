using GestionBD.MySQL;
using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lopezBoutique_V3
{
    public partial class FrmAccueil : MaterialForm
    {
        public FrmAccueil()
        {
            InitializeComponent();

            this.Text = "Accueil";
            this.BackColor = ColorTranslator.FromHtml("#f8f6ec");

        }

        private void FrmAccueil_Load(object sender, EventArgs e)
        {
            GestionBoutique.seConnecter();
        }

        public void RestoreVisibility()
        {
            // Rétablir la visibilité des éléments
            lblBoutique.Visible = true;
            // Autres éléments à rétablir si nécessaire
        }

       

        private void btnClient_Click(object sender, EventArgs e)
        {
            Form FrmGestionClient = new FrmGestionClient();
            this.Hide();
            FrmGestionClient.ShowDialog();
            this.Close(); ;
        }

        private void btnAccueil_Click(object sender, EventArgs e)
        {
            Form FrmAccueil = new FrmAccueil();
            this.Hide();
            FrmAccueil.ShowDialog();
            this.Close();
        }

        private void btnFournisseur_Click(object sender, EventArgs e)
        {
            Form FrmGestionFournisseur = new FrmGestionFournisseur();
            this.Hide();
            FrmGestionFournisseur.ShowDialog();
            this.Close();
        }

        private void btnProduit_Click(object sender, EventArgs e)
        {
            Form FrmGestionProduit = new FrmGestionProduit();
            this.Hide();
            FrmGestionProduit.ShowDialog();
            this.Close();
        }

        private void btnCommande_Click(object sender, EventArgs e)
        {
            Form FrmGestionCommande = new FrmGestionCommande();
            this.Hide();
            FrmGestionCommande.ShowDialog();
            this.Close();
        }

        private void btnCategorie_Click(object sender, EventArgs e)
        {
            Form FrmGestionCategorie = new FrmGestionCategorie();
            this.Hide();
            FrmGestionCategorie.ShowDialog();
            this.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
