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
using lopezBoutique;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Net.Sockets;

namespace lopezBoutique
{
    public partial class FrmGestionClient : Form
    {
        public FrmGestionClient()
        {
            InitializeComponent();
           

        }

        private void FrmGestionClient_Load(object sender, EventArgs e)
        {
            GestionBoutique.seConnecter();
            GestionInterface.coloriserDataGrid(dgvListeClient);
            dgvListeClient.DataSource = GestionClients.getTuples();

            //cbbAccueil.DataSource = GestionClients.getPatronymes();
            //cbbAccueil.DisplayMember = "Patronyme";
            //cbbAccueil.ValueMember = "id"; //Pour info, cbClients.SelectedValue contient la valeur de la clé primaire associé au client
            GestionInterface.remplirComboBox(cbClients, GestionClients.getPatronymes(), "Patronyme", "id");
        }

        private void FrmGestion_FormClosed(object sender, FormClosedEventArgs e)
        {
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



        private void cbClients_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                int idClient = (int)cbClients.SelectedValue;
                DataRow leClient = GestionClients.getTupleById(idClient);

                txtbNomClient.Text = leClient[1].ToString();
                txtbPrenomClient.Text = leClient[2].ToString();
                txtbRueClient.Text = leClient[3].ToString();
                txtbCpClient.Text = leClient[4].ToString();
                txtbVilleClient.Text = leClient[5].ToString();
                txtbTelClient.Text = leClient[6].ToString();
                txtbEmailClient.Text = leClient[7].ToString();
            }
            catch (Exception)
            {

            }
        }


        private void btnSupprimerClient_Click(object sender, EventArgs e)
        {
            int id = (int)cbClients.SelectedValue;
            GestionClients.supprimer(id);


            dgvListeClient.DataSource = GestionClients.getTuples();
            GestionInterface.remplirComboBox(cbClients, GestionClients.getPatronymes(), "Patronyme", "id");

            Rafraichirtxtb();
        }

        private void btnAjouterClient_Click(object sender, EventArgs e)
        {
            // récupération des variables
            string nom = txtbNomClientAj.Text;
            string prenom = txtbPrenomClientAj.Text;
            string rue = txtbRueClientAj.Text;
            string codePostal = txtbCpClientAj.Text;
            string ville = txtbVilleClientAj.Text;
            string tel = txtbTelClientAj.Text;
            string email = txtbEmailClientAj.Text;

            // création de la requête sql d'insertion, il faut la compléter
            GestionClients.ajouter(nom, prenom, rue, codePostal, ville, tel, email);

            dgvListeClient.DataSource = GestionClients.getTuples();
            GestionInterface.remplirComboBox(cbClients, GestionClients.getPatronymes(), "Patronyme", "id");

            Rafraichirtxtb();
        }

        

        private void btnModifierClient_Click(object sender, EventArgs e)
        {
            // récupération des variables
            int id = (int)cbClients.SelectedValue;
            string nom = txtbNomClient.Text;
            string prenom = txtbPrenomClient.Text;
            string rue = txtbRueClient.Text;
            int codePostal = Convert.ToInt32(txtbCpClient.Text);
            string ville = txtbVilleClient.Text;
            string tel = txtbTelClient.Text;
            string email = txtbEmailClient.Text;

            GestionClients.modifier(id, nom, prenom, rue, codePostal, ville, tel, email);
            dgvListeClient.DataSource = GestionClients.getTuples();
            GestionInterface.remplirComboBox(cbClients, GestionClients.getPatronymes(), "Patronyme", "id");

            Rafraichirtxtb();
        }

        private void tbcControle_SelectedIndexChanged(object sender, EventArgs e)
        {
            Rafraichirtxtb();
        }

        public void Rafraichirtxtb()
        {
            txtbNomClient.Text = "";
            txtbPrenomClient.Text = "";
            txtbRueClient.Text = "";
            txtbCpClient.Text = "";
            txtbVilleClient.Text = "";
            txtbTelClient.Text = "";
            txtbEmailClient.Text = "";

            txtbNomClientAj.Text = "";
            txtbPrenomClientAj.Text = "";
            txtbRueClientAj.Text = "";
            txtbCpClientAj.Text = "";
            txtbVilleClientAj.Text = "";
            txtbTelClientAj.Text = "";
            txtbEmailClientAj.Text = "";
        }
    }
}
