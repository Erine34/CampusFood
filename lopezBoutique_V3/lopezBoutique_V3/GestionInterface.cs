using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lopezBoutique_V3
{
    internal class GestionInterface
    {

        public static void remplirComboBox(ComboBox maComboBox, DataTable maDataTable, string displayMember, string valueMember)
        {
            maComboBox.DataSource = maDataTable;
            maComboBox.DisplayMember = displayMember;
            maComboBox.ValueMember = valueMember;
        }

        public static void coloriserDataGrid(DataGridView monDataDridView)
        {
            // Police cohérente avec le style global
            monDataDridView.DefaultCellStyle.Font = new Font("Roboto", 10, FontStyle.Regular);

            // Couleur de sélection en accord avec un style moderne
            monDataDridView.DefaultCellStyle.SelectionBackColor = Color.FromArgb(108, 99, 255); // Couleur principale
            monDataDridView.DefaultCellStyle.SelectionForeColor = Color.White; // Texte clair sur fond sélectionné

            // Couleurs des lignes alternées
            monDataDridView.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240); // Gris clair
            monDataDridView.DefaultCellStyle.BackColor = Color.White; // Couleur de base des lignes
            monDataDridView.DefaultCellStyle.ForeColor = Color.Black; // Texte standard

            // En-têtes de colonnes
            monDataDridView.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(63, 81, 181); // Couleur primaire (bleu)
            monDataDridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; // Texte clair pour l'en-tête
            monDataDridView.ColumnHeadersDefaultCellStyle.Font = new Font("Roboto", 11, FontStyle.Bold); // Police en-tête

            // Bordures
            monDataDridView.GridColor = Color.LightGray; // Couleur des lignes de séparation

            // Désactiver les bordures 3D pour un look moderne
            monDataDridView.EnableHeadersVisualStyles = false;

            // Désactiver la sélection de ligne entière (optionnel, pour plus de flexibilité)
            monDataDridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }


        public static void AppliquerStyleGlobal(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Button button)
                {
                    // Styliser les boutons
                    button.BackColor = Color.FromArgb(63, 81, 181); // Couleur primaire
                    button.ForeColor = Color.White; // Texte en blanc
                    button.FlatStyle = FlatStyle.Flat; // Style moderne
                    button.Font = new Font("Roboto", 10, FontStyle.Bold); // Police
                }
                else if (control is Label label)
                {
                    // Styliser les labels
                    label.ForeColor = Color.FromArgb(33, 33, 33); // Texte noir/gris foncé
                    label.Font = new Font("Roboto", 10, FontStyle.Regular); // Police
                }
                else if (control is TextBox textBox)
                {
                    // Styliser les TextBox
                    textBox.BackColor = Color.White; // Fond blanc
                    textBox.ForeColor = Color.Black; // Texte noir
                    textBox.BorderStyle = BorderStyle.FixedSingle; // Bordure fine
                    textBox.Font = new Font("Roboto", 10, FontStyle.Regular); // Police
                }
                else if (control is DataGridView dataGridView)
                {
                    // Appel à votre méthode de stylisation de DataGridView
                    coloriserDataGrid((DataGridView)control);
                }

                // Appel récursif pour les contrôles enfants
                if (control.Controls.Count > 0)
                {
                    AppliquerStyleGlobal(control);
                }
            }
        }
        public static void StyliserTabPages(TabControl tabControl, Color backgroundColor, TabPage tabPageToExclude = null)
        {
            foreach (TabPage tabPage in tabControl.TabPages)
            {
                // Ignorer le TabPage spécifié
                if (tabPage == tabPageToExclude)
                {
                    continue;
                }

                // Appliquer une couleur de fond fixe
                tabPage.BackColor = backgroundColor;

                // Appliquer un style global aux contrôles de chaque TabPage
                foreach (Control control in tabPage.Controls)
                {
                    if (control is Label label)
                    {
                        label.ForeColor = Color.White; // Exemple : Texte en blanc
                    }
                    else if (control is Button button)
                    {
                        button.BackColor = Color.FromArgb(63, 81, 181); // Couleur des boutons
                        button.ForeColor = Color.White; // Texte en blanc
                        button.FlatStyle = FlatStyle.Flat; // Style moderne
                    }
                    else if (control is DataGridView dgv)
                    {
                        dgv.BackgroundColor = backgroundColor; // Fond uniforme pour le DataGridView
                    }
                }
            }
        }


        public static void StyliserTabControl(TabControl tabControl)
        {
            tabControl.BackColor = Color.FromArgb(34, 49, 63); // Fond pour le TabControl
            tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl.ItemSize = new Size(150, 40);
            tabControl.SizeMode = TabSizeMode.Fixed;

            tabControl.DrawItem += (sender, e) =>
            {
                Graphics g = e.Graphics;
                Rectangle tabBounds = tabControl.GetTabRect(e.Index);

                // Dessiner l'onglet actif/inactif
                g.FillRectangle(
                    new SolidBrush(e.State == DrawItemState.Selected ? Color.FromArgb(63, 81, 181) : Color.FromArgb(200, 200, 200)),
                    tabBounds
                );

                // Texte centré
                string tabText = tabControl.TabPages[e.Index].Text;
                TextRenderer.DrawText(
                    g, tabText, new Font("Roboto", 10, FontStyle.Bold), tabBounds,
                    e.State == DrawItemState.Selected ? Color.White : Color.Black,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
                );
            };

            // Animation : effet d’estompe fluide lors du changement de page
            tabControl.SelectedIndexChanged += (s, e) =>
            {
                TabControl tc = (TabControl)s;
                TabPage currentPage = tc.SelectedTab;

                // Masquer la TabPage actuelle et utiliser une animation d'estompe
                currentPage.Visible = false;
                Timer timer = new Timer { Interval = 25 };
                double opacity = 0.1;

                timer.Tick += (sender, args) =>
                {
                    opacity += 0.1;

                    // Appliquer l'opacité progressivement
                    if (opacity >= 1.0)
                    {
                        currentPage.Visible = true;
                        timer.Stop();
                    }
                };

                timer.Start();
            };
        }


        public static void AjusterColonnes(DataGridView dataGridView)
        {
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells; // Ajuster par contenu
            dataGridView.AutoResizeColumns(); // Forcer la mise à jour immédiate
        }


        public static bool isChaineValide(string chaine)
        {
            Regex myRegex;
            myRegex = new Regex("[a-zA-Z]");

            return myRegex.IsMatch(chaine); // retourne true ou false selon la vérification
        }


        internal static bool ContainsLetters(string text)
        {
            // Utiliser une expression régulière pour vérifier si le texte contient des lettres
            return Regex.IsMatch(text, "[a-zA-Z]");
        }

        public static bool ValiderChampsGenerique(params (TextBox textBox, Func<TextBox, bool> validation, string messageErreur)[] champs)
        {
            foreach (var champ in champs)
            {
                if (!champ.validation(champ.textBox))
                {
                    MessageBox.Show(champ.messageErreur, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    champ.textBox.Focus();
                    return false;
                }
            }
            return true;
        }


        // Vérifier si un champ est vide
        public static bool EstChampVide(TextBox textBox)
        {
            return string.IsNullOrWhiteSpace(textBox.Text);
        }

        // Vérifier si un champ contient uniquement des lettres
        public static bool EstTexteValide(TextBox textBox)
        {
            return Regex.IsMatch(textBox.Text, "^[a-zA-ZÀ-ÿ -]+$");
        }

        // Vérifier si un champ contient uniquement des chiffres
        public static bool EstNumerique(TextBox textBox)
        {
            return Regex.IsMatch(textBox.Text, "^[0-9]+$");
        }

        // Vérifier si un champ est une adresse e-mail valide
        public static bool EstEmailValide(TextBox textBox)
        {
            return Regex.IsMatch(textBox.Text, @"^[^\s@]+@[^\s@]+\.[^\s@]+$");
        }

        // Vérifier si un numéro de téléphone est valide (10 chiffres en France)
        public static bool EstTelephoneValide(TextBox textBox)
        {
            return Regex.IsMatch(textBox.Text, "^0[1-9][0-9]{8}$");
        }

        // Vérifier si un code postal est valide (5 chiffres)
        public static bool EstCodePostalValide(TextBox textBox)
        {
            // Supprime les espaces avant de valider
            string codePostal = textBox.Text.Trim();

            // Vérifie si le code postal est constitué uniquement de chiffres
            if (codePostal.All(Char.IsDigit) && codePostal.Length == 5)
            {
                return true; // Code postal valide
            }
            else
            {
                return false; // Code postal invalide
            }
        }

        public static bool EstRueValide(TextBox textBox)
        {
            return Regex.IsMatch(textBox.Text, "^[a-zA-Z0-9À-ÿ\\s\\-\\,\\.]+$");
        }

        // Vérifier si un champ contient une valeur numérique (mais autorise aussi les espaces et les tirets)
        public static bool EstNumeriqueAvecEspacesEtTirets(TextBox textBox)
        {
            return Regex.IsMatch(textBox.Text, "^[0-9 -]+$");
        }

        private bool EstDateValide(string date)
        {
            DateTime resultat;
            // Vérification du format jj/mm/aaaa
            return DateTime.TryParseExact(date, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out resultat);
        }


    }
}
