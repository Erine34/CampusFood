using GestionBD.MySQL;
using System;
using MaterialSkin;
using MaterialSkin.Controls;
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
    public partial class FrmGestionLigneDeCommande : MaterialForm
    {
        public FrmGestionLigneDeCommande()
        {
            InitializeComponent();
        }

        private void FrmGestionLigneDeCommande_Load(object sender, EventArgs e)
        {
            btnSupprimerLigneDeCommande.Enabled = false;
            btnModifierLigneDeCommande.Enabled = false;

            GestionBoutique.seConnecter();

            DataTable dt = GestionCommande.getDates();

            // Remplir une seule fois
            GestionInterface.remplirComboBox(cbbIdCommandeAj, dt, "Patronyme", "id");

            GestionInterface.coloriserDataGrid(dgvListeLigneDeCommande);
            dgvListeLigneDeCommande.DataSource = GestionCommande.getCommandes();

            GestionInterface.remplirComboBox(cbbIdProduitAj, GestionProduit.getPatronymes(), "Patronyme", "id");

        }

        private void btnAccueil_Click(object sender, EventArgs e)
        {
            Form FrmAccueil = new FrmAccueil();
            this.Hide();
            FrmAccueil.ShowDialog();
            this.Close();
        }

        private void btnClient_Click(object sender, EventArgs e)
        {
            Form FrmGestionClient = new FrmGestionClient();
            this.Hide();
            FrmGestionClient.ShowDialog();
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


        private void btnCategorie_Click(object sender, EventArgs e)
        {
            Form FrmGestionCategorie = new FrmGestionCategorie();
            this.Hide();
            FrmGestionCategorie.ShowDialog();
            this.Close();
        }

        private void btnCommande_Click(object sender, EventArgs e)
        {
            Form FrmGestionCommande = new FrmGestionCommande();
            this.Hide();
            FrmGestionCommande.ShowDialog();
            this.Close();
        }


        private void btnLigneCommande_Click(object sender, EventArgs e)
        {
            Form FrmGestionLigneDeCommande = new FrmGestionLigneDeCommande();
            this.Hide();
            FrmGestionLigneDeCommande.ShowDialog();
            this.Close();
        }

        public void Rafraichirtxtb()
        {
            txtbQteAj.Text = "";

            txtbQte.Text = "";
        }

        private void btnAjouterLigneDeCommande_Click(object sender, EventArgs e)
        {
            int quantite = Convert.ToInt32(txtbQteAj.Text);
            int idCommande = Convert.ToInt32(cbbIdCommandeAj.SelectedValue);
            int idProduit = Convert.ToInt32(cbbIdProduitAj.SelectedValue);

            // création de la requête sql d'insertion
            GestionLigneDeCommande.ajouterLigneCommande(quantite, idCommande, idProduit);

            dgvListeLigneDeCommande.DataSource = GestionLigneDeCommande.getLigneCommandes();
            GestionInterface.remplirComboBox(cbbIdCommande, GestionLigneDeCommande.getDates(), "Patronyme", "id");

            Rafraichirtxtb();
        }
    }
}
