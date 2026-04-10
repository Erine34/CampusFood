using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lopezBoutique
{
    public partial class FrmSupprimerClient : Form
    {
        public FrmSupprimerClient()
        {
            InitializeComponent();
        }

        private void btnCreationClient_Click(object sender, EventArgs e)
        {

        }

        private void FrmSupprimerClient_Load(object sender, EventArgs e)
        {

            // à faire : désactivation des zones de saisies
            txtbNomClient.Enabled = false;
            txtbPrenomClient.Enabled = false;
            txtbRueClient.Enabled = false;
            txtbCpClient.Enabled = false;
            txtbVilleClient.Enabled = false;
            txtbTelClient.Enabled = false;
            txtbEmailClient.Enabled = false;
        }
    }
    
}
