namespace AutoEcole34
{
    partial class FrmConnexion
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblConnexion = new System.Windows.Forms.Label();
            this.lblNomServeur = new System.Windows.Forms.Label();
            this.lbNomBDD = new System.Windows.Forms.Label();
            this.chkBAuthWin = new System.Windows.Forms.CheckBox();
            this.btnConnexion = new System.Windows.Forms.Button();
            this.txtBoxServeur = new System.Windows.Forms.TextBox();
            this.txtBoxBDD = new System.Windows.Forms.TextBox();
            this.lblLogin = new System.Windows.Forms.Label();
            this.lblMdp = new System.Windows.Forms.Label();
            this.txtBoxLogin = new System.Windows.Forms.TextBox();
            this.txtBoxMDP = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblConnexion
            // 
            this.lblConnexion.AutoSize = true;
            this.lblConnexion.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConnexion.Location = new System.Drawing.Point(85, 61);
            this.lblConnexion.Name = "lblConnexion";
            this.lblConnexion.Size = new System.Drawing.Size(195, 13);
            this.lblConnexion.TabIndex = 0;
            this.lblConnexion.Text = "Connexion à la Base de Données";
            // 
            // lblNomServeur
            // 
            this.lblNomServeur.AutoSize = true;
            this.lblNomServeur.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomServeur.Location = new System.Drawing.Point(63, 135);
            this.lblNomServeur.Name = "lblNomServeur";
            this.lblNomServeur.Size = new System.Drawing.Size(90, 13);
            this.lblNomServeur.TabIndex = 1;
            this.lblNomServeur.Text = "Nom du Serveur :";
            // 
            // lbNomBDD
            // 
            this.lbNomBDD.AutoSize = true;
            this.lbNomBDD.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNomBDD.Location = new System.Drawing.Point(63, 183);
            this.lbNomBDD.Name = "lbNomBDD";
            this.lbNomBDD.Size = new System.Drawing.Size(87, 13);
            this.lbNomBDD.TabIndex = 2;
            this.lbNomBDD.Text = "Nom de la BDD :";
            // 
            // chkBAuthWin
            // 
            this.chkBAuthWin.AutoSize = true;
            this.chkBAuthWin.Location = new System.Drawing.Point(66, 235);
            this.chkBAuthWin.Name = "chkBAuthWin";
            this.chkBAuthWin.Size = new System.Drawing.Size(146, 17);
            this.chkBAuthWin.TabIndex = 3;
            this.chkBAuthWin.Text = "Authentification Windows";
            this.chkBAuthWin.UseVisualStyleBackColor = true;
            // 
            // btnConnexion
            // 
            this.btnConnexion.Location = new System.Drawing.Point(105, 409);
            this.btnConnexion.Name = "btnConnexion";
            this.btnConnexion.Size = new System.Drawing.Size(155, 23);
            this.btnConnexion.TabIndex = 4;
            this.btnConnexion.Text = "Connexion";
            this.btnConnexion.UseVisualStyleBackColor = true;
            this.btnConnexion.Click += new System.EventHandler(this.btnConnexion_Click);
            // 
            // txtBoxServeur
            // 
            this.txtBoxServeur.Location = new System.Drawing.Point(180, 132);
            this.txtBoxServeur.Name = "txtBoxServeur";
            this.txtBoxServeur.Size = new System.Drawing.Size(100, 20);
            this.txtBoxServeur.TabIndex = 5;
            // 
            // txtBoxBDD
            // 
            this.txtBoxBDD.Location = new System.Drawing.Point(180, 183);
            this.txtBoxBDD.Name = "txtBoxBDD";
            this.txtBoxBDD.Size = new System.Drawing.Size(100, 20);
            this.txtBoxBDD.TabIndex = 6;
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogin.Location = new System.Drawing.Point(63, 293);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(39, 13);
            this.lblLogin.TabIndex = 7;
            this.lblLogin.Text = "Login :";
            // 
            // lblMdp
            // 
            this.lblMdp.AutoSize = true;
            this.lblMdp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMdp.Location = new System.Drawing.Point(63, 335);
            this.lblMdp.Name = "lblMdp";
            this.lblMdp.Size = new System.Drawing.Size(78, 13);
            this.lblMdp.TabIndex = 8;
            this.lblMdp.Text = "Mot de Passe :";
            // 
            // txtBoxLogin
            // 
            this.txtBoxLogin.Location = new System.Drawing.Point(180, 290);
            this.txtBoxLogin.Name = "txtBoxLogin";
            this.txtBoxLogin.Size = new System.Drawing.Size(100, 20);
            this.txtBoxLogin.TabIndex = 9;
            // 
            // txtBoxMDP
            // 
            this.txtBoxMDP.Location = new System.Drawing.Point(180, 332);
            this.txtBoxMDP.Name = "txtBoxMDP";
            this.txtBoxMDP.PasswordChar = '*';
            this.txtBoxMDP.Size = new System.Drawing.Size(100, 20);
            this.txtBoxMDP.TabIndex = 10;
            // 
            // FrmConnexion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(360, 463);
            this.Controls.Add(this.txtBoxMDP);
            this.Controls.Add(this.txtBoxLogin);
            this.Controls.Add(this.lblMdp);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.txtBoxBDD);
            this.Controls.Add(this.txtBoxServeur);
            this.Controls.Add(this.btnConnexion);
            this.Controls.Add(this.chkBAuthWin);
            this.Controls.Add(this.lbNomBDD);
            this.Controls.Add(this.lblNomServeur);
            this.Controls.Add(this.lblConnexion);
            this.Name = "FrmConnexion";
            this.Text = "Formulaire de Connexion";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblConnexion;
        private System.Windows.Forms.Label lblNomServeur;
        private System.Windows.Forms.Label lbNomBDD;
        private System.Windows.Forms.CheckBox chkBAuthWin;
        private System.Windows.Forms.Button btnConnexion;
        private System.Windows.Forms.TextBox txtBoxServeur;
        private System.Windows.Forms.TextBox txtBoxBDD;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.Label lblMdp;
        private System.Windows.Forms.TextBox txtBoxLogin;
        private System.Windows.Forms.TextBox txtBoxMDP;
    }
}