using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionBD.MySQL //Exemple de nom de namespace bien approprié pour ranger la classe
{
    internal static class MysqlConfig
    {
        public const string SERVEUR = "localhost";//"sio2.btssio.net";
        public const string BASE = "lopez1";//A adapter bien entendu...
        public const string UTILISATEUR = "root";//"lopez";
        public const string MOT_DE_PASSE = "";//"knabh";
    }

    internal class DatabaseHelper
    {
        public static MySqlConnection GetConnection()
        {
            // Construire la chaîne de connexion à partir des valeurs dans MysqlConfig
            string connectionString = $"Server={MysqlConfig.SERVEUR};Database={MysqlConfig.BASE};User ID={MysqlConfig.UTILISATEUR};Password={MysqlConfig.MOT_DE_PASSE};";

            // Retourner l'objet de connexion
            return new MySqlConnection(connectionString);
        }

        public static void TestConnection()
        {
            try
            {
                using (MySqlConnection connection = GetConnection())
                {
                    connection.Open();
                    Console.WriteLine("Connexion réussie à la base de données.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur lors de la connexion à la base de données : " + ex.Message);
            }
        }
    }
}
