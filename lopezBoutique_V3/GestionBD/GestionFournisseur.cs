using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionBD.MySQL
{
    public class GestionFournisseur
    {
        
        /// <summary>
        /// Retourne la liste de tous les fournisseurs
        /// </summary>
        /// <returns></returns>
        public static DataTable getTuples()
        {
            return GestionBoutique.getTuplesRequeteSelect("select * FROM fournisseur", "TousLesFournisseur");    
        }

        /// <summary>
        /// Retourne la liste de tous les fournisseurs par id
        /// </summary>
        /// <returns></returns>
        public static DataRow getTupleById(int idFournisseur)
        {
            return GestionBoutique.getTuplesRequeteSelect("select * from fournisseur where id = " + idFournisseur, " +LeFournisseurParId").Rows[0];
        }

        /// <summary>
        /// Retourne la liste des Patronymes de fournisseurs : id et NOM)
        /// </summary>
        /// <returns></returns>
        public static DataTable getNom()
        { 
            return GestionBoutique.getTuplesRequeteSelect("SELECT id, nom FROM fournisseur", "TousLesPatronymesfournisseurs");
        }

        /// <summary>
        /// Recherche le n'importe quelle information du fournisseur 
        /// </summary>
        /// <returns></returns>
        public static DataTable getRecherche(string txtRecherche)
        {
            return GestionBoutique.getTuplesRequeteSelect("SELECT * FROM fournisseur where nom LIKE '%" + txtRecherche + "%'", "RechercheParFournisseur");
        }

        /// <summary>
        /// Retourne le nombre de fournisseurs
        /// </summary>
        /// <returns></returns>
        public static int getNbTuples()
        {
            return Convert.ToInt16(GestionBoutique.getResultatRequeteScalaire("select count(*) from fournisseur"));
        }

        /// <summary>
        /// Ajoute un fournisseur
        /// </summary>
        /// <param name="nom">Nom du fournisseur</param>
        /// <param name="rue">Rue du fournisseur</param>
        /// <param name="codePostal">Code postal du fournisseur</param>
        /// <param name="ville">Ville du fournisseur</param>
        /// <param name="tel">Téléphone du fournisseur</param>
        /// <param name="email">Email du fournisseur</param>
        public static void ajouter(string nom, string rue, string codePostal, string ville, string tel, string email)
        {
            GestionBoutique.executerRequeteAction("INSERT INTO fournisseur (nom, rue, codePostal, ville, tel, email) VALUES ('" + nom + "', '" + rue + "', '" + codePostal + "' , '" + ville + "', '" + tel + "', '" + email + "')");
        }

        /// <summary>
        /// Modifie les informations d'un fournisseur
        /// </summary>
        /// <param name="id">Identifiant du fournisseur à modifier</param>
        /// <param name="nom">Nom du fournisseur à modifier</param>
        /// <param name="rue">Rue du fournisseur à modifier</param>
        /// <param name="codePostal">Code postal du fournisseur à modifier</param>
        /// <param name="ville">Ville du fournisseur à modifier</param>
        /// <param name="tel">Téléphone du fournisseur à modifier</param>
        /// <param name="email">Email du fournisseur à modifier</param>
        public static void modifier(int id, string nom, string rue, int codePostal, string ville, string tel, string email)
        {
            GestionBoutique.executerRequeteAction("UPDATE fournisseur SET nom = '" + nom + "',rue = '" + rue +"',codePostal =" + codePostal + ",ville='" + ville + "', tel = '" + tel + "', email='" + email + "' WHERE id = " + id) ;
        }

        /// <summary>
        /// Supprime un fournisseur
        /// </summary>
        /// <param name="id">Identifiant du fournisseur à supprimer</param>
        public static void supprimer(int id)
        {
            // Remarque : Si l'on veut que la suppression supprime aussi les commandes et lignesCommandes associées
            // Il faut alors ajouter sur les clés étrangères "ON DELETE CASCADE"

            GestionBoutique.executerRequeteAction("DELETE FROM fournisseur WHERE id = " + id);
        }

    }
}
