using GestionBD.MySQL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lopezBoutique
{
    public partial class FrmGestionProduit : Form
    {
        #region Champs

        OpenFileDialog openFileDialog = new OpenFileDialog(); // Déclaration de openFileDialog

        #endregion

        public FrmGestionProduit()
        {
            InitializeComponent();
            GestionBoutique.seConnecter();
            GestionInterface.coloriserDataGrid(dgvListeProduit);
            dgvListeProduit.DataSource = GestionProduit.getTuples();
        }

        private void FrmGestionProduit_Load(object sender, EventArgs e)
        {
            GestionInterface.remplirComboBox(cbbIdCategorieAj, GestionCategorie.getPatronymes(), "Patronyme", "id");
            GestionInterface.remplirComboBox(cbbIdFournisseurAj, GestionFournisseur.getPatronymes(), "Patronyme", "id");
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

        private void btnChoixImage_Click(object sender, EventArgs e)
        {
            // Définition des filtres pour les types de fichiers à afficher
            openFileDialog.Filter = "Fichiers image|*.jpg;*.jpeg;*.png;*.gif;*.bmp|Tous les fichiers|*.*";

            // Afficher la boîte de dialogue
            DialogResult result = openFileDialog.ShowDialog();

            // Vérifier si l'utilisateur a appuyé sur le bouton OK dans la boîte de dialogue
            if (result == DialogResult.OK)
            {
                // Récupérer le chemin du fichier sélectionné
                string selectedFilePath = openFileDialog.FileName;

                // Récupérer le nom du fichier à partir du chemin
                string fileName = Path.GetFileName(selectedFilePath);

                btnChoixImageAj.Text = fileName ;

                // Charger l'image à partir du fichier sélectionné
                Image selectedImage = Image.FromFile(selectedFilePath);

                // Faire quelque chose avec l'image sélectionnée, comme l'afficher dans une fenêtre ou la traiter d'une autre manière
                Console.WriteLine("Image sélectionnée : " + selectedFilePath);

                // N'oubliez pas de libérer les ressources de l'image après utilisation
                selectedImage.Dispose();
                
            }
            

        }

        private void btnAjouterProduit_Click(object sender, EventArgs e)
        {
            // récupération des variables
            
            string nom = txtbNomProduitAj.Text;
            string description = txtbDescripProduitAj.Text;
            txtbPrixProduitAj.Text = txtbPrixProduitAj.Text.Replace(".",","); //Pour ne pas faire crash Visual Studio qui a besoin d'une virgule
            string prix = txtbPrixProduitAj.Text.Replace(",",".");//Pour ne pas faire crash MySql qui a besoin d'un point
            string image = btnChoixImageAj.Text;
            int idCategorie = Convert.ToInt32(cbbIdCategorieAj.SelectedValue);
            int idFournisseur = Convert.ToInt32(cbbIdFournisseurAj.SelectedValue);

            // création de la requête sql d'insertion
            GestionProduit.ajouter(nom, description, prix, image, idCategorie, idFournisseur);

            // Déplacer l'image vers le dossier de destination
            string dossier = "C:\\wamp64\\www\\lopez.erine\\04_siteAP_dynamique\\v4_mise_en_forme_donnees\\boutique\\public\\images\\produits";
            string selectedFilePath = openFileDialog.FileName;
            string fileName = Path.GetFileName(selectedFilePath);
            File.Move(fileName, dossier);

            dgvListeProduit.DataSource = GestionProduit.getTuples();
            GestionInterface.remplirComboBox(cbbProduits, GestionProduit.getPatronymes(), "Patronyme", "id");


            Rafraichirtxtb();
        }

        public void Rafraichirtxtb()
        {
            txtbNomProduit.Text = "";
            txtbDescripProduit.Text = "";
            txtbPrixProduit.Text = "";

            txtbNomProduitAj.Text = "";
            txtbDescripProduitAj.Text = "";
            txtbPrixProduitAj.Text = "";
        }
    }
}
