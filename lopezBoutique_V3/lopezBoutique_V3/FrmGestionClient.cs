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
using lopezBoutique_V3;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Net.Sockets;
using System.Text.RegularExpressions;

namespace lopezBoutique_V3
{
    public partial class FrmGestionClient : MaterialForm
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
            DataTable clients = GestionClients.getPatronymes();  // Récupérer les données des clients
            GestionInterface.remplirComboBox(cbbClientsBest, clients, "Patronyme", "id");
            GestionInterface.remplirComboBox(cbAdresses, GestionClients.getAdresses(), "Patronyme", "id");
            GestionInterface.remplirComboBox(cbAdressesAj, GestionClients.getPatronymes(), "Patronyme", "id");
            // Remplir le ComboBox avec les options "Livraison" et "Facturation"
            cbTypeClient.Items.Add("Livraison");
            cbTypeClient.Items.Add("Facturation");
            cbTypeClient.SelectedIndex = 0; // Sélectionner par défaut "Livraison"
                                            // Remplir le ComboBox avec les options "Livraison" et "Facturation"
            cbTypeClientAj.Items.Add("Livraison");
            cbTypeClientAj.Items.Add("Facturation");
            cbTypeClientAj.SelectedIndex = 0; // Sélectionner par défaut "Livraison"


            btnSupprimerClient.Enabled = false;
            btnModifierClient.Enabled = false;

            btnAjouterAdresse.Enabled = false;
            btnSupprimerAdresse.Enabled = false;
            btnModifierAdresse.Enabled = false;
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

        private void cbClients_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnSupprimerClient.Enabled = true;
            btnModifierClient.Enabled = true;

