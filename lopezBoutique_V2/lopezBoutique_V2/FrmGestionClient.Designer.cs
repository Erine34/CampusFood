namespace lopezBoutique
{
    partial class FrmGestionClient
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmGestionClient));
            this.pnlFond = new System.Windows.Forms.Panel();
            this.btnCommande = new System.Windows.Forms.Button();
            this.btnClient = new System.Windows.Forms.Button();
            this.btnAccueil = new System.Windows.Forms.Button();
            this.btnProduit = new System.Windows.Forms.Button();
            this.btnFournisseur = new System.Windows.Forms.Button();
            this.dgvListeClient = new System.Windows.Forms.DataGridView();
            this.grpbAjouter = new System.Windows.Forms.GroupBox();
            this.btnAjouterClient = new System.Windows.Forms.Button();
            this.txtbEmailClientAj = new System.Windows.Forms.TextBox();
            this.txtbTelClientAj = new System.Windows.Forms.TextBox();
            this.txtbVilleClientAj = new System.Windows.Forms.TextBox();
            this.txtbCpClientAj = new System.Windows.Forms.TextBox();
            this.lblEmailClientAj = new System.Windows.Forms.Label();
            this.lblTelClientAj = new System.Windows.Forms.Label();
            this.lblVilleClientAj = new System.Windows.Forms.Label();
            this.lblCpClientAj = new System.Windows.Forms.Label();
            this.txtbPrenomClientAj = new System.Windows.Forms.TextBox();
            this.lblPrenomClientAj = new System.Windows.Forms.Label();
            this.txtbNomClientAj = new System.Windows.Forms.TextBox();
            this.txtbRueClientAj = new System.Windows.Forms.TextBox();
            this.lblNomClientAj = new System.Windows.Forms.Label();
            this.lblRueClientAj = new System.Windows.Forms.Label();
            this.tbcControle = new System.Windows.Forms.TabControl();
            this.tbpAjouter = new System.Windows.Forms.TabPage();
            this.tbpAction = new System.Windows.Forms.TabPage();
            this.grpbAction = new System.Windows.Forms.GroupBox();
            this.btnModifierClient = new System.Windows.Forms.Button();
            this.lblNomPrenom = new System.Windows.Forms.Label();
            this.btnSupprimerClient = new System.Windows.Forms.Button();
            this.cbClients = new System.Windows.Forms.ComboBox();
            this.txtbEmailClient = new System.Windows.Forms.TextBox();
            this.txtbTelClient = new System.Windows.Forms.TextBox();
            this.txtbVilleClient = new System.Windows.Forms.TextBox();
            this.txtbCpClient = new System.Windows.Forms.TextBox();
            this.lblEmailClient = new System.Windows.Forms.Label();
            this.lblTelClient = new System.Windows.Forms.Label();
            this.lblVilleClient = new System.Windows.Forms.Label();
            this.lblCpClient = new System.Windows.Forms.Label();
            this.txtbPrenomClient = new System.Windows.Forms.TextBox();
            this.lblPrenomClient = new System.Windows.Forms.Label();
            this.txtbNomClient = new System.Windows.Forms.TextBox();
            this.txtbRueClient = new System.Windows.Forms.TextBox();
            this.lblNomClient = new System.Windows.Forms.Label();
            this.lblRueClient = new System.Windows.Forms.Label();
            this.pnlFond.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeClient)).BeginInit();
            this.grpbAjouter.SuspendLayout();
            this.tbcControle.SuspendLayout();
            this.tbpAjouter.SuspendLayout();
            this.tbpAction.SuspendLayout();
            this.grpbAction.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlFond
            // 
            this.pnlFond.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.pnlFond.Controls.Add(this.btnCommande);
            this.pnlFond.Controls.Add(this.btnClient);
            this.pnlFond.Controls.Add(this.btnAccueil);
            this.pnlFond.Controls.Add(this.btnProduit);
            this.pnlFond.Controls.Add(this.btnFournisseur);
            this.pnlFond.Location = new System.Drawing.Point(12, 12);
            this.pnlFond.Name = "pnlFond";
            this.pnlFond.Size = new System.Drawing.Size(161, 621);
            this.pnlFond.TabIndex = 7;
            // 
            // btnCommande
            // 
            this.btnCommande.Font = new System.Drawing.Font("Microsoft Tai Le", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCommande.Location = new System.Drawing.Point(16, 467);
            this.btnCommande.Name = "btnCommande";
            this.btnCommande.Size = new System.Drawing.Size(131, 37);
            this.btnCommande.TabIndex = 13;
            this.btnCommande.Text = "Commande";
            this.btnCommande.UseVisualStyleBackColor = true;
            this.btnCommande.Click += new System.EventHandler(this.btnCommande_Click);
            // 
            // btnClient
            // 
            this.btnClient.Font = new System.Drawing.Font("Microsoft Tai Le", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClient.Location = new System.Drawing.Point(16, 55);
            this.btnClient.Name = "btnClient";
            this.btnClient.Size = new System.Drawing.Size(131, 37);
            this.btnClient.TabIndex = 10;
            this.btnClient.Text = "Client";
            this.btnClient.UseVisualStyleBackColor = true;
            this.btnClient.Click += new System.EventHandler(this.btnClient_Click);
            // 
            // btnAccueil
            // 
            this.btnAccueil.Font = new System.Drawing.Font("Microsoft Tai Le", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAccueil.Location = new System.Drawing.Point(16, 12);
            this.btnAccueil.Name = "btnAccueil";
            this.btnAccueil.Size = new System.Drawing.Size(131, 37);
            this.btnAccueil.TabIndex = 3;
            this.btnAccueil.Text = "Accueil";
            this.btnAccueil.UseVisualStyleBackColor = true;
            this.btnAccueil.Click += new System.EventHandler(this.btnAccueil_Click);
            // 
            // btnProduit
            // 
            this.btnProduit.Font = new System.Drawing.Font("Microsoft Tai Le", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProduit.Location = new System.Drawing.Point(16, 329);
            this.btnProduit.Name = "btnProduit";
            this.btnProduit.Size = new System.Drawing.Size(131, 37);
            this.btnProduit.TabIndex = 5;
            this.btnProduit.Text = "Produit";
            this.btnProduit.UseVisualStyleBackColor = true;
            this.btnProduit.Click += new System.EventHandler(this.btnProduit_Click);
            // 
            // btnFournisseur
            // 
            this.btnFournisseur.Font = new System.Drawing.Font("Microsoft Tai Le", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFournisseur.Location = new System.Drawing.Point(16, 189);
            this.btnFournisseur.Name = "btnFournisseur";
            this.btnFournisseur.Size = new System.Drawing.Size(131, 37);
            this.btnFournisseur.TabIndex = 4;
            this.btnFournisseur.Text = "Fournisseur";
            this.btnFournisseur.UseVisualStyleBackColor = true;
            this.btnFournisseur.Click += new System.EventHandler(this.btnFournisseur_Click);
            // 
            // dgvListeClient
            // 
            this.dgvListeClient.AllowUserToAddRows = false;
            this.dgvListeClient.AllowUserToDeleteRows = false;
            this.dgvListeClient.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListeClient.ImeMode = System.Windows.Forms.ImeMode.On;
            this.dgvListeClient.Location = new System.Drawing.Point(194, 24);
            this.dgvListeClient.Name = "dgvListeClient";
            this.dgvListeClient.ReadOnly = true;
            this.dgvListeClient.Size = new System.Drawing.Size(847, 260);
            this.dgvListeClient.TabIndex = 1;
            // 
            // grpbAjouter
            // 
            this.grpbAjouter.Controls.Add(this.btnAjouterClient);
            this.grpbAjouter.Controls.Add(this.txtbEmailClientAj);
            this.grpbAjouter.Controls.Add(this.txtbTelClientAj);
            this.grpbAjouter.Controls.Add(this.txtbVilleClientAj);
            this.grpbAjouter.Controls.Add(this.txtbCpClientAj);
            this.grpbAjouter.Controls.Add(this.lblEmailClientAj);
            this.grpbAjouter.Controls.Add(this.lblTelClientAj);
            this.grpbAjouter.Controls.Add(this.lblVilleClientAj);
            this.grpbAjouter.Controls.Add(this.lblCpClientAj);
            this.grpbAjouter.Controls.Add(this.txtbPrenomClientAj);
            this.grpbAjouter.Controls.Add(this.lblPrenomClientAj);
            this.grpbAjouter.Controls.Add(this.txtbNomClientAj);
            this.grpbAjouter.Controls.Add(this.txtbRueClientAj);
            this.grpbAjouter.Controls.Add(this.lblNomClientAj);
            this.grpbAjouter.Controls.Add(this.lblRueClientAj);
            this.grpbAjouter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbAjouter.Location = new System.Drawing.Point(3, 3);
            this.grpbAjouter.Name = "grpbAjouter";
            this.grpbAjouter.Size = new System.Drawing.Size(779, 288);
            this.grpbAjouter.TabIndex = 16;
            this.grpbAjouter.TabStop = false;
            // 
            // btnAjouterClient
            // 
            this.btnAjouterClient.Location = new System.Drawing.Point(547, 116);
            this.btnAjouterClient.Name = "btnAjouterClient";
            this.btnAjouterClient.Size = new System.Drawing.Size(145, 48);
            this.btnAjouterClient.TabIndex = 32;
            this.btnAjouterClient.Text = "Ajouter";
            this.btnAjouterClient.UseVisualStyleBackColor = true;
            this.btnAjouterClient.Click += new System.EventHandler(this.btnAjouterClient_Click);
            // 
            // txtbEmailClientAj
            // 
            this.txtbEmailClientAj.Location = new System.Drawing.Point(258, 239);
            this.txtbEmailClientAj.Name = "txtbEmailClientAj";
            this.txtbEmailClientAj.Size = new System.Drawing.Size(181, 22);
            this.txtbEmailClientAj.TabIndex = 31;
            // 
            // txtbTelClientAj
            // 
            this.txtbTelClientAj.Location = new System.Drawing.Point(258, 206);
            this.txtbTelClientAj.Name = "txtbTelClientAj";
            this.txtbTelClientAj.Size = new System.Drawing.Size(181, 22);
            this.txtbTelClientAj.TabIndex = 30;
            // 
            // txtbVilleClientAj
            // 
            this.txtbVilleClientAj.Location = new System.Drawing.Point(258, 173);
            this.txtbVilleClientAj.Name = "txtbVilleClientAj";
            this.txtbVilleClientAj.Size = new System.Drawing.Size(181, 22);
            this.txtbVilleClientAj.TabIndex = 29;
            // 
            // txtbCpClientAj
            // 
            this.txtbCpClientAj.Location = new System.Drawing.Point(258, 142);
            this.txtbCpClientAj.Name = "txtbCpClientAj";
            this.txtbCpClientAj.Size = new System.Drawing.Size(181, 22);
            this.txtbCpClientAj.TabIndex = 28;
            // 
            // lblEmailClientAj
            // 
            this.lblEmailClientAj.AutoSize = true;
            this.lblEmailClientAj.Location = new System.Drawing.Point(169, 242);
            this.lblEmailClientAj.Name = "lblEmailClientAj";
            this.lblEmailClientAj.Size = new System.Drawing.Size(83, 16);
            this.lblEmailClientAj.TabIndex = 27;
            this.lblEmailClientAj.Text = "Email Client :";
            // 
            // lblTelClientAj
            // 
            this.lblTelClientAj.AutoSize = true;
            this.lblTelClientAj.Location = new System.Drawing.Point(134, 209);
            this.lblTelClientAj.Name = "lblTelClientAj";
            this.lblTelClientAj.Size = new System.Drawing.Size(118, 16);
            this.lblTelClientAj.TabIndex = 26;
            this.lblTelClientAj.Text = "Téléphone Client : ";
            // 
            // lblVilleClientAj
            // 
            this.lblVilleClientAj.AutoSize = true;
            this.lblVilleClientAj.Location = new System.Drawing.Point(176, 176);
            this.lblVilleClientAj.Name = "lblVilleClientAj";
            this.lblVilleClientAj.Size = new System.Drawing.Size(78, 16);
            this.lblVilleClientAj.TabIndex = 25;
            this.lblVilleClientAj.Text = "Ville Client : ";
            // 
            // lblCpClientAj
            // 
            this.lblCpClientAj.AutoSize = true;
            this.lblCpClientAj.Location = new System.Drawing.Point(134, 142);
            this.lblCpClientAj.Name = "lblCpClientAj";
            this.lblCpClientAj.Size = new System.Drawing.Size(120, 16);
            this.lblCpClientAj.TabIndex = 24;
            this.lblCpClientAj.Text = "CodePostal Client :";
            // 
            // txtbPrenomClientAj
            // 
            this.txtbPrenomClientAj.Location = new System.Drawing.Point(258, 82);
            this.txtbPrenomClientAj.Name = "txtbPrenomClientAj";
            this.txtbPrenomClientAj.Size = new System.Drawing.Size(181, 22);
            this.txtbPrenomClientAj.TabIndex = 23;
            // 
            // lblPrenomClientAj
            // 
            this.lblPrenomClientAj.AutoSize = true;
            this.lblPrenomClientAj.Location = new System.Drawing.Point(156, 85);
            this.lblPrenomClientAj.Name = "lblPrenomClientAj";
            this.lblPrenomClientAj.Size = new System.Drawing.Size(96, 16);
            this.lblPrenomClientAj.TabIndex = 22;
            this.lblPrenomClientAj.Text = "Prenom Client :";
            // 
            // txtbNomClientAj
            // 
            this.txtbNomClientAj.Location = new System.Drawing.Point(258, 55);
            this.txtbNomClientAj.Name = "txtbNomClientAj";
            this.txtbNomClientAj.Size = new System.Drawing.Size(181, 22);
            this.txtbNomClientAj.TabIndex = 21;
            // 
            // txtbRueClientAj
            // 
            this.txtbRueClientAj.Location = new System.Drawing.Point(258, 114);
            this.txtbRueClientAj.Name = "txtbRueClientAj";
            this.txtbRueClientAj.Size = new System.Drawing.Size(181, 22);
            this.txtbRueClientAj.TabIndex = 20;
            // 
            // lblNomClientAj
            // 
            this.lblNomClientAj.AutoSize = true;
            this.lblNomClientAj.Location = new System.Drawing.Point(176, 55);
            this.lblNomClientAj.Name = "lblNomClientAj";
            this.lblNomClientAj.Size = new System.Drawing.Size(78, 16);
            this.lblNomClientAj.TabIndex = 19;
            this.lblNomClientAj.Text = "Nom Client :";
            // 
            // lblRueClientAj
            // 
            this.lblRueClientAj.AutoSize = true;
            this.lblRueClientAj.Location = new System.Drawing.Point(178, 114);
            this.lblRueClientAj.Name = "lblRueClientAj";
            this.lblRueClientAj.Size = new System.Drawing.Size(74, 16);
            this.lblRueClientAj.TabIndex = 18;
            this.lblRueClientAj.Text = "Rue Client :";
            // 
            // tbcControle
            // 
            this.tbcControle.Controls.Add(this.tbpAjouter);
            this.tbcControle.Controls.Add(this.tbpAction);
            this.tbcControle.Location = new System.Drawing.Point(216, 310);
            this.tbcControle.Name = "tbcControle";
            this.tbcControle.SelectedIndex = 0;
            this.tbcControle.Size = new System.Drawing.Size(796, 323);
            this.tbcControle.TabIndex = 17;
            this.tbcControle.SelectedIndexChanged += new System.EventHandler(this.tbcControle_SelectedIndexChanged);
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
            this.grpbAction.Controls.Add(this.btnModifierClient);
            this.grpbAction.Controls.Add(this.lblNomPrenom);
            this.grpbAction.Controls.Add(this.btnSupprimerClient);
            this.grpbAction.Controls.Add(this.cbClients);
            this.grpbAction.Controls.Add(this.txtbEmailClient);
            this.grpbAction.Controls.Add(this.txtbTelClient);
            this.grpbAction.Controls.Add(this.txtbVilleClient);
            this.grpbAction.Controls.Add(this.txtbCpClient);
            this.grpbAction.Controls.Add(this.lblEmailClient);
            this.grpbAction.Controls.Add(this.lblTelClient);
            this.grpbAction.Controls.Add(this.lblVilleClient);
            this.grpbAction.Controls.Add(this.lblCpClient);
            this.grpbAction.Controls.Add(this.txtbPrenomClient);
            this.grpbAction.Controls.Add(this.lblPrenomClient);
            this.grpbAction.Controls.Add(this.txtbNomClient);
            this.grpbAction.Controls.Add(this.txtbRueClient);
            this.grpbAction.Controls.Add(this.lblNomClient);
            this.grpbAction.Controls.Add(this.lblRueClient);
            this.grpbAction.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbAction.Location = new System.Drawing.Point(3, 3);
            this.grpbAction.Name = "grpbAction";
            this.grpbAction.Size = new System.Drawing.Size(779, 288);
            this.grpbAction.TabIndex = 18;
            this.grpbAction.TabStop = false;
            // 
            // btnModifierClient
            // 
            this.btnModifierClient.Location = new System.Drawing.Point(521, 171);
            this.btnModifierClient.Name = "btnModifierClient";
            this.btnModifierClient.Size = new System.Drawing.Size(145, 48);
            this.btnModifierClient.TabIndex = 33;
            this.btnModifierClient.Text = "Modifier";
            this.btnModifierClient.UseVisualStyleBackColor = true;
            this.btnModifierClient.Click += new System.EventHandler(this.btnModifierClient_Click);
            // 
            // lblNomPrenom
            // 
            this.lblNomPrenom.AutoSize = true;
            this.lblNomPrenom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomPrenom.Location = new System.Drawing.Point(171, 40);
            this.lblNomPrenom.Name = "lblNomPrenom";
            this.lblNomPrenom.Size = new System.Drawing.Size(24, 16);
            this.lblNomPrenom.TabIndex = 19;
            this.lblNomPrenom.Text = "Id :";
            // 
            // btnSupprimerClient
            // 
            this.btnSupprimerClient.Location = new System.Drawing.Point(521, 80);
            this.btnSupprimerClient.Name = "btnSupprimerClient";
            this.btnSupprimerClient.Size = new System.Drawing.Size(145, 48);
            this.btnSupprimerClient.TabIndex = 32;
            this.btnSupprimerClient.Text = "Supprimer";
            this.btnSupprimerClient.UseVisualStyleBackColor = true;
            this.btnSupprimerClient.Click += new System.EventHandler(this.btnSupprimerClient_Click);
            // 
            // cbClients
            // 
            this.cbClients.FormattingEnabled = true;
            this.cbClients.Location = new System.Drawing.Point(201, 35);
            this.cbClients.Name = "cbClients";
            this.cbClients.Size = new System.Drawing.Size(181, 24);
            this.cbClients.TabIndex = 18;
            this.cbClients.SelectedIndexChanged += new System.EventHandler(this.cbClients_SelectedIndexChanged);
            // 
            // txtbEmailClient
            // 
            this.txtbEmailClient.Location = new System.Drawing.Point(201, 250);
            this.txtbEmailClient.Name = "txtbEmailClient";
            this.txtbEmailClient.Size = new System.Drawing.Size(181, 22);
            this.txtbEmailClient.TabIndex = 31;
            // 
            // txtbTelClient
            // 
            this.txtbTelClient.Location = new System.Drawing.Point(201, 217);
            this.txtbTelClient.Name = "txtbTelClient";
            this.txtbTelClient.Size = new System.Drawing.Size(181, 22);
            this.txtbTelClient.TabIndex = 30;
            // 
            // txtbVilleClient
            // 
            this.txtbVilleClient.Location = new System.Drawing.Point(201, 184);
            this.txtbVilleClient.Name = "txtbVilleClient";
            this.txtbVilleClient.Size = new System.Drawing.Size(181, 22);
            this.txtbVilleClient.TabIndex = 29;
            // 
            // txtbCpClient
            // 
            this.txtbCpClient.Location = new System.Drawing.Point(201, 153);
            this.txtbCpClient.Name = "txtbCpClient";
            this.txtbCpClient.Size = new System.Drawing.Size(181, 22);
            this.txtbCpClient.TabIndex = 28;
            // 
            // lblEmailClient
            // 
            this.lblEmailClient.AutoSize = true;
            this.lblEmailClient.Location = new System.Drawing.Point(112, 253);
            this.lblEmailClient.Name = "lblEmailClient";
            this.lblEmailClient.Size = new System.Drawing.Size(83, 16);
            this.lblEmailClient.TabIndex = 27;
            this.lblEmailClient.Text = "Email Client :";
            // 
            // lblTelClient
            // 
            this.lblTelClient.AutoSize = true;
            this.lblTelClient.Location = new System.Drawing.Point(77, 220);
            this.lblTelClient.Name = "lblTelClient";
            this.lblTelClient.Size = new System.Drawing.Size(118, 16);
            this.lblTelClient.TabIndex = 26;
            this.lblTelClient.Text = "Téléphone Client : ";
            // 
            // lblVilleClient
            // 
            this.lblVilleClient.AutoSize = true;
            this.lblVilleClient.Location = new System.Drawing.Point(119, 187);
            this.lblVilleClient.Name = "lblVilleClient";
            this.lblVilleClient.Size = new System.Drawing.Size(78, 16);
            this.lblVilleClient.TabIndex = 25;
            this.lblVilleClient.Text = "Ville Client : ";
            // 
            // lblCpClient
            // 
            this.lblCpClient.AutoSize = true;
            this.lblCpClient.Location = new System.Drawing.Point(77, 153);
            this.lblCpClient.Name = "lblCpClient";
            this.lblCpClient.Size = new System.Drawing.Size(120, 16);
            this.lblCpClient.TabIndex = 24;
            this.lblCpClient.Text = "CodePostal Client :";
            // 
            // txtbPrenomClient
            // 
            this.txtbPrenomClient.Location = new System.Drawing.Point(201, 93);
            this.txtbPrenomClient.Name = "txtbPrenomClient";
            this.txtbPrenomClient.Size = new System.Drawing.Size(181, 22);
            this.txtbPrenomClient.TabIndex = 23;
            // 
            // lblPrenomClient
            // 
            this.lblPrenomClient.AutoSize = true;
            this.lblPrenomClient.Location = new System.Drawing.Point(99, 96);
            this.lblPrenomClient.Name = "lblPrenomClient";
            this.lblPrenomClient.Size = new System.Drawing.Size(96, 16);
            this.lblPrenomClient.TabIndex = 22;
            this.lblPrenomClient.Text = "Prenom Client :";
            // 
            // txtbNomClient
            // 
            this.txtbNomClient.Location = new System.Drawing.Point(201, 66);
            this.txtbNomClient.Name = "txtbNomClient";
            this.txtbNomClient.Size = new System.Drawing.Size(181, 22);
            this.txtbNomClient.TabIndex = 21;
            // 
            // txtbRueClient
            // 
            this.txtbRueClient.Location = new System.Drawing.Point(201, 125);
            this.txtbRueClient.Name = "txtbRueClient";
            this.txtbRueClient.Size = new System.Drawing.Size(181, 22);
            this.txtbRueClient.TabIndex = 20;
            // 
            // lblNomClient
            // 
            this.lblNomClient.AutoSize = true;
            this.lblNomClient.Location = new System.Drawing.Point(119, 66);
            this.lblNomClient.Name = "lblNomClient";
            this.lblNomClient.Size = new System.Drawing.Size(78, 16);
            this.lblNomClient.TabIndex = 19;
            this.lblNomClient.Text = "Nom Client :";
            // 
            // lblRueClient
            // 
            this.lblRueClient.AutoSize = true;
            this.lblRueClient.Location = new System.Drawing.Point(121, 125);
            this.lblRueClient.Name = "lblRueClient";
            this.lblRueClient.Size = new System.Drawing.Size(74, 16);
            this.lblRueClient.TabIndex = 18;
            this.lblRueClient.Text = "Rue Client :";
            // 
            // FrmGestionClient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.ClientSize = new System.Drawing.Size(1053, 645);
            this.Controls.Add(this.tbcControle);
            this.Controls.Add(this.dgvListeClient);
            this.Controls.Add(this.pnlFond);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmGestionClient";
            this.Text = "Gestion des Clients";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmGestion_FormClosed);
            this.Load += new System.EventHandler(this.FrmGestionClient_Load);
            this.pnlFond.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeClient)).EndInit();
            this.grpbAjouter.ResumeLayout(false);
            this.grpbAjouter.PerformLayout();
            this.tbcControle.ResumeLayout(false);
            this.tbpAjouter.ResumeLayout(false);
            this.tbpAction.ResumeLayout(false);
            this.grpbAction.ResumeLayout(false);
            this.grpbAction.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlFond;
        private System.Windows.Forms.Button btnAccueil;
        private System.Windows.Forms.Button btnProduit;
        private System.Windows.Forms.Button btnFournisseur;
        private System.Windows.Forms.DataGridView dgvListeClient;
        private System.Windows.Forms.Button btnClient;
        private System.Windows.Forms.Button btnCommande;
        private System.Windows.Forms.GroupBox grpbAjouter;
        private System.Windows.Forms.TextBox txtbPrenomClientAj;
        private System.Windows.Forms.Label lblPrenomClientAj;
        private System.Windows.Forms.TextBox txtbNomClientAj;
        private System.Windows.Forms.TextBox txtbRueClientAj;
        private System.Windows.Forms.Label lblNomClientAj;
        private System.Windows.Forms.Label lblRueClientAj;
        private System.Windows.Forms.TextBox txtbEmailClientAj;
        private System.Windows.Forms.TextBox txtbTelClientAj;
        private System.Windows.Forms.TextBox txtbVilleClientAj;
        private System.Windows.Forms.TextBox txtbCpClientAj;
        private System.Windows.Forms.Label lblEmailClientAj;
        private System.Windows.Forms.Label lblTelClientAj;
        private System.Windows.Forms.Label lblVilleClientAj;
        private System.Windows.Forms.Label lblCpClientAj;
        private System.Windows.Forms.Button btnAjouterClient;
        private System.Windows.Forms.TabControl tbcControle;
        private System.Windows.Forms.TabPage tbpAjouter;
        private System.Windows.Forms.TabPage tbpAction;
        private System.Windows.Forms.GroupBox grpbAction;
        private System.Windows.Forms.Button btnSupprimerClient;
        private System.Windows.Forms.TextBox txtbEmailClient;
        private System.Windows.Forms.TextBox txtbTelClient;
        private System.Windows.Forms.TextBox txtbVilleClient;
        private System.Windows.Forms.TextBox txtbCpClient;
        private System.Windows.Forms.Label lblEmailClient;
        private System.Windows.Forms.Label lblTelClient;
        private System.Windows.Forms.Label lblVilleClient;
        private System.Windows.Forms.Label lblCpClient;
        private System.Windows.Forms.TextBox txtbPrenomClient;
        private System.Windows.Forms.Label lblPrenomClient;
        private System.Windows.Forms.TextBox txtbNomClient;
        private System.Windows.Forms.TextBox txtbRueClient;
        private System.Windows.Forms.Label lblNomClient;
        private System.Windows.Forms.Label lblRueClient;
        private System.Windows.Forms.Label lblNomPrenom;
        private System.Windows.Forms.ComboBox cbClients;
        private System.Windows.Forms.Button btnModifierClient;
    }
}