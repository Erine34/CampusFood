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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Windows.Input;
using System.ComponentModel.Design;
using System.Globalization;

namespace lopezBoutique_V3
{
    public partial class FrmGestionCommande : MaterialForm
    {
        public FrmGestionCommande()
        {
            InitializeComponent();
        }

        private void FrmGestionCommande_Load(object sender, EventArgs e)
        {
            btnSupprimerCommande.Enabled = false;
            btnModifierCommande.Enabled = false;
            btnAjouterCommande.Enabled = false;

            GestionBoutique.seConnecter();
            
            // Remplir le ComboBox des commandes
            GestionInterface.remplirComboBox(cbbCommandes, GestionCommande.getIdNomPrenomCommande(), "patronyme", "id_Commande");

            //GestionInterface.remplirComboBox(cbbCommandes, GestionClients.getPatronymes(), "Patronyme", "id");


            // Colorier le DataGridView des commandes
            GestionInterface.coloriserDataGrid(dgvListeCommande);
            dgvListeCommande.DataSource = GestionCommande.getCommandes();

            // Remplir le ComboBox des clients
            GestionInterface.remplirComboBox(cbbIdClientAj, GestionClients.getPatronymes(), "Patronyme", "id");
            GestionInterface.remplirComboBox(cbbIdClient, GestionClients.getPatronymes(), "Patronyme", "id");

            // Charger les produits dans le DataGridView pour l'ajout de commande
            ChargerProduitsDansDataGridView();  // Cette méthode remplit le DataGridView avec les produits et une colonne pour la quantité

            if (cbbCommandes.SelectedValue != null)
            {
                int idCommande = Convert.ToInt32(cbbCommandes.SelectedValue);
                ChargerProduitsCommandeDansDataGridView(idCommande);
            }


            txtbDateAj.Text = DateTime.Now.ToString("dd/MM/yyyy");
            txtbDateAj.ReadOnly = true; // Empêcher la modification

            VerifierChampsAvantAction();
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

        public void Rafraichirtxtb()
        {

            txtbDate.Text = "";
        }

        private void ChargerProduitsDansDataGridView()
        {
            // Récupérer les produits depuis la base de données, y compris le stock
            DataTable produits = GestionProduit.getTuples();  // Assurez-vous d'avoir une méthode pour récupérer tous les produits

            // Effacer les anciennes lignes
            dgvCommandeProduitAj.Columns.Clear();

            // Ajouter la colonne de sélection (CheckBox)
            DataGridViewCheckBoxColumn colSelection = new DataGridViewCheckBoxColumn();
            colSelection.Name = "Selectionner";
            colSelection.HeaderText = "Sélectionner";
            dgvCommandeProduitAj.Columns.Add(colSelection);

            // Ajouter les autres colonnes pour les informations produit
            dgvCommandeProduitAj.Columns.Add("idProduit", "ID Produit");
            dgvCommandeProduitAj.Columns.Add("quantite", "Quantité");
            dgvCommandeProduitAj.Columns.Add("nomProduit", "Nom Produit");
            dgvCommandeProduitAj.Columns.Add("prixProduit", "Prix Produit");
            dgvCommandeProduitAj.Columns.Add("stockProduit", "Stock Disponible");
            

            // Ajouter chaque produit au DataGridView
            foreach (DataRow row in produits.Rows)
            {
                dgvCommandeProduitAj.Rows.Add(
                    false,  // La case est décochée par défaut
                     row["id"],
                     1 , // Quantité par défaut
                    row["nom"],
                    row["prix"],
                   
                    row["stock"] // Afficher le stock disponible
                   
                );
            }

            // Assurez-vous que la colonne Quantité est bien editable
            dgvCommandeProduitAj.Columns["quantite"].ReadOnly = false;
        }


        private void ChargerProduitsCommandeDansDataGridView(int idCommande)
        {
            try
            {
                DataTable tousLesProduits = GestionProduit.getTuples();  // Récupère tous les produits
                DataTable produitsCommandes = GestionCommande.getProduitsDeCommande(idCommande);  // Récupère les produits commandés

                // Nettoyer le DataGridView
                dgvCommandeProduit.Rows.Clear();
                dgvCommandeProduit.Columns.Clear();

                // Ajouter une colonne de sélection (Checkbox)
                DataGridViewCheckBoxColumn colSelection = new DataGridViewCheckBoxColumn
                {
                    Name = "Selectionner",
                    HeaderText = "Sélectionner"
                };
                dgvCommandeProduit.Columns.Add(colSelection);

                // Ajouter les autres colonnes produit
                dgvCommandeProduit.Columns.Add("idProduit", "ID Produit");
                dgvCommandeProduit.Columns.Add("quantite", "Quantité Commandée");
                dgvCommandeProduit.Columns.Add("nomProduit", "Nom Produit");
                dgvCommandeProduit.Columns.Add("prixProduit", "Prix Produit");
                dgvCommandeProduit.Columns.Add("stockProduit", "Stock Disponible");
                  

                // Ajouter les produits avec gestion du cochage
                foreach (DataRow row in tousLesProduits.Rows)
                {

                    int idProduit = Convert.ToInt32(row["id"]);
                    // Vérifier si le produit est dans la commande
                    DataRow[] produitCommande = produitsCommandes.Select($"Id_Produit = {idProduit}");

                    bool estCommande = produitCommande.Length > 0;
                    int quantiteCommande = estCommande ? Convert.ToInt32(produitCommande[0]["Quantite_Commandee"]) : 1;
                    string nomProduit = row["nom"].ToString();
                    decimal prixProduit = Convert.ToDecimal(row["prix"]);
                    int stockProduit = Convert.ToInt32(row["stock"]);
                    

                    // Ajouter la ligne au DataGridView
                    dgvCommandeProduit.Rows.Add(estCommande, idProduit, quantiteCommande, nomProduit, prixProduit, stockProduit);
                }

                // Rendre la colonne Quantité modifiable
                dgvCommandeProduit.Columns["quantite"].ReadOnly = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des produits : {ex.Message}");
            }
        }


        private void MettreAJourInfosCommande(int idCommande)
        {
            try
            {
                if (idCommande <= 0)
                {
                    MessageBox.Show("Aucune commande sélectionnée.");
                    return;
                }

                DataRow commande = GestionCommande.getTupleById(idCommande);
                if (commande != null)
                {
                    // 🔍 Vérifier et récupérer l'ID du client en toute sécurité
                    if (commande.Table.Columns.Contains("idUtilisateur") && commande["idUtilisateur"] != DBNull.Value)
                    {
                        if (int.TryParse(commande["idUtilisateur"].ToString(), out int idClient))
                        {
                            cbbIdClient.SelectedValue = idClient;
                        }
                        else
                        {
                            MessageBox.Show("Erreur : Impossible de convertir 'idClient' en entier.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Erreur : La colonne 'idClient' est vide ou introuvable.");
                    }

                    // 🔍 Vérifier et récupérer la date en toute sécurité
                    if (commande.Table.Columns.Contains("date") && commande["date"] != DBNull.Value)
                    {
                        if (DateTime.TryParse(commande["date"].ToString(), out DateTime dateCommande))
                        {
                            txtbDate.Text = dateCommande.ToString("dd/MM/yyyy");
                        }
                        else
                        {
                            MessageBox.Show("Erreur : Impossible de convertir 'Date_de_Commande' en date.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Erreur : La colonne 'Date_de_Commande' est vide ou introuvable.");
                    }
                }
                else
                {
                    MessageBox.Show("Erreur : Impossible de récupérer les informations de la commande.");
                    txtbDate.Text = "";
                }

                VerifierChampsAvantAction(); // Vérification après mise à jour
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la mise à jour des infos : {ex.Message}");
            }
        }


        private void VerifierChampsAvantAction()
        {
            bool champsValides = !string.IsNullOrWhiteSpace(txtbDate.Text);

            btnModifierCommande.Enabled = champsValides;
            btnSupprimerCommande.Enabled = champsValides;
        }



        private void cbbCommandes_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnSupprimerCommande.Enabled = true;
            btnModifierCommande.Enabled = true;

            if (cbbCommandes.SelectedValue == null || cbbCommandes.SelectedValue is System.Data.DataRowView)
            {
                return; // Ne fait rien si la valeur n'est pas encore valide
            }

            int idCommande;
            if (int.TryParse(cbbCommandes.SelectedValue.ToString(), out idCommande))
            {
                MettreAJourInfosCommande(idCommande);
                ChargerProduitsCommandeDansDataGridView(idCommande);
            }
            else
            {
                MessageBox.Show("Impossible de récupérer l'ID de la commande.");
            }
        }


        private void txtbDate_TextChanged(object sender, EventArgs e)
        {
            VerifierChampsAvantAction();
        }


        private void btnAjouterCommande_Click(object sender, EventArgs e)
        {
            // Vérification si le client est bien sélectionné
            if (cbbIdClientAj.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un client avant d'ajouter la commande.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Récupération de l'ID client
            int idClient = Convert.ToInt32(cbbIdClientAj.SelectedValue);

            // Récupération de la date
            string date = txtbDateAj.Text;

            // Vérifier si la date est valide
            DateTime dateCommande;
            if (!DateTime.TryParse(date, out dateCommande))
            {
                MessageBox.Show("Veuillez entrer une date valide (format : jj/mm/aaaa).", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Liste pour stocker les produits et les quantités
            List<Tuple<int, int>> produits = new List<Tuple<int, int>>();

            // Parcourir les lignes du DataGridView pour vérifier les produits sélectionnés
            foreach (DataGridViewRow row in dgvCommandeProduitAj.Rows)
            {
                bool estSelectionne = Convert.ToBoolean(row.Cells["Selectionner"].Value);

                if (estSelectionne)
                {
                    int idProduit = Convert.ToInt32(row.Cells["idProduit"].Value);
                    int quantiteDemandee = Convert.ToInt32(row.Cells["quantite"].Value);
                    int stockDisponible = Convert.ToInt32(row.Cells["stockProduit"].Value);

                    // Vérifier que la quantité demandée ne dépasse pas le stock disponible
                    if (quantiteDemandee > stockDisponible)
                    {
                        MessageBox.Show($"La quantité demandée pour le produit {row.Cells["nomProduit"].Value} dépasse le stock disponible ({stockDisponible} en stock).", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;  // Sortir de la méthode pour éviter l'ajout de la commande
                    }

                    // Ajouter le produit à la liste des produits de la commande
                    produits.Add(new Tuple<int, int>(idProduit, quantiteDemandee));
                }
            }

            // Vérifier si des produits ont été ajoutés à la commande
            if (produits.Count > 0)
            {
                try
                {
                    // Ajouter la commande avec les produits validés
                    int idCommande = GestionCommande.ajouterCommande(dateCommande.ToString("dd/MM/yyyy"), idClient, produits);

                    // **Recharger toutes les commandes avec les détails des produits**
                    DataTable dt = GestionCommande.getCommandes(); // Récupérer toutes les commandes mises à jour
                    dgvListeCommande.DataSource = null;
                    dgvListeCommande.DataSource = dt;

                    // Optionnel: Vous pouvez aussi colorier ou modifier l'apparence de votre DataGridView ici, si nécessaire
                    GestionInterface.coloriserDataGrid(dgvListeCommande);

                    // Rafraîchir la liste des combobox pour les commandes et clients
                    GestionInterface.remplirComboBox(cbbCommandes, GestionCommande.getIdNomPrenomCommande(), "patronyme", "id_Commande");

                    // Rafraîchir les champs de la commande (si nécessaire)
                    Rafraichirtxtb();

                    MessageBox.Show("Commande ajoutée avec succès.", "Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    // En cas d'erreur lors de l'ajout de la commande
                    MessageBox.Show($"Erreur lors de l'ajout de la commande : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Aucun produit sélectionné pour la commande.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }



        private void btnSupprimerCommande_Click(object sender, EventArgs e)
        {
            // Vérification si une commande est sélectionnée
            if (cbbCommandes.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner une commande à supprimer.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Demander une confirmation avant de supprimer
            DialogResult result = MessageBox.Show("Êtes-vous sûr de vouloir supprimer cette commande ?",
                                                  "Confirmation de suppression",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int id = (int)cbbCommandes.SelectedValue;

                    // Appeler la méthode de suppression
                    GestionCommande.supprimer(id);

                    // Rafraîchir la liste des commandes
                    dgvListeCommande.DataSource = GestionCommande.getCommandes();

                    // Mettre à jour la ComboBox
                    GestionInterface.remplirComboBox(cbbCommandes, GestionCommande.getIdNomPrenomCommande(), "patronyme", "id_Commande");

                    // Afficher un message de confirmation
                    MessageBox.Show("📦 Commande supprimée avec succès !", "Confirmation", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Rafraîchir les champs de texte
                    Rafraichirtxtb();
                }
                catch (Exception ex)
                {
                    // Afficher un message d'erreur en cas de problème lors de la suppression
                    MessageBox.Show($"Erreur lors de la suppression de la commande : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void btnModifierCommande_Click(object sender, EventArgs e)
        {
            // récupération des variables
            int id = (int)cbbCommandes.SelectedValue;
            string date = txtbDate.Text;
            int idClient = Convert.ToInt32(cbbIdClient.SelectedValue);

            // Vérification si la date est renseignée
            if (string.IsNullOrWhiteSpace(date))
            {
                MessageBox.Show("Veuillez entrer une date avant de modifier la commande.");
                return;
            }

            // Validation du format de la date
            DateTime dateCommande;
            if (!DateTime.TryParseExact(date, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateCommande))
            {
                MessageBox.Show("Veuillez entrer une date valide au format JJ/MM/AAAA.");
                return;
            }

            // Appel à la méthode pour modifier la commande
            try
            {
                GestionCommande.modifier(id, date, idClient);

                // Rafraîchir la liste des commandes
                dgvListeCommande.DataSource = GestionCommande.getCommandes();
                GestionInterface.remplirComboBox(cbbCommandes, GestionCommande.getIdNomPrenomCommande(), "patronyme", "id_Commande");

                // Rafraîchir le champ de texte
                Rafraichirtxtb();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la modification de la commande : {ex.Message}");
            }
        }


        private void cbbIdClientAj_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnAjouterCommande.Enabled = true;
        }

        private void dgvCommandeProduit_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCommandeProduit.Rows[e.RowIndex];

                bool estSelectionne = Convert.ToBoolean(row.Cells["Selectionner"].Value);
                int idProduit = Convert.ToInt32(row.Cells["idProduit"].Value);
                int nouvelleQuantite = Convert.ToInt32(row.Cells["quantite"].Value);
                int idCommande = Convert.ToInt32(cbbCommandes.SelectedValue);

                if (estSelectionne)
                {
                    // Vérifier si le produit existe déjà dans la commande
                    DataTable produitsCommandes = GestionCommande.getProduitsDeCommande(idCommande);
                    DataRow[] produitExistant = produitsCommandes.Select($"Id_Produit = {idProduit}");

                    if (produitExistant.Length > 0)
                    {
                        // Produit déjà présent -> Modifier la quantité
                        GestionCommande.modifierQuantiteProduit(idCommande, idProduit, nouvelleQuantite);
                    }
                    else
                    {
                        // Nouveau produit -> Ajouter dans la commande
                        GestionCommande.ajouterProduitACommande(idCommande, idProduit, nouvelleQuantite);
                    }
                }
                else
                {
                    // Supprimer le produit de la commande
                    GestionCommande.supprimerProduitDeCommande(idCommande, idProduit);
                }

                // Rafraîchir l'affichage
                ChargerProduitsCommandeDansDataGridView(idCommande);
            }
        }

    }
}
