namespace sln_prj_gest_stock
{
    partial class frmArticle
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitre = new System.Windows.Forms.Label();
            this.grpInfos = new System.Windows.Forms.GroupBox();
            this.lblRefC = new System.Windows.Forms.Label();
            this.txtRefConstructeur = new System.Windows.Forms.TextBox();
            this.lblRefF = new System.Windows.Forms.Label();
            this.txtRefFinanciere = new System.Windows.Forms.TextBox();
            this.lblDesig = new System.Windows.Forms.Label();
            this.txtDesignation = new System.Windows.Forms.TextBox();
            this.lblCasier = new System.Windows.Forms.Label();
            this.cmbCasier = new System.Windows.Forms.ComboBox();
            this.lblPrix = new System.Windows.Forms.Label();
            this.txtPrixUnitaire = new System.Windows.Forms.TextBox();
            this.lblStockInit = new System.Windows.Forms.Label();
            this.txtStockInitial = new System.Windows.Forms.TextBox();
            this.lblStockMini = new System.Windows.Forms.Label();
            this.txtStockMini = new System.Windows.Forms.TextBox();
            this.dgvArticles = new System.Windows.Forms.DataGridView();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.btnFermer = new System.Windows.Forms.Button();
            this.btnQuitter = new System.Windows.Forms.Button();
            this.grpInfos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArticles)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitre
            // 
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblTitre.Location = new System.Drawing.Point(20, 15);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(860, 35);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "GESTION DES ARTICLES";
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpInfos
            // 
            this.grpInfos.Controls.Add(this.lblRefC);
            this.grpInfos.Controls.Add(this.txtRefConstructeur);
            this.grpInfos.Controls.Add(this.lblRefF);
            this.grpInfos.Controls.Add(this.txtRefFinanciere);
            this.grpInfos.Controls.Add(this.lblDesig);
            this.grpInfos.Controls.Add(this.txtDesignation);
            this.grpInfos.Controls.Add(this.lblCasier);
            this.grpInfos.Controls.Add(this.cmbCasier);
            this.grpInfos.Controls.Add(this.lblPrix);
            this.grpInfos.Controls.Add(this.txtPrixUnitaire);
            this.grpInfos.Controls.Add(this.lblStockInit);
            this.grpInfos.Controls.Add(this.txtStockInitial);
            this.grpInfos.Controls.Add(this.lblStockMini);
            this.grpInfos.Controls.Add(this.txtStockMini);
            this.grpInfos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpInfos.Location = new System.Drawing.Point(20, 55);
            this.grpInfos.Name = "grpInfos";
            this.grpInfos.Size = new System.Drawing.Size(860, 160);
            this.grpInfos.TabIndex = 1;
            this.grpInfos.TabStop = false;
            this.grpInfos.Text = "Informations de l'Article";
            // 
            // lblRefC
            // 
            this.lblRefC.AutoSize = true;
            this.lblRefC.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRefC.Location = new System.Drawing.Point(20, 30);
            this.lblRefC.Name = "lblRefC";
            this.lblRefC.Size = new System.Drawing.Size(127, 20);
            this.lblRefC.TabIndex = 0;
            this.lblRefC.Text = "Réf. Constructeur :";
            // 
            // txtRefConstructeur
            // 
            this.txtRefConstructeur.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRefConstructeur.Location = new System.Drawing.Point(155, 27);
            this.txtRefConstructeur.Name = "txtRefConstructeur";
            this.txtRefConstructeur.Size = new System.Drawing.Size(170, 27);
            this.txtRefConstructeur.TabIndex = 1;
            // 
            // lblRefF
            // 
            this.lblRefF.AutoSize = true;
            this.lblRefF.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRefF.Location = new System.Drawing.Point(350, 30);
            this.lblRefF.Name = "lblRefF";
            this.lblRefF.Size = new System.Drawing.Size(120, 20);
            this.lblRefF.TabIndex = 2;
            this.lblRefF.Text = "Réf. Suite Finan. :";
            // 
            // txtRefFinanciere
            // 
            this.txtRefFinanciere.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtRefFinanciere.Location = new System.Drawing.Point(475, 27);
            this.txtRefFinanciere.Name = "txtRefFinanciere";
            this.txtRefFinanciere.Size = new System.Drawing.Size(150, 27);
            this.txtRefFinanciere.TabIndex = 3;
            // 
            // lblCasier
            // 
            this.lblCasier.AutoSize = true;
            this.lblCasier.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCasier.Location = new System.Drawing.Point(645, 30);
            this.lblCasier.Name = "lblCasier";
            this.lblCasier.Size = new System.Drawing.Size(56, 20);
            this.lblCasier.TabIndex = 4;
            this.lblCasier.Text = "Casier :";
            // 
            // cmbCasier
            // 
            this.cmbCasier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCasier.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbCasier.FormattingEnabled = true;
            this.cmbCasier.Location = new System.Drawing.Point(710, 27);
            this.cmbCasier.Name = "cmbCasier";
            this.cmbCasier.Size = new System.Drawing.Size(130, 28);
            this.cmbCasier.TabIndex = 5;
            // 
            // lblDesig
            // 
            this.lblDesig.AutoSize = true;
            this.lblDesig.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDesig.Location = new System.Drawing.Point(20, 72);
            this.lblDesig.Name = "lblDesig";
            this.lblDesig.Size = new System.Drawing.Size(96, 20);
            this.lblDesig.TabIndex = 6;
            this.lblDesig.Text = "Désignation :";
            // 
            // txtDesignation
            // 
            this.txtDesignation.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDesignation.Location = new System.Drawing.Point(155, 69);
            this.txtDesignation.Name = "txtDesignation";
            this.txtDesignation.Size = new System.Drawing.Size(470, 27);
            this.txtDesignation.TabIndex = 7;
            // 
            // lblPrix
            // 
            this.lblPrix.AutoSize = true;
            this.lblPrix.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPrix.Location = new System.Drawing.Point(645, 72);
            this.lblPrix.Name = "lblPrix";
            this.lblPrix.Size = new System.Drawing.Size(65, 20);
            this.lblPrix.TabIndex = 8;
            this.lblPrix.Text = "Prix U. :";
            // 
            // txtPrixUnitaire
            // 
            this.txtPrixUnitaire.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPrixUnitaire.Location = new System.Drawing.Point(710, 69);
            this.txtPrixUnitaire.Name = "txtPrixUnitaire";
            this.txtPrixUnitaire.Size = new System.Drawing.Size(130, 27);
            this.txtPrixUnitaire.TabIndex = 9;
            // 
            // lblStockInit
            // 
            this.lblStockInit.AutoSize = true;
            this.lblStockInit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockInit.Location = new System.Drawing.Point(20, 115);
            this.lblStockInit.Name = "lblStockInit";
            this.lblStockInit.Size = new System.Drawing.Size(94, 20);
            this.lblStockInit.TabIndex = 10;
            this.lblStockInit.Text = "Stock Initial :";
            // 
            // txtStockInitial
            // 
            this.txtStockInitial.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtStockInitial.Location = new System.Drawing.Point(155, 112);
            this.txtStockInitial.Name = "txtStockInitial";
            this.txtStockInitial.Size = new System.Drawing.Size(170, 27);
            this.txtStockInitial.TabIndex = 11;
            // 
            // lblStockMini
            // 
            this.lblStockMini.AutoSize = true;
            this.lblStockMini.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblStockMini.Location = new System.Drawing.Point(350, 115);
            this.lblStockMini.Name = "lblStockMini";
            this.lblStockMini.Size = new System.Drawing.Size(115, 20);
            this.lblStockMini.TabIndex = 12;
            this.lblStockMini.Text = "Stock Minimum :";
            // 
            // txtStockMini
            // 
            this.txtStockMini.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtStockMini.Location = new System.Drawing.Point(475, 112);
            this.txtStockMini.Name = "txtStockMini";
            this.txtStockMini.Size = new System.Drawing.Size(150, 27);
            this.txtStockMini.TabIndex = 13;
            // 
            // dgvArticles
            // 
            this.dgvArticles.AllowUserToAddRows = false;
            this.dgvArticles.AllowUserToDeleteRows = false;
            this.dgvArticles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvArticles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvArticles.Location = new System.Drawing.Point(20, 230);
            this.dgvArticles.MultiSelect = false;
            this.dgvArticles.Name = "dgvArticles";
            this.dgvArticles.ReadOnly = true;
            this.dgvArticles.RowHeadersVisible = false;
            this.dgvArticles.RowHeadersWidth = 51;
            this.dgvArticles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvArticles.Size = new System.Drawing.Size(860, 240);
            this.dgvArticles.TabIndex = 2;
            this.dgvArticles.SelectionChanged += new System.EventHandler(this.dgvArticles_SelectionChanged);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnOK.Location = new System.Drawing.Point(20, 490);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(120, 36);
            this.btnOK.TabIndex = 3;
            this.btnOK.Text = "OK (Ajouter)";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnModifier.Location = new System.Drawing.Point(155, 490);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(110, 36);
            this.btnModifier.TabIndex = 4;
            this.btnModifier.Text = "Modifier";
            this.btnModifier.UseVisualStyleBackColor = true;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSupprimer.Location = new System.Drawing.Point(280, 490);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(110, 36);
            this.btnSupprimer.TabIndex = 5;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = true;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAnnuler.Location = new System.Drawing.Point(405, 490);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(110, 36);
            this.btnAnnuler.TabIndex = 6;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // btnFermer
            // 
            this.btnFermer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnFermer.Location = new System.Drawing.Point(630, 490);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(110, 36);
            this.btnFermer.TabIndex = 7;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.UseVisualStyleBackColor = true;
            this.btnFermer.Click += new System.EventHandler(this.btnFermer_Click);
            // 
            // btnQuitter
            // 
            this.btnQuitter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuitter.ForeColor = System.Drawing.Color.DarkRed;
            this.btnQuitter.Location = new System.Drawing.Point(755, 490);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(125, 36);
            this.btnQuitter.TabIndex = 8;
            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.UseVisualStyleBackColor = true;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);
            // 
            // frmArticle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 545);
            this.Controls.Add(this.btnQuitter);
            this.Controls.Add(this.btnFermer);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.btnSupprimer);
            this.Controls.Add(this.btnModifier);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.dgvArticles);
            this.Controls.Add(this.grpInfos);
            this.Controls.Add(this.lblTitre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmArticle";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestion des Articles";
            this.Load += new System.EventHandler(this.frmArticle_Load);
            this.grpInfos.ResumeLayout(false);
            this.grpInfos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvArticles)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.GroupBox grpInfos;
        private System.Windows.Forms.Label lblRefC;
        private System.Windows.Forms.TextBox txtRefConstructeur;
        private System.Windows.Forms.Label lblRefF;
        private System.Windows.Forms.TextBox txtRefFinanciere;
        private System.Windows.Forms.Label lblDesig;
        private System.Windows.Forms.TextBox txtDesignation;
        private System.Windows.Forms.Label lblCasier;
        private System.Windows.Forms.ComboBox cmbCasier;
        private System.Windows.Forms.Label lblPrix;
        private System.Windows.Forms.TextBox txtPrixUnitaire;
        private System.Windows.Forms.Label lblStockInit;
        private System.Windows.Forms.TextBox txtStockInitial;
        private System.Windows.Forms.Label lblStockMini;
        private System.Windows.Forms.TextBox txtStockMini;
        private System.Windows.Forms.DataGridView dgvArticles;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Button btnFermer;
        private System.Windows.Forms.Button btnQuitter;
    }
}
