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
    public partial class FrmGestionCategorie : MaterialForm
    {
        public FrmGestionCategorie()
        {
            InitializeComponent();
        }

        private void FrmGestionCategorie_Load(object sender, EventArgs e)
        {
            btnSupprimerCategorie.Enabled = false;
            btnModifierCategorie.Enabled = false;

            GestionBoutique.seConnecter();
            GestionInterface.coloriserDataGrid(dgvListeCategorie);
            dgvListeCategorie.DataSource = GestionCategorie.getTuples();
            GestionInterface.remplirComboBox(cbbCategorie, GestionCategorie.getLibelle(), "nom", "id");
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

        private void btnAjouterCategorie_Click(object sender, EventArgs e)
        {
            // récupération des variables
            string libelle = txtbLibelleCategorieAj.Text;
            // création de la requête sql d'insertion, il faut la compléter
            GestionCategorie.ajouter(libelle);

            dgvListeCategorie.DataSource = GestionCategorie.getTuples();
            GestionInterface.remplirComboBox(cbbCategorie, GestionCategorie.getLibelle(), "nom", "id");

            Rafraichirtxtb();
        }

        public void Rafraichirtxtb()
        {
            txtbLibelleCategorieAj.Text = "";
        }

        private void btnSupprimerCategorie_Click(object sender, EventArgs e)
        {
            int id = (int)cbbCategorie.SelectedValue;
            GestionCategorie.supprimer(id);


            dgvListeCategorie.DataSource = GestionCategorie.getTuples();
            GestionInterface.remplirComboBox(cbbCategorie, GestionCategorie.getLibelle(), "nom", "id");

            Rafraichirtxtb();
        }

        private void btnModifierCategorie_Click(object sender, EventArgs e)
        {
            // récupération des variables
            int id = (int)cbbCategorie.SelectedValue;
            string libelle = txtbLibelleCategorie.Text;

            GestionCategorie.modifier(id,libelle);
            dgvListeCategorie.DataSource = GestionCategorie.getTuples();
            GestionInterface.remplirComboBox(cbbCategorie, GestionCategorie.getLibelle(), "nom", "id");

            Rafraichirtxtb();
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            DataTable dataTableCategorie = GestionCategorie.getRecherche(txtRecherche.Text);
            dgvListeCategorie.DataSource = dataTableCategorie;
        }

        private void cbbCategorie_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnSupprimerCategorie.Enabled = true;
            btnModifierCategorie.Enabled = true;

            DataTable dataTableCategorie = GestionCategorie.getRecherche(txtRecherche.Text);
            dgvListeCategorie.DataSource = dataTableCategorie;

            try
            {
                int idCategorie = (int)cbbCategorie.SelectedValue;
                DataRow laCategorie = GestionCategorie.getTupleById(idCategorie);

                txtbLibelleCategorie.Text = laCategorie[1].ToString();
            }
            catch (Exception)
            {

            }
        }

    }
}
