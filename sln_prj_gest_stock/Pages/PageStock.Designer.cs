// =====================================================================
//  Fichier : Pages/PageStock.Designer.cs
//  Rôle    : Disposition visuelle de l'état du stock (Concepteur Windows Forms).
//            Contient InitializeComponent() : création et placement des contrôles.
//            Pour modifier l'écran, ouvrir PageStock.cs dans le Concepteur (Maj+F7)
//            plutôt que d'éditer ce fichier à la main. La logique est dans PageStock.cs.
// =====================================================================

namespace GestionStock.Pages
{
    partial class PageStock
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
            this.kpiValeur = new GestionStock.Ui.Controles.CarteKpi();
            this.kpiOk = new GestionStock.Ui.Controles.CarteKpi();
            this.kpiCommander = new GestionStock.Ui.Controles.CarteKpi();
            this.kpiRuptures = new GestionStock.Ui.Controles.CarteKpi();
            this.carte = new GestionStock.Ui.Controles.Carte();
            this.grille = new GestionStock.Ui.Controles.Grille();
            this.panEspace = new System.Windows.Forms.Panel();
            this.panOutils = new System.Windows.Forms.Panel();
            this.btnExporter = new GestionStock.Ui.Controles.BoutonModerne();
            this.onglets = new GestionStock.Ui.Controles.OngletsSegment();
            this.txtRecherche = new GestionStock.Ui.Controles.ChampTexte();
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
            this.tlpKpis.Controls.Add(this.kpiValeur, 0, 0);
            this.tlpKpis.Controls.Add(this.kpiOk, 1, 0);
            this.tlpKpis.Controls.Add(this.kpiCommander, 2, 0);
            this.tlpKpis.Controls.Add(this.kpiRuptures, 3, 0);
            this.tlpKpis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpKpis.Margin = new System.Windows.Forms.Padding(0);
            this.tlpKpis.Name = "tlpKpis";
            this.tlpKpis.RowCount = 1;
            this.tlpKpis.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKpis.Size = new System.Drawing.Size(1136, 134);
            this.tlpKpis.TabIndex = 0;
            //
            // kpiValeur
            //
            this.kpiValeur.Commentaire = "articles en catalogue";
            this.kpiValeur.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiValeur.Libelle = "Valeur totale";
            this.kpiValeur.Margin = new System.Windows.Forms.Padding(0, 0, 8, 16);
            this.kpiValeur.Name = "kpiValeur";
            this.kpiValeur.TabIndex = 0;
            //
            // kpiOk
            //
            this.kpiOk.Commentaire = "au-dessus du stock minimum";
            this.kpiOk.Couleur = System.Drawing.Color.FromArgb(22, 163, 74);
            this.kpiOk.Cursor = System.Windows.Forms.Cursors.Hand;
            this.kpiOk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiOk.Icone = "";
            this.kpiOk.Libelle = "Stock correct";
            this.kpiOk.Margin = new System.Windows.Forms.Padding(8, 0, 8, 16);
            this.kpiOk.Name = "kpiOk";
            this.kpiOk.TabIndex = 1;
            //
            // kpiCommander
            //
            this.kpiCommander.Commentaire = "stock ≤ stock minimum";
            this.kpiCommander.Couleur = System.Drawing.Color.FromArgb(217, 119, 6);
            this.kpiCommander.Cursor = System.Windows.Forms.Cursors.Hand;
            this.kpiCommander.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiCommander.Icone = "";
            this.kpiCommander.Libelle = "À commander";
            this.kpiCommander.Margin = new System.Windows.Forms.Padding(8, 0, 8, 16);
            this.kpiCommander.Name = "kpiCommander";
            this.kpiCommander.TabIndex = 2;
            //
            // kpiRuptures
            //
            this.kpiRuptures.Commentaire = "plus aucune pièce disponible";
            this.kpiRuptures.Couleur = System.Drawing.Color.FromArgb(220, 38, 38);
            this.kpiRuptures.Cursor = System.Windows.Forms.Cursors.Hand;
            this.kpiRuptures.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiRuptures.Icone = "";
            this.kpiRuptures.Libelle = "En rupture";
            this.kpiRuptures.Margin = new System.Windows.Forms.Padding(8, 0, 0, 16);
            this.kpiRuptures.Name = "kpiRuptures";
            this.kpiRuptures.TabIndex = 3;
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
            this.panOutils.Controls.Add(this.txtRecherche);
            this.panOutils.Dock = System.Windows.Forms.DockStyle.Top;
            this.panOutils.Name = "panOutils";
            this.panOutils.Size = new System.Drawing.Size(1104, 52);
            this.panOutils.TabIndex = 0;
            //
            // btnExporter
            //
            this.btnExporter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExporter.Icone = "";
            this.btnExporter.Location = new System.Drawing.Point(934, 0);
            this.btnExporter.Name = "btnExporter";
            this.btnExporter.Size = new System.Drawing.Size(170, 42);
            this.btnExporter.TabIndex = 2;
            this.btnExporter.Text = "Exporter (Excel)";
            this.btnExporter.Variante = GestionStock.Ui.Controles.VarianteBouton.Secondaire;
            //
            // onglets
            //
            this.onglets.Elements = new string[] { "Tous", "À commander", "En rupture", "Stock correct" };
            this.onglets.Location = new System.Drawing.Point(336, 2);
            this.onglets.Name = "onglets";
            this.onglets.Size = new System.Drawing.Size(400, 38);
            this.onglets.TabIndex = 1;
            //
            // txtRecherche
            //
            this.txtRecherche.Icone = "";
            this.txtRecherche.Indication = "Référence, désignation, casier…";
            this.txtRecherche.Location = new System.Drawing.Point(0, 0);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(320, 42);
            this.txtRecherche.TabIndex = 0;
            //
            // lblCompteur
            //
            this.lblCompteur.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblCompteur.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCompteur.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblCompteur.Name = "lblCompteur";
            this.lblCompteur.Size = new System.Drawing.Size(1104, 30);
            this.lblCompteur.TabIndex = 3;
            this.lblCompteur.Text = "0 article";
            this.lblCompteur.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // PageStock
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tlpRacine);
            this.Name = "PageStock";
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
        private GestionStock.Ui.Controles.CarteKpi kpiValeur;
        private GestionStock.Ui.Controles.CarteKpi kpiOk;
        private GestionStock.Ui.Controles.CarteKpi kpiCommander;
        private GestionStock.Ui.Controles.CarteKpi kpiRuptures;
        private GestionStock.Ui.Controles.Carte carte;
        private GestionStock.Ui.Controles.Grille grille;
        private System.Windows.Forms.Panel panEspace;
        private System.Windows.Forms.Panel panOutils;
        private GestionStock.Ui.Controles.BoutonModerne btnExporter;
        private GestionStock.Ui.Controles.OngletsSegment onglets;
        private GestionStock.Ui.Controles.ChampTexte txtRecherche;
        private System.Windows.Forms.Label lblCompteur;
    }
}
