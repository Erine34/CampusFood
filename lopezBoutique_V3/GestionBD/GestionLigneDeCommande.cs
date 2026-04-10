using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionBD.MySQL
{
    public class GestionLigneDeCommande : GestionBoutique
    {

        private static int numDataTable = 0;

        /// <summary>
        /// Retourne la liste de toutes les commandes
        /// </summary>
        /// <returns></returns>
        public static DataTable getLigneCommandes()
        {
            return getTuplesRequeteSelect("SELECT commande.id AS Id_de_la_Commande, client.nom AS Nom_du_Client, client.prenom AS Prenom_du_Client, produit.id AS Id_du_Produit, produit.nom AS Nom_du_Produit, lignedecommande.quantite AS Quantité, commande.date AS Date_de_Commande, produit.prix AS Prix_du_Produit FROM produit, lignedecommande, commande ,client WHERE produit.id = lignedecommande.idProduit AND lignedecommande.idCommande = commande.id AND commande.idClient = client.id", "TouteLesCommandes");
        }

        /// <summary>
        /// Retourne la liste de toutes les commandes par id
        /// </summary>
        /// <returns></returns>
        public static DataRow getCommandeById(int idCommande)
        {
            return getTuplesRequeteSelect("select * from lignedecommande where id = " + idCommande, " +LaCommandeParId").Rows[0];
        }

        /// <summary>
        /// Retourne la liste des Patronymes de commandes : id et date)
        /// </summary>
        /// <returns></returns>
        public static DataTable getDates()
        {
            return getTuplesRequeteSelect("SELECT id, CONCAT(UPPER(id),' ',date) AS Patronyme FROM commande", "TousLesPatronymescommandes");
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
        /// <param name="idClient">Numéro de client de la commande</param>
        public static void ajouterCommande(string date, int idClient)
        {
            executerRequeteAction("INSERT INTO commande (date, idClient) VALUES ('" + date + "','" + idClient + "')");
        }

        /// <summary>
        /// Ajoute une ligne de commande
        /// </summary>
        /// <param name="idCommande">Identifiant de la commande</param>
        /// <param name="idProduit">Identifiant du produit</param>
        /// <param name="quantiteeProduit">Quantiter du produit</param>
        public static void ajouterLigneCommande(int idCommande, int idProduit, int quantiteeProduit)
        {
            executerRequeteAction("INSERT INTO lignedecommande (idCommande, idProduit, QuantiteCom) VALUES (" + idCommande + "," + idProduit + "," + quantiteeProduit + ")");
        }

        /// <summary>
        /// Modifie les informations d'un commande
        /// </summary>
        /// <param name="id">Identifiant du commande à modifier</param>
        /// <param name="date">Date de la commande à modifier</param>
        /// <param name="idClient">Numéro de client de la commande à modifier</param>
        public static void modifier(int id, string date, int idClient)
        {
            executerRequeteAction("UPDATE commande SET date = '" + date + "',idClient = '" + idClient + "' WHERE id = " + id);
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

    }
}
