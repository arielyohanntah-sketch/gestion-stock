// =====================================================================
//  Fichier : Pages/PageJournal.Designer.cs
//  Rôle    : Disposition visuelle du journal des connexions (Concepteur Windows Forms).
//            Contient InitializeComponent() : création et placement des contrôles.
//            Pour modifier l'écran, ouvrir PageJournal.cs dans le Concepteur (Maj+F7)
//            plutôt que d'éditer ce fichier à la main. La logique est dans PageJournal.cs.
// =====================================================================

namespace GestionStock.Pages
{
    partial class PageJournal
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
            this.tlpRacine = new System.Windows.Forms.TableLayoutPanel();
            this.tlpKpis = new System.Windows.Forms.TableLayoutPanel();
            this.kpiReussies = new GestionStock.Ui.Controles.CarteKpi();
            this.kpiEchecs = new GestionStock.Ui.Controles.CarteKpi();
            this.kpiBlocages = new GestionStock.Ui.Controles.CarteKpi();
            this.kpiPostes = new GestionStock.Ui.Controles.CarteKpi();
            this.carte = new GestionStock.Ui.Controles.Carte();
            this.grille = new GestionStock.Ui.Controles.Grille();
            this.panEspace = new System.Windows.Forms.Panel();
            this.panOutils = new System.Windows.Forms.Panel();
            this.btnExporter = new GestionStock.Ui.Controles.BoutonModerne();
            this.onglets = new GestionStock.Ui.Controles.OngletsSegment();
            this.lblCompteur = new System.Windows.Forms.Label();
            this.tlpRacine.SuspendLayout();
            this.tlpKpis.SuspendLayout();
            this.carte.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grille)).BeginInit();
            this.panOutils.SuspendLayout();
            this.SuspendLayout();
            //
            // tlpRacine
            //
            this.tlpRacine.ColumnCount = 1;
            this.tlpRacine.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRacine.Controls.Add(this.tlpKpis, 0, 0);
            this.tlpRacine.Controls.Add(this.carte, 0, 1);
            this.tlpRacine.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRacine.Location = new System.Drawing.Point(24, 20);
            this.tlpRacine.Name = "tlpRacine";
            this.tlpRacine.RowCount = 2;
            this.tlpRacine.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 134F));
            this.tlpRacine.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRacine.Size = new System.Drawing.Size(1136, 721);
            this.tlpRacine.TabIndex = 0;
            //
            // tlpKpis
            //
            this.tlpKpis.ColumnCount = 4;
            this.tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpis.Controls.Add(this.kpiReussies, 0, 0);
            this.tlpKpis.Controls.Add(this.kpiEchecs, 1, 0);
            this.tlpKpis.Controls.Add(this.kpiBlocages, 2, 0);
            this.tlpKpis.Controls.Add(this.kpiPostes, 3, 0);
            this.tlpKpis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpKpis.Margin = new System.Windows.Forms.Padding(0);
            this.tlpKpis.Name = "tlpKpis";
            this.tlpKpis.RowCount = 1;
            this.tlpKpis.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKpis.Size = new System.Drawing.Size(1136, 134);
            this.tlpKpis.TabIndex = 0;
            //
            // kpiReussies
            //
            this.kpiReussies.Commentaire = "sessions ouvertes";
            this.kpiReussies.Couleur = System.Drawing.Color.FromArgb(22, 163, 74);
            this.kpiReussies.Icone = "E930";
            this.kpiReussies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiReussies.Libelle = "Connexions réussies (24 h)";
            this.kpiReussies.Margin = new System.Windows.Forms.Padding(0, 0, 8, 16);
            this.kpiReussies.Name = "kpiReussies";
            this.kpiReussies.TabIndex = 0;
            //
            // kpiEchecs
            //
            this.kpiEchecs.Commentaire = "mots de passe ou identifiants erronés";
            this.kpiEchecs.Couleur = System.Drawing.Color.FromArgb(220, 38, 38);
            this.kpiEchecs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiEchecs.Icone = "";
            this.kpiEchecs.Libelle = "Échecs (24 h)";
            this.kpiEchecs.Margin = new System.Windows.Forms.Padding(8, 0, 8, 16);
            this.kpiEchecs.Name = "kpiEchecs";
            this.kpiEchecs.TabIndex = 1;
            //
            // kpiBlocages
            //
            this.kpiBlocages.Commentaire = "tentatives sur compte bloqué";
            this.kpiBlocages.Couleur = System.Drawing.Color.FromArgb(217, 119, 6);
            this.kpiBlocages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiBlocages.Icone = "";
            this.kpiBlocages.Libelle = "Blocages (24 h)";
            this.kpiBlocages.Margin = new System.Windows.Forms.Padding(8, 0, 8, 16);
            this.kpiBlocages.Name = "kpiBlocages";
            this.kpiBlocages.TabIndex = 2;
            //
            // kpiPostes
            //
            this.kpiPostes.Commentaire = "ordinateurs utilisés";
            this.kpiPostes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiPostes.Icone = "";
            this.kpiPostes.Libelle = "Postes différents (24 h)";
            this.kpiPostes.Margin = new System.Windows.Forms.Padding(8, 0, 0, 16);
            this.kpiPostes.Name = "kpiPostes";
            this.kpiPostes.TabIndex = 3;
            //
            // carte
            //
            this.carte.Controls.Add(this.grille);
            this.carte.Controls.Add(this.panEspace);
            this.carte.Controls.Add(this.panOutils);
            this.carte.Controls.Add(this.lblCompteur);
            this.carte.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carte.Margin = new System.Windows.Forms.Padding(0);
            this.carte.Name = "carte";
            this.carte.Padding = new System.Windows.Forms.Padding(16, 16, 16, 8);
            this.carte.Size = new System.Drawing.Size(1136, 587);
            this.carte.TabIndex = 1;
            //
            // grille
            //
            this.grille.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grille.Name = "grille";
            this.grille.TabIndex = 2;
            //
            // panEspace
            //
            this.panEspace.Dock = System.Windows.Forms.DockStyle.Top;
            this.panEspace.Name = "panEspace";
            this.panEspace.Size = new System.Drawing.Size(1104, 6);
            this.panEspace.TabIndex = 1;
            //
            // panOutils
            //
            this.panOutils.Controls.Add(this.btnExporter);
            this.panOutils.Controls.Add(this.onglets);
            this.panOutils.Dock = System.Windows.Forms.DockStyle.Top;
            this.panOutils.Name = "panOutils";
            this.panOutils.Size = new System.Drawing.Size(1104, 52);
            this.panOutils.TabIndex = 0;
            //
            // btnExporter
            //
            this.btnExporter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExporter.Icone = "";
            this.btnExporter.Location = new System.Drawing.Point(974, 0);
            this.btnExporter.Name = "btnExporter";
            this.btnExporter.Size = new System.Drawing.Size(130, 42);
            this.btnExporter.TabIndex = 2;
            this.btnExporter.Text = "Exporter";
            this.btnExporter.Variante = GestionStock.Ui.Controles.VarianteBouton.Secondaire;
            //
            // onglets
            //
            this.onglets.Elements = new string[] { "Tout", "Réussites", "Échecs", "Blocages", "Déconnexions" };
            this.onglets.Location = new System.Drawing.Point(0, 2);
            this.onglets.Name = "onglets";
            this.onglets.Size = new System.Drawing.Size(460, 38);
            this.onglets.TabIndex = 1;
            //
            // lblCompteur
            //
            this.lblCompteur.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblCompteur.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCompteur.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblCompteur.Name = "lblCompteur";
            this.lblCompteur.Size = new System.Drawing.Size(1104, 30);
            this.lblCompteur.TabIndex = 3;
            this.lblCompteur.Text = "0 événement";
            this.lblCompteur.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // PageJournal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tlpRacine);
            this.Name = "PageJournal";
            this.Padding = new System.Windows.Forms.Padding(24, 20, 24, 24);
            this.Size = new System.Drawing.Size(1184, 765);
            this.tlpRacine.ResumeLayout(false);
            this.tlpKpis.ResumeLayout(false);
            this.carte.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grille)).EndInit();
            this.panOutils.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRacine;
        private System.Windows.Forms.TableLayoutPanel tlpKpis;
        private GestionStock.Ui.Controles.CarteKpi kpiReussies;
        private GestionStock.Ui.Controles.CarteKpi kpiEchecs;
        private GestionStock.Ui.Controles.CarteKpi kpiBlocages;
        private GestionStock.Ui.Controles.CarteKpi kpiPostes;
        private GestionStock.Ui.Controles.Carte carte;
        private GestionStock.Ui.Controles.Grille grille;
        private System.Windows.Forms.Panel panEspace;
        private System.Windows.Forms.Panel panOutils;
        private GestionStock.Ui.Controles.BoutonModerne btnExporter;
        private GestionStock.Ui.Controles.OngletsSegment onglets;
        private System.Windows.Forms.Label lblCompteur;
    }
}
