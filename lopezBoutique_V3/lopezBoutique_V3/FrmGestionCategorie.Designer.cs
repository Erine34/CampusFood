namespace lopezBoutique_V3
{
    partial class FrmGestionCategorie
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
            this.lbllRecherche = new System.Windows.Forms.Label();
            this.txtRecherche = new System.Windows.Forms.TextBox();
            this.grpbAjouter = new System.Windows.Forms.GroupBox();
            this.txtbLibelleCategorieAj = new System.Windows.Forms.TextBox();
            this.btnAjouterCategorie = new System.Windows.Forms.Button();
            this.lblLibelleCategorieAj = new System.Windows.Forms.Label();
            this.dgvListeCategorie = new System.Windows.Forms.DataGridView();
            this.pnlGestionCategorie = new System.Windows.Forms.Panel();
            this.grpbAction = new System.Windows.Forms.GroupBox();
            this.btnModifierCategorie = new System.Windows.Forms.Button();
            this.btnSupprimerCategorie = new System.Windows.Forms.Button();
            this.lblLibelleCategorie = new System.Windows.Forms.Label();
            this.lblIdCategorie = new System.Windows.Forms.Label();
            this.cbbCategorie = new System.Windows.Forms.ComboBox();
            this.txtbLibelleCategorie = new System.Windows.Forms.TextBox();
            this.pnlFond = new System.Windows.Forms.Panel();
            this.btnCategorie = new System.Windows.Forms.Button();
            this.btnCommande = new System.Windows.Forms.Button();
            this.btnClient = new System.Windows.Forms.Button();
            this.btnAccueil = new System.Windows.Forms.Button();
            this.btnProduit = new System.Windows.Forms.Button();
            this.btnFournisseur = new System.Windows.Forms.Button();
            this.grpbAjouter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeCategorie)).BeginInit();
            this.pnlGestionCategorie.SuspendLayout();
            this.grpbAction.SuspendLayout();
            this.pnlFond.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbllRecherche
            // 
            this.lbllRecherche.AutoSize = true;
            this.lbllRecherche.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbllRecherche.Location = new System.Drawing.Point(749, 330);
            this.lbllRecherche.Name = "lbllRecherche";
            this.lbllRecherche.Size = new System.Drawing.Size(73, 15);
            this.lbllRecherche.TabIndex = 46;
            this.lbllRecherche.Text = "Recherche :";
            // 
            // txtRecherche
            // 
            this.txtRecherche.Location = new System.Drawing.Point(828, 329);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(181, 20);
            this.txtRecherche.TabIndex = 45;
            this.txtRecherche.TextChanged += new System.EventHandler(this.txtRecherche_TextChanged);
            // 
            // grpbAjouter
            // 
            this.grpbAjouter.Controls.Add(this.txtbLibelleCategorieAj);
            this.grpbAjouter.Controls.Add(this.btnAjouterCategorie);
            this.grpbAjouter.Controls.Add(this.lblLibelleCategorieAj);
            this.grpbAjouter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbAjouter.Location = new System.Drawing.Point(12, 9);
            this.grpbAjouter.Name = "grpbAjouter";
            this.grpbAjouter.Size = new System.Drawing.Size(374, 279);
            this.grpbAjouter.TabIndex = 16;
            this.grpbAjouter.TabStop = false;
            this.grpbAjouter.Text = "Ajouter";
            // 
            // txtbLibelleCategorieAj
            // 
            this.txtbLibelleCategorieAj.Location = new System.Drawing.Point(155, 83);
            this.txtbLibelleCategorieAj.Name = "txtbLibelleCategorieAj";
            this.txtbLibelleCategorieAj.Size = new System.Drawing.Size(181, 22);
            this.txtbLibelleCategorieAj.TabIndex = 48;
            // 
            // btnAjouterCategorie
            // 
            this.btnAjouterCategorie.Location = new System.Drawing.Point(112, 157);
            this.btnAjouterCategorie.Name = "btnAjouterCategorie";
            this.btnAjouterCategorie.Size = new System.Drawing.Size(145, 48);
            this.btnAjouterCategorie.TabIndex = 32;
            this.btnAjouterCategorie.Text = "Ajouter";
            this.btnAjouterCategorie.UseVisualStyleBackColor = true;
            this.btnAjouterCategorie.Click += new System.EventHandler(this.btnAjouterCategorie_Click);
            // 
            // lblLibelleCategorieAj
            // 
            this.lblLibelleCategorieAj.AutoSize = true;
            this.lblLibelleCategorieAj.Location = new System.Drawing.Point(34, 86);
            this.lblLibelleCategorieAj.Name = "lblLibelleCategorieAj";
            this.lblLibelleCategorieAj.Size = new System.Drawing.Size(115, 16);
            this.lblLibelleCategorieAj.TabIndex = 19;
            this.lblLibelleCategorieAj.Text = "Libelle Catégorie :";
            // 
            // dgvListeCategorie
            // 
            this.dgvListeCategorie.AllowUserToAddRows = false;
            this.dgvListeCategorie.AllowUserToDeleteRows = false;
            this.dgvListeCategorie.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListeCategorie.Location = new System.Drawing.Point(192, 67);
            this.dgvListeCategorie.Name = "dgvListeCategorie";
            this.dgvListeCategorie.ReadOnly = true;
            this.dgvListeCategorie.Size = new System.Drawing.Size(847, 242);
            this.dgvListeCategorie.TabIndex = 42;
            // 
            // pnlGestionCategorie
            // 
            this.pnlGestionCategorie.BackColor = System.Drawing.SystemColors.Control;
            this.pnlGestionCategorie.Controls.Add(this.grpbAction);
            this.pnlGestionCategorie.Controls.Add(this.grpbAjouter);
            this.pnlGestionCategorie.Location = new System.Drawing.Point(213, 366);
            this.pnlGestionCategorie.Name = "pnlGestionCategorie";
            this.pnlGestionCategorie.Size = new System.Drawing.Size(809, 298);
            this.pnlGestionCategorie.TabIndex = 47;
            // 
            // grpbAction
            // 
            this.grpbAction.Controls.Add(this.btnModifierCategorie);
            this.grpbAction.Controls.Add(this.btnSupprimerCategorie);
            this.grpbAction.Controls.Add(this.lblLibelleCategorie);
            this.grpbAction.Controls.Add(this.lblIdCategorie);
            this.grpbAction.Controls.Add(this.cbbCategorie);
            this.grpbAction.Controls.Add(this.txtbLibelleCategorie);
            this.grpbAction.Location = new System.Drawing.Point(392, 9);
            this.grpbAction.Name = "grpbAction";
            this.grpbAction.Size = new System.Drawing.Size(404, 279);
            this.grpbAction.TabIndex = 17;
            this.grpbAction.TabStop = false;
            this.grpbAction.Text = "Supprimer/Modifier";
            // 
            // btnModifierCategorie
            // 
            this.btnModifierCategorie.Location = new System.Drawing.Point(131, 206);
            this.btnModifierCategorie.Name = "btnModifierCategorie";
            this.btnModifierCategorie.Size = new System.Drawing.Size(145, 48);
            this.btnModifierCategorie.TabIndex = 56;
            this.btnModifierCategorie.Text = "Modifier";
            this.btnModifierCategorie.UseVisualStyleBackColor = true;
            this.btnModifierCategorie.Click += new System.EventHandler(this.btnModifierCategorie_Click);
            // 
            // btnSupprimerCategorie
            // 
            this.btnSupprimerCategorie.Location = new System.Drawing.Point(131, 141);
            this.btnSupprimerCategorie.Name = "btnSupprimerCategorie";
            this.btnSupprimerCategorie.Size = new System.Drawing.Size(145, 48);
            this.btnSupprimerCategorie.TabIndex = 55;
            this.btnSupprimerCategorie.Text = "Supprimer";
            this.btnSupprimerCategorie.UseVisualStyleBackColor = true;
            this.btnSupprimerCategorie.Click += new System.EventHandler(this.btnSupprimerCategorie_Click);
            // 
            // lblLibelleCategorie
            // 
            this.lblLibelleCategorie.AutoSize = true;
            this.lblLibelleCategorie.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLibelleCategorie.Location = new System.Drawing.Point(55, 83);
            this.lblLibelleCategorie.Name = "lblLibelleCategorie";
            this.lblLibelleCategorie.Size = new System.Drawing.Size(111, 16);
            this.lblLibelleCategorie.TabIndex = 54;
            this.lblLibelleCategorie.Text = "libelle Catégorie :";
            // 
            // lblIdCategorie
            // 
            this.lblIdCategorie.AutoSize = true;
            this.lblIdCategorie.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIdCategorie.Location = new System.Drawing.Point(142, 48);
            this.lblIdCategorie.Name = "lblIdCategorie";
            this.lblIdCategorie.Size = new System.Drawing.Size(24, 16);
            this.lblIdCategorie.TabIndex = 53;
            this.lblIdCategorie.Text = "Id :";
            // 
            // cbbCategorie
            // 
            this.cbbCategorie.FormattingEnabled = true;
            this.cbbCategorie.Location = new System.Drawing.Point(172, 48);
            this.cbbCategorie.Name = "cbbCategorie";
            this.cbbCategorie.Size = new System.Drawing.Size(181, 21);
            this.cbbCategorie.TabIndex = 52;
            this.cbbCategorie.SelectedIndexChanged += new System.EventHandler(this.cbbCategorie_SelectedIndexChanged);
            // 
            // txtbLibelleCategorie
            // 
            this.txtbLibelleCategorie.Location = new System.Drawing.Point(172, 80);
            this.txtbLibelleCategorie.Name = "txtbLibelleCategorie";
            this.txtbLibelleCategorie.Size = new System.Drawing.Size(181, 20);
            this.txtbLibelleCategorie.TabIndex = 51;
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
            this.pnlFond.Location = new System.Drawing.Point(6, 58);
            this.pnlFond.Name = "pnlFond";
            this.pnlFond.Size = new System.Drawing.Size(161, 606);
            this.pnlFond.TabIndex = 43;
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
            // FrmGestionCategorie
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(246)))), ((int)(((byte)(236)))));
            this.ClientSize = new System.Drawing.Size(1063, 683);
            this.Controls.Add(this.pnlFond);
            this.Controls.Add(this.pnlGestionCategorie);
            this.Controls.Add(this.lbllRecherche);
            this.Controls.Add(this.txtRecherche);
            this.Controls.Add(this.dgvListeCategorie);
            this.Name = "FrmGestionCategorie";
            this.Text = "Gestion des Catégories";
            this.Load += new System.EventHandler(this.FrmGestionCategorie_Load);
            this.grpbAjouter.ResumeLayout(false);
            this.grpbAjouter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeCategorie)).EndInit();
            this.pnlGestionCategorie.ResumeLayout(false);
            this.grpbAction.ResumeLayout(false);
            this.grpbAction.PerformLayout();
            this.pnlFond.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbllRecherche;
        private System.Windows.Forms.TextBox txtRecherche;
        private System.Windows.Forms.GroupBox grpbAjouter;
        private System.Windows.Forms.Button btnAjouterCategorie;
        private System.Windows.Forms.Label lblLibelleCategorieAj;
        private System.Windows.Forms.DataGridView dgvListeCategorie;
        private System.Windows.Forms.TextBox txtbLibelleCategorieAj;
        private System.Windows.Forms.Panel pnlGestionCategorie;
        private System.Windows.Forms.GroupBox grpbAction;
        private System.Windows.Forms.Button btnModifierCategorie;
        private System.Windows.Forms.Button btnSupprimerCategorie;
        private System.Windows.Forms.Label lblLibelleCategorie;
        private System.Windows.Forms.Label lblIdCategorie;
        private System.Windows.Forms.ComboBox cbbCategorie;
        private System.Windows.Forms.TextBox txtbLibelleCategorie;
        private System.Windows.Forms.Panel pnlFond;
        private System.Windows.Forms.Button btnCategorie;
        private System.Windows.Forms.Button btnCommande;
        private System.Windows.Forms.Button btnClient;
        private System.Windows.Forms.Button btnAccueil;
        private System.Windows.Forms.Button btnProduit;
        private System.Windows.Forms.Button btnFournisseur;
    }
}