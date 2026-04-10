namespace lopezBoutique_V3
{
    partial class FrmGestionCommande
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
            this.dgvListeCommande = new System.Windows.Forms.DataGridView();
            this.lblRecherche = new System.Windows.Forms.Label();
            this.txtRecherche = new System.Windows.Forms.TextBox();
            this.tbcControle = new System.Windows.Forms.TabControl();
            this.tbpAjouter = new System.Windows.Forms.TabPage();
            this.grpbAjouter = new System.Windows.Forms.GroupBox();
            this.txtbDateAj = new System.Windows.Forms.TextBox();
            this.lblDateAj = new System.Windows.Forms.Label();
            this.dgvCommandeProduitAj = new System.Windows.Forms.DataGridView();
            this.cbbIdClientAj = new System.Windows.Forms.ComboBox();
            this.btnAjouterCommande = new System.Windows.Forms.Button();
            this.lblIdClientAj = new System.Windows.Forms.Label();
            this.tbpAction = new System.Windows.Forms.TabPage();
            this.grpbAction = new System.Windows.Forms.GroupBox();
            this.cbbCommandes = new System.Windows.Forms.ComboBox();
            this.dgvCommandeProduit = new System.Windows.Forms.DataGridView();
            this.cbbIdClient = new System.Windows.Forms.ComboBox();
            this.btnModifierCommande = new System.Windows.Forms.Button();
            this.lblIdCommande = new System.Windows.Forms.Label();
            this.btnSupprimerCommande = new System.Windows.Forms.Button();
            this.lblIdClient = new System.Windows.Forms.Label();
            this.txtbDate = new System.Windows.Forms.TextBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.pnlFond = new System.Windows.Forms.Panel();
            this.btnCategorie = new System.Windows.Forms.Button();
            this.btnCommande = new System.Windows.Forms.Button();
            this.btnClient = new System.Windows.Forms.Button();
            this.btnAccueil = new System.Windows.Forms.Button();
            this.btnProduit = new System.Windows.Forms.Button();
            this.btnFournisseur = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeCommande)).BeginInit();
            this.tbcControle.SuspendLayout();
            this.tbpAjouter.SuspendLayout();
            this.grpbAjouter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCommandeProduitAj)).BeginInit();
            this.tbpAction.SuspendLayout();
            this.grpbAction.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCommandeProduit)).BeginInit();
            this.pnlFond.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvListeCommande
            // 
            this.dgvListeCommande.AllowUserToAddRows = false;
            this.dgvListeCommande.AllowUserToDeleteRows = false;
            this.dgvListeCommande.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListeCommande.Location = new System.Drawing.Point(194, 67);
            this.dgvListeCommande.Name = "dgvListeCommande";
            this.dgvListeCommande.ReadOnly = true;
            this.dgvListeCommande.Size = new System.Drawing.Size(847, 250);
            this.dgvListeCommande.TabIndex = 5;
            // 
            // lblRecherche
            // 
            this.lblRecherche.AutoSize = true;
            this.lblRecherche.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecherche.Location = new System.Drawing.Point(730, 324);
            this.lblRecherche.Name = "lblRecherche";
            this.lblRecherche.Size = new System.Drawing.Size(73, 15);
            this.lblRecherche.TabIndex = 49;
            this.lblRecherche.Text = "Recherche :";
            // 
            // txtRecherche
            // 
            this.txtRecherche.Location = new System.Drawing.Point(809, 323);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(181, 20);
            this.txtRecherche.TabIndex = 48;
            // 
            // tbcControle
            // 
            this.tbcControle.Controls.Add(this.tbpAjouter);
            this.tbcControle.Controls.Add(this.tbpAction);
            this.tbcControle.Location = new System.Drawing.Point(217, 342);
            this.tbcControle.Name = "tbcControle";
            this.tbcControle.SelectedIndex = 0;
            this.tbcControle.Size = new System.Drawing.Size(796, 323);
            this.tbcControle.TabIndex = 50;
            // 
            // tbpAjouter
            // 
            this.tbpAjouter.Controls.Add(this.grpbAjouter);
            this.tbpAjouter.Location = new System.Drawing.Point(4, 22);
            this.tbpAjouter.Name = "tbpAjouter";
            this.tbpAjouter.Padding = new System.Windows.Forms.Padding(3);
            this.tbpAjouter.Size = new System.Drawing.Size(788, 297);
            this.tbpAjouter.TabIndex = 0;
            this.tbpAjouter.Text = "Ajouter";
            this.tbpAjouter.UseVisualStyleBackColor = true;
            // 
            // grpbAjouter
            // 
            this.grpbAjouter.Controls.Add(this.txtbDateAj);
            this.grpbAjouter.Controls.Add(this.lblDateAj);
            this.grpbAjouter.Controls.Add(this.dgvCommandeProduitAj);
            this.grpbAjouter.Controls.Add(this.cbbIdClientAj);
            this.grpbAjouter.Controls.Add(this.btnAjouterCommande);
            this.grpbAjouter.Controls.Add(this.lblIdClientAj);
            this.grpbAjouter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbAjouter.Location = new System.Drawing.Point(6, 6);
            this.grpbAjouter.Name = "grpbAjouter";
            this.grpbAjouter.Size = new System.Drawing.Size(776, 285);
            this.grpbAjouter.TabIndex = 16;
            this.grpbAjouter.TabStop = false;
            // 
            // txtbDateAj
            // 
            this.txtbDateAj.Location = new System.Drawing.Point(133, 132);
            this.txtbDateAj.Name = "txtbDateAj";
            this.txtbDateAj.Size = new System.Drawing.Size(181, 22);
            this.txtbDateAj.TabIndex = 48;
            // 
            // lblDateAj
            // 
            this.lblDateAj.AutoSize = true;
            this.lblDateAj.Location = new System.Drawing.Point(71, 135);
            this.lblDateAj.Name = "lblDateAj";
            this.lblDateAj.Size = new System.Drawing.Size(42, 16);
            this.lblDateAj.TabIndex = 47;
            this.lblDateAj.Text = "Date :";
            // 
            // dgvCommandeProduitAj
            // 
            this.dgvCommandeProduitAj.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCommandeProduitAj.Location = new System.Drawing.Point(340, 26);
            this.dgvCommandeProduitAj.Name = "dgvCommandeProduitAj";
            this.dgvCommandeProduitAj.Size = new System.Drawing.Size(423, 240);
            this.dgvCommandeProduitAj.TabIndex = 46;
            // 
            // cbbIdClientAj
            // 
            this.cbbIdClientAj.FormattingEnabled = true;
            this.cbbIdClientAj.Location = new System.Drawing.Point(133, 86);
            this.cbbIdClientAj.Name = "cbbIdClientAj";
            this.cbbIdClientAj.Size = new System.Drawing.Size(181, 24);
            this.cbbIdClientAj.TabIndex = 36;
            this.cbbIdClientAj.SelectedIndexChanged += new System.EventHandler(this.cbbIdClientAj_SelectedIndexChanged);
            // 
            // btnAjouterCommande
            // 
            this.btnAjouterCommande.Location = new System.Drawing.Point(107, 178);
            this.btnAjouterCommande.Name = "btnAjouterCommande";
            this.btnAjouterCommande.Size = new System.Drawing.Size(145, 48);
            this.btnAjouterCommande.TabIndex = 32;
            this.btnAjouterCommande.Text = "Ajouter";
            this.btnAjouterCommande.UseVisualStyleBackColor = true;
            this.btnAjouterCommande.Click += new System.EventHandler(this.btnAjouterCommande_Click);
            // 
            // lblIdClientAj
            // 
            this.lblIdClientAj.AutoSize = true;
            this.lblIdClientAj.Location = new System.Drawing.Point(16, 89);
            this.lblIdClientAj.Name = "lblIdClientAj";
            this.lblIdClientAj.Size = new System.Drawing.Size(97, 16);
            this.lblIdClientAj.TabIndex = 27;
            this.lblIdClientAj.Text = "Numéro Client :";
            // 
            // tbpAction
            // 
            this.tbpAction.Controls.Add(this.grpbAction);
            this.tbpAction.Location = new System.Drawing.Point(4, 22);
            this.tbpAction.Name = "tbpAction";
            this.tbpAction.Padding = new System.Windows.Forms.Padding(3);
            this.tbpAction.Size = new System.Drawing.Size(788, 297);
            this.tbpAction.TabIndex = 1;
            this.tbpAction.Text = "Supprimer/Modifier";
            this.tbpAction.UseVisualStyleBackColor = true;
            // 
            // grpbAction
            // 
            this.grpbAction.Controls.Add(this.cbbCommandes);
            this.grpbAction.Controls.Add(this.dgvCommandeProduit);
            this.grpbAction.Controls.Add(this.cbbIdClient);
            this.grpbAction.Controls.Add(this.btnModifierCommande);
            this.grpbAction.Controls.Add(this.lblIdCommande);
            this.grpbAction.Controls.Add(this.btnSupprimerCommande);
            this.grpbAction.Controls.Add(this.lblIdClient);
            this.grpbAction.Controls.Add(this.txtbDate);
            this.grpbAction.Controls.Add(this.lblDate);
            this.grpbAction.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbAction.Location = new System.Drawing.Point(3, 3);
            this.grpbAction.Name = "grpbAction";
            this.grpbAction.Size = new System.Drawing.Size(779, 291);
            this.grpbAction.TabIndex = 18;
            this.grpbAction.TabStop = false;
            // 
            // cbbCommandes
            // 
            this.cbbCommandes.FormattingEnabled = true;
            this.cbbCommandes.Location = new System.Drawing.Point(123, 24);
            this.cbbCommandes.Name = "cbbCommandes";
            this.cbbCommandes.Size = new System.Drawing.Size(181, 24);
            this.cbbCommandes.TabIndex = 48;
            this.cbbCommandes.SelectedIndexChanged += new System.EventHandler(this.cbbCommandes_SelectedIndexChanged);
            // 
            // dgvCommandeProduit
            // 
            this.dgvCommandeProduit.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCommandeProduit.Location = new System.Drawing.Point(343, 24);
            this.dgvCommandeProduit.Name = "dgvCommandeProduit";
            this.dgvCommandeProduit.Size = new System.Drawing.Size(423, 249);
            this.dgvCommandeProduit.TabIndex = 47;
            this.dgvCommandeProduit.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCommandeProduit_CellValueChanged);
            // 
            // cbbIdClient
            // 
            this.cbbIdClient.FormattingEnabled = true;
            this.cbbIdClient.Location = new System.Drawing.Point(123, 86);
            this.cbbIdClient.Name = "cbbIdClient";
            this.cbbIdClient.Size = new System.Drawing.Size(181, 24);
            this.cbbIdClient.TabIndex = 34;
            // 
            // btnModifierCommande
            // 
            this.btnModifierCommande.Location = new System.Drawing.Point(178, 184);
            this.btnModifierCommande.Name = "btnModifierCommande";
            this.btnModifierCommande.Size = new System.Drawing.Size(145, 48);
            this.btnModifierCommande.TabIndex = 33;
            this.btnModifierCommande.Text = "Modifier";
            this.btnModifierCommande.UseVisualStyleBackColor = true;
            this.btnModifierCommande.Click += new System.EventHandler(this.btnModifierCommande_Click);
            // 
            // lblIdCommande
            // 
            this.lblIdCommande.AutoSize = true;
            this.lblIdCommande.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIdCommande.Location = new System.Drawing.Point(93, 24);
            this.lblIdCommande.Name = "lblIdCommande";
            this.lblIdCommande.Size = new System.Drawing.Size(24, 16);
            this.lblIdCommande.TabIndex = 19;
            this.lblIdCommande.Text = "Id :";
            // 
            // btnSupprimerCommande
            // 
            this.btnSupprimerCommande.Location = new System.Drawing.Point(17, 184);
            this.btnSupprimerCommande.Name = "btnSupprimerCommande";
            this.btnSupprimerCommande.Size = new System.Drawing.Size(145, 48);
            this.btnSupprimerCommande.TabIndex = 32;
            this.btnSupprimerCommande.Text = "Supprimer";
            this.btnSupprimerCommande.UseVisualStyleBackColor = true;
            this.btnSupprimerCommande.Click += new System.EventHandler(this.btnSupprimerCommande_Click);
            // 
            // lblIdClient
            // 
            this.lblIdClient.AutoSize = true;
            this.lblIdClient.Location = new System.Drawing.Point(20, 89);
            this.lblIdClient.Name = "lblIdClient";
            this.lblIdClient.Size = new System.Drawing.Size(97, 16);
            this.lblIdClient.TabIndex = 27;
            this.lblIdClient.Text = "Numéro Client :";
            // 
            // txtbDate
            // 
            this.txtbDate.Location = new System.Drawing.Point(123, 116);
            this.txtbDate.Name = "txtbDate";
            this.txtbDate.Size = new System.Drawing.Size(181, 22);
            this.txtbDate.TabIndex = 21;
            this.txtbDate.TextChanged += new System.EventHandler(this.txtbDate_TextChanged);
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(75, 119);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(42, 16);
            this.lblDate.TabIndex = 19;
            this.lblDate.Text = "Date :";
            // 
            // pnlFond
            // 
            this.pnlFond.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(211)))), ((int)(((byte)(224)))));
            this.pnlFond.Controls.Add(this.btnCategorie);
            this.pnlFond.Controls.Add(this.btnCommande);
            this.pnlFond.Controls.Add(this.btnClient);
            this.pnlFond.Controls.Add(this.btnAccueil);
            this.pnlFond.Controls.Add(this.btnProduit);
            this.pnlFond.Controls.Add(this.btnFournisseur);
            this.pnlFond.Location = new System.Drawing.Point(12, 59);
            this.pnlFond.Name = "pnlFond";
            this.pnlFond.Size = new System.Drawing.Size(161, 606);
            this.pnlFond.TabIndex = 51;
            // 
            // btnCategorie
            // 
            this.btnCategorie.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(177)))), ((int)(((byte)(200)))));
            this.btnCategorie.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCategorie.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(68)))), ((int)(((byte)(85)))));
            this.btnCategorie.Location = new System.Drawing.Point(14, 327);
            this.btnCategorie.Name = "btnCategorie";
            this.btnCategorie.Size = new System.Drawing.Size(131, 37);
            this.btnCategorie.TabIndex = 64;
            this.btnCategorie.Text = "Catégorie";
            this.btnCategorie.UseVisualStyleBackColor = false;
            this.btnCategorie.Click += new System.EventHandler(this.btnCategorie_Click);
            // 
            // btnCommande
            // 
            this.btnCommande.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(177)))), ((int)(((byte)(200)))));
            this.btnCommande.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCommande.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(68)))), ((int)(((byte)(85)))));
            this.btnCommande.Location = new System.Drawing.Point(14, 397);
            this.btnCommande.Name = "btnCommande";
            this.btnCommande.Size = new System.Drawing.Size(131, 37);
            this.btnCommande.TabIndex = 63;
            this.btnCommande.Text = "Commande";
            this.btnCommande.UseVisualStyleBackColor = false;
            this.btnCommande.Click += new System.EventHandler(this.btnCommande_Click);
            // 
            // btnClient
            // 
            this.btnClient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(177)))), ((int)(((byte)(200)))));
            this.btnClient.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClient.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(68)))), ((int)(((byte)(85)))));
            this.btnClient.Location = new System.Drawing.Point(14, 114);
            this.btnClient.Name = "btnClient";
            this.btnClient.Size = new System.Drawing.Size(131, 37);
            this.btnClient.TabIndex = 62;
            this.btnClient.Text = "Client";
            this.btnClient.UseVisualStyleBackColor = false;
            this.btnClient.Click += new System.EventHandler(this.btnClient_Click);
            // 
            // btnAccueil
            // 
            this.btnAccueil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(177)))), ((int)(((byte)(200)))));
            this.btnAccueil.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAccueil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(68)))), ((int)(((byte)(85)))));
            this.btnAccueil.Location = new System.Drawing.Point(14, 42);
            this.btnAccueil.Name = "btnAccueil";
            this.btnAccueil.Size = new System.Drawing.Size(131, 37);
            this.btnAccueil.TabIndex = 59;
            this.btnAccueil.Text = "Accueil";
            this.btnAccueil.UseVisualStyleBackColor = false;
            this.btnAccueil.Click += new System.EventHandler(this.btnAccueil_Click);
            // 
            // btnProduit
            // 
            this.btnProduit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(177)))), ((int)(((byte)(200)))));
            this.btnProduit.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProduit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(68)))), ((int)(((byte)(85)))));
            this.btnProduit.Location = new System.Drawing.Point(14, 256);
            this.btnProduit.Name = "btnProduit";
            this.btnProduit.Size = new System.Drawing.Size(131, 37);
            this.btnProduit.TabIndex = 61;
            this.btnProduit.Text = "Produit";
            this.btnProduit.UseVisualStyleBackColor = false;
            this.btnProduit.Click += new System.EventHandler(this.btnProduit_Click);
            // 
            // btnFournisseur
            // 
            this.btnFournisseur.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(177)))), ((int)(((byte)(200)))));
            this.btnFournisseur.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFournisseur.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(68)))), ((int)(((byte)(85)))));
            this.btnFournisseur.Location = new System.Drawing.Point(14, 185);
            this.btnFournisseur.Name = "btnFournisseur";
            this.btnFournisseur.Size = new System.Drawing.Size(131, 37);
            this.btnFournisseur.TabIndex = 60;
            this.btnFournisseur.Text = "Fournisseur";
            this.btnFournisseur.UseVisualStyleBackColor = false;
            this.btnFournisseur.Click += new System.EventHandler(this.btnFournisseur_Click);
            // 
            // FrmGestionCommande
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(246)))), ((int)(((byte)(236)))));
            this.ClientSize = new System.Drawing.Size(1083, 726);
            this.Controls.Add(this.pnlFond);
            this.Controls.Add(this.tbcControle);
            this.Controls.Add(this.lblRecherche);
            this.Controls.Add(this.txtRecherche);
            this.Controls.Add(this.dgvListeCommande);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "FrmGestionCommande";
            this.Text = "Gestion des Commandes";
            this.Load += new System.EventHandler(this.FrmGestionCommande_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeCommande)).EndInit();
            this.tbcControle.ResumeLayout(false);
            this.tbpAjouter.ResumeLayout(false);
            this.grpbAjouter.ResumeLayout(false);
            this.grpbAjouter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCommandeProduitAj)).EndInit();
            this.tbpAction.ResumeLayout(false);
            this.grpbAction.ResumeLayout(false);
            this.grpbAction.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCommandeProduit)).EndInit();
            this.pnlFond.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvListeCommande;
        private System.Windows.Forms.Label lblRecherche;
        private System.Windows.Forms.TextBox txtRecherche;
        private System.Windows.Forms.TabControl tbcControle;
        private System.Windows.Forms.TabPage tbpAjouter;
        private System.Windows.Forms.GroupBox grpbAjouter;
        private System.Windows.Forms.ComboBox cbbIdClientAj;
        private System.Windows.Forms.Button btnAjouterCommande;
        private System.Windows.Forms.Label lblIdClientAj;
        private System.Windows.Forms.TabPage tbpAction;
        private System.Windows.Forms.GroupBox grpbAction;
        private System.Windows.Forms.ComboBox cbbIdClient;
        private System.Windows.Forms.Button btnModifierCommande;
        private System.Windows.Forms.Label lblIdCommande;
        private System.Windows.Forms.Button btnSupprimerCommande;
        private System.Windows.Forms.Label lblIdClient;
        private System.Windows.Forms.TextBox txtbDate;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Panel pnlFond;
        private System.Windows.Forms.Button btnCategorie;
        private System.Windows.Forms.Button btnCommande;
        private System.Windows.Forms.Button btnClient;
        private System.Windows.Forms.Button btnAccueil;
        private System.Windows.Forms.Button btnProduit;
        private System.Windows.Forms.Button btnFournisseur;
        private System.Windows.Forms.DataGridView dgvCommandeProduitAj;
        private System.Windows.Forms.DataGridView dgvCommandeProduit;
        private System.Windows.Forms.TextBox txtbDateAj;
        private System.Windows.Forms.Label lblDateAj;
        private System.Windows.Forms.ComboBox cbbCommandes;
    }
}