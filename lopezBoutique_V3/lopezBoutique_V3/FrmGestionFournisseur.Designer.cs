namespace lopezBoutique_V3
{
    partial class FrmGestionFournisseur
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvListeFournisseur = new System.Windows.Forms.DataGridView();
            this.tbcControle = new System.Windows.Forms.TabControl();
            this.tbpAjouter = new System.Windows.Forms.TabPage();
            this.grpbAjouter = new System.Windows.Forms.GroupBox();
            this.btnAjouterFournisseur = new System.Windows.Forms.Button();
            this.txtbEmailFournisseurAj = new System.Windows.Forms.TextBox();
            this.txtbTelFournisseurAj = new System.Windows.Forms.TextBox();
            this.txtbVilleFournisseurAj = new System.Windows.Forms.TextBox();
            this.txtbCpFournisseurAj = new System.Windows.Forms.TextBox();
            this.lblEmailFournisseurAj = new System.Windows.Forms.Label();
            this.lblTelFournisseurAj = new System.Windows.Forms.Label();
            this.lblVilleFournisseurAj = new System.Windows.Forms.Label();
            this.lblCpFournisseurAj = new System.Windows.Forms.Label();
            this.txtbNomFournisseurAj = new System.Windows.Forms.TextBox();
            this.txtbRueFournisseurAj = new System.Windows.Forms.TextBox();
            this.lblNomFournisseurAj = new System.Windows.Forms.Label();
            this.lblRueFournisseurAj = new System.Windows.Forms.Label();
            this.tbpAction = new System.Windows.Forms.TabPage();
            this.grpbAction = new System.Windows.Forms.GroupBox();
            this.btnModifierFournisseur = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSupprimerFournisseur = new System.Windows.Forms.Button();
            this.cbbFournisseurs = new System.Windows.Forms.ComboBox();
            this.txtbEmailFournisseur = new System.Windows.Forms.TextBox();
            this.txtbTelFournisseur = new System.Windows.Forms.TextBox();
            this.txtbVilleFournisseur = new System.Windows.Forms.TextBox();
            this.txtbCpFournisseur = new System.Windows.Forms.TextBox();
            this.lblEmailFournisseur = new System.Windows.Forms.Label();
            this.lblTelFournisseur = new System.Windows.Forms.Label();
            this.lblVilleFournisseur = new System.Windows.Forms.Label();
            this.lblCpFournisseur = new System.Windows.Forms.Label();
            this.txtbNomFournisseur = new System.Windows.Forms.TextBox();
            this.txtbRueFournisseur = new System.Windows.Forms.TextBox();
            this.lblNomFournisseur = new System.Windows.Forms.Label();
            this.lblRueFournisseur = new System.Windows.Forms.Label();
            this.lblRecherche = new System.Windows.Forms.Label();
            this.txtRecherche = new System.Windows.Forms.TextBox();
            this.pnlFond = new System.Windows.Forms.Panel();
            this.btnCategorie = new System.Windows.Forms.Button();
            this.btnCommande = new System.Windows.Forms.Button();
            this.btnClient = new System.Windows.Forms.Button();
            this.btnAccueil = new System.Windows.Forms.Button();
            this.btnProduit = new System.Windows.Forms.Button();
            this.btnFournisseur = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeFournisseur)).BeginInit();
            this.tbcControle.SuspendLayout();
            this.tbpAjouter.SuspendLayout();
            this.grpbAjouter.SuspendLayout();
            this.tbpAction.SuspendLayout();
            this.grpbAction.SuspendLayout();
            this.pnlFond.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvListeFournisseur
            // 
            this.dgvListeFournisseur.AllowUserToAddRows = false;
            this.dgvListeFournisseur.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvListeFournisseur.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvListeFournisseur.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvListeFournisseur.DefaultCellStyle = dataGridViewCellStyle5;
            this.dgvListeFournisseur.Location = new System.Drawing.Point(198, 67);
            this.dgvListeFournisseur.Name = "dgvListeFournisseur";
            this.dgvListeFournisseur.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvListeFournisseur.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvListeFournisseur.Size = new System.Drawing.Size(847, 243);
            this.dgvListeFournisseur.TabIndex = 4;
            // 
            // tbcControle
            // 
            this.tbcControle.Controls.Add(this.tbpAjouter);
            this.tbcControle.Controls.Add(this.tbpAction);
            this.tbcControle.Location = new System.Drawing.Point(222, 336);
            this.tbcControle.Name = "tbcControle";
            this.tbcControle.SelectedIndex = 0;
            this.tbcControle.Size = new System.Drawing.Size(796, 323);
            this.tbcControle.TabIndex = 28;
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
            this.grpbAjouter.Controls.Add(this.btnAjouterFournisseur);
            this.grpbAjouter.Controls.Add(this.txtbEmailFournisseurAj);
            this.grpbAjouter.Controls.Add(this.txtbTelFournisseurAj);
            this.grpbAjouter.Controls.Add(this.txtbVilleFournisseurAj);
            this.grpbAjouter.Controls.Add(this.txtbCpFournisseurAj);
            this.grpbAjouter.Controls.Add(this.lblEmailFournisseurAj);
            this.grpbAjouter.Controls.Add(this.lblTelFournisseurAj);
            this.grpbAjouter.Controls.Add(this.lblVilleFournisseurAj);
            this.grpbAjouter.Controls.Add(this.lblCpFournisseurAj);
            this.grpbAjouter.Controls.Add(this.txtbNomFournisseurAj);
            this.grpbAjouter.Controls.Add(this.txtbRueFournisseurAj);
            this.grpbAjouter.Controls.Add(this.lblNomFournisseurAj);
            this.grpbAjouter.Controls.Add(this.lblRueFournisseurAj);
            this.grpbAjouter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbAjouter.Location = new System.Drawing.Point(3, 3);
            this.grpbAjouter.Name = "grpbAjouter";
            this.grpbAjouter.Size = new System.Drawing.Size(779, 288);
            this.grpbAjouter.TabIndex = 16;
            this.grpbAjouter.TabStop = false;
            // 
            // btnAjouterFournisseur
            // 
            this.btnAjouterFournisseur.Location = new System.Drawing.Point(555, 120);
            this.btnAjouterFournisseur.Name = "btnAjouterFournisseur";
            this.btnAjouterFournisseur.Size = new System.Drawing.Size(145, 48);
            this.btnAjouterFournisseur.TabIndex = 32;
            this.btnAjouterFournisseur.Text = "Ajouter";
            this.btnAjouterFournisseur.UseVisualStyleBackColor = true;
            this.btnAjouterFournisseur.Click += new System.EventHandler(this.btnAjouterFournisseur_Click);
            // 
            // txtbEmailFournisseurAj
            // 
            this.txtbEmailFournisseurAj.Location = new System.Drawing.Point(271, 210);
            this.txtbEmailFournisseurAj.Name = "txtbEmailFournisseurAj";
            this.txtbEmailFournisseurAj.Size = new System.Drawing.Size(181, 22);
            this.txtbEmailFournisseurAj.TabIndex = 31;
            // 
            // txtbTelFournisseurAj
            // 
            this.txtbTelFournisseurAj.Location = new System.Drawing.Point(271, 180);
            this.txtbTelFournisseurAj.Name = "txtbTelFournisseurAj";
            this.txtbTelFournisseurAj.Size = new System.Drawing.Size(181, 22);
            this.txtbTelFournisseurAj.TabIndex = 30;
            // 
            // txtbVilleFournisseurAj
            // 
            this.txtbVilleFournisseurAj.Location = new System.Drawing.Point(271, 152);
            this.txtbVilleFournisseurAj.Name = "txtbVilleFournisseurAj";
            this.txtbVilleFournisseurAj.Size = new System.Drawing.Size(181, 22);
            this.txtbVilleFournisseurAj.TabIndex = 29;
            // 
            // txtbCpFournisseurAj
            // 
            this.txtbCpFournisseurAj.Location = new System.Drawing.Point(271, 121);
            this.txtbCpFournisseurAj.Name = "txtbCpFournisseurAj";
            this.txtbCpFournisseurAj.Size = new System.Drawing.Size(181, 22);
            this.txtbCpFournisseurAj.TabIndex = 28;
            // 
            // lblEmailFournisseurAj
            // 
            this.lblEmailFournisseurAj.AutoSize = true;
            this.lblEmailFournisseurAj.Location = new System.Drawing.Point(145, 210);
            this.lblEmailFournisseurAj.Name = "lblEmailFournisseurAj";
            this.lblEmailFournisseurAj.Size = new System.Drawing.Size(120, 16);
            this.lblEmailFournisseurAj.TabIndex = 27;
            this.lblEmailFournisseurAj.Text = "Email Fournisseur :";
            // 
            // lblTelFournisseurAj
            // 
            this.lblTelFournisseurAj.AutoSize = true;
            this.lblTelFournisseurAj.Location = new System.Drawing.Point(113, 183);
            this.lblTelFournisseurAj.Name = "lblTelFournisseurAj";
            this.lblTelFournisseurAj.Size = new System.Drawing.Size(152, 16);
            this.lblTelFournisseurAj.TabIndex = 26;
            this.lblTelFournisseurAj.Text = "Téléphone Fournisseur :";
            // 
            // lblVilleFournisseurAj
            // 
            this.lblVilleFournisseurAj.AutoSize = true;
            this.lblVilleFournisseurAj.Location = new System.Drawing.Point(153, 152);
            this.lblVilleFournisseurAj.Name = "lblVilleFournisseurAj";
            this.lblVilleFournisseurAj.Size = new System.Drawing.Size(112, 16);
            this.lblVilleFournisseurAj.TabIndex = 25;
            this.lblVilleFournisseurAj.Text = "Ville Fournisseur :";
            // 
            // lblCpFournisseurAj
            // 
            this.lblCpFournisseurAj.AutoSize = true;
            this.lblCpFournisseurAj.Location = new System.Drawing.Point(108, 124);
            this.lblCpFournisseurAj.Name = "lblCpFournisseurAj";
            this.lblCpFournisseurAj.Size = new System.Drawing.Size(157, 16);
            this.lblCpFournisseurAj.TabIndex = 24;
            this.lblCpFournisseurAj.Text = "CodePostal Fournisseur :";
            // 
            // txtbNomFournisseurAj
            // 
            this.txtbNomFournisseurAj.Location = new System.Drawing.Point(271, 67);
            this.txtbNomFournisseurAj.Name = "txtbNomFournisseurAj";
            this.txtbNomFournisseurAj.Size = new System.Drawing.Size(181, 22);
            this.txtbNomFournisseurAj.TabIndex = 21;
            // 
            // txtbRueFournisseurAj
            // 
            this.txtbRueFournisseurAj.Location = new System.Drawing.Point(271, 96);
            this.txtbRueFournisseurAj.Name = "txtbRueFournisseurAj";
            this.txtbRueFournisseurAj.Size = new System.Drawing.Size(181, 22);
            this.txtbRueFournisseurAj.TabIndex = 20;
            // 
            // lblNomFournisseurAj
            // 
            this.lblNomFournisseurAj.AutoSize = true;
            this.lblNomFournisseurAj.Location = new System.Drawing.Point(150, 67);
            this.lblNomFournisseurAj.Name = "lblNomFournisseurAj";
            this.lblNomFournisseurAj.Size = new System.Drawing.Size(115, 16);
            this.lblNomFournisseurAj.TabIndex = 19;
            this.lblNomFournisseurAj.Text = "Nom Fournisseur :";
            // 
            // lblRueFournisseurAj
            // 
            this.lblRueFournisseurAj.AutoSize = true;
            this.lblRueFournisseurAj.Location = new System.Drawing.Point(154, 96);
            this.lblRueFournisseurAj.Name = "lblRueFournisseurAj";
            this.lblRueFournisseurAj.Size = new System.Drawing.Size(111, 16);
            this.lblRueFournisseurAj.TabIndex = 18;
            this.lblRueFournisseurAj.Text = "Rue Fournisseur :";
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
            this.grpbAction.Controls.Add(this.btnModifierFournisseur);
            this.grpbAction.Controls.Add(this.label1);
            this.grpbAction.Controls.Add(this.btnSupprimerFournisseur);
            this.grpbAction.Controls.Add(this.cbbFournisseurs);
            this.grpbAction.Controls.Add(this.txtbEmailFournisseur);
            this.grpbAction.Controls.Add(this.txtbTelFournisseur);
            this.grpbAction.Controls.Add(this.txtbVilleFournisseur);
            this.grpbAction.Controls.Add(this.txtbCpFournisseur);
            this.grpbAction.Controls.Add(this.lblEmailFournisseur);
            this.grpbAction.Controls.Add(this.lblTelFournisseur);
            this.grpbAction.Controls.Add(this.lblVilleFournisseur);
            this.grpbAction.Controls.Add(this.lblCpFournisseur);
            this.grpbAction.Controls.Add(this.txtbNomFournisseur);
            this.grpbAction.Controls.Add(this.txtbRueFournisseur);
            this.grpbAction.Controls.Add(this.lblNomFournisseur);
            this.grpbAction.Controls.Add(this.lblRueFournisseur);
            this.grpbAction.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbAction.Location = new System.Drawing.Point(3, 3);
            this.grpbAction.Name = "grpbAction";
            this.grpbAction.Size = new System.Drawing.Size(779, 291);
            this.grpbAction.TabIndex = 18;
            this.grpbAction.TabStop = false;
            // 
            // btnModifierFournisseur
            // 
            this.btnModifierFournisseur.Location = new System.Drawing.Point(523, 170);
            this.btnModifierFournisseur.Name = "btnModifierFournisseur";
            this.btnModifierFournisseur.Size = new System.Drawing.Size(145, 48);
            this.btnModifierFournisseur.TabIndex = 33;
            this.btnModifierFournisseur.Text = "Modifier";
            this.btnModifierFournisseur.UseVisualStyleBackColor = true;
            this.btnModifierFournisseur.Click += new System.EventHandler(this.btnModifierFournisseur_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(199, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(24, 16);
            this.label1.TabIndex = 19;
            this.label1.Text = "Id :";
            // 
            // btnSupprimerFournisseur
            // 
            this.btnSupprimerFournisseur.Location = new System.Drawing.Point(523, 76);
            this.btnSupprimerFournisseur.Name = "btnSupprimerFournisseur";
            this.btnSupprimerFournisseur.Size = new System.Drawing.Size(145, 48);
            this.btnSupprimerFournisseur.TabIndex = 32;
            this.btnSupprimerFournisseur.Text = "Supprimer";
            this.btnSupprimerFournisseur.UseVisualStyleBackColor = true;
            this.btnSupprimerFournisseur.Click += new System.EventHandler(this.btnSupprimerFournisseur_Click);
            // 
            // cbbFournisseurs
            // 
            this.cbbFournisseurs.FormattingEnabled = true;
            this.cbbFournisseurs.Location = new System.Drawing.Point(229, 47);
            this.cbbFournisseurs.Name = "cbbFournisseurs";
            this.cbbFournisseurs.Size = new System.Drawing.Size(181, 24);
            this.cbbFournisseurs.TabIndex = 18;
            this.cbbFournisseurs.SelectedIndexChanged += new System.EventHandler(this.cbbFournisseurs_SelectedIndexChanged);
            // 
            // txtbEmailFournisseur
            // 
            this.txtbEmailFournisseur.Location = new System.Drawing.Point(229, 238);
            this.txtbEmailFournisseur.Name = "txtbEmailFournisseur";
            this.txtbEmailFournisseur.Size = new System.Drawing.Size(181, 22);
            this.txtbEmailFournisseur.TabIndex = 31;
            // 
            // txtbTelFournisseur
            // 
            this.txtbTelFournisseur.Location = new System.Drawing.Point(229, 205);
            this.txtbTelFournisseur.Name = "txtbTelFournisseur";
            this.txtbTelFournisseur.Size = new System.Drawing.Size(181, 22);
            this.txtbTelFournisseur.TabIndex = 30;
            // 
            // txtbVilleFournisseur
            // 
            this.txtbVilleFournisseur.Location = new System.Drawing.Point(229, 172);
            this.txtbVilleFournisseur.Name = "txtbVilleFournisseur";
            this.txtbVilleFournisseur.Size = new System.Drawing.Size(181, 22);
            this.txtbVilleFournisseur.TabIndex = 29;
            // 
            // txtbCpFournisseur
            // 
            this.txtbCpFournisseur.Location = new System.Drawing.Point(229, 141);
            this.txtbCpFournisseur.Name = "txtbCpFournisseur";
            this.txtbCpFournisseur.Size = new System.Drawing.Size(181, 22);
            this.txtbCpFournisseur.TabIndex = 28;
            // 
            // lblEmailFournisseur
            // 
            this.lblEmailFournisseur.AutoSize = true;
            this.lblEmailFournisseur.Location = new System.Drawing.Point(103, 241);
            this.lblEmailFournisseur.Name = "lblEmailFournisseur";
            this.lblEmailFournisseur.Size = new System.Drawing.Size(120, 16);
            this.lblEmailFournisseur.TabIndex = 27;
            this.lblEmailFournisseur.Text = "Email Fournisseur :";
            // 
            // lblTelFournisseur
            // 
            this.lblTelFournisseur.AutoSize = true;
            this.lblTelFournisseur.Location = new System.Drawing.Point(71, 208);
            this.lblTelFournisseur.Name = "lblTelFournisseur";
            this.lblTelFournisseur.Size = new System.Drawing.Size(152, 16);
            this.lblTelFournisseur.TabIndex = 26;
            this.lblTelFournisseur.Text = "Téléphone Fournisseur :";
            // 
            // lblVilleFournisseur
            // 
            this.lblVilleFournisseur.AutoSize = true;
            this.lblVilleFournisseur.Location = new System.Drawing.Point(111, 178);
            this.lblVilleFournisseur.Name = "lblVilleFournisseur";
            this.lblVilleFournisseur.Size = new System.Drawing.Size(112, 16);
            this.lblVilleFournisseur.TabIndex = 25;
            this.lblVilleFournisseur.Text = "Ville Fournisseur :";
            // 
            // lblCpFournisseur
            // 
            this.lblCpFournisseur.AutoSize = true;
            this.lblCpFournisseur.Location = new System.Drawing.Point(66, 144);
            this.lblCpFournisseur.Name = "lblCpFournisseur";
            this.lblCpFournisseur.Size = new System.Drawing.Size(157, 16);
            this.lblCpFournisseur.TabIndex = 24;
            this.lblCpFournisseur.Text = "CodePostal Fournisseur :";
            // 
            // txtbNomFournisseur
            // 
            this.txtbNomFournisseur.Location = new System.Drawing.Point(229, 78);
            this.txtbNomFournisseur.Name = "txtbNomFournisseur";
            this.txtbNomFournisseur.Size = new System.Drawing.Size(181, 22);
            this.txtbNomFournisseur.TabIndex = 21;
            // 
            // txtbRueFournisseur
            // 
            this.txtbRueFournisseur.Location = new System.Drawing.Point(229, 113);
            this.txtbRueFournisseur.Name = "txtbRueFournisseur";
            this.txtbRueFournisseur.Size = new System.Drawing.Size(181, 22);
            this.txtbRueFournisseur.TabIndex = 20;
            // 
            // lblNomFournisseur
            // 
            this.lblNomFournisseur.AutoSize = true;
            this.lblNomFournisseur.Location = new System.Drawing.Point(108, 84);
            this.lblNomFournisseur.Name = "lblNomFournisseur";
            this.lblNomFournisseur.Size = new System.Drawing.Size(115, 16);
            this.lblNomFournisseur.TabIndex = 19;
            this.lblNomFournisseur.Text = "Nom Fournisseur :";
            // 
            // lblRueFournisseur
            // 
            this.lblRueFournisseur.AutoSize = true;
            this.lblRueFournisseur.Location = new System.Drawing.Point(112, 116);
            this.lblRueFournisseur.Name = "lblRueFournisseur";
            this.lblRueFournisseur.Size = new System.Drawing.Size(111, 16);
            this.lblRueFournisseur.TabIndex = 18;
            this.lblRueFournisseur.Text = "Rue Fournisseur :";
            // 
            // lblRecherche
            // 
            this.lblRecherche.AutoSize = true;
            this.lblRecherche.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecherche.Location = new System.Drawing.Point(737, 317);
            this.lblRecherche.Name = "lblRecherche";
            this.lblRecherche.Size = new System.Drawing.Size(73, 15);
            this.lblRecherche.TabIndex = 43;
            this.lblRecherche.Text = "Recherche :";
            // 
            // txtRecherche
            // 
            this.txtRecherche.Location = new System.Drawing.Point(816, 316);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(181, 20);
            this.txtRecherche.TabIndex = 42;
            this.txtRecherche.TextChanged += new System.EventHandler(this.txtRecherche_TextChanged);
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
            this.pnlFond.Size = new System.Drawing.Size(161, 596);
            this.pnlFond.TabIndex = 44;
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
            // FrmGestionFournisseur
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(246)))), ((int)(((byte)(236)))));
            this.ClientSize = new System.Drawing.Size(1063, 683);
            this.Controls.Add(this.pnlFond);
            this.Controls.Add(this.lblRecherche);
            this.Controls.Add(this.txtRecherche);
            this.Controls.Add(this.tbcControle);
            this.Controls.Add(this.dgvListeFournisseur);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "FrmGestionFournisseur";
            this.Text = "Gestion des Fournisseurs";
            this.Load += new System.EventHandler(this.FrmGestionFournisseur_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeFournisseur)).EndInit();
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

        private System.Windows.Forms.DataGridView dgvListeFournisseur;
        private System.Windows.Forms.TabControl tbcControle;
        private System.Windows.Forms.TabPage tbpAjouter;
        private System.Windows.Forms.GroupBox grpbAjouter;
        private System.Windows.Forms.Button btnAjouterFournisseur;
        private System.Windows.Forms.TextBox txtbEmailFournisseurAj;
        private System.Windows.Forms.TextBox txtbTelFournisseurAj;
        private System.Windows.Forms.TextBox txtbVilleFournisseurAj;
        private System.Windows.Forms.TextBox txtbCpFournisseurAj;
        private System.Windows.Forms.Label lblEmailFournisseurAj;
        private System.Windows.Forms.Label lblTelFournisseurAj;
        private System.Windows.Forms.Label lblVilleFournisseurAj;
        private System.Windows.Forms.Label lblCpFournisseurAj;
        private System.Windows.Forms.TextBox txtbNomFournisseurAj;
        private System.Windows.Forms.TextBox txtbRueFournisseurAj;
        private System.Windows.Forms.Label lblNomFournisseurAj;
        private System.Windows.Forms.Label lblRueFournisseurAj;
        private System.Windows.Forms.TabPage tbpAction;
        private System.Windows.Forms.GroupBox grpbAction;
        private System.Windows.Forms.Button btnModifierFournisseur;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSupprimerFournisseur;
        private System.Windows.Forms.ComboBox cbbFournisseurs;
        private System.Windows.Forms.TextBox txtbEmailFournisseur;
        private System.Windows.Forms.TextBox txtbTelFournisseur;
        private System.Windows.Forms.TextBox txtbVilleFournisseur;
        private System.Windows.Forms.TextBox txtbCpFournisseur;
        private System.Windows.Forms.Label lblEmailFournisseur;
        private System.Windows.Forms.Label lblTelFournisseur;
        private System.Windows.Forms.Label lblVilleFournisseur;
        private System.Windows.Forms.Label lblCpFournisseur;
        private System.Windows.Forms.TextBox txtbNomFournisseur;
        private System.Windows.Forms.TextBox txtbRueFournisseur;
        private System.Windows.Forms.Label lblNomFournisseur;
        private System.Windows.Forms.Label lblRueFournisseur;
        private System.Windows.Forms.Label lblRecherche;
        private System.Windows.Forms.TextBox txtRecherche;
        private System.Windows.Forms.Panel pnlFond;
        private System.Windows.Forms.Button btnCategorie;
        private System.Windows.Forms.Button btnCommande;
        private System.Windows.Forms.Button btnClient;
        private System.Windows.Forms.Button btnAccueil;
        private System.Windows.Forms.Button btnProduit;
        private System.Windows.Forms.Button btnFournisseur;
    }
}