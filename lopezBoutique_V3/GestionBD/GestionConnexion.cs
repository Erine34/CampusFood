using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionBD.MySQL
{

    public class GestionConnexion
    {
        public static bool VerifConnexion(string email, string mdp)
        {

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(mdp))
            {
                // Si l'un des champs est vide, on retourne false directement
                Console.WriteLine("L'email ou le mot de passe est vide.");
                return false;
            }

            try
            {
                GestionBoutique.seConnecter();
                DataTable dtResultat = GestionBoutique.getTuplesRequeteSelect(
                    "SELECT * FROM utilisateur WHERE email = '" + email + "' and passe ='" + GestionMdpHachage.HashPassword(email+mdp)+ "' and isAdmin = 1",
                    "VerifConnexion"
                );

                // Vérifier s'il y a des résultats (si l'utilisateur et le mot de passe existent)
                if (dtResultat.Rows.Count > 0)
                {
                    return true;  // L'utilisateur existe et le mot de passe est correct
                }
                else
                {
                    // Aucune correspondance trouvée
                    return false;
                }
            }
            catch (Exception ex)
            {
                // Log l’erreur pour le débogage
                Console.WriteLine($"Erreur lors de la connexion : {ex.Message}");
                return false;
            }
        }


    }


}

