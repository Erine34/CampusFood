namespace lopezBoutique_V3
{
    partial class FrmGestionLigneDeCommande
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
            this.tbcControle = new System.Windows.Forms.TabControl();
            this.tbpAjouter = new System.Windows.Forms.TabPage();
            this.grpbAjouter = new System.Windows.Forms.GroupBox();
            this.cbbIdProduitAj = new System.Windows.Forms.ComboBox();
            this.lblProduitAj = new System.Windows.Forms.Label();
            this.cbbIdCommandeAj = new System.Windows.Forms.ComboBox();
            this.btnAjouterLigneDeCommande = new System.Windows.Forms.Button();
            this.lblIdCommandeAj = new System.Windows.Forms.Label();
            this.txtbQteAj = new System.Windows.Forms.TextBox();
            this.lblQuantiteAj = new System.Windows.Forms.Label();
            this.tbpAction = new System.Windows.Forms.TabPage();
            this.grpbAction = new System.Windows.Forms.GroupBox();
            this.cbbIdProduit = new System.Windows.Forms.ComboBox();
            this.lblIdProduit = new System.Windows.Forms.Label();
            this.cbbIdCommande = new System.Windows.Forms.ComboBox();
            this.lblIdCommande = new System.Windows.Forms.Label();
            this.txtbQte = new System.Windows.Forms.TextBox();
            this.lblQuantite = new System.Windows.Forms.Label();
            this.btnModifierLigneDeCommande = new System.Windows.Forms.Button();
            this.btnSupprimerLigneDeCommande = new System.Windows.Forms.Button();
            this.lblRecherche = new System.Windows.Forms.Label();
            this.txtRecherche = new System.Windows.Forms.TextBox();
            this.dgvListeLigneDeCommande = new System.Windows.Forms.DataGridView();
            this.pnlFond = new System.Windows.Forms.Panel();
            this.btnLigneCommande = new System.Windows.Forms.Button();
            this.btnCategorie = new System.Windows.Forms.Button();
            this.btnCommande = new System.Windows.Forms.Button();
            this.btnClient = new System.Windows.Forms.Button();
            this.btnAccueil = new System.Windows.Forms.Button();
            this.btnProduit = new System.Windows.Forms.Button();
            this.btnFournisseur = new System.Windows.Forms.Button();
            this.tbcControle.SuspendLayout();
            this.tbpAjouter.SuspendLayout();
            this.grpbAjouter.SuspendLayout();
            this.tbpAction.SuspendLayout();
            this.grpbAction.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeLigneDeCommande)).BeginInit();
            this.pnlFond.SuspendLayout();
            this.SuspendLayout();
            // 
            // tbcControle
            // 
            this.tbcControle.Controls.Add(this.tbpAjouter);
            this.tbcControle.Controls.Add(this.tbpAction);
            this.tbcControle.Location = new System.Drawing.Point(214, 343);
            this.tbcControle.Name = "tbcControle";
            this.tbcControle.SelectedIndex = 0;
            this.tbcControle.Size = new System.Drawing.Size(796, 323);
            this.tbcControle.TabIndex = 55;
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
            this.grpbAjouter.Controls.Add(this.cbbIdProduitAj);
            this.grpbAjouter.Controls.Add(this.lblProduitAj);
            this.grpbAjouter.Controls.Add(this.cbbIdCommandeAj);
            this.grpbAjouter.Controls.Add(this.btnAjouterLigneDeCommande);
            this.grpbAjouter.Controls.Add(this.lblIdCommandeAj);
            this.grpbAjouter.Controls.Add(this.txtbQteAj);
            this.grpbAjouter.Controls.Add(this.lblQuantiteAj);
            this.grpbAjouter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbAjouter.Location = new System.Drawing.Point(6, 6);
            this.grpbAjouter.Name = "grpbAjouter";
            this.grpbAjouter.Size = new System.Drawing.Size(776, 285);
            this.grpbAjouter.TabIndex = 16;
            this.grpbAjouter.TabStop = false;
            // 
            // cbbIdProduitAj
            // 
            this.cbbIdProduitAj.FormattingEnabled = true;
            this.cbbIdProduitAj.Location = new System.Drawing.Point(236, 133);
            this.cbbIdProduitAj.Name = "cbbIdProduitAj";
            this.cbbIdProduitAj.Size = new System.Drawing.Size(181, 24);
            this.cbbIdProduitAj.TabIndex = 40;
            // 
            // lblProduitAj
            // 
            this.lblProduitAj.AutoSize = true;
            this.lblProduitAj.Location = new System.Drawing.Point(110, 136);
            this.lblProduitAj.Name = "lblProduitAj";
            this.lblProduitAj.Size = new System.Drawing.Size(106, 16);
            this.lblProduitAj.TabIndex = 39;
            this.lblProduitAj.Text = "Numéro Produit :";
            // 
            // cbbIdCommandeAj
            // 
            this.cbbIdCommandeAj.FormattingEnabled = true;
            this.cbbIdCommandeAj.Location = new System.Drawing.Point(236, 103);
            this.cbbIdCommandeAj.Name = "cbbIdCommandeAj";
            this.cbbIdCommandeAj.Size = new System.Drawing.Size(181, 24);
            this.cbbIdCommandeAj.TabIndex = 36;
            // 
            // btnAjouterLigneDeCommande
            // 
            this.btnAjouterLigneDeCommande.Location = new System.Drawing.Point(526, 109);
            this.btnAjouterLigneDeCommande.Name = "btnAjouterLigneDeCommande";
            this.btnAjouterLigneDeCommande.Size = new System.Drawing.Size(145, 48);
            this.btnAjouterLigneDeCommande.TabIndex = 32;
            this.btnAjouterLigneDeCommande.Text = "Ajouter";
            this.btnAjouterLigneDeCommande.UseVisualStyleBackColor = true;
            this.btnAjouterLigneDeCommande.Click += new System.EventHandler(this.btnAjouterLigneDeCommande_Click);
            // 
            // lblIdCommandeAj
            // 
            this.lblIdCommandeAj.AutoSize = true;
            this.lblIdCommandeAj.Location = new System.Drawing.Point(82, 106);
            this.lblIdCommandeAj.Name = "lblIdCommandeAj";
            this.lblIdCommandeAj.Size = new System.Drawing.Size(134, 16);
            this.lblIdCommandeAj.TabIndex = 27;
            this.lblIdCommandeAj.Text = "Numéro Commande :";
            // 
            // txtbQteAj
            // 
            this.txtbQteAj.Location = new System.Drawing.Point(236, 163);
            this.txtbQteAj.Name = "txtbQteAj";
            this.txtbQteAj.Size = new System.Drawing.Size(181, 22);
            this.txtbQteAj.TabIndex = 21;
            // 
            // lblQuantiteAj
            // 
            this.lblQuantiteAj.AutoSize = true;
            this.lblQuantiteAj.Location = new System.Drawing.Point(154, 166);
            this.lblQuantiteAj.Name = "lblQuantiteAj";
            this.lblQuantiteAj.Size = new System.Drawing.Size(62, 16);
            this.lblQuantiteAj.TabIndex = 19;
            this.lblQuantiteAj.Text = "Quantité :";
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
            this.grpbAction.Controls.Add(this.cbbIdProduit);
            this.grpbAction.Controls.Add(this.lblIdProduit);
            this.grpbAction.Controls.Add(this.cbbIdCommande);
            this.grpbAction.Controls.Add(this.lblIdCommande);
            this.grpbAction.Controls.Add(this.txtbQte);
            this.grpbAction.Controls.Add(this.lblQuantite);
            this.grpbAction.Controls.Add(this.btnModifierLigneDeCommande);
            this.grpbAction.Controls.Add(this.btnSupprimerLigneDeCommande);
            this.grpbAction.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbAction.Location = new System.Drawing.Point(3, 3);
            this.grpbAction.Name = "grpbAction";
            this.grpbAction.Size = new System.Drawing.Size(779, 291);
            this.grpbAction.TabIndex = 18;
            this.grpbAction.TabStop = false;
            // 
            // cbbIdProduit
            // 
            this.cbbIdProduit.FormattingEnabled = true;
            this.cbbIdProduit.Location = new System.Drawing.Point(260, 130);
            this.cbbIdProduit.Name = "cbbIdProduit";
            this.cbbIdProduit.Size = new System.Drawing.Size(181, 24);
            this.cbbIdProduit.TabIndex = 46;
            // 
            // lblIdProduit
            // 
            this.lblIdProduit.AutoSize = true;
            this.lblIdProduit.Location = new System.Drawing.Point(134, 133);
            this.lblIdProduit.Name = "lblIdProduit";
            this.lblIdProduit.Size = new System.Drawing.Size(106, 16);
            this.lblIdProduit.TabIndex = 45;
            this.lblIdProduit.Text = "Numéro Produit :";
            // 
            // cbbIdCommande
            // 
            this.cbbIdCommande.FormattingEnabled = true;
            this.cbbIdCommande.Location = new System.Drawing.Point(260, 100);
            this.cbbIdCommande.Name = "cbbIdCommande";
            this.cbbIdCommande.Size = new System.Drawing.Size(181, 24);
            this.cbbIdCommande.TabIndex = 44;
            // 
            // lblIdCommande
            // 
            this.lblIdCommande.AutoSize = true;
            this.lblIdCommande.Location = new System.Drawing.Point(106, 103);
            this.lblIdCommande.Name = "lblIdCommande";
            this.lblIdCommande.Size = new System.Drawing.Size(134, 16);
            this.lblIdCommande.TabIndex = 43;
            this.lblIdCommande.Text = "Numéro Commande :";
            // 
            // txtbQte
            // 
            this.txtbQte.Location = new System.Drawing.Point(260, 160);
            this.txtbQte.Name = "txtbQte";
            this.txtbQte.Size = new System.Drawing.Size(181, 22);
            this.txtbQte.TabIndex = 42;
            // 
            // lblQuantite
            // 
            this.lblQuantite.AutoSize = true;
            this.lblQuantite.Location = new System.Drawing.Point(178, 163);
            this.lblQuantite.Name = "lblQuantite";
            this.lblQuantite.Size = new System.Drawing.Size(62, 16);
            this.lblQuantite.TabIndex = 41;
            this.lblQuantite.Text = "Quantité :";
            // 
            // btnModifierLigneDeCommande
            // 
            this.btnModifierLigneDeCommande.Location = new System.Drawing.Point(523, 170);
            this.btnModifierLigneDeCommande.Name = "btnModifierLigneDeCommande";
            this.btnModifierLigneDeCommande.Size = new System.Drawing.Size(145, 48);
            this.btnModifierLigneDeCommande.TabIndex = 33;
            this.btnModifierLigneDeCommande.Text = "Modifier";
            this.btnModifierLigneDeCommande.UseVisualStyleBackColor = true;
            // 
            // btnSupprimerLigneDeCommande
            // 
            this.btnSupprimerLigneDeCommande.Location = new System.Drawing.Point(523, 76);
            this.btnSupprimerLigneDeCommande.Name = "btnSupprimerLigneDeCommande";
            this.btnSupprimerLigneDeCommande.Size = new System.Drawing.Size(145, 48);
            this.btnSupprimerLigneDeCommande.TabIndex = 32;
            this.btnSupprimerLigneDeCommande.Text = "Supprimer";
            this.btnSupprimerLigneDeCommande.UseVisualStyleBackColor = true;
            // 
            // lblRecherche
            // 
            this.lblRecherche.AutoSize = true;
            this.lblRecherche.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecherche.Location = new System.Drawing.Point(727, 325);
            this.lblRecherche.Name = "lblRecherche";
            this.lblRecherche.Size = new System.Drawing.Size(73, 15);
            this.lblRecherche.TabIndex = 54;
            this.lblRecherche.Text = "Recherche :";
            // 
            // txtRecherche
            // 
            this.txtRecherche.Location = new System.Drawing.Point(806, 324);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(181, 20);
            this.txtRecherche.TabIndex = 53;
            // 
            // dgvListeLigneDeCommande
            // 
            this.dgvListeLigneDeCommande.AllowUserToAddRows = false;
            this.dgvListeLigneDeCommande.AllowUserToDeleteRows = false;
            this.dgvListeLigneDeCommande.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListeLigneDeCommande.Location = new System.Drawing.Point(192, 67);
            this.dgvListeLigneDeCommande.Name = "dgvListeLigneDeCommande";
            this.dgvListeLigneDeCommande.ReadOnly = true;
            this.dgvListeLigneDeCommande.Size = new System.Drawing.Size(847, 251);
            this.dgvListeLigneDeCommande.TabIndex = 51;
            // 
            // pnlFond
            // 
            this.pnlFond.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(211)))), ((int)(((byte)(224)))));
            this.pnlFond.Controls.Add(this.btnLigneCommande);
            this.pnlFond.Controls.Add(this.btnCategorie);
            this.pnlFond.Controls.Add(this.btnCommande);
            this.pnlFond.Controls.Add(this.btnClient);
            this.pnlFond.Controls.Add(this.btnAccueil);
            this.pnlFond.Controls.Add(this.btnProduit);
            this.pnlFond.Controls.Add(this.btnFournisseur);
            this.pnlFond.Location = new System.Drawing.Point(6, 60);
            this.pnlFond.Name = "pnlFond";
            this.pnlFond.Size = new System.Drawing.Size(161, 606);
            this.pnlFond.TabIndex = 56;
            // 
            // btnLigneCommande
            // 
            this.btnLigneCommande.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(177)))), ((int)(((byte)(200)))));
            this.btnLigneCommande.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLigneCommande.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(68)))), ((int)(((byte)(85)))));
            this.btnLigneCommande.Location = new System.Drawing.Point(14, 465);
            this.btnLigneCommande.Name = "btnLigneCommande";
            this.btnLigneCommande.Size = new System.Drawing.Size(131, 37);
            this.btnLigneCommande.TabIndex = 65;
            this.btnLigneCommande.Text = "LigneCom";
            this.btnLigneCommande.UseVisualStyleBackColor = false;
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
            // FrmGestionLigneDeCommande
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(246)))), ((int)(((byte)(236)))));
            this.ClientSize = new System.Drawing.Size(1063, 683);
            this.Controls.Add(this.pnlFond);
            this.Controls.Add(this.tbcControle);
            this.Controls.Add(this.lblRecherche);
            this.Controls.Add(this.txtRecherche);
            this.Controls.Add(this.dgvListeLigneDeCommande);
            this.Name = "FrmGestionLigneDeCommande";
            this.Text = "Gestion des Lignes De Commande";
            this.Load += new System.EventHandler(this.FrmGestionLigneDeCommande_Load);
            this.tbcControle.ResumeLayout(false);
            this.tbpAjouter.ResumeLayout(false);
            this.grpbAjouter.ResumeLayout(false);
            this.grpbAjouter.PerformLayout();
            this.tbpAction.ResumeLayout(false);
            this.grpbAction.ResumeLayout(false);
            this.grpbAction.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeLigneDeCommande)).EndInit();
            this.pnlFond.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tbcControle;
        private System.Windows.Forms.TabPage tbpAjouter;
        private System.Windows.Forms.GroupBox grpbAjouter;
        private System.Windows.Forms.ComboBox cbbIdProduitAj;
        private System.Windows.Forms.Label lblProduitAj;
        private System.Windows.Forms.ComboBox cbbIdCommandeAj;
        private System.Windows.Forms.Button btnAjouterLigneDeCommande;
        private System.Windows.Forms.Label lblIdCommandeAj;
        private System.Windows.Forms.TextBox txtbQteAj;
        private System.Windows.Forms.Label lblQuantiteAj;
        private System.Windows.Forms.TabPage tbpAction;
        private System.Windows.Forms.GroupBox grpbAction;
        private System.Windows.Forms.ComboBox cbbIdProduit;
        private System.Windows.Forms.Label lblIdProduit;
        private System.Windows.Forms.ComboBox cbbIdCommande;
        private System.Windows.Forms.Label lblIdCommande;
        private System.Windows.Forms.TextBox txtbQte;
        private System.Windows.Forms.Label lblQuantite;
        private System.Windows.Forms.Button btnModifierLigneDeCommande;
        private System.Windows.Forms.Button btnSupprimerLigneDeCommande;
        private System.Windows.Forms.Label lblRecherche;
        private System.Windows.Forms.TextBox txtRecherche;
        private System.Windows.Forms.DataGridView dgvListeLigneDeCommande;
        private System.Windows.Forms.Panel pnlFond;
        private System.Windows.Forms.Button btnLigneCommande;
        private System.Windows.Forms.Button btnCategorie;
        private System.Windows.Forms.Button btnCommande;
        private System.Windows.Forms.Button btnClient;
        private System.Windows.Forms.Button btnAccueil;
        private System.Windows.Forms.Button btnProduit;
        private System.Windows.Forms.Button btnFournisseur;
    }
}