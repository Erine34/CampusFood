using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;

namespace GestionBD.MySQL
{
    public static class GestionPs
    {
        #region champs statiques

        private static MySqlConnection maConnexion = new MySqlConnection();
        private static MySqlCommand maCommandeSpecialRequete = new MySqlCommand();
        private static MySqlDataAdapter monRemplisseur = new MySqlDataAdapter();
        private static DataSet monJeuDeDonnees = new DataSet();
        private static string maRequete;

        #endregion

        #region Méthodes statiques

        /// <summary>
        /// Permet de se connecter avec les infos de connexions de la classe MysqlConfig
        /// </summary>
        public static void seConnecter()
        {
            if (maConnexion.State == ConnectionState.Closed)
            {
                string maChaine = "Server=" + MysqlConfig.SERVEUR + ";Database=" + MysqlConfig.BASE + "; Uid=" + MysqlConfig.UTILISATEUR + "; Pwd=" + MysqlConfig.MOT_DE_PASSE + ";";

                maConnexion.ConnectionString = maChaine;
                maConnexion.Open();

                monJeuDeDonnees = new DataSet("dsGestionPs");
                monJeuDeDonnees.Clear();
                maCommandeSpecialRequete.CommandType = CommandType.Text;
                maCommandeSpecialRequete.Connection = maConnexion;
            }
        }

        /// <summary>
        /// Permet de se connecter avec des paramètres spécifiques.
        /// </summary>
        public static void seConnecter(string nomServeur, string nomBase, string nomUtilisateur, string motDePasse)
        {
            if (maConnexion.State == ConnectionState.Closed)
            {
                string maChaine = "Server=" + nomServeur + ";Database=" + nomBase + "; Uid=" + nomUtilisateur + "; Pwd=" + motDePasse + ";";

                maConnexion.ConnectionString = maChaine;
                maConnexion.Open();

                monJeuDeDonnees = new DataSet("dsGestionPs");
                monJeuDeDonnees.Clear();
                maCommandeSpecialRequete.CommandType = CommandType.Text;
                maCommandeSpecialRequete.Connection = maConnexion;
            }
        }

        /// <summary>
        /// Permet de vider le DataSet en mémoire.
        /// </summary>
        public static void viderJeuDonnees()
        {
            monJeuDeDonnees.Clear();
        }

        /// <summary>
        /// Exécute une procédure stockée sans paramètre.
        /// </summary>
        /// <param name="nomProcedure">Nom de la procédure stockée</param>
        public static void executerProcedureStockee(string nomProcedure)
        {
            maCommandeSpecialRequete.CommandType = CommandType.StoredProcedure;
            maCommandeSpecialRequete.CommandText = nomProcedure;
            maCommandeSpecialRequete.ExecuteNonQuery();
        }

        /// <summary>
        /// Exécute une procédure stockée avec des paramètres.
        /// </summary>
        /// <param name="nomProcedure">Nom de la procédure stockée</param>
        /// <param name="parametres">Dictionnaire des paramètres à passer</param>
        public static void executerProcedureStockee(string nomProcedure, Dictionary<string, object> parametres)
        {
            maCommandeSpecialRequete.CommandType = CommandType.StoredProcedure;
            maCommandeSpecialRequete.CommandText = nomProcedure;
            maCommandeSpecialRequete.Parameters.Clear();

            foreach (var param in parametres)
            {
                maCommandeSpecialRequete.Parameters.AddWithValue(param.Key, param.Value);
            }

            maCommandeSpecialRequete.ExecuteNonQuery();
        }

        /// <summary>
        /// Récupère le résultat d'une procédure stockée.
        /// </summary>
        /// <param name="nomProcedure">Nom de la procédure stockée</param>
        /// <param name="nomDataTable">Nom de la DataTable</param>
        /// <returns>DataTable contenant les résultats</returns>
        public static DataTable getResultatProcedureStockee(string nomProcedure, string nomDataTable)
        {
            maCommandeSpecialRequete.CommandType = CommandType.StoredProcedure;
            maCommandeSpecialRequete.CommandText = nomProcedure;
            monRemplisseur.SelectCommand = maCommandeSpecialRequete;

            if (monJeuDeDonnees.Tables.Contains(nomDataTable))
            {
                monJeuDeDonnees.Tables[nomDataTable].Clear();
            }

            monRemplisseur.Fill(monJeuDeDonnees, nomDataTable);
            return monJeuDeDonnees.Tables[nomDataTable];
        }

        #region Gestion des Produits

        public static DataTable getDetailsProduits()
        {
            return GestionBoutique.executerRequeteSelect("CALL '_selectDetailsProduits'","DétailsPrdouits");
        }

        public static void supprimerProduit(int idProduit)
        {
            GestionBoutique.executerRequeteAction("CALL '_deleteProduitById'('" + idProduit + "')");
        }

        #endregion


        #region Gestion des Commandes

        public static double getNBCommandesByClient_PS(int idClient)
        {
            return GestionBoutique.getResultatRequeteScalaire("CALL '_selectNbCommandesByClient_PS'('" + idClient + "')");
        }

        public static double getNBCommandesByClient_FS(int idClient)
        {
           return GestionBoutique.getResultatRequeteScalaire("SELECT '_selectNbCommandesByClient_FS'('" + idClient + "')");
        }

        #endregion

        #endregion
    }
}
