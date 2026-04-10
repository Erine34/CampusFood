using GestionBD.MySQL;
using System;
using MaterialSkin;
using MaterialSkin.Controls;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace lopezBoutique_V3
{
    public partial class FrmGestionProduit : MaterialForm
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
            GestionInterface.remplirComboBox(cbbProduits, GestionProduit.getPatronymes(), "Patronyme", "id");
        }

        private void FrmGestionProduit_Load(object sender, EventArgs e)
        {
            GestionInterface.remplirComboBox(cbbNomCategorie, GestionCategorie.getLibelle(), "libelle", "id");
            GestionInterface.remplirComboBox(cbbNomCategorieAj, GestionCategorie.getLibelle(), "libelle", "id");
            GestionInterface.remplirComboBox(cbbNomFournisseur, GestionFournisseur.getNom(), "nom", "id");
            GestionInterface.remplirComboBox(cbbNomFournisseurAj, GestionFournisseur.getNom(), "nom", "id");

            btnSupprimerProduit.Enabled = false;
            btnModifierProduit.Enabled = false;

            //cbbProduits.DropDownStyle = ComboBoxStyle.DropDownList;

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
            string image = btnChoixImageAj.Text.Replace(".jpg", "_" + DateTime.Now.ToFileTime().ToString() + ".jpg");
            int idCategorie = Convert.ToInt32(cbbNomCategorieAj.SelectedValue);
            int idFournisseur = Convert.ToInt32(cbbNomFournisseurAj.SelectedValue);


            // création de la requête sql d'insertion
            GestionProduit.ajouter(nom, description, prix, image, idCategorie, idFournisseur);

            // Déplacer l'image vers le dossier de destination
            string dossier = "C:\\wamp64\\www\\lopez.erine\\04_siteAP_dynamique\\v6_index_reduit\\boutique\\public\\images\\produits\\" + cbbNomCategorieAj.Text;

            string selectedFilePath = openFileDialog.FileName;
            
            // Récupérer le nom du fichier à partir du chemin
            string fileName = image;
         

            // Déplacer le fichier vers le dossier de destination
            File.Copy(selectedFilePath, dossier +"\\"+fileName);

            dgvListeProduit.DataSource = GestionProduit.getTuples();
            GestionInterface.remplirComboBox(cbbProduits, GestionProduit.getPatronymes(), "Patronyme", "id");


            Rafraichirtxtb();
        }

       

        private void btnChoixImageAj_Click(object sender, EventArgs e)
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

                btnChoixImageAj.Text = fileName;

                // Charger l'image à partir du fichier sélectionné
                Image selectedImage = Image.FromFile(selectedFilePath);

                // Faire quelque chose avec l'image sélectionnée, comme l'afficher dans une fenêtre ou la traiter d'une autre manière
                Console.WriteLine("Image sélectionnée : " + selectedFilePath);

                // N'oubliez pas de libérer les ressources de l'image après utilisation
                selectedImage.Dispose();

            }
        }



        private void btnSupprimerProduit_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbbProduits.SelectedValue == null)
                {
                    MessageBox.Show("Veuillez sélectionner un produit à supprimer.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int id = (int)cbbProduits.SelectedValue;
                GestionPs.supprimerProduit(id);
                dgvListeProduit.DataSource = GestionProduit.getTuples();
                Rafraichirtxtb();
                MessageBox.Show("Produit supprimé avec succès !", "Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur est survenue lors de la suppression du produit : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModifierProduit_Click(object sender, EventArgs e)
        {

            // récupération des variables
            int id = (int)cbbProduits.SelectedValue;
            string nom = txtbNomProduitAj.Text;
            string description = txtbDescripProduitAj.Text;
            txtbPrixProduitAj.Text = txtbPrixProduitAj.Text.Replace(".", ","); //Pour ne pas faire crash Visual Studio qui a besoin d'une virgule
            string prix = txtbPrixProduitAj.Text.Replace(",", ".");//Pour ne pas faire crash MySql qui a besoin d'un point
            string image = btnChoixImageAj.Text.Replace(".jpg", "_" + DateTime.Now.ToFileTime().ToString() + ".jpg");
            int idCategorie = Convert.ToInt32(cbbNomCategorieAj.SelectedValue);
            int idFournisseur = Convert.ToInt32(cbbNomFournisseurAj.SelectedValue);

            GestionProduit.modifier(id, nom, description, prix, image, idCategorie, idFournisseur);
            dgvListeProduit.DataSource = GestionProduit.getTuples();
            GestionInterface.remplirComboBox(cbbProduits, GestionProduit.getPatronymes(), "Patronyme", "id");

            Rafraichirtxtb();
        }

        private void cbbProduits_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnSupprimerProduit.Enabled = true;
            btnModifierProduit.Enabled = true;

            DataTable dataTableProduit = GestionProduit.getRecherche(txtRecherche.Text);
            dgvListeProduit.DataSource = dataTableProduit;

            try
            {
                int idProduit = (int)cbbProduits.SelectedValue;
                DataRow leProduit = GestionProduit.getTupleById(idProduit);

                txtbNomProduit.Text = leProduit[1].ToString();
                txtbDescripProduit.Text = leProduit[2].ToString();
                txtbPrixProduit.Text = leProduit[3].ToString();
                btnChoixImage.Text = leProduit[4].ToString();
                cbbNomCategorie.Text = leProduit[5].ToString();
                cbbNomFournisseur.Text = leProduit[6].ToString();
            }
            catch (Exception)
            {

            }
        }

        public void Rafraichirtxtb()
        {
            txtbNomProduit.Text = "";
            txtbDescripProduit.Text = "";
            txtbPrixProduit.Text = "";
            cbbProduits.Text = "";
            btnChoixImage.Text = string.Empty;
            cbbNomCategorie.Text = string.Empty;
            cbbNomFournisseur.Text = string.Empty;

            btnSupprimerProduit.Enabled = false;
            btnModifierProduit.Enabled = false;

            //cbbNomFournisseur.DropDownStyle = ComboBoxStyle.DropDownList;
            txtbNomProduitAj.Text = "";
            txtbDescripProduitAj.Text = "";
            txtbPrixProduitAj.Text = "";
            btnChoixImageAj.Text = string.Empty;
            cbbNomCategorieAj.Text = string.Empty;
            cbbNomFournisseurAj.Text = string.Empty;

        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            DataTable dataTableProduit = GestionProduit.getRecherche(txtRecherche.Text);
            dgvListeProduit.DataSource = dataTableProduit;
        }
    }
}
