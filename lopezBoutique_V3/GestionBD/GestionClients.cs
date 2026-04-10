using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;

namespace GestionBD.MySQL
{
    public class GestionClients
    {
        
        /// <summary>
        /// Retourne la liste de tous les clients
        /// </summary>
        /// <returns></returns>
        public static DataTable getTuples()
        {
            return GestionBoutique.getTuplesRequeteSelect("SELECT utilisateur.id, utilisateur.nom, utilisateur.prenom, utilisateur.passe, utilisateur.email, utilisateur.tel, utilisateur.totalAchats, utilisateur.isAdmin, adresse.id AS idAdresse, adresse.rue, adresse.cp, adresse.ville, adresse.type\r\nFROM utilisateur\r\nLEFT JOIN adresse ON utilisateur.id = adresse.idUtilisateur;", "TousClients");    
        }

        /// <summary>
        /// Retourne la liste de tous les clients par id
        /// </summary>
        /// <returns></returns>
        public static DataRow getTupleById(int idUtilisateur)
        {
            return GestionBoutique.getTuplesRequeteSelect("select * from utilisateur where id = " + idUtilisateur, " +LeClientParId").Rows[0];
        }

        /// <summary>
        /// Retourne la liste de toutes les adresses par id
        /// </summary>
        /// <returns></returns>
        public static DataRow getTupleAdresseById(int idUtilisateur)
        {
            return GestionBoutique.getTuplesRequeteSelect("select idUtilisateur, rue, cp, ville, type from adresse, utilisateur where utilisateur.id = " + idUtilisateur, " +LAdresseParId").Rows[0];
        }



        /// <summary>
        /// Retourne la liste des Patronymes de l'utilisateur : id et NOM prenom)
        /// </summary>
        /// <returns></returns>
        public static DataTable getPatronymes()
        { 
            return GestionBoutique.getTuplesRequeteSelect("SELECT utilisateur.id, CONCAT(UPPER(utilisateur.id), ' ', nom, ' ', prenom) AS Patronyme FROM utilisateur", "TousLesPatronymesClients");
        }

        /// <summary>
        /// Retourne la liste des adresses : id et cp)
        /// </summary>
        /// <returns></returns>
        public static DataTable getAdresses()
        {
            return GestionBoutique.getTuplesRequeteSelect("SELECT adresse.id, CONCAT(UPPER(utilisateur.id), ' ', nom, ' ', prenom) AS Patronyme FROM adresse, utilisateur WHERE utilisateur.id = adresse.idUtilisateur", "TousLesAdresses");
        }

        /// <summary>
        /// Retourne le type d'adresse : id et type)
        /// </summary>
        /// <returns></returns>
        public static DataTable getTypeAdresse()
        {
            return GestionBoutique.getTuplesRequeteSelect("SELECT id, type FROM adresse", "TousLesAdresses");
        }

        /// <summary>
        /// Recherche le n'importe quelle information du client 
        /// </summary>
        /// <returns></returns>
        public static DataTable getRecherche(string txtRecherche)
        {
            return GestionBoutique.getTuplesRequeteSelect("SELECT * FROM adresse, utilisateur where utilisateur.id = adresse.idUtilisateur AND nom LIKE '%" + txtRecherche + "%'", "RechercheParClient");
        }

        /// <summary>
        /// Retourne le nombre de clients
        /// </summary>
        /// <returns></returns>
        public static int getNbTuples()
        {
            return Convert.ToInt16(GestionBoutique.getResultatRequeteScalaire("select count(*) FROM adresse, utilisateur where utilisateur.id = adresse.idUtilisateur"));
        }

        /// <summary>
        /// Ajoute un client
        /// </summary>
        /// <param name="nom">Nom du client</param>
        /// <param name="prenom">Prénom du client</param>
        /// <param name="tel">Téléphone du client</param>
        /// <param name="email">Email du client</param>
        /// <param name="passe">Mot de passe du client</param>
        /// <param name="isAdmin">Droit du client</param>
        public static void ajouterUtilisateur(string nom, string prenom, string tel, string email, string passe, bool isAdmin)
        {
            GestionBoutique.executerRequeteAction("INSERT INTO utilisateur (passe, nom, prenom, email, isAdmin, tel) VALUES ('" + GestionMdpHachage.HashPassword(email + passe) + "','" + nom + "','" + prenom + "', '" + email + "', '" + isAdmin + "', '" + tel + "')");
        }

        /// <summary>
        /// Ajoute une adresse
        /// </summary>
        /// <param name="rue">Rue du client</param>
        /// <param name="CP">Code postal du client</param>
        /// <param name="ville">Ville du client</param>
        /// <param name="type">Type d'adresse</param>
        public static void ajouterAdresse(int id, string rue, string CP, string ville, string type)
        {
            GestionBoutique.executerRequeteAction("INSERT INTO adresse (idUtilisateur, rue, CP, ville, type) VALUES ('" + id + "','" + rue + "', '" + CP + "' , '" + ville + "','" + type + "')");
        }

        /// <summary>
        /// Modifie les informations d'un client
        /// </summary>
        /// <param name="id">Identifiant du client à modifier</param>
        /// <param name="nom">Nom du client à modifier</param>
        /// <param name="prenom">Prénom du client à modifier</param>
        /// <param name="tel">Téléphone du client à modifier</param>
        /// <param name="email">Email du client à modifier</param>
        public static void modifierUtilisateur(int id, string passe, string nom, string prenom, string email, string tel, bool isAdmin)
        {
            GestionBoutique.executerRequeteAction("UPDATE utilisateur SET passe = '" +  passe + "' ,nom = '" + nom + "',prenom = '" + prenom + "', email='" + email + "', tel = '" + tel + "', isAdmin='" + isAdmin + "' WHERE id = " + id) ;
        }

        /// <summary>
        /// Modifie les informations d'une adresse
        /// </summary>
        /// <param name="id">Identifiant du client à modifier</param>
        /// <param name="rue">Rue du client à modifier</param>
        /// <param name="codePostal">Code postal du client à modifier</param>
        /// <param name="ville">Ville du client à modifier</param>
        /// <param name="type">Type d'adresse à modifier</param>
        public static void modifierAdresse(int id, string rue, int codePostal, string ville, string type)
        {
            GestionBoutique.executerRequeteAction("UPDATE adresse SET rue = '" + rue + "',CP =" + codePostal + ",ville='" + ville + "',type='" + type + "' WHERE idUtilisateur = " + id);
        }

        /// <summary>
        /// Supprime un client
        /// </summary>
        /// <param name="id">Identifiant du client à supprimer</param>
        public static void supprimerUtilisateur(int id)
        {
            // Remarque : Si l'on veut que la suppression supprime aussi les commandes et lignesCommandes associées
            // Il faut alors ajouter sur les clés étrangères "ON DELETE CASCADE"

            GestionBoutique.executerRequeteAction("DELETE FROM utilisateur WHERE id = " + id);
        }

        /// <summary>
        /// Supprime un client
        /// </summary>
        /// <param name="id">Identifiant du client à supprimer</param>
        public static void supprimerAdresse(int id)
        {
            // Remarque : Si l'on veut que la suppression supprime aussi les commandes et lignesCommandes associées
            // Il faut alors ajouter sur les clés étrangères "ON DELETE CASCADE"

            GestionBoutique.executerRequeteAction("DELETE FROM adresse WHERE idUtilisateur = " + id);
        }



    }
}
