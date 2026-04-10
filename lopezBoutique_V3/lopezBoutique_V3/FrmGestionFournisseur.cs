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
    public partial class FrmGestionFournisseur : MaterialForm
    {
        public FrmGestionFournisseur()
        {
            InitializeComponent();

        }

        private void FrmGestionFournisseur_Load(object sender, EventArgs e)
        {
            btnSupprimerFournisseur.Enabled = false;
            btnModifierFournisseur.Enabled = false;

            GestionBoutique.seConnecter();
            GestionInterface.coloriserDataGrid(dgvListeFournisseur);
            dgvListeFournisseur.DataSource = GestionFournisseur.getTuples();
            GestionInterface.remplirComboBox(cbbFournisseurs, GestionFournisseur.getNom(), "nom", "id");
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

        private void btnAjouterFournisseur_Click(object sender, EventArgs e)
        {
            // récupération des variables
            string nom = txtbNomFournisseurAj.Text;
            string rue = txtbRueFournisseurAj.Text;
            string codePostal = txtbCpFournisseur.Text;
            string ville = txtbVilleFournisseurAj.Text;
            string tel = txtbTelFournisseurAj.Text;
            string email = txtbEmailFournisseurAj.Text;

            // création de la requête sql d'insertion, il faut la compléter
            GestionFournisseur.ajouter(nom, rue, codePostal, ville, tel, email);

            dgvListeFournisseur.DataSource = GestionFournisseur.getTuples();
            GestionInterface.remplirComboBox(cbbFournisseurs, GestionFournisseur.getNom(), "nom", "id");

            Rafraichirtxtb();
        }

        private void btnSupprimerFournisseur_Click(object sender, EventArgs e)
        {

            int id = (int)cbbFournisseurs.SelectedValue;
            GestionFournisseur.supprimer(id);


            dgvListeFournisseur.DataSource = GestionFournisseur.getTuples();
            GestionInterface.remplirComboBox(cbbFournisseurs, GestionFournisseur.getNom(), "nom", "id");

            Rafraichirtxtb();
        }

        private void btnModifierFournisseur_Click(object sender, EventArgs e)
        {
            // récupération des variables
            int id = (int)cbbFournisseurs.SelectedValue;
            string nom = txtbNomFournisseur.Text;
            string rue = txtbRueFournisseur.Text;
            int codePostal = Convert.ToInt32(txtbCpFournisseur.Text);
            string ville = txtbVilleFournisseur.Text;
            string tel = txtbTelFournisseur.Text;
            string email = txtbEmailFournisseur.Text;

            GestionFournisseur.modifier(id, nom, rue, codePostal, ville, tel, email);
            dgvListeFournisseur.DataSource = GestionFournisseur.getTuples();
            GestionInterface.remplirComboBox(cbbFournisseurs, GestionFournisseur.getNom(), "nom", "id");

            Rafraichirtxtb();
        }


        public void Rafraichirtxtb()
        {
            txtbNomFournisseur.Text = "";
            txtbRueFournisseur.Text = "";
            txtbCpFournisseur.Text = "";
            txtbVilleFournisseur.Text = "";
            txtbTelFournisseur.Text = "";
            txtbEmailFournisseur.Text = "";

            txtbNomFournisseurAj.Text = "";
            txtbRueFournisseurAj.Text = "";
            txtbCpFournisseurAj.Text = "";
            txtbVilleFournisseurAj.Text = "";
            txtbTelFournisseurAj.Text = "";
            txtbEmailFournisseurAj.Text = "";
        }

        private void cbbFournisseurs_SelectedIndexChanged(object sender, EventArgs e)
        {

            btnSupprimerFournisseur.Enabled = true;
            btnModifierFournisseur.Enabled = true;

            try
            {
                int idFournisseur = (int)cbbFournisseurs.SelectedValue;
                DataRow leFournisseur = GestionFournisseur.getTupleById(idFournisseur);

                txtbNomFournisseur.Text = leFournisseur[1].ToString();
                txtbRueFournisseur.Text = leFournisseur[2].ToString();
                txtbCpFournisseur.Text = leFournisseur[3].ToString();
                txtbVilleFournisseur.Text = leFournisseur[4].ToString();
                txtbTelFournisseur.Text = leFournisseur[5].ToString();
                txtbEmailFournisseur.Text = leFournisseur[6].ToString();
            }
            catch (Exception)
            {

            }
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            DataTable dataTableFournisseur = GestionFournisseur.getRecherche(txtRecherche.Text);
            dgvListeFournisseur.DataSource = dataTableFournisseur;
        }

        
    }
}
