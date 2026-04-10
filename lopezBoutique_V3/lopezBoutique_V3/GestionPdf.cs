using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lopezBoutique_V3
{
    public class GestionPdf
    {

        public static void CreationPDF(string[] args)
        {
            // Définir les paramètres pour remplir le PDF
            string nom = "Steve Jones";
            int age = 48;
            string adresse = "12 rue des palmiers, Béziers";

            // Chemin vers le fichier PDF de modèle
            string templatePdfPath = "C:/Users/eri34/Desktop/lopezBoutique_V3/pdfCmd/PDFCommande.pdf";

            // Chemin de sortie pour le nouveau fichier PDF rempli
            string outputPdfPath = "C:/Users/eri34/Desktop/lopezBoutique_V3/pdfCmd/PDFCommande1.pdf";

            RemplirPDF(templatePdfPath, outputPdfPath, nom, age, adresse);
        }

        static void RemplirPDF(string templatePdfPath, string outputPdfPath, string nom, int age, string adresse)
        {
            using (var existingFileStream = new FileStream(templatePdfPath, FileMode.Open))
            using (var newFileStream = new FileStream(outputPdfPath, FileMode.Create))
            {
                // Ouvrir le document PDF existant
                var pdfReader = new PdfReader(existingFileStream);
                var stamper = new PdfStamper(pdfReader, newFileStream);

                // Obtenez les champs de formulaire éditables du PDF
                var formFields = stamper.AcroFields;

                // Remplir les champs de formulaire avec les valeurs spécifiées
                formFields.SetField("Text1", nom);
                formFields.SetField("Text2", age.ToString());
                formFields.SetField("Text24", adresse);

                // Fermer le tampon et le lecteur PDF
                stamper.Close();
                pdfReader.Close();
            }
        }

    }
}
