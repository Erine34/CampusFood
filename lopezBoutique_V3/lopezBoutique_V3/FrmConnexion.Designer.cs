namespace lopezBoutique_V3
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
            this.components = new System.ComponentModel.Container();
            this.txtBoxMDP = new System.Windows.Forms.TextBox();
            this.txtBoxId = new System.Windows.Forms.TextBox();
            this.lblMdp = new System.Windows.Forms.Label();
            this.lblId = new System.Windows.Forms.Label();
            this.btnConnexion = new System.Windows.Forms.Button();
            this.lblErreur = new System.Windows.Forms.Label();
            this.erp = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.erp)).BeginInit();
            this.SuspendLayout();
            // 
            // txtBoxMDP
            // 
            this.txtBoxMDP.Location = new System.Drawing.Point(157, 146);
            this.txtBoxMDP.Name = "txtBoxMDP";
            this.txtBoxMDP.PasswordChar = '*';
            this.txtBoxMDP.Size = new System.Drawing.Size(141, 20);
            this.txtBoxMDP.TabIndex = 16;
            this.txtBoxMDP.Text = "JeGagneUnMaxDeBle!3";
            // 
            // txtBoxId
            // 
            this.txtBoxId.Location = new System.Drawing.Point(157, 104);
            this.txtBoxId.Name = "txtBoxId";
            this.txtBoxId.Size = new System.Drawing.Size(141, 20);
            this.txtBoxId.TabIndex = 15;
            this.txtBoxId.Text = "oalbertAdmin@gmail.com";
            // 
            // lblMdp
            // 
            this.lblMdp.AutoSize = true;
            this.lblMdp.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMdp.Location = new System.Drawing.Point(40, 149);
            this.lblMdp.Name = "lblMdp";
            this.lblMdp.Size = new System.Drawing.Size(78, 13);
            this.lblMdp.TabIndex = 14;
            this.lblMdp.Text = "Mot de Passe :";
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblId.Location = new System.Drawing.Point(59, 107);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(59, 13);
            this.lblId.TabIndex = 13;
            this.lblId.Text = "Identifiant :";
            // 
            // btnConnexion
            // 
            this.btnConnexion.Location = new System.Drawing.Point(91, 268);
            this.btnConnexion.Name = "btnConnexion";
            this.btnConnexion.Size = new System.Drawing.Size(155, 33);
            this.btnConnexion.TabIndex = 12;
            this.btnConnexion.Text = "Connexion";
            this.btnConnexion.UseVisualStyleBackColor = true;
            this.btnConnexion.Click += new System.EventHandler(this.btnConnexion_Click);
            // 
            // lblErreur
            // 
            this.lblErreur.AutoSize = true;
            this.lblErreur.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblErreur.ForeColor = System.Drawing.Color.Red;
            this.lblErreur.Location = new System.Drawing.Point(113, 218);
            this.lblErreur.Name = "lblErreur";
            this.lblErreur.Size = new System.Drawing.Size(174, 24);
            this.lblErreur.TabIndex = 17;
            this.lblErreur.Text = "Veuillez réessayer !";
            this.lblErreur.Visible = false;
            // 
            // erp
            // 
            this.erp.ContainerControl = this;
            // 
            // FrmConnexion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(345, 333);
            this.Controls.Add(this.lblErreur);
            this.Controls.Add(this.txtBoxMDP);
            this.Controls.Add(this.txtBoxId);
            this.Controls.Add(this.lblMdp);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.btnConnexion);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "FrmConnexion";
            this.Text = "Formulaire de Connexion";
            ((System.ComponentModel.ISupportInitialize)(this.erp)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtBoxMDP;
        private System.Windows.Forms.TextBox txtBoxId;
        private System.Windows.Forms.Label lblMdp;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Button btnConnexion;
        private System.Windows.Forms.Label lblErreur;
        private System.Windows.Forms.ErrorProvider erp;
    }
}