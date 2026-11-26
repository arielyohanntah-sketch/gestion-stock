// =====================================================================
//  Fichier : Pages/PageMouvements.Designer.cs
//  Rôle    : Disposition visuelle de l'historique (Concepteur Windows Forms).
//            Contient InitializeComponent() : création et placement des contrôles.
//            Pour modifier l'écran, ouvrir PageMouvements.cs dans le Concepteur (Maj+F7)
//            plutôt que d'éditer ce fichier à la main. La logique est dans PageMouvements.cs.
// =====================================================================

namespace GestionStock.Pages
{
    partial class PageMouvements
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
            this.carte = new GestionStock.Ui.Controles.Carte();
            this.grille = new GestionStock.Ui.Controles.Grille();
            this.flpFiltres = new System.Windows.Forms.FlowLayoutPanel();
            this.chDebut = new GestionStock.Ui.Controles.ChampFormulaire();
            this.dateDebut = new GestionStock.Ui.Controles.SelecteurDate();
            this.chFin = new GestionStock.Ui.Controles.ChampFormulaire();
            this.dateFin = new GestionStock.Ui.Controles.SelecteurDate();
            this.chType = new GestionStock.Ui.Controles.ChampFormulaire();
            this.ongletsType = new GestionStock.Ui.Controles.OngletsSegment();
            this.chRecherche = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtRecherche = new GestionStock.Ui.Controles.ChampTexte();
            this.btnExporter = new GestionStock.Ui.Controles.BoutonModerne();
            this.lblResume = new System.Windows.Forms.Label();
            this.carte.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grille)).BeginInit();
            this.flpFiltres.SuspendLayout();
            this.chDebut.SuspendLayout();
            this.chFin.SuspendLayout();
            this.chType.SuspendLayout();
            this.chRecherche.SuspendLayout();
            this.SuspendLayout();
            //
            // carte
            //
            this.carte.Controls.Add(this.grille);
            this.carte.Controls.Add(this.flpFiltres);
            this.carte.Controls.Add(this.lblResume);
            this.carte.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carte.Location = new System.Drawing.Point(24, 20);
            this.carte.Name = "carte";
            this.carte.Padding = new System.Windows.Forms.Padding(16, 14, 16, 8);
            this.carte.Size = new System.Drawing.Size(1136, 721);
            this.carte.TabIndex = 0;
            //
            // grille
            //
            this.grille.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grille.Name = "grille";
            this.grille.TabIndex = 1;
            //
            // flpFiltres
            //
            this.flpFiltres.Controls.Add(this.chDebut);
            this.flpFiltres.Controls.Add(this.chFin);
            this.flpFiltres.Controls.Add(this.chType);
            this.flpFiltres.Controls.Add(this.chRecherche);
            this.flpFiltres.Controls.Add(this.btnExporter);
            this.flpFiltres.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpFiltres.Name = "flpFiltres";
            this.flpFiltres.Size = new System.Drawing.Size(1104, 82);
            this.flpFiltres.TabIndex = 0;
            this.flpFiltres.WrapContents = false;
            //
            // chDebut
            //
            this.chDebut.Controls.Add(this.dateDebut);
            this.chDebut.Libelle = "Du";
            this.chDebut.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.chDebut.Name = "chDebut";
            this.chDebut.Size = new System.Drawing.Size(150, 74);
            this.chDebut.TabIndex = 0;
            //
            // dateDebut
            //
            this.dateDebut.Dock = System.Windows.Forms.DockStyle.Top;
            this.dateDebut.Name = "dateDebut";
            this.dateDebut.Size = new System.Drawing.Size(150, 42);
            this.dateDebut.TabIndex = 0;
            //
            // chFin
            //
            this.chFin.Controls.Add(this.dateFin);
            this.chFin.Libelle = "Au";
            this.chFin.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.chFin.Name = "chFin";
            this.chFin.Size = new System.Drawing.Size(150, 74);
            this.chFin.TabIndex = 1;
            //
            // dateFin
            //
            this.dateFin.Dock = System.Windows.Forms.DockStyle.Top;
            this.dateFin.Name = "dateFin";
            this.dateFin.Size = new System.Drawing.Size(150, 42);
            this.dateFin.TabIndex = 0;
            //
            // chType
            //
            this.chType.Controls.Add(this.ongletsType);
            this.chType.Libelle = "Type";
            this.chType.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.chType.Name = "chType";
            this.chType.Size = new System.Drawing.Size(250, 74);
            this.chType.TabIndex = 2;
            //
            // ongletsType
            //
            this.ongletsType.Elements = new string[] { "Tous", "Entrées", "Sorties" };
            this.ongletsType.Location = new System.Drawing.Point(0, 26);
            this.ongletsType.Name = "ongletsType";
            this.ongletsType.Size = new System.Drawing.Size(240, 38);
            this.ongletsType.TabIndex = 0;
            //
            // chRecherche
            //
            this.chRecherche.Controls.Add(this.txtRecherche);
            this.chRecherche.Libelle = "Recherche";
            this.chRecherche.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.chRecherche.Name = "chRecherche";
            this.chRecherche.Size = new System.Drawing.Size(280, 74);
            this.chRecherche.TabIndex = 3;
            //
            // txtRecherche
            //
            this.txtRecherche.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtRecherche.Icone = "";
            this.txtRecherche.Indication = "Référence, tiers, document…";
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(280, 42);
            this.txtRecherche.TabIndex = 0;
            //
            // btnExporter
            //
            this.btnExporter.Icone = "";
            this.btnExporter.Margin = new System.Windows.Forms.Padding(0, 24, 0, 0);
            this.btnExporter.Name = "btnExporter";
            this.btnExporter.Size = new System.Drawing.Size(130, 42);
            this.btnExporter.TabIndex = 4;
            this.btnExporter.Text = "Exporter";
            this.btnExporter.Variante = GestionStock.Ui.Controles.VarianteBouton.Secondaire;
            //
            // lblResume
            //
            this.lblResume.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblResume.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblResume.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblResume.Name = "lblResume";
            this.lblResume.Size = new System.Drawing.Size(1104, 30);
            this.lblResume.TabIndex = 2;
            this.lblResume.Text = "0 mouvement";
            this.lblResume.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // PageMouvements
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.carte);
            this.Name = "PageMouvements";
            this.Padding = new System.Windows.Forms.Padding(24, 20, 24, 24);
            this.Size = new System.Drawing.Size(1184, 765);
            this.carte.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grille)).EndInit();
            this.flpFiltres.ResumeLayout(false);
            this.chDebut.ResumeLayout(false);
            this.chFin.ResumeLayout(false);
            this.chType.ResumeLayout(false);
            this.chRecherche.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private GestionStock.Ui.Controles.Carte carte;
        private GestionStock.Ui.Controles.Grille grille;
        private System.Windows.Forms.FlowLayoutPanel flpFiltres;
        private GestionStock.Ui.Controles.ChampFormulaire chDebut;
        private GestionStock.Ui.Controles.SelecteurDate dateDebut;
        private GestionStock.Ui.Controles.ChampFormulaire chFin;
        private GestionStock.Ui.Controles.SelecteurDate dateFin;
        private GestionStock.Ui.Controles.ChampFormulaire chType;
        private GestionStock.Ui.Controles.OngletsSegment ongletsType;
        private GestionStock.Ui.Controles.ChampFormulaire chRecherche;
        private GestionStock.Ui.Controles.ChampTexte txtRecherche;
        private GestionStock.Ui.Controles.BoutonModerne btnExporter;
        private System.Windows.Forms.Label lblResume;
    }
}
