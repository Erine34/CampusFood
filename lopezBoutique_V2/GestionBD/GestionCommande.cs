using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionBD.MySQL
{
    public class GestionCommande
    {
        
        /// <summary>
        /// Retourne la liste de toutes les commandes
        /// </summary>
        /// <returns></returns>
        public static DataTable getTuples()
        {
            return GestionBoutique.getTuplesRequeteSelect("SELECT commande.id AS Id_de_la_Commande, client.nom AS Nom_du_Client, client.prenom AS Prenom_du_Client, produit.id AS Id_du_Produit, produit.nom AS Nom_du_Produit, lignedecommande.quantite AS Quantité, commande.date AS Date_de_Commande, produit.prix AS Prix_du_Produit FROM produit, lignedecommande, commande ,client WHERE produit.id = lignedecommande.idProduit AND lignedecommande.idCommande = commande.id AND commande.idClient = client.id", "TouteLesCommandes");    
        }

        /// <summary>
        /// Retourne la liste de toutes les commandes par id
        /// </summary>
        /// <returns></returns>
        public static DataRow getTupleById(int idCommande)
        {
            return GestionBoutique.getTuplesRequeteSelect("select * from commande where id = " + idCommande, " +LeClientParId").Rows[0];
        }

        /// <summary>
        /// Retourne la liste des Patronymes de commandes : id et nom prenom du client)
        /// </summary>
        /// <returns></returns>
        public static DataTable getPatronymes()
        { 
            return GestionBoutique.getTuplesRequeteSelect("SELECT id, CONCAT(UPPER(client.nom),' ',prenom) AS Patronyme FROM client", "TousLesPatronymescommandes");
        }

        /// <summary>
        /// Retourne le nombre de commandes
        /// </summary>
        /// <returns></returns>
        public static int getNbTuples()
        {
            return Convert.ToInt16(GestionBoutique.getResultatRequeteScalaire("select count(*) from commande"));
        }

        /// <summary>
        /// Ajoute un commande
        /// </summary>
        /// <param name="nom">Nom du commande</param>
        /// <param name="prenom">Prénom du commande</param>
        /// <param name="rue">Rue du commande</param>
        /// <param name="codePostal">Code postal du commande</param>
        /// <param name="ville">Ville du commande</param>
        /// <param name="tel">Téléphone du commande</param>
        /// <param name="email">Email du commande</param>
        public static void ajouter(string nom, string prenom, string rue, string codePostal, string ville, string tel, string email)
        {
            GestionBoutique.executerRequeteAction("INSERT INTO commande (nom, prenom, rue, codePostal, ville, tel, email) VALUES ('" + nom + "','" + prenom + "', '" + rue + "', '" + codePostal + "' , '" + ville + "', '" + tel + "', '" + email + "')");
        }

        /// <summary>
        /// Modifie les informations d'un commande
        /// </summary>
        /// <param name="id">Identifiant du commande à modifier</param>
        /// <param name="nom">Nom du commande à modifier</param>
        /// <param name="prenom">Prénom du commande à modifier</param>
        /// <param name="rue">Rue du commande à modifier</param>
        /// <param name="codePostal">Code postal du commande à modifier</param>
        /// <param name="ville">Ville du commande à modifier</param>
        /// <param name="tel">Téléphone du commande à modifier</param>
        /// <param name="email">Email du commande à modifier</param>
        public static void modifier(int id, string nom, string prenom, string rue, int codePostal, string ville, string tel, string email)
        {
            GestionBoutique.executerRequeteAction("UPDATE commande SET nom = '" + nom + "',prenom = '" + prenom + "',rue = '" + rue +"',codePostal =" + codePostal + ",ville='" + ville + "', tel = '" + tel + "', email='" + email + "' WHERE id = " + id) ;
        }

        /// <summary>
        /// Supprime un commande
        /// </summary>
        /// <param name="id">Identifiant du commande à supprimer</param>
        public static void supprimer(int id)
        {
            // Remarque : Si l'on veut que la suppression supprime aussi les commandes et lignesCommandes associées
            // Il faut alors ajouter sur les clés étrangères "ON DELETE CASCADE"

            GestionBoutique.executerRequeteAction("DELETE FROM commande WHERE id = " + id);
        }

    }
}
