// =====================================================================
//  Fichier : Pages/PageReferentiels.Designer.cs
//  Rôle    : Disposition visuelle de la page Référentiels (Concepteur Windows Forms).
//            Contient InitializeComponent() : création et placement des contrôles.
//            Pour modifier l'écran, ouvrir PageReferentiels.cs dans le Concepteur (Maj+F7)
//            plutôt que d'éditer ce fichier à la main. La logique est dans PageReferentiels.cs.
// =====================================================================

namespace GestionStock.Pages
{
    partial class PageReferentiels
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

        #region Code généré par le Concepteur de composants

        private void InitializeComponent()
        {
            this.panHaut = new System.Windows.Forms.Panel();
            this.onglets = new GestionStock.Ui.Controles.OngletsSegment();
            this.panZone = new System.Windows.Forms.Panel();
            this.vueCasiers = new GestionStock.Pages.VueCasiers();
            this.vueFournisseurs = new GestionStock.Pages.VueFournisseurs();
            this.vueDepots = new GestionStock.Pages.VueDepots();
            this.vueVehicules = new GestionStock.Pages.VueVehicules();
            this.panHaut.SuspendLayout();
            this.panZone.SuspendLayout();
            this.SuspendLayout();
            //
            // panHaut
            //
            this.panHaut.Controls.Add(this.onglets);
            this.panHaut.Dock = System.Windows.Forms.DockStyle.Top;
            this.panHaut.Location = new System.Drawing.Point(24, 20);
            this.panHaut.Name = "panHaut";
            this.panHaut.Size = new System.Drawing.Size(1136, 56);
            this.panHaut.TabIndex = 0;
            //
            // onglets
            //
            this.onglets.Elements = new string[] { "Casiers", "Fournisseurs", "Dépôts", "Véhicules" };
            this.onglets.Location = new System.Drawing.Point(0, 0);
            this.onglets.Name = "onglets";
            this.onglets.Size = new System.Drawing.Size(420, 38);
            this.onglets.TabIndex = 0;
            //
            // panZone
            //
            this.panZone.Controls.Add(this.vueCasiers);
            this.panZone.Controls.Add(this.vueFournisseurs);
            this.panZone.Controls.Add(this.vueDepots);
            this.panZone.Controls.Add(this.vueVehicules);
            this.panZone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panZone.Location = new System.Drawing.Point(24, 76);
            this.panZone.Name = "panZone";
            this.panZone.Size = new System.Drawing.Size(1136, 665);
            this.panZone.TabIndex = 1;
            //
            // vueCasiers
            //
            this.vueCasiers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.vueCasiers.Name = "vueCasiers";
            this.vueCasiers.TabIndex = 0;
            //
            // vueFournisseurs
            //
            this.vueFournisseurs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.vueFournisseurs.Name = "vueFournisseurs";
            this.vueFournisseurs.TabIndex = 1;
            this.vueFournisseurs.Visible = false;
            //
            // vueDepots
            //
            this.vueDepots.Dock = System.Windows.Forms.DockStyle.Fill;
            this.vueDepots.Name = "vueDepots";
            this.vueDepots.TabIndex = 2;
            this.vueDepots.Visible = false;
            //
            // vueVehicules
            //
            this.vueVehicules.Dock = System.Windows.Forms.DockStyle.Fill;
            this.vueVehicules.Name = "vueVehicules";
            this.vueVehicules.TabIndex = 3;
            this.vueVehicules.Visible = false;
            //
            // PageReferentiels
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.panZone);
            this.Controls.Add(this.panHaut);
            this.Name = "PageReferentiels";
            this.Padding = new System.Windows.Forms.Padding(24, 20, 24, 24);
            this.Size = new System.Drawing.Size(1184, 765);
            this.panHaut.ResumeLayout(false);
            this.panZone.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panHaut;
        private GestionStock.Ui.Controles.OngletsSegment onglets;
        private System.Windows.Forms.Panel panZone;
        private GestionStock.Pages.VueCasiers vueCasiers;
        private GestionStock.Pages.VueFournisseurs vueFournisseurs;
        private GestionStock.Pages.VueDepots vueDepots;
        private GestionStock.Pages.VueVehicules vueVehicules;
    }
}
