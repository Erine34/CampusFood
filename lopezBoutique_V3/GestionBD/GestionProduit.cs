using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionBD.MySQL
{
    public class GestionProduit
    {
        
        /// <summary>
        /// Retourne la liste de tous les produits
        /// </summary>
        /// <returns></returns>
        public static DataTable getTuples()
        {
            return GestionBoutique.getTuplesRequeteSelect("select produit.id, produit.nom, produit.description, produit.image, fournisseur.nom as fournisseur, categorie.libelle as categorie, produit.prix, produit.stock FROM produit, fournisseur, categorie WHERE produit.idFournisseur = fournisseur.id AND produit.idCategorie = categorie.id", "TousLesProduits");    
        }

        /// <summary>
        /// Retourne la liste de tous les produits par id
        /// </summary>
        /// <returns></returns>
        public static DataRow getTupleById(int idProduit)
        {
            return GestionBoutique.getTuplesRequeteSelect("select * from produit where id = " + idProduit, " +LeProduitParId").Rows[0];
        }


        /// <summary>
        /// Retourne la liste des Patronymes de produits : id et nom)
        /// </summary>
        /// <returns></returns>
        public static DataTable getPatronymes()
        {
            return GestionBoutique.getTuplesRequeteSelect("SELECT id, CONCAT(UPPER(id),' ',nom) AS Patronyme FROM produit", "TousLesPatronymesproduits");
        }


        /// <summary>
        /// Recherche le nom du produit
        /// </summary>
        /// <returns></returns>
        public static DataTable getRecherche(string txtRecherche)
        {
            return GestionBoutique.getTuplesRequeteSelect("SELECT * FROM produit where nom LIKE '%" +txtRecherche +"%'", "RechercheParproduit");
        }

        /// <summary>
        /// Retourne le nombre de produits
        /// </summary>
        /// <returns></returns>
        public static int getNbTuples()
        {
            return Convert.ToInt16(GestionBoutique.getResultatRequeteScalaire("select count(*) from produit"));
        }

        /// <summary>
        /// Ajoute un produit
        /// </summary>
        /// <param name="nom">Nom du produit</param>
        /// <param name="description">Description du produit</param>
        /// <param name="prix">Prix du produit</param>
        /// <param name="image">Image du produit</param>
        /// <param name="idCategorie">Numéro de la catégorie du produit</param>
        /// <param name="idFournisseur">Numéro de fournisseur du produit</param>
        public static void ajouter(string nom, string description, string prix, string image, int idCategorie, int idFournisseur)
        {
           // string prixPoint = prix.ToString().Replace(",", ".");
            
            GestionBoutique.executerRequeteAction("INSERT INTO produit (nom, description, prix, image, idCategorie, idFournisseur) VALUES ('" + nom + "','" + description + "', '" + prix + "', '" + image + "' , '" + idCategorie + "', '" + idFournisseur + "')");
        }

        /// <summary>
        /// Modifie les informations d'un produit
        /// </summary>
        /// <param name="id">Identifiant du produit à modifier</param>
        /// <param name="nom">Nom du produit</param>
        /// <param name="description">Description du produit</param>
        /// <param name="prix">Prix du produit</param>
        /// <param name="image">Image du produit</param>
        /// <param name="idCategorie">Numéro de la catégorie du produit</param>
        /// <param name="idFournisseur">Numéro de fournisseur du produit</param>
        public static void modifier(int id, string nom, string description, string prix, string image, int idCategorie, int idFournisseur)
        {
            GestionBoutique.executerRequeteAction("UPDATE produit SET nom = '" + nom + "',description = '" + description + "',prix = '" + prix + "',image =" + image + ",idCategorie='" + idCategorie + "',idFournisseur = '" + idFournisseur + "' WHERE id = " + id) ;
        }

        /// <summary>
        /// Supprime un produit
        /// </summary>
        /// <param name="id">Identifiant du produit à supprimer</param>
        public static void supprimer(int id)
        {
            // Remarque : Si l'on veut que la suppression supprime aussi les commandes et lignesCommandes associées
            // Il faut alors ajouter sur les clés étrangères "ON DELETE CASCADE"

            GestionBoutique.executerRequeteAction("DELETE FROM produit WHERE id = " + id);
        }

    }
}
