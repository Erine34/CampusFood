namespace lopezBoutique_V3
{
    partial class FrmAccueil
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAccueil));
            this.lblBoutique = new System.Windows.Forms.Label();
            this.pnlFond = new System.Windows.Forms.Panel();
            this.btnCategorie = new System.Windows.Forms.Button();
            this.pnlAccueilNom = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pnlFond.SuspendLayout();
            this.pnlAccueilNom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBoutique
            // 
            this.lblBoutique.AutoSize = true;
            this.lblBoutique.BackColor = System.Drawing.Color.Transparent;
            this.lblBoutique.Font = new System.Drawing.Font("Mistral", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBoutique.Image = ((System.Drawing.Image)(resources.GetObject("lblBoutique.Image")));
            this.lblBoutique.Location = new System.Drawing.Point(23, 8);
            this.lblBoutique.Name = "lblBoutique";
            this.lblBoutique.Size = new System.Drawing.Size(336, 76);
            this.lblBoutique.TabIndex = 0;
            this.lblBoutique.Text = "                   ";
            this.lblBoutique.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlFond
            // 
            this.pnlFond.BackColor = System.Drawing.Color.Green;
            this.pnlFond.Controls.Add(this.pictureBox1);
            this.pnlFond.Location = new System.Drawing.Point(-2, 654);
            this.pnlFond.Name = "pnlFond";
            this.pnlFond.Size = new System.Drawing.Size(404, 92);
            this.pnlFond.TabIndex = 6;
            // 
            // btnCategorie
            // 
            this.btnCategorie.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(177)))), ((int)(((byte)(200)))));
            this.btnCategorie.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCategorie.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(68)))), ((int)(((byte)(85)))));
            this.btnCategorie.Location = new System.Drawing.Point(116, 106);
            this.btnCategorie.Name = "btnCategorie";
            this.btnCategorie.Size = new System.Drawing.Size(131, 37);
            this.btnCategorie.TabIndex = 64;
            this.btnCategorie.Text = "Catégorie";
            this.btnCategorie.UseVisualStyleBackColor = false;
            this.btnCategorie.Click += new System.EventHandler(this.btnCategorie_Click);
            // 
            // pnlAccueilNom
            // 
            this.pnlAccueilNom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(135)))), ((int)(((byte)(177)))), ((int)(((byte)(200)))));
            this.pnlAccueilNom.Controls.Add(this.lblBoutique);
            this.pnlAccueilNom.Location = new System.Drawing.Point(426, 127);
            this.pnlAccueilNom.Name = "pnlAccueilNom";
            this.pnlAccueilNom.Size = new System.Drawing.Size(377, 89);
            this.pnlAccueilNom.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 35F);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(107, 245);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(0, 54);
            this.label3.TabIndex = 0;
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.InitialImage")));
            this.pictureBox1.Location = new System.Drawing.Point(158, 25);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(85, 50);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // FrmAccueil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(400, 800);
            this.Controls.Add(this.btnCategorie);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.pnlFond);
            this.Controls.Add(this.pnlAccueilNom);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmAccueil";
            this.Text = "Accueil";
            this.Load += new System.EventHandler(this.FrmAccueil_Load);
            this.pnlFond.ResumeLayout(false);
            this.pnlAccueilNom.ResumeLayout(false);
            this.pnlAccueilNom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBoutique;
        private System.Windows.Forms.Panel pnlFond;
        private System.Windows.Forms.Panel pnlAccueilNom;
        private System.Windows.Forms.Button btnCategorie;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}