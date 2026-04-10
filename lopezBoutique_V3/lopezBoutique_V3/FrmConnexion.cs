using GestionBD;
using GestionBD.MySQL;
using System;
using MaterialSkin;
using MaterialSkin.Controls;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lopezBoutique_V3
{
    public partial class FrmConnexion : MaterialForm
    {
        public FrmConnexion()
        {
            InitializeComponent();
            GestionInterface.AppliquerStyleGlobal(this);
        }

        private void btnConnexion_Click(object sender, EventArgs e)
        {
            string email = txtBoxId.Text;
            string mdp = txtBoxMDP.Text;
            if (GestionConnexion.VerifConnexion(email, mdp))
            {
                FrmAccueil formulaire = new FrmAccueil();
                formulaire.Show();
                this.Hide();
            } 
            else
{
                erp.SetError(lblErreur, "L'email ou le mot de passe ne peut pas être vide.");
                lblErreur.Visible = true;
                return;
            }

        }

        private void boxMdp_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return) btnConnexion.PerformClick();
        }
    }
}