            try
            {
                int idClient = (int)cbClients.SelectedValue;
                DataRow leClient = GestionClients.getTupleById(idClient);

                txtbPasseClient.Text = leClient[1].ToString();
                txtbNomClient.Text = leClient[2].ToString();
                txtbPrenomClient.Text = leClient[3].ToString();
                txtbEmailClient.Text = leClient[4].ToString();
                txtbTelClient.Text = leClient[5].ToString();
                txtbIsAdminClient.Text = leClient[6].ToString();
            }
            catch (Exception)
            {

            }
        }


        private void cbbClientsBest_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // Vérifier si une valeur a bien été sélectionnée dans la ComboBox
                if (cbbClientsBest.SelectedItem != null)
                {
                    // Récupérer le DataRowView sélectionné
                    DataRowView selectedRow = cbbClientsBest.SelectedItem as DataRowView;

                    // Vérifier si l'objet est valide et obtenir l'ID du client
                    if (selectedRow != null)
                    {
                        // Récupérer l'ID du client à partir de la colonne "id"
                        int idClient = Convert.ToInt32(selectedRow["id"]);

                        // Utiliser l'ID du client pour obtenir le nombre de commandes
                        double nbCommandes = GestionPs.getNBCommandesByClient_FS(idClient);

                        // Afficher ou utiliser le nombre de commandes
                        MessageBox.Show($"Le client avec l'ID {idClient} a {nbCommandes} commandes.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur est survenue : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbAdresses_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnSupprimerAdresse.Enabled = true;
            btnModifierAdresse.Enabled = true;

            try
            {
                int idAdresse = (int)cbAdresses.SelectedValue;
                DataRow lAdresse = GestionClients.getTupleAdresseById(idAdresse);

                txtbRueClient.Text = lAdresse[1].ToString();
                txtbCpClient.Text = lAdresse[2].ToString();
                txtbVilleClient.Text = lAdresse[3].ToString();
                cbTypeClient.Text = lAdresse[4].ToString();
            }
            catch (Exception)
            {

            }
        }

        private void cbAdressesAj_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnAjouterAdresse.Enabled = true;
        }

        private void btnSupprimerClient_Click(object sender, EventArgs e)
        {
            // Vérifier qu'un client est bien sélectionné
            if (cbClients.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un client à supprimer.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Arrêter l'exécution si aucun client n'est sélectionné
            }

            // Demander la confirmation de la suppression
            DialogResult result = MessageBox.Show("Êtes-vous sûr de vouloir supprimer ce client ?",
                                                  "Confirmation de suppression",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Warning);

            // Si l'utilisateur clique sur "Oui", procéder à la suppression
            if (result == DialogResult.Yes)
            {
                int id = (int)cbClients.SelectedValue;

                // Appeler la méthode de suppression
                GestionClients.supprimerUtilisateur(id);

                // Rafraîchir la liste des clients dans le DataGridView et ComboBox
                dgvListeClient.DataSource = GestionClients.getTuples();
                GestionInterface.remplirComboBox(cbClients, GestionClients.getPatronymes(), "Patronyme", "id");

                // Réinitialiser les champs de texte
                Rafraichirtxtb();
            }
        }

        private void btnAjouterClient_Click(object sender, EventArgs e)
        {
            // récupération des variables
            string nom = txtbNomClientAj.Text;
            string prenom = txtbPrenomClientAj.Text;
            string tel = txtbTelClientAj.Text;
            string email = txtbEmailClientAj.Text;
            string passe = txtbPasseClientAj.Text;

            // Conversion sécurisée du champ isAdmin
            bool isAdmin = false; // valeur par défaut
            if (!bool.TryParse(txtbIsAdminClientAj.Text, out isAdmin))
            {
                MessageBox.Show("Le champ 'Admin' doit être 'true' ou 'false'.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Arrêter l'exécution si la valeur n'est pas valide
            }

            // Validation des champs
            if (!GestionInterface.ValiderChampsGenerique(
                (txtbNomClientAj, GestionInterface.EstTexteValide, "Le nom doit contenir uniquement des lettres."),
                (txtbPrenomClientAj, GestionInterface.EstTexteValide, "Le prénom doit contenir uniquement des lettres."),
                (txtbEmailClientAj, GestionInterface.EstEmailValide, "L'email est invalide."),
                (txtbTelClientAj, GestionInterface.EstTelephoneValide, "Le téléphone doit être valide (10 chiffres).")
            ))
            {
                return;
            }

            // Hachage du mot de passe avant de l'envoyer à la base de données
            string motDePasseHache = GestionMdpHachage.HashPassword(passe);

            // Création de la requête SQL d'insertion avec le mot de passe haché
            GestionClients.ajouterUtilisateur(nom, prenom, tel, email, motDePasseHache, isAdmin);

            // Rafraîchissement des données
            dgvListeClient.DataSource = GestionClients.getTuples();
            GestionInterface.remplirComboBox(cbClients, GestionClients.getPatronymes(), "Patronyme", "id");

            // Rafraîchir les champs de texte
            Rafraichirtxtb();
        }


        private void btnModifierClient_Click(object sender, EventArgs e)
        {
            // Récupération des variables
            int id = (int)cbClients.SelectedValue;
            string nom = txtbNomClient.Text;
            string prenom = txtbPrenomClient.Text;
            string tel = txtbTelClient.Text;
            string email = txtbEmailClient.Text;
            string passe = txtbPasseClient.Text;

            // Conversion sécurisée du champ isAdmin
            bool isAdmin = false; // valeur par défaut
            if (!bool.TryParse(txtbIsAdminClient.Text, out isAdmin))
            {
                MessageBox.Show("Le champ 'Admin' doit être 'true' ou 'false'.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Arrêter l'exécution si la valeur n'est pas valide
            }

            // Validation des champs
            if (!GestionInterface.ValiderChampsGenerique(
                (txtbNomClient, GestionInterface.EstTexteValide, "Le nom doit contenir uniquement des lettres."),
                (txtbPrenomClient, GestionInterface.EstTexteValide, "Le prénom doit contenir uniquement des lettres."),
                (txtbEmailClient, GestionInterface.EstEmailValide, "L'email est invalide."),
                (txtbTelClient, GestionInterface.EstTelephoneValide, "Le téléphone doit être valide (10 chiffres).")
            ))
            {
                return;
            }

            // Demander à l'utilisateur s'il souhaite modifier le mot de passe
            DialogResult result = MessageBox.Show("Voulez-vous modifier le mot de passe ?", "Modifier le mot de passe", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            string motDePasseHache;

            if (result == DialogResult.Yes)
            {
                // Si l'utilisateur veut modifier le mot de passe, on le hache
                if (!string.IsNullOrEmpty(passe))
                {
                    motDePasseHache = GestionMdpHachage.HashPassword(passe);
                }
                else
                {
                    // Si le mot de passe est vide, vous pouvez afficher un message d'erreur ou le gérer différemment.
                    MessageBox.Show("Le mot de passe ne peut pas être vide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                motDePasseHache = passe;
            }

            // Appeler la méthode pour modifier les informations de l'utilisateur avec le mot de passe (haché ou non)
            GestionClients.modifierUtilisateur(id, motDePasseHache, nom, prenom, email, tel, isAdmin);

            // Rafraîchissement des données
            dgvListeClient.DataSource = GestionClients.getTuples();
            GestionInterface.remplirComboBox(cbClients, GestionClients.getPatronymes(), "Patronyme", "id");

            // Rafraîchir les champs de texte
            Rafraichirtxtb();
        }



        private void btnAjouterAdresse_Click(object sender, EventArgs e)
        {
            // récupération des variables
            int idUtilisateur = Convert.ToInt32(cbAdressesAj.SelectedValue);
            // Récupération des variables
            string rue = txtbRueClientAj.Text;
            string codePostal = txtbCpClientAj.Text;

            if (string.IsNullOrWhiteSpace(codePostal) || !codePostal.All(char.IsDigit))
            {
                MessageBox.Show("Le code postal doit contenir uniquement des chiffres.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            // Vérification que le code postal contient uniquement des chiffres
            if (string.IsNullOrWhiteSpace(codePostal) || !codePostal.All(char.IsDigit))
            {
                MessageBox.Show("Le code postal doit contenir uniquement des chiffres.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Arrêter l'exécution si le code postal est invalide
            }

            string ville = txtbVilleClientAj.Text;
            string type = cbTypeClientAj.SelectedItem.ToString(); // Récupérer "Livraison" ou "Facturation"

            // Validation des champs
            if (!GestionInterface.ValiderChampsGenerique(
                (txtbRueClientAj, GestionInterface.EstRueValide, "La rue doit contenir uniquement des lettres et des espaces."),
                (txtbVilleClientAj, GestionInterface.EstTexteValide, "La ville doit contenir uniquement des lettres et des espaces.")
            ))
            {
                return;
            }

            // Appeler la méthode pour ajouter l'adresse avec les informations saisies
            GestionClients.ajouterAdresse(idUtilisateur,rue, codePostal, ville, type);

            // Rafraîchir la liste des adresses dans le DataGridView
            dgvListeClient.DataSource = GestionClients.getTuples(); // Rafraîchir la source de données

            // Remplir à nouveau le ComboBox avec les adresses mises à jour
            GestionInterface.remplirComboBox(cbAdressesAj, GestionClients.getAdresses(), "Patronyme", "id");

            // Réinitialiser les champs de texte pour une nouvelle saisie
            Rafraichirtxtb();
        }

        private void btnSupprimerAdresse_Click(object sender, EventArgs e)
        {
            // Vérifier qu'une adresse est bien sélectionnée
            if (cbAdresses.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner une adresse à supprimer.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Arrêter l'exécution si aucune adresse n'est sélectionnée
            }

            int idAdresse = (int)cbAdresses.SelectedValue;

            // Appeler la méthode pour supprimer l'adresse avec l'id sélectionné
            GestionClients.supprimerAdresse(idAdresse);

            // Rafraîchir la liste des adresses dans le DataGridView
            dgvListeClient.DataSource = GestionClients.getTuples(); // Rafraîchir la source de données

            // Remplir à nouveau le ComboBox avec les adresses mises à jour
            GestionInterface.remplirComboBox(cbAdresses, GestionClients.getAdresses(), "Patronyme", "id");

            // Réinitialiser les champs de texte pour une nouvelle saisie
            Rafraichirtxtb();
        }


        private void btnModifierAdresse_Click(object sender, EventArgs e)
        {
            // Vérifier qu'une adresse est bien sélectionnée
            if (cbAdresses.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner une adresse à modifier.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Arrêter l'exécution si aucune adresse n'est sélectionnée
            }

            // Récupération des variables
            int idAdresse = (int)cbAdresses.SelectedValue;
            string rue = txtbRueClient.Text;
            int codePostal;

            // Vérification que le code postal est un entier valide
            if (!int.TryParse(txtbCpClient.Text, out codePostal))
            {
                MessageBox.Show("Le code postal doit être un nombre valide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // Arrêter l'exécution si le code postal n'est pas valide
            }

            string ville = txtbVilleClient.Text;
            string type = cbTypeClient.SelectedItem.ToString();  // Récupérer la valeur sélectionnée (Livraison ou Facturation)

            // Validation des champs
            if (!GestionInterface.ValiderChampsGenerique(
                (txtbRueClient, GestionInterface.EstRueValide, "La rue doit contenir uniquement des lettres et des espaces."),
                (txtbVilleClient, GestionInterface.EstTexteValide, "La ville doit contenir uniquement des lettres et des espaces."),
                (txtbCpClient, GestionInterface.EstCodePostalValide, "Le code postal doit être valide (5 chiffres).")
            ))
            {
                return;
            }

            // Appeler la méthode pour modifier l'adresse avec les informations saisies
            GestionClients.modifierAdresse(idAdresse, rue, codePostal, ville, type);

            // Rafraîchir la liste des adresses dans le DataGridView
            dgvListeClient.DataSource = GestionClients.getTuples(); // Rafraîchir la source de données

            // Remplir à nouveau le ComboBox avec les adresses mises à jour
            GestionInterface.remplirComboBox(cbAdresses, GestionClients.getAdresses(), "Patronyme", "id");

            // Réinitialiser les champs de texte pour une nouvelle saisie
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
            txtbPasseClient.Text = "";
            txtbIsAdminClient.Text = "";

            txtbNomClientAj.Text = "";
            txtbPrenomClientAj.Text = "";
            txtbRueClientAj.Text = "";
            txtbCpClientAj.Text = "";
            txtbVilleClientAj.Text = "";
            txtbTelClientAj.Text = "";
            txtbEmailClientAj.Text = "";
            txtbPasseClientAj.Text = "";
            txtbIsAdminClientAj.Text = "";
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            DataTable dataTableClient = GestionClients.getRecherche(txtRecherche.Text);
            dgvListeClient.DataSource = dataTableClient;
        }

    }
}
