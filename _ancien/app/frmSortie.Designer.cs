namespace sln_prj_gest_stock
{
    partial class frmSortie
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
            this.lblDepot = new System.Windows.Forms.Label();
            this.cmbDepot = new System.Windows.Forms.ComboBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblQteDmd = new System.Windows.Forms.Label();
            this.txtQteDmd = new System.Windows.Forms.TextBox();
            this.lblQteSortie = new System.Windows.Forms.Label();
            this.txtQteSortie = new System.Windows.Forms.TextBox();
            this.lblTransfert = new System.Windows.Forms.Label();
            this.txtTransfert = new System.Windows.Forms.TextBox();
            this.lblVehicules = new System.Windows.Forms.Label();
            this.txtVehicules = new System.Windows.Forms.TextBox();
            this.dgvSorties = new System.Windows.Forms.DataGridView();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.btnFermer = new System.Windows.Forms.Button();
            this.btnQuitter = new System.Windows.Forms.Button();
            this.grpInfos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSorties)).BeginInit();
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
            this.lblTitre.Text = "SORTIES DE STOCK (EXPÉDITIONS DÉPÔTS / VÉHICULES)";
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpInfos
            // 
            this.grpInfos.Controls.Add(this.lblArticle);
            this.grpInfos.Controls.Add(this.cmbArticle);
            this.grpInfos.Controls.Add(this.lblDepot);
            this.grpInfos.Controls.Add(this.cmbDepot);
            this.grpInfos.Controls.Add(this.lblDate);
            this.grpInfos.Controls.Add(this.dtpDate);
            this.grpInfos.Controls.Add(this.lblQteDmd);
            this.grpInfos.Controls.Add(this.txtQteDmd);
            this.grpInfos.Controls.Add(this.lblQteSortie);
            this.grpInfos.Controls.Add(this.txtQteSortie);
            this.grpInfos.Controls.Add(this.lblTransfert);
            this.grpInfos.Controls.Add(this.txtTransfert);
            this.grpInfos.Controls.Add(this.lblVehicules);
            this.grpInfos.Controls.Add(this.txtVehicules);
            this.grpInfos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpInfos.Location = new System.Drawing.Point(20, 55);
            this.grpInfos.Name = "grpInfos";
            this.grpInfos.Size = new System.Drawing.Size(860, 150);
            this.grpInfos.TabIndex = 1;
            this.grpInfos.TabStop = false;
            this.grpInfos.Text = "Informations de Sortie";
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
            // lblDepot
            // 
            this.lblDepot.AutoSize = true;
            this.lblDepot.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDepot.Location = new System.Drawing.Point(430, 30);
            this.lblDepot.Name = "lblDepot";
            this.lblDepot.Size = new System.Drawing.Size(111, 20);
            this.lblDepot.TabIndex = 2;
            this.lblDepot.Text = "Dépôt / Client :";
            // 
            // cmbDepot
            // 
            this.cmbDepot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDepot.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbDepot.FormattingEnabled = true;
            this.cmbDepot.Location = new System.Drawing.Point(550, 27);
            this.cmbDepot.Name = "cmbDepot";
            this.cmbDepot.Size = new System.Drawing.Size(280, 28);
            this.cmbDepot.TabIndex = 3;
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
            // lblQteDmd
            // 
            this.lblQteDmd.AutoSize = true;
            this.lblQteDmd.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblQteDmd.Location = new System.Drawing.Point(260, 68);
            this.lblQteDmd.Name = "lblQteDmd";
            this.lblQteDmd.Size = new System.Drawing.Size(81, 20);
            this.lblQteDmd.TabIndex = 6;
            this.lblQteDmd.Text = "Qté Dmd :";
            // 
            // txtQteDmd
            // 
            this.txtQteDmd.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtQteDmd.Location = new System.Drawing.Point(345, 65);
            this.txtQteDmd.Name = "txtQteDmd";
            this.txtQteDmd.Size = new System.Drawing.Size(55, 27);
            this.txtQteDmd.TabIndex = 7;
            // 
            // lblQteSortie
            // 
            this.lblQteSortie.AutoSize = true;
            this.lblQteSortie.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblQteSortie.Location = new System.Drawing.Point(430, 68);
            this.lblQteSortie.Name = "lblQteSortie";
            this.lblQteSortie.Size = new System.Drawing.Size(83, 20);
            this.lblQteSortie.TabIndex = 8;
            this.lblQteSortie.Text = "Qté Sortie :";
            // 
            // txtQteSortie
            // 
            this.txtQteSortie.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtQteSortie.Location = new System.Drawing.Point(550, 65);
            this.txtQteSortie.Name = "txtQteSortie";
            this.txtQteSortie.Size = new System.Drawing.Size(80, 27);
            this.txtQteSortie.TabIndex = 9;
            // 
            // lblTransfert
            // 
            this.lblTransfert.AutoSize = true;
            this.lblTransfert.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTransfert.Location = new System.Drawing.Point(20, 108);
            this.lblTransfert.Name = "lblTransfert";
            this.lblTransfert.Size = new System.Drawing.Size(95, 20);
            this.lblTransfert.TabIndex = 10;
            this.lblTransfert.Text = "Transfert Log :";
            // 
            // txtTransfert
            // 
            this.txtTransfert.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtTransfert.Location = new System.Drawing.Point(120, 105);
            this.txtTransfert.Name = "txtTransfert";
            this.txtTransfert.Size = new System.Drawing.Size(280, 27);
            this.txtTransfert.TabIndex = 11;
            // 
            // lblVehicules
            // 
            this.lblVehicules.AutoSize = true;
            this.lblVehicules.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblVehicules.Location = new System.Drawing.Point(430, 108);
            this.lblVehicules.Name = "lblVehicules";
            this.lblVehicules.Size = new System.Drawing.Size(107, 20);
            this.lblVehicules.TabIndex = 12;
            this.lblVehicules.Text = "N° Véhicule(s) :";
            // 
            // txtVehicules
            // 
            this.txtVehicules.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtVehicules.Location = new System.Drawing.Point(550, 105);
            this.txtVehicules.Name = "txtVehicules";
            this.txtVehicules.Size = new System.Drawing.Size(280, 27);
            this.txtVehicules.TabIndex = 13;
            // 
            // dgvSorties
            // 
            this.dgvSorties.AllowUserToAddRows = false;
            this.dgvSorties.AllowUserToDeleteRows = false;
            this.dgvSorties.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSorties.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSorties.Location = new System.Drawing.Point(20, 220);
            this.dgvSorties.MultiSelect = false;
            this.dgvSorties.Name = "dgvSorties";
            this.dgvSorties.ReadOnly = true;
            this.dgvSorties.RowHeadersVisible = false;
            this.dgvSorties.RowHeadersWidth = 51;
            this.dgvSorties.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSorties.Size = new System.Drawing.Size(860, 240);
            this.dgvSorties.TabIndex = 2;
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnOK.Location = new System.Drawing.Point(20, 480);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(160, 36);
            this.btnOK.TabIndex = 3;
            this.btnOK.Text = "OK (Valider Sortie)";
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
            // frmSortie
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 535);
            this.Controls.Add(this.btnQuitter);
            this.Controls.Add(this.btnFermer);
            this.Controls.Add(this.btnAnnuler);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.dgvSorties);
            this.Controls.Add(this.grpInfos);
            this.Controls.Add(this.lblTitre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmSortie";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sorties de Stock";
            this.Load += new System.EventHandler(this.frmSortie_Load);
            this.grpInfos.ResumeLayout(false);
            this.grpInfos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSorties)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.GroupBox grpInfos;
        private System.Windows.Forms.Label lblArticle;
        private System.Windows.Forms.ComboBox cmbArticle;
        private System.Windows.Forms.Label lblDepot;
        private System.Windows.Forms.ComboBox cmbDepot;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblQteDmd;
        private System.Windows.Forms.TextBox txtQteDmd;
        private System.Windows.Forms.Label lblQteSortie;
        private System.Windows.Forms.TextBox txtQteSortie;
        private System.Windows.Forms.Label lblTransfert;
        private System.Windows.Forms.TextBox txtTransfert;
        private System.Windows.Forms.Label lblVehicules;
        private System.Windows.Forms.TextBox txtVehicules;
        private System.Windows.Forms.DataGridView dgvSorties;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Button btnFermer;
        private System.Windows.Forms.Button btnQuitter;
    }
}
