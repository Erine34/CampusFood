namespace lopezBoutique_V3
{
    partial class FrmGestionProduit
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
            this.dgvListeProduit = new System.Windows.Forms.DataGridView();
            this.tbcControle = new System.Windows.Forms.TabControl();
            this.tbpAjouter = new System.Windows.Forms.TabPage();
            this.grpbAjouter = new System.Windows.Forms.GroupBox();
            this.btnChoixImageAj = new System.Windows.Forms.Button();
            this.cbbNomCategorieAj = new System.Windows.Forms.ComboBox();
            this.cbbNomFournisseurAj = new System.Windows.Forms.ComboBox();
            this.btnAjouterProduit = new System.Windows.Forms.Button();
            this.txtbPrixProduitAj = new System.Windows.Forms.TextBox();
            this.lblNomFournisseurAj = new System.Windows.Forms.Label();
            this.lblNomCategorieAj = new System.Windows.Forms.Label();
            this.lblImageProduitAj = new System.Windows.Forms.Label();
            this.lblPrixProduitAj = new System.Windows.Forms.Label();
            this.txtbNomProduitAj = new System.Windows.Forms.TextBox();
            this.txtbDescripProduitAj = new System.Windows.Forms.TextBox();
            this.lblNomProduitAj = new System.Windows.Forms.Label();
            this.lblDescripProduitAj = new System.Windows.Forms.Label();
            this.tbpAction = new System.Windows.Forms.TabPage();
            this.grpbAction = new System.Windows.Forms.GroupBox();
            this.btnChoixImage = new System.Windows.Forms.Button();
            this.cbbNomCategorie = new System.Windows.Forms.ComboBox();
            this.cbbNomFournisseur = new System.Windows.Forms.ComboBox();
            this.btnModifierProduit = new System.Windows.Forms.Button();
            this.lblIdProduit = new System.Windows.Forms.Label();
            this.btnSupprimerProduit = new System.Windows.Forms.Button();
            this.cbbProduits = new System.Windows.Forms.ComboBox();
            this.txtbPrixProduit = new System.Windows.Forms.TextBox();
            this.lblIdFournisseur = new System.Windows.Forms.Label();
            this.lblNomCategorie = new System.Windows.Forms.Label();
            this.lblPrixProduit = new System.Windows.Forms.Label();
            this.lblImageProduit = new System.Windows.Forms.Label();
            this.txtbNomProduit = new System.Windows.Forms.TextBox();
            this.txtbDescripProduit = new System.Windows.Forms.TextBox();
            this.lblNomProduit = new System.Windows.Forms.Label();
            this.lblDescripProduit = new System.Windows.Forms.Label();
            this.txtRecherche = new System.Windows.Forms.TextBox();
            this.lblRecherche = new System.Windows.Forms.Label();
            this.pnlFond = new System.Windows.Forms.Panel();
            this.btnCategorie = new System.Windows.Forms.Button();
            this.btnCommande = new System.Windows.Forms.Button();
            this.btnClient = new System.Windows.Forms.Button();
            this.btnAccueil = new System.Windows.Forms.Button();
            this.btnProduit = new System.Windows.Forms.Button();
            this.btnFournisseur = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeProduit)).BeginInit();
            this.tbcControle.SuspendLayout();
            this.tbpAjouter.SuspendLayout();
            this.grpbAjouter.SuspendLayout();
            this.tbpAction.SuspendLayout();
            this.grpbAction.SuspendLayout();
            this.pnlFond.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvListeProduit
            // 
            this.dgvListeProduit.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListeProduit.Location = new System.Drawing.Point(189, 67);
            this.dgvListeProduit.Name = "dgvListeProduit";
            this.dgvListeProduit.Size = new System.Drawing.Size(850, 247);
            this.dgvListeProduit.TabIndex = 3;
            // 
            // tbcControle
            // 
            this.tbcControle.Controls.Add(this.tbpAjouter);
            this.tbcControle.Controls.Add(this.tbpAction);
            this.tbcControle.Location = new System.Drawing.Point(216, 345);
            this.tbcControle.Name = "tbcControle";
            this.tbcControle.SelectedIndex = 0;
            this.tbcControle.Size = new System.Drawing.Size(796, 323);
            this.tbcControle.TabIndex = 29;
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
            this.grpbAjouter.Controls.Add(this.btnChoixImageAj);
            this.grpbAjouter.Controls.Add(this.cbbNomCategorieAj);
            this.grpbAjouter.Controls.Add(this.cbbNomFournisseurAj);
            this.grpbAjouter.Controls.Add(this.btnAjouterProduit);
            this.grpbAjouter.Controls.Add(this.txtbPrixProduitAj);
            this.grpbAjouter.Controls.Add(this.lblNomFournisseurAj);
            this.grpbAjouter.Controls.Add(this.lblNomCategorieAj);
            this.grpbAjouter.Controls.Add(this.lblImageProduitAj);
            this.grpbAjouter.Controls.Add(this.lblPrixProduitAj);
            this.grpbAjouter.Controls.Add(this.txtbNomProduitAj);
            this.grpbAjouter.Controls.Add(this.txtbDescripProduitAj);
            this.grpbAjouter.Controls.Add(this.lblNomProduitAj);
            this.grpbAjouter.Controls.Add(this.lblDescripProduitAj);
            this.grpbAjouter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbAjouter.Location = new System.Drawing.Point(6, 6);
            this.grpbAjouter.Name = "grpbAjouter";
            this.grpbAjouter.Size = new System.Drawing.Size(776, 285);
            this.grpbAjouter.TabIndex = 16;
            this.grpbAjouter.TabStop = false;
            // 
            // btnChoixImageAj
            // 
            this.btnChoixImageAj.Location = new System.Drawing.Point(271, 149);
            this.btnChoixImageAj.Name = "btnChoixImageAj";
            this.btnChoixImageAj.Size = new System.Drawing.Size(181, 29);
            this.btnChoixImageAj.TabIndex = 38;
            this.btnChoixImageAj.Text = "Choix de L\'image";
            this.btnChoixImageAj.UseVisualStyleBackColor = true;
            this.btnChoixImageAj.Click += new System.EventHandler(this.btnChoixImageAj_Click);
            // 
            // cbbNomCategorieAj
            // 
            this.cbbNomCategorieAj.FormattingEnabled = true;
            this.cbbNomCategorieAj.Location = new System.Drawing.Point(271, 183);
            this.cbbNomCategorieAj.Name = "cbbNomCategorieAj";
            this.cbbNomCategorieAj.Size = new System.Drawing.Size(181, 24);
            this.cbbNomCategorieAj.TabIndex = 37;
            // 
            // cbbNomFournisseurAj
            // 
            this.cbbNomFournisseurAj.FormattingEnabled = true;
            this.cbbNomFournisseurAj.Location = new System.Drawing.Point(271, 214);
            this.cbbNomFournisseurAj.Name = "cbbNomFournisseurAj";
            this.cbbNomFournisseurAj.Size = new System.Drawing.Size(181, 24);
            this.cbbNomFournisseurAj.TabIndex = 36;
            // 
            // btnAjouterProduit
            // 
            this.btnAjouterProduit.Location = new System.Drawing.Point(555, 120);
            this.btnAjouterProduit.Name = "btnAjouterProduit";
            this.btnAjouterProduit.Size = new System.Drawing.Size(145, 48);
            this.btnAjouterProduit.TabIndex = 32;
            this.btnAjouterProduit.Text = "Ajouter";
            this.btnAjouterProduit.UseVisualStyleBackColor = true;
            this.btnAjouterProduit.Click += new System.EventHandler(this.btnAjouterProduit_Click);
            // 
            // txtbPrixProduitAj
            // 
            this.txtbPrixProduitAj.Location = new System.Drawing.Point(271, 121);
            this.txtbPrixProduitAj.Name = "txtbPrixProduitAj";
            this.txtbPrixProduitAj.Size = new System.Drawing.Size(181, 22);
            this.txtbPrixProduitAj.TabIndex = 28;
            // 
            // lblNomFournisseurAj
            // 
            this.lblNomFournisseurAj.AutoSize = true;
            this.lblNomFournisseurAj.Location = new System.Drawing.Point(136, 214);
            this.lblNomFournisseurAj.Name = "lblNomFournisseurAj";
            this.lblNomFournisseurAj.Size = new System.Drawing.Size(115, 16);
            this.lblNomFournisseurAj.TabIndex = 27;
            this.lblNomFournisseurAj.Text = "Nom Fournisseur :";
            // 
            // lblNomCategorieAj
            // 
            this.lblNomCategorieAj.AutoSize = true;
            this.lblNomCategorieAj.Location = new System.Drawing.Point(147, 186);
            this.lblNomCategorieAj.Name = "lblNomCategorieAj";
            this.lblNomCategorieAj.Size = new System.Drawing.Size(104, 16);
            this.lblNomCategorieAj.TabIndex = 26;
            this.lblNomCategorieAj.Text = "Nom Categorie :";
            // 
            // lblImageProduitAj
            // 
            this.lblImageProduitAj.AutoSize = true;
            this.lblImageProduitAj.Location = new System.Drawing.Point(155, 155);
            this.lblImageProduitAj.Name = "lblImageProduitAj";
            this.lblImageProduitAj.Size = new System.Drawing.Size(96, 16);
            this.lblImageProduitAj.TabIndex = 25;
            this.lblImageProduitAj.Text = "Image Produit :";
            // 
            // lblPrixProduitAj
            // 
            this.lblPrixProduitAj.AutoSize = true;
            this.lblPrixProduitAj.Location = new System.Drawing.Point(171, 127);
            this.lblPrixProduitAj.Name = "lblPrixProduitAj";
            this.lblPrixProduitAj.Size = new System.Drawing.Size(80, 16);
            this.lblPrixProduitAj.TabIndex = 24;
            this.lblPrixProduitAj.Text = "Prix Produit :";
            // 
            // txtbNomProduitAj
            // 
            this.txtbNomProduitAj.Location = new System.Drawing.Point(271, 67);
            this.txtbNomProduitAj.Name = "txtbNomProduitAj";
            this.txtbNomProduitAj.Size = new System.Drawing.Size(181, 22);
            this.txtbNomProduitAj.TabIndex = 21;
            // 
            // txtbDescripProduitAj
            // 
            this.txtbDescripProduitAj.Location = new System.Drawing.Point(271, 96);
            this.txtbDescripProduitAj.Name = "txtbDescripProduitAj";
            this.txtbDescripProduitAj.Size = new System.Drawing.Size(181, 22);
            this.txtbDescripProduitAj.TabIndex = 20;
            // 
            // lblNomProduitAj
            // 
            this.lblNomProduitAj.AutoSize = true;
            this.lblNomProduitAj.Location = new System.Drawing.Point(164, 67);
            this.lblNomProduitAj.Name = "lblNomProduitAj";
            this.lblNomProduitAj.Size = new System.Drawing.Size(87, 16);
            this.lblNomProduitAj.TabIndex = 19;
            this.lblNomProduitAj.Text = "Nom Produit :";
            // 
            // lblDescripProduitAj
            // 
            this.lblDescripProduitAj.AutoSize = true;
            this.lblDescripProduitAj.Location = new System.Drawing.Point(125, 99);
            this.lblDescripProduitAj.Name = "lblDescripProduitAj";
            this.lblDescripProduitAj.Size = new System.Drawing.Size(126, 16);
            this.lblDescripProduitAj.TabIndex = 18;
            this.lblDescripProduitAj.Text = "Description Produit :";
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
            this.grpbAction.Controls.Add(this.btnChoixImage);
            this.grpbAction.Controls.Add(this.cbbNomCategorie);
            this.grpbAction.Controls.Add(this.cbbNomFournisseur);
            this.grpbAction.Controls.Add(this.btnModifierProduit);
            this.grpbAction.Controls.Add(this.lblIdProduit);
            this.grpbAction.Controls.Add(this.btnSupprimerProduit);
            this.grpbAction.Controls.Add(this.cbbProduits);
            this.grpbAction.Controls.Add(this.txtbPrixProduit);
            this.grpbAction.Controls.Add(this.lblIdFournisseur);
            this.grpbAction.Controls.Add(this.lblNomCategorie);
            this.grpbAction.Controls.Add(this.lblPrixProduit);
            this.grpbAction.Controls.Add(this.lblImageProduit);
            this.grpbAction.Controls.Add(this.txtbNomProduit);
            this.grpbAction.Controls.Add(this.txtbDescripProduit);
            this.grpbAction.Controls.Add(this.lblNomProduit);
            this.grpbAction.Controls.Add(this.lblDescripProduit);
            this.grpbAction.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbAction.Location = new System.Drawing.Point(3, 3);
            this.grpbAction.Name = "grpbAction";
            this.grpbAction.Size = new System.Drawing.Size(779, 291);
            this.grpbAction.TabIndex = 18;
            this.grpbAction.TabStop = false;
            // 
            // btnChoixImage
            // 
            this.btnChoixImage.Location = new System.Drawing.Point(229, 169);
            this.btnChoixImage.Name = "btnChoixImage";
            this.btnChoixImage.Size = new System.Drawing.Size(181, 29);
            this.btnChoixImage.TabIndex = 39;
            this.btnChoixImage.Text = "Choix de L\'image";
            this.btnChoixImage.UseVisualStyleBackColor = true;
            this.btnChoixImage.Click += new System.EventHandler(this.btnChoixImage_Click);
            // 
            // cbbNomCategorie
            // 
            this.cbbNomCategorie.FormattingEnabled = true;
            this.cbbNomCategorie.Location = new System.Drawing.Point(229, 207);
            this.cbbNomCategorie.Name = "cbbNomCategorie";
            this.cbbNomCategorie.Size = new System.Drawing.Size(181, 24);
            this.cbbNomCategorie.TabIndex = 35;
            // 
            // cbbNomFournisseur
            // 
            this.cbbNomFournisseur.FormattingEnabled = true;
            this.cbbNomFournisseur.Location = new System.Drawing.Point(229, 238);
            this.cbbNomFournisseur.Name = "cbbNomFournisseur";
            this.cbbNomFournisseur.Size = new System.Drawing.Size(181, 24);
            this.cbbNomFournisseur.TabIndex = 34;
            // 
            // btnModifierProduit
            // 
            this.btnModifierProduit.Location = new System.Drawing.Point(523, 170);
            this.btnModifierProduit.Name = "btnModifierProduit";
            this.btnModifierProduit.Size = new System.Drawing.Size(145, 48);
            this.btnModifierProduit.TabIndex = 33;
            this.btnModifierProduit.Text = "Modifier";
            this.btnModifierProduit.UseVisualStyleBackColor = true;
            this.btnModifierProduit.Click += new System.EventHandler(this.btnModifierProduit_Click);
            // 
            // lblIdProduit
            // 
            this.lblIdProduit.AutoSize = true;
            this.lblIdProduit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIdProduit.Location = new System.Drawing.Point(199, 52);
            this.lblIdProduit.Name = "lblIdProduit";
            this.lblIdProduit.Size = new System.Drawing.Size(24, 16);
            this.lblIdProduit.TabIndex = 19;
            this.lblIdProduit.Text = "Id :";
            // 
            // btnSupprimerProduit
            // 
            this.btnSupprimerProduit.Location = new System.Drawing.Point(523, 76);
            this.btnSupprimerProduit.Name = "btnSupprimerProduit";
            this.btnSupprimerProduit.Size = new System.Drawing.Size(145, 48);
            this.btnSupprimerProduit.TabIndex = 32;
            this.btnSupprimerProduit.Text = "Supprimer";
            this.btnSupprimerProduit.UseVisualStyleBackColor = true;
            this.btnSupprimerProduit.Click += new System.EventHandler(this.btnSupprimerProduit_Click);
            // 
            // cbbProduits
            // 
            this.cbbProduits.FormattingEnabled = true;
            this.cbbProduits.Location = new System.Drawing.Point(229, 52);
            this.cbbProduits.Name = "cbbProduits";
            this.cbbProduits.Size = new System.Drawing.Size(181, 24);
            this.cbbProduits.TabIndex = 18;
            this.cbbProduits.SelectedIndexChanged += new System.EventHandler(this.cbbProduits_SelectedIndexChanged);
            // 
            // txtbPrixProduit
            // 
            this.txtbPrixProduit.Location = new System.Drawing.Point(229, 141);
            this.txtbPrixProduit.Name = "txtbPrixProduit";
            this.txtbPrixProduit.Size = new System.Drawing.Size(181, 22);
            this.txtbPrixProduit.TabIndex = 29;
            // 
            // lblIdFournisseur
            // 
            this.lblIdFournisseur.AutoSize = true;
            this.lblIdFournisseur.Location = new System.Drawing.Point(108, 238);
            this.lblIdFournisseur.Name = "lblIdFournisseur";
            this.lblIdFournisseur.Size = new System.Drawing.Size(115, 16);
            this.lblIdFournisseur.TabIndex = 27;
            this.lblIdFournisseur.Text = "Nom Fournisseur :";
            // 
            // lblNomCategorie
            // 
            this.lblNomCategorie.AutoSize = true;
            this.lblNomCategorie.Location = new System.Drawing.Point(119, 210);
            this.lblNomCategorie.Name = "lblNomCategorie";
            this.lblNomCategorie.Size = new System.Drawing.Size(104, 16);
            this.lblNomCategorie.TabIndex = 26;
            this.lblNomCategorie.Text = "Nom Categorie :";
            // 
            // lblPrixProduit
            // 
            this.lblPrixProduit.AutoSize = true;
            this.lblPrixProduit.Location = new System.Drawing.Point(143, 144);
            this.lblPrixProduit.Name = "lblPrixProduit";
            this.lblPrixProduit.Size = new System.Drawing.Size(80, 16);
            this.lblPrixProduit.TabIndex = 25;
            this.lblPrixProduit.Text = "Prix Produit :";
            // 
            // lblImageProduit
            // 
            this.lblImageProduit.AutoSize = true;
            this.lblImageProduit.Location = new System.Drawing.Point(127, 175);
            this.lblImageProduit.Name = "lblImageProduit";
            this.lblImageProduit.Size = new System.Drawing.Size(96, 16);
            this.lblImageProduit.TabIndex = 24;
            this.lblImageProduit.Text = "Image Produit :";
            // 
            // txtbNomProduit
            // 
            this.txtbNomProduit.Location = new System.Drawing.Point(229, 78);
            this.txtbNomProduit.Name = "txtbNomProduit";
            this.txtbNomProduit.Size = new System.Drawing.Size(181, 22);
            this.txtbNomProduit.TabIndex = 21;
            // 
            // txtbDescripProduit
            // 
            this.txtbDescripProduit.Location = new System.Drawing.Point(229, 110);
            this.txtbDescripProduit.Name = "txtbDescripProduit";
            this.txtbDescripProduit.Size = new System.Drawing.Size(181, 22);
            this.txtbDescripProduit.TabIndex = 20;
            // 
            // lblNomProduit
            // 
            this.lblNomProduit.AutoSize = true;
            this.lblNomProduit.Location = new System.Drawing.Point(136, 84);
            this.lblNomProduit.Name = "lblNomProduit";
            this.lblNomProduit.Size = new System.Drawing.Size(87, 16);
            this.lblNomProduit.TabIndex = 19;
            this.lblNomProduit.Text = "Nom Produit :";
            // 
            // lblDescripProduit
            // 
            this.lblDescripProduit.AutoSize = true;
            this.lblDescripProduit.Location = new System.Drawing.Point(97, 113);
            this.lblDescripProduit.Name = "lblDescripProduit";
            this.lblDescripProduit.Size = new System.Drawing.Size(126, 16);
            this.lblDescripProduit.TabIndex = 18;
            this.lblDescripProduit.Text = "Description Produit :";
            // 
            // txtRecherche
            // 
            this.txtRecherche.Location = new System.Drawing.Point(802, 327);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(181, 20);
            this.txtRecherche.TabIndex = 40;
            this.txtRecherche.TextChanged += new System.EventHandler(this.txtRecherche_TextChanged);
            // 
            // lblRecherche
            // 
            this.lblRecherche.AutoSize = true;
            this.lblRecherche.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecherche.Location = new System.Drawing.Point(713, 328);
            this.lblRecherche.Name = "lblRecherche";
            this.lblRecherche.Size = new System.Drawing.Size(73, 15);
            this.lblRecherche.TabIndex = 41;
            this.lblRecherche.Text = "Recherche :";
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
            this.pnlFond.Location = new System.Drawing.Point(6, 60);
            this.pnlFond.Name = "pnlFond";
            this.pnlFond.Size = new System.Drawing.Size(161, 608);
            this.pnlFond.TabIndex = 42;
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
            // FrmGestionProduit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(246)))), ((int)(((byte)(236)))));
            this.ClientSize = new System.Drawing.Size(1063, 683);
            this.Controls.Add(this.pnlFond);
            this.Controls.Add(this.lblRecherche);
            this.Controls.Add(this.txtRecherche);
            this.Controls.Add(this.tbcControle);
            this.Controls.Add(this.dgvListeProduit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "FrmGestionProduit";
            this.Text = "Gestion des Produits";
            this.Load += new System.EventHandler(this.FrmGestionProduit_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeProduit)).EndInit();
            this.tbcControle.ResumeLayout(false);
            this.tbpAjouter.ResumeLayout(false);
            this.grpbAjouter.ResumeLayout(false);
            this.grpbAjouter.PerformLayout();
            this.tbpAction.ResumeLayout(false);
            this.grpbAction.ResumeLayout(false);
            this.grpbAction.PerformLayout();
            this.pnlFond.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvListeProduit;
        private System.Windows.Forms.TabControl tbcControle;
        private System.Windows.Forms.TabPage tbpAjouter;
        private System.Windows.Forms.GroupBox grpbAjouter;
        private System.Windows.Forms.Button btnAjouterProduit;
        private System.Windows.Forms.TextBox txtbPrixProduitAj;
        private System.Windows.Forms.Label lblNomFournisseurAj;
        private System.Windows.Forms.Label lblNomCategorieAj;
        private System.Windows.Forms.Label lblImageProduitAj;
        private System.Windows.Forms.Label lblPrixProduitAj;
        private System.Windows.Forms.TextBox txtbNomProduitAj;
        private System.Windows.Forms.TextBox txtbDescripProduitAj;
        private System.Windows.Forms.Label lblNomProduitAj;
        private System.Windows.Forms.Label lblDescripProduitAj;
        private System.Windows.Forms.TabPage tbpAction;
        private System.Windows.Forms.GroupBox grpbAction;
        private System.Windows.Forms.Button btnModifierProduit;
        private System.Windows.Forms.Label lblIdProduit;
        private System.Windows.Forms.Button btnSupprimerProduit;
        private System.Windows.Forms.ComboBox cbbProduits;
        private System.Windows.Forms.TextBox txtbPrixProduit;
        private System.Windows.Forms.Label lblIdFournisseur;
        private System.Windows.Forms.Label lblNomCategorie;
        private System.Windows.Forms.Label lblPrixProduit;
        private System.Windows.Forms.Label lblImageProduit;
        private System.Windows.Forms.TextBox txtbNomProduit;
        private System.Windows.Forms.TextBox txtbDescripProduit;
        private System.Windows.Forms.Label lblNomProduit;
        private System.Windows.Forms.Label lblDescripProduit;
        private System.Windows.Forms.ComboBox cbbNomCategorie;
        private System.Windows.Forms.ComboBox cbbNomFournisseur;
        private System.Windows.Forms.ComboBox cbbNomCategorieAj;
        private System.Windows.Forms.ComboBox cbbNomFournisseurAj;
        private System.Windows.Forms.Button btnChoixImageAj;
        private System.Windows.Forms.Button btnChoixImage;
        private System.Windows.Forms.TextBox txtRecherche;
        private System.Windows.Forms.Label lblRecherche;
        private System.Windows.Forms.Panel pnlFond;
        private System.Windows.Forms.Button btnCategorie;
        private System.Windows.Forms.Button btnCommande;
        private System.Windows.Forms.Button btnClient;
        private System.Windows.Forms.Button btnAccueil;
        private System.Windows.Forms.Button btnProduit;
        private System.Windows.Forms.Button btnFournisseur;
    }
}