using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace GestionBD.MySQL
{
    public class GestionCommande : GestionBoutique
    {

        private static int numDataTable = 0;

        /// <summary>
        /// Retourne la liste de toutes les commandes
        /// </summary>
        /// <returns></returns>
        public static DataTable getCommandes()
        {
            return getTuplesRequeteSelect("SELECT commande.id , utilisateur.nom AS Nom_du_Client, utilisateur.prenom AS Prenom_du_Client, produit.id AS Id_du_Produit, produit.nom AS Nom_du_Produit, lignedecommande.quantite AS Quantité, commande.date AS Date_de_Commande, produit.prix AS Prix_du_Produit FROM produit, lignedecommande, commande ,utilisateur WHERE produit.id = lignedecommande.idProduit AND lignedecommande.idCommande = commande.id AND commande.idUtilisateur = utilisateur.id ORDER BY commande.id", "TouteLesCommandes");
        }

        /// <summary>
        /// Retourne la liste de toutes les commandes par id
        /// </summary>
        /// <returns></returns>
        public static DataRow getTupleById(int idCommande)
        {
            return getTuplesRequeteSelect("select * from commande where id = " + idCommande, " +LaCommandeParId").Rows[0];
        }

        /// <summary>
        /// Retourne la liste des idEtDate de commandes : id et date)
        /// </summary>
        /// <returns></returns>
        public static DataTable getDates()
        {
            GestionCommande.numDataTable++;

            //return getTuplesRequeteSelect("SELECT id ,date FROM commande","ToutesLesDatescommandes"+ GestionCommande.numDataTable);
                     return getTuplesRequeteSelect("SELECT id, CONCAT(UPPER(id),' ',date) AS idEtDate FROM commande","ToutesLesDatescommandes"+ GestionCommande.numDataTable);

        }

        /// <summary>
        /// Retourne la liste des patronyme de commandes : id et date)
        /// </summary>
        /// <returns></returns>
        public static DataTable getIdNomPrenomCommande()
        {
            GestionCommande.numDataTable++;

            return getTuplesRequeteSelect("SELECT commande.id AS id_Commande, CONCAT(UPPER(commande.id),' ',nom, ' ', prenom) AS patronyme FROM commande, utilisateur WHERE idUtilisateur = utilisateur.id ORDER BY commande.id", "ToutesLesDatescommandes" + GestionCommande.numDataTable);

        }

        /// <summary>
        /// Retourne le nombre de commandes
        /// </summary>
        /// <returns></returns>
        public static int getNbCommandes()
        {
            return Convert.ToInt16(getResultatRequeteScalaire("select count(*) from commande"));
        }

        /// <summary>
        /// Retourne les produits d'une commande spécifique
        /// </summary>
        /// <returns>DataTable contenant les produits de la commande</returns>
        public static DataTable getProduitsDeCommande(int idCommande)
        {
            // Construire la requête SQL pour obtenir les produits associés à la commande
            string texteRequete =
                "SELECT produit.id AS Id_Produit,lignedecommande.quantite AS Quantite_Commandee, produit.nom AS Nom_Produit, produit.prix AS Prix_Produit, " +
                " produit.stock AS Stock_Produit " +
                "FROM produit " +
                "INNER JOIN lignedecommande ON produit.id = lignedecommande.idProduit " +
                "INNER JOIN commande ON lignedecommande.idCommande = commande.id " +
                "WHERE commande.id = " + idCommande;

            // Utiliser la méthode getTuplesRequeteSelect pour exécuter la requête et retourner les résultats
            return getTuplesRequeteSelect(texteRequete, "ProduitsDeCommande");
        }


        /// <summary>
        /// Recherche le nom de la commande
        /// </summary>
        /// <returns></returns>
        public static DataTable getRecherche(string txtRecherche)
        {
            return getTuplesRequeteSelect("SELECT * FROM commande where date LIKE '%" + txtRecherche + "%'", "RechercheCommande");
        }


        /// <summary>
        /// Ajoute un commande
        /// </summary>
        /// <param name="date">Date de la commande</param>
        /// <param name="idUtilisateur">Numéro de client de la commande</param>
        public static int ajouterCommande(string date, int idUtilisateur, List<Tuple<int, int>> produits)
        {
            int idCommande;

            // 🔹 Utilisation de la méthode GetConnection() pour obtenir la connexion MySQL
            using (MySqlConnection connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                string queryCommande = "INSERT INTO commande (date, idUtilisateur) VALUES (@date, @idUtilisateur); SELECT LAST_INSERT_ID();";

                using (MySqlCommand cmd = new MySqlCommand(queryCommande, connection))
                {
                    cmd.Parameters.AddWithValue("@date", date);
                    cmd.Parameters.AddWithValue("@idUtilisateur", idUtilisateur);
                    idCommande = Convert.ToInt32(cmd.ExecuteScalar());
                }
            }

            // 🔹 Insérer les produits associés
            foreach (var produit in produits)
            {
                ajouterLigneCommande(idCommande, produit.Item1, produit.Item2);
            }

            return idCommande;
        }



        /// <summary>
        /// Ajoute une ligne de commande
        /// </summary>
        /// <param name="idCommande">Identifiant de la commande</param>
        /// <param name="idProduit">Identifiant du produit</param>
        /// <param name="quantiteeProduit">Quantiter du produit</param>
        public static void ajouterLigneCommande(int idCommande, int idProduit, int quantiteeProduit)
        {
            executerRequeteAction("INSERT INTO lignedecommande (idCommande, idProduit, quantite) VALUES (" + idCommande + "," + idProduit + "," + quantiteeProduit + ")");
        }

        /// <summary>
        /// Modifie les informations d'un commande
        /// </summary>
        /// <param name="id">Identifiant du commande à modifier</param>
        /// <param name="date">Date de la commande à modifier</param>
        /// <param name="idUtilisateur">Numéro de client de la commande à modifier</param>
        public static void modifier(int id, string date, int idUtilisateur)
        {
            executerRequeteAction("UPDATE commande SET date = '" + date + "',idUtilisateur = '" + idUtilisateur + "' WHERE id = " + id);
        }

        /// <summary>
        /// Supprime un commande
        /// </summary>
        /// <param name="id">Identifiant du commande à supprimer</param>
        public static void supprimer(int id)
        {
            // Remarque : Si l'on veut que la suppression supprime aussi les commandes et lignesCommandes associées
            // Il faut alors ajouter sur les clés étrangères "ON DELETE CASCADE"

                executerRequeteAction("DELETE FROM commande WHERE id = " + id);
        }

        public static void modifierQuantiteProduit(int idCommande, int idProduit, int nouvelleQuantite)
        {
            executerRequeteAction("UPDATE lignedecommande SET quantite = " + nouvelleQuantite +
                                  " WHERE idCommande = " + idCommande + " AND idProduit = " + idProduit);
        }

        public static void supprimerProduitDeCommande(int idCommande, int idProduit)
        {
            executerRequeteAction("DELETE FROM lignedecommande WHERE " +
                "idCommande = " + idCommande + " AND idProduit = " + idProduit);
        }

        public static void ajouterProduitACommande(int idCommande, int idProduit, int quantite)
        {
            executerRequeteAction("INSERT INTO lignedecommande (idCommande, idProduit, quantite) " +
                                  "VALUES (" + idCommande + ", " + idProduit + ", " + quantite + ")");
        }


    }
}
