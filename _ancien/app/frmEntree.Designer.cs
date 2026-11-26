namespace sln_prj_gest_stock
{
    partial class frmEntree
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
            this.lblArticle = new System.Windows.Forms.Label();
            this.cmbArticle = new System.Windows.Forms.ComboBox();
            this.lblFournisseur = new System.Windows.Forms.Label();
            this.cmbFournisseur = new System.Windows.Forms.ComboBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblQteCmd = new System.Windows.Forms.Label();
            this.txtQteCmd = new System.Windows.Forms.TextBox();
            this.lblQteRec = new System.Windows.Forms.Label();
            this.txtQteRecue = new System.Windows.Forms.TextBox();
            this.lblDossier = new System.Windows.Forms.Label();
            this.txtDossier = new System.Windows.Forms.TextBox();
            this.lblCFM = new System.Windows.Forms.Label();
            this.txtCFM = new System.Windows.Forms.TextBox();
            this.lblBRM = new System.Windows.Forms.Label();
            this.txtBRM = new System.Windows.Forms.TextBox();
            this.dgvEntrees = new System.Windows.Forms.DataGridView();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.btnFermer = new System.Windows.Forms.Button();
            this.btnQuitter = new System.Windows.Forms.Button();
            this.grpInfos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEntrees)).BeginInit();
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
            this.lblTitre.Text = "ENTRÉES DE STOCK (RÉCEPTIONS FOURNISSEURS)";
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpInfos
            // 
            this.grpInfos.Controls.Add(this.lblArticle);
            this.grpInfos.Controls.Add(this.cmbArticle);
            this.grpInfos.Controls.Add(this.lblFournisseur);
            this.grpInfos.Controls.Add(this.cmbFournisseur);
            this.grpInfos.Controls.Add(this.lblDate);
            this.grpInfos.Controls.Add(this.dtpDate);
            this.grpInfos.Controls.Add(this.lblQteCmd);
            this.grpInfos.Controls.Add(this.txtQteCmd);
            this.grpInfos.Controls.Add(this.lblQteRec);
            this.grpInfos.Controls.Add(this.txtQteRecue);
            this.grpInfos.Controls.Add(this.lblDossier);
            this.grpInfos.Controls.Add(this.txtDossier);
            this.grpInfos.Controls.Add(this.lblCFM);
            this.grpInfos.Controls.Add(this.txtCFM);
            this.grpInfos.Controls.Add(this.lblBRM);
            this.grpInfos.Controls.Add(this.txtBRM);
            this.grpInfos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpInfos.Location = new System.Drawing.Point(20, 55);
            this.grpInfos.Name = "grpInfos";
            this.grpInfos.Size = new System.Drawing.Size(860, 150);
            this.grpInfos.TabIndex = 1;
            this.grpInfos.TabStop = false;
            this.grpInfos.Text = "Informations de Réception";
            // 
            // lblArticle
            // 
            this.lblArticle.AutoSize = true;
            this.lblArticle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblArticle.Location = new System.Drawing.Point(20, 30);
            this.lblArticle.Name = "lblArticle";
            this.lblArticle.Size = new System.Drawing.Size(59, 20);
            this.lblArticle.TabIndex = 0;
            this.lblArticle.Text = "Article :";
            // 
            // cmbArticle
            // 
            this.cmbArticle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbArticle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbArticle.FormattingEnabled = true;
            this.cmbArticle.Location = new System.Drawing.Point(120, 27);
            this.cmbArticle.Name = "cmbArticle";
            this.cmbArticle.Size = new System.Drawing.Size(280, 28);
            this.cmbArticle.TabIndex = 1;
            // 
            // lblFournisseur
            // 
            this.lblFournisseur.AutoSize = true;
            this.lblFournisseur.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFournisseur.Location = new System.Drawing.Point(430, 30);
            this.lblFournisseur.Name = "lblFournisseur";
            this.lblFournisseur.Size = new System.Drawing.Size(90, 20);
            this.lblFournisseur.TabIndex = 2;
            this.lblFournisseur.Text = "Fournisseur :";
            // 
            // cmbFournisseur
            // 
            this.cmbFournisseur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFournisseur.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbFournisseur.FormattingEnabled = true;
            this.cmbFournisseur.Location = new System.Drawing.Point(540, 27);
            this.cmbFournisseur.Name = "cmbFournisseur";
            this.cmbFournisseur.Size = new System.Drawing.Size(290, 28);
            this.cmbFournisseur.TabIndex = 3;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDate.Location = new System.Drawing.Point(20, 68);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(48, 20);
            this.lblDate.TabIndex = 4;
            this.lblDate.Text = "Date :";
            // 
            // dtpDate
            // 
            this.dtpDate.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(120, 65);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(120, 27);
            this.dtpDate.TabIndex = 5;
            // 
            // lblQteCmd
            // 
            this.lblQteCmd.AutoSize = true;
            this.lblQteCmd.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblQteCmd.Location = new System.Drawing.Point(260, 68);
            this.lblQteCmd.Name = "lblQteCmd";
            this.lblQteCmd.Size = new System.Drawing.Size(78, 20);
            this.lblQteCmd.TabIndex = 6;
            this.lblQteCmd.Text = "Qté Cmd :";
            // 
            // txtQteCmd
            // 
            this.txtQteCmd.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtQteCmd.Location = new System.Drawing.Point(340, 65);
            this.txtQteCmd.Name = "txtQteCmd";
            this.txtQteCmd.Size = new System.Drawing.Size(60, 27);
            this.txtQteCmd.TabIndex = 7;
            // 
            // lblQteRec
            // 
            this.lblQteRec.AutoSize = true;
            this.lblQteRec.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblQteRec.Location = new System.Drawing.Point(430, 68);
            this.lblQteRec.Name = "lblQteRec";
            this.lblQteRec.Size = new System.Drawing.Size(83, 20);
            this.lblQteRec.TabIndex = 8;
            this.lblQteRec.Text = "Qté Reçue :";
            // 
            // txtQteRecue
            // 
            this.txtQteRecue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtQteRecue.Location = new System.Drawing.Point(540, 65);
            this.txtQteRecue.Name = "txtQteRecue";
            this.txtQteRecue.Size = new System.Drawing.Size(80, 27);
            this.txtQteRecue.TabIndex = 9;
            // 
            // lblDossier
            // 
            this.lblDossier.AutoSize = true;
            this.lblDossier.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDossier.Location = new System.Drawing.Point(640, 68);
            this.lblDossier.Name = "lblDossier";
            this.lblDossier.Size = new System.Drawing.Size(65, 20);
            this.lblDossier.TabIndex = 10;
            this.lblDossier.Text = "Dossier :";
            // 
            // txtDossier
            // 
            this.txtDossier.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDossier.Location = new System.Drawing.Point(710, 65);
            this.txtDossier.Name = "txtDossier";
            this.txtDossier.Size = new System.Drawing.Size(120, 27);
            this.txtDossier.TabIndex = 11;
            // 
            // lblCFM
            // 
            this.lblCFM.AutoSize = true;
            this.lblCFM.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCFM.Location = new System.Drawing.Point(20, 108);
            this.lblCFM.Name = "lblCFM";
            this.lblCFM.Size = new System.Drawing.Size(84, 20);
            this.lblCFM.TabIndex = 12;
            this.lblCFM.Text = "Saisie CFM :";
            // 
            // txtCFM
            // 
            this.txtCFM.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCFM.Location = new System.Drawing.Point(120, 105);
            this.txtCFM.Name = "txtCFM";
            this.txtCFM.Size = new System.Drawing.Size(280, 27);
            this.txtCFM.TabIndex = 13;
            // 
            // lblBRM
            // 
            this.lblBRM.AutoSize = true;
            this.lblBRM.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBRM.Location = new System.Drawing.Point(430, 108);
            this.lblBRM.Name = "lblBRM";
            this.lblBRM.Size = new System.Drawing.Size(84, 20);
            this.lblBRM.TabIndex = 14;
            this.lblBRM.Text = "Saisie BRM :";
            // 
            // txtBRM
            // 
            this.txtBRM.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtBRM.Location = new System.Drawing.Point(540, 105);
            this.txtBRM.Name = "txtBRM";
            this.txtBRM.Size = new System.Drawing.Size(290, 27);
            this.txtBRM.TabIndex = 15;
            // 
            // dgvEntrees
            // 
            this.dgvEntrees.AllowUserToAddRows = false;
            this.dgvEntrees.AllowUserToDeleteRows = false;
            this.dgvEntrees.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEntrees.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEntrees.Location = new System.Drawing.Point(20, 220);
            this.dgvEntrees.MultiSelect = false;
            this.dgvEntrees.Name = "dgvEntrees";
            this.dgvEntrees.ReadOnly = true;
            this.dgvEntrees.RowHeadersVisible = false;
            this.dgvEntrees.RowHeadersWidth = 51;
            this.dgvEntrees.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEntrees.Size = new System.Drawing.Size(860, 240);
            this.dgvEntrees.TabIndex = 2;
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnOK.Location = new System.Drawing.Point(20, 480);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(160, 36);
            this.btnOK.TabIndex = 3;
            this.btnOK.Text = "OK (Valider Entrée)";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAnnuler.Location = new System.Drawing.Point(200, 480);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(120, 36);
            this.btnAnnuler.TabIndex = 4;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = true;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // btnFermer
            // 
            this.btnFermer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnFermer.Location = new System.Drawing.Point(620, 480);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(110, 36);
            this.btnFermer.TabIndex = 5;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.UseVisualStyleBackColor = true;
            this.btnFermer.Click += new System.EventHandler(this.btnFermer_Click);
            // 
            // btnQuitter
            // 
            this.btnQuitter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuitter.ForeColor = System.Drawing.Color.DarkRed;
            this.btnQuitter.Location = new System.Drawing.Point(750, 480);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(130, 36);
            this.btnQuitter.TabIndex = 6;
            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.UseVisualStyleBackColor = true;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);
            // 
            // frmEntree
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 535);
            this.Controls.Add(this.btnQuitter);
            this.Controls.Add(this.btnFermer);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.dgvEntrees);
            this.Controls.Add(this.grpInfos);
            this.Controls.Add(this.lblTitre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmEntree";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Entrées de Stock";
            this.Load += new System.EventHandler(this.frmEntree_Load);
            this.grpInfos.ResumeLayout(false);
            this.grpInfos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEntrees)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.GroupBox grpInfos;
        private System.Windows.Forms.Label lblArticle;
        private System.Windows.Forms.ComboBox cmbArticle;
        private System.Windows.Forms.Label lblFournisseur;
        private System.Windows.Forms.ComboBox cmbFournisseur;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblQteCmd;
        private System.Windows.Forms.TextBox txtQteCmd;
        private System.Windows.Forms.Label lblQteRec;
        private System.Windows.Forms.TextBox txtQteRecue;
        private System.Windows.Forms.Label lblDossier;
        private System.Windows.Forms.TextBox txtDossier;
        private System.Windows.Forms.Label lblCFM;
        private System.Windows.Forms.TextBox txtCFM;
        private System.Windows.Forms.Label lblBRM;
        private System.Windows.Forms.TextBox txtBRM;
        private System.Windows.Forms.DataGridView dgvEntrees;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Button btnFermer;
        private System.Windows.Forms.Button btnQuitter;
    }
}
