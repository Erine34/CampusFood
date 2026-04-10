using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionBD.MySQL
{
    public class GestionCategorie
    {
        
        /// <summary>
        /// Retourne la liste de tous les categories
        /// </summary>
        /// <returns></returns>
        public static DataTable getTuples()
        {
            return GestionBoutique.getTuplesRequeteSelect("select * from categorie", "Touscategories");    
        }

        /// <summary>
        /// Retourne la liste de tous les categories par id
        /// </summary>
        /// <returns></returns>
        public static DataRow getTupleById(int idCategorie)
        {
            return GestionBoutique.getTuplesRequeteSelect("select * from categorie where id = " + idCategorie, " +LecategorieParId").Rows[0];
        }

        /// <summary>
        /// Retourne la liste des Patronymes de categories : id et nom
        /// )
        /// </summary>
        /// <returns></returns>
        public static DataTable getLibelle()
        { 
            return GestionBoutique.getTuplesRequeteSelect("SELECT id,libelle FROM categorie", "TousLesPatronymescategories");
        }

        /// <summary>
        /// Recherche le n'importe quelle information du catégorie 
        /// </summary>
        /// <returns></returns>
        public static DataTable getRecherche(string txtRecherche)
        {
            return GestionBoutique.getTuplesRequeteSelect("SELECT * FROM categorie where libelle LIKE '%" + txtRecherche + "%'", "RechercheParCategorie");
        }

        /// <summary>
        /// Retourne le nombre de categories
        /// </summary>
        /// <returns></returns>
        public static int getNbTuples()
        {
            return Convert.ToInt16(GestionBoutique.getResultatRequeteScalaire("select count(*) from categorie"));
        }

        /// <summary>
        /// Ajoute un categorie
        /// </summary>
        /// <param name="libelle">Nom du categorie</param>
        public static void ajouter(string libelle)
        {
            GestionBoutique.executerRequeteAction("INSERT INTO categorie (libelle) VALUES ('" + libelle + "')");
        }

        /// <summary>
        /// Modifie les informations d'un categorie
        /// </summary>
        /// <param name="id">Identifiant du categorie à modifier</param>
        /// <param name="libelle">Nom du categorie</param>
        public static void modifier(int id, string libelle)
        {
            GestionBoutique.executerRequeteAction("UPDATE categorie SET libelle = '" + libelle + "' WHERE id = " + id) ;
        }

        /// <summary>
        /// Supprime un categorie
        /// </summary>
        /// <param name="id">Identifiant du categorie à supprimer</param>
        public static void supprimer(int id)
        {
            // Remarque : Si l'on veut que la suppression supprime aussi les commandes et lignesCommandes associées
            // Il faut alors ajouter sur les clés étrangères "ON DELETE CASCADE"

            GestionBoutique.executerRequeteAction("DELETE FROM categorie WHERE id = " + id);
        }



    }
}
