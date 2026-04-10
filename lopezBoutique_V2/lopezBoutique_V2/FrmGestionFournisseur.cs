using GestionBD.MySQL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lopezBoutique
{
    public partial class FrmGestionFournisseur : Form
    {
        public FrmGestionFournisseur()
        {
            InitializeComponent();

        }

        private void FrmGestionFournisseur_Load(object sender, EventArgs e)
        {
            GestionBoutique.seConnecter();
            GestionInterface.coloriserDataGrid(dgvListeFournisseur);
            dgvListeFournisseur.DataSource = GestionFournisseur.getTuples();
            GestionInterface.remplirComboBox(cbbFournisseurs, GestionFournisseur.getPatronymes(), "Patronyme", "id");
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
            int codePostal = Convert.ToInt32(txtbCpFournisseur.Text);
            string ville = txtbVilleFournisseurAj.Text;
            string tel = txtbTelFournisseurAj.Text;
            string email = txtbEmailFournisseurAj.Text;

            // création de la requête sql d'insertion, il faut la compléter
            GestionFournisseur.ajouter(nom, rue, codePostal, ville, tel, email);

            dgvListeFournisseur.DataSource = GestionFournisseur.getTuples();
            GestionInterface.remplirComboBox(cbbFournisseurs, GestionFournisseur.getPatronymes(), "Patronyme", "id");

            Rafraichirtxtb();
        }

        private void btnSupprimerFournisseur_Click(object sender, EventArgs e)
        {

            int id = (int)cbbFournisseurs.SelectedValue;
            GestionFournisseur.supprimer(id);


            dgvListeFournisseur.DataSource = GestionFournisseur.getTuples();
            GestionInterface.remplirComboBox(cbbFournisseurs, GestionFournisseur.getPatronymes(), "Patronyme", "id");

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
            GestionInterface.remplirComboBox(cbbFournisseurs, GestionFournisseur.getPatronymes(), "Patronyme", "id");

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
    }
}
