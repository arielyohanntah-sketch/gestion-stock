namespace sln_prj_gest_stock
{
    partial class frmMenu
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
            this.grpMenu = new System.Windows.Forms.GroupBox();
            this.btnArticles = new System.Windows.Forms.Button();
            this.btnEntrees = new System.Windows.Forms.Button();
            this.btnSorties = new System.Windows.Forms.Button();
            this.btnStock = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnFermer = new System.Windows.Forms.Button();
            this.btnQuitter = new System.Windows.Forms.Button();
            this.grpMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitre
            // 
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblTitre.Location = new System.Drawing.Point(20, 20);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(540, 40);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "APPLICATION GESTION DE STOCK";
            this.lblTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpMenu
            // 
            this.grpMenu.Controls.Add(this.btnArticles);
            this.grpMenu.Controls.Add(this.btnEntrees);
            this.grpMenu.Controls.Add(this.btnSorties);
            this.grpMenu.Controls.Add(this.btnStock);
            this.grpMenu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpMenu.Location = new System.Drawing.Point(50, 75);
            this.grpMenu.Name = "grpMenu";
            this.grpMenu.Size = new System.Drawing.Size(480, 260);
            this.grpMenu.TabIndex = 1;
            this.grpMenu.TabStop = false;
            this.grpMenu.Text = "Menu Principal";
            // 
            // btnArticles
            // 
            this.btnArticles.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnArticles.Location = new System.Drawing.Point(40, 35);
            this.btnArticles.Name = "btnArticles";
            this.btnArticles.Size = new System.Drawing.Size(400, 42);
            this.btnArticles.TabIndex = 0;
            this.btnArticles.Text = "Gestion des Articles";
            this.btnArticles.UseVisualStyleBackColor = true;
            this.btnArticles.Click += new System.EventHandler(this.btnArticles_Click);
            // 
            // btnEntrees
            // 
            this.btnEntrees.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnEntrees.Location = new System.Drawing.Point(40, 90);
            this.btnEntrees.Name = "btnEntrees";
            this.btnEntrees.Size = new System.Drawing.Size(400, 42);
            this.btnEntrees.TabIndex = 1;
            this.btnEntrees.Text = "Entrées de Stock (Fournisseurs)";
            this.btnEntrees.UseVisualStyleBackColor = true;
            this.btnEntrees.Click += new System.EventHandler(this.btnEntrees_Click);
            // 
            // btnSorties
            // 
            this.btnSorties.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSorties.Location = new System.Drawing.Point(40, 145);
            this.btnSorties.Name = "btnSorties";
            this.btnSorties.Size = new System.Drawing.Size(400, 42);
            this.btnSorties.TabIndex = 2;
            this.btnSorties.Text = "Sorties de Stock (Dépôts / Véhicules)";
            this.btnSorties.UseVisualStyleBackColor = true;
            this.btnSorties.Click += new System.EventHandler(this.btnSorties_Click);
            // 
            // btnStock
            // 
            this.btnStock.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnStock.Location = new System.Drawing.Point(40, 200);
            this.btnStock.Name = "btnStock";
            this.btnStock.Size = new System.Drawing.Size(400, 42);
            this.btnStock.TabIndex = 3;
            this.btnStock.Text = "Consultation du Stock && Alertes";
            this.btnStock.UseVisualStyleBackColor = true;
            this.btnStock.Click += new System.EventHandler(this.btnStock_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnOK.Location = new System.Drawing.Point(90, 360);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(110, 36);
            this.btnOK.TabIndex = 2;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnFermer
            // 
            this.btnFermer.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnFermer.Location = new System.Drawing.Point(235, 360);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(110, 36);
            this.btnFermer.TabIndex = 3;
            this.btnFermer.Text = "Fermer";
            this.btnFermer.UseVisualStyleBackColor = true;
            this.btnFermer.Click += new System.EventHandler(this.btnFermer_Click);
            // 
            // btnQuitter
            // 
            this.btnQuitter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuitter.ForeColor = System.Drawing.Color.DarkRed;
            this.btnQuitter.Location = new System.Drawing.Point(380, 360);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(110, 36);
            this.btnQuitter.TabIndex = 4;
            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.UseVisualStyleBackColor = true;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);
            // 
            // frmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(580, 420);
            this.Controls.Add(this.btnQuitter);
            this.Controls.Add(this.btnFermer);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.grpMenu);
            this.Controls.Add(this.lblTitre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestion de Stock - Menu Principal";
            this.grpMenu.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.GroupBox grpMenu;
        private System.Windows.Forms.Button btnArticles;
        private System.Windows.Forms.Button btnEntrees;
        private System.Windows.Forms.Button btnSorties;
        private System.Windows.Forms.Button btnStock;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnFermer;
        private System.Windows.Forms.Button btnQuitter;
    }
}
