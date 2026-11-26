// =====================================================================
//  Fichier : Pages/PageTableauBord.Designer.cs
//  Rôle    : Disposition visuelle du tableau de bord (Concepteur Windows Forms).
//            Contient InitializeComponent() : création et placement des contrôles.
//            Pour modifier l'écran, ouvrir PageTableauBord.cs dans le Concepteur (Maj+F7)
//            plutôt que d'éditer ce fichier à la main. La logique est dans PageTableauBord.cs.
// =====================================================================

namespace GestionStock.Pages
{
    partial class PageTableauBord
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
            this.lblSalutation = new System.Windows.Forms.Label();
            this.tlpKpis = new System.Windows.Forms.TableLayoutPanel();
            this.kpiValeur = new GestionStock.Ui.Controles.CarteKpi();
            this.kpiArticles = new GestionStock.Ui.Controles.CarteKpi();
            this.kpiAlertes = new GestionStock.Ui.Controles.CarteKpi();
            this.kpiService = new GestionStock.Ui.Controles.CarteKpi();
            this.tlpMilieu = new System.Windows.Forms.TableLayoutPanel();
            this.carteGraphique = new GestionStock.Ui.Controles.Carte();
            this.graphique = new GestionStock.Ui.Controles.GraphiqueBarres();
            this.enTeteGraphique = new GestionStock.Ui.Controles.EnTeteCarte();
            this.carteAlertes = new GestionStock.Ui.Controles.Carte();
            this.grilleAlertes = new GestionStock.Ui.Controles.Grille();
            this.enTeteAlertes = new GestionStock.Ui.Controles.EnTeteCarte();
            this.carteMouvements = new GestionStock.Ui.Controles.Carte();
            this.grilleMouvements = new GestionStock.Ui.Controles.Grille();
            this.enTeteMouvements = new GestionStock.Ui.Controles.EnTeteCarte();
            this.lnkHistorique = new System.Windows.Forms.LinkLabel();
            this.tlpRacine.SuspendLayout();
            this.tlpKpis.SuspendLayout();
            this.tlpMilieu.SuspendLayout();
            this.carteGraphique.SuspendLayout();
            this.carteAlertes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilleAlertes)).BeginInit();
            this.carteMouvements.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grilleMouvements)).BeginInit();
            this.enTeteMouvements.SuspendLayout();
            this.SuspendLayout();
            //
            // tlpRacine
            //
            this.tlpRacine.ColumnCount = 1;
            this.tlpRacine.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpRacine.Controls.Add(this.lblSalutation, 0, 0);
            this.tlpRacine.Controls.Add(this.tlpKpis, 0, 1);
            this.tlpRacine.Controls.Add(this.tlpMilieu, 0, 2);
            this.tlpRacine.Controls.Add(this.carteMouvements, 0, 3);
            this.tlpRacine.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpRacine.Location = new System.Drawing.Point(24, 20);
            this.tlpRacine.Name = "tlpRacine";
            this.tlpRacine.RowCount = 4;
            this.tlpRacine.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpRacine.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 136F));
            this.tlpRacine.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 56F));
            this.tlpRacine.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.tlpRacine.Size = new System.Drawing.Size(1136, 721);
            this.tlpRacine.TabIndex = 0;
            //
            // lblSalutation
            //
            this.lblSalutation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSalutation.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblSalutation.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblSalutation.Margin = new System.Windows.Forms.Padding(0);
            this.lblSalutation.Name = "lblSalutation";
            this.lblSalutation.TabIndex = 0;
            this.lblSalutation.Text = "Bonjour, voici l\'état du magasin aujourd\'hui.";
            //
            // tlpKpis
            //
            this.tlpKpis.ColumnCount = 4;
            this.tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpis.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpis.Controls.Add(this.kpiValeur, 0, 0);
            this.tlpKpis.Controls.Add(this.kpiArticles, 1, 0);
            this.tlpKpis.Controls.Add(this.kpiAlertes, 2, 0);
            this.tlpKpis.Controls.Add(this.kpiService, 3, 0);
            this.tlpKpis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpKpis.Margin = new System.Windows.Forms.Padding(0);
            this.tlpKpis.Name = "tlpKpis";
            this.tlpKpis.RowCount = 1;
            this.tlpKpis.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKpis.TabIndex = 1;
            //
            // kpiValeur
            //
            this.kpiValeur.Commentaire = "pièces en magasin";
            this.kpiValeur.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiValeur.Libelle = "Valeur du stock";
            this.kpiValeur.Margin = new System.Windows.Forms.Padding(0, 0, 8, 16);
            this.kpiValeur.Name = "kpiValeur";
            this.kpiValeur.TabIndex = 0;
            //
            // kpiArticles
            //
            this.kpiArticles.Commentaire = "fournisseurs · dépôts clients";
            this.kpiArticles.Couleur = System.Drawing.Color.FromArgb(124, 58, 237);
            this.kpiArticles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiArticles.Icone = "";
            this.kpiArticles.Libelle = "Articles référencés";
            this.kpiArticles.Margin = new System.Windows.Forms.Padding(8, 0, 8, 16);
            this.kpiArticles.Name = "kpiArticles";
            this.kpiArticles.TabIndex = 1;
            //
            // kpiAlertes
            //
            this.kpiAlertes.Commentaire = "articles à commander · cliquer pour voir";
            this.kpiAlertes.Couleur = System.Drawing.Color.FromArgb(217, 119, 6);
            this.kpiAlertes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.kpiAlertes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiAlertes.Icone = "";
            this.kpiAlertes.Libelle = "Alertes de stock";
            this.kpiAlertes.Margin = new System.Windows.Forms.Padding(8, 0, 8, 16);
            this.kpiAlertes.Name = "kpiAlertes";
            this.kpiAlertes.TabIndex = 2;
            //
            // kpiService
            //
            this.kpiService.Commentaire = "Livraison fournisseurs : —";
            this.kpiService.Couleur = System.Drawing.Color.FromArgb(22, 163, 74);
            this.kpiService.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kpiService.Icone = "";
            this.kpiService.Libelle = "Taux de service dépôts";
            this.kpiService.Margin = new System.Windows.Forms.Padding(8, 0, 0, 16);
            this.kpiService.Name = "kpiService";
            this.kpiService.TabIndex = 3;
            //
            // tlpMilieu
            //
            this.tlpMilieu.ColumnCount = 2;
            this.tlpMilieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpMilieu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpMilieu.Controls.Add(this.carteGraphique, 0, 0);
            this.tlpMilieu.Controls.Add(this.carteAlertes, 1, 0);
            this.tlpMilieu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpMilieu.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this.tlpMilieu.Name = "tlpMilieu";
            this.tlpMilieu.RowCount = 1;
            this.tlpMilieu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpMilieu.TabIndex = 2;
            //
            // carteGraphique
            //
            this.carteGraphique.Controls.Add(this.graphique);
            this.carteGraphique.Controls.Add(this.enTeteGraphique);
            this.carteGraphique.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteGraphique.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.carteGraphique.Name = "carteGraphique";
            this.carteGraphique.TabIndex = 0;
            //
            // graphique
            //
            this.graphique.Dock = System.Windows.Forms.DockStyle.Fill;
            this.graphique.Name = "graphique";
            this.graphique.TabIndex = 1;
            //
            // enTeteGraphique
            //
            this.enTeteGraphique.Dock = System.Windows.Forms.DockStyle.Top;
            this.enTeteGraphique.Icone = "";
            this.enTeteGraphique.Name = "enTeteGraphique";
            this.enTeteGraphique.Size = new System.Drawing.Size(300, 52);
            this.enTeteGraphique.SousTitre = "Quantités par mois — 6 derniers mois";
            this.enTeteGraphique.TabIndex = 0;
            this.enTeteGraphique.Text = "Entrées et sorties";
            //
            // carteAlertes
            //
            this.carteAlertes.Controls.Add(this.grilleAlertes);
            this.carteAlertes.Controls.Add(this.enTeteAlertes);
            this.carteAlertes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteAlertes.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.carteAlertes.Name = "carteAlertes";
            this.carteAlertes.TabIndex = 1;
            //
            // grilleAlertes
            //
            this.grilleAlertes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilleAlertes.Name = "grilleAlertes";
            this.grilleAlertes.TabIndex = 1;
            this.grilleAlertes.TexteVide = "Aucun article à réapprovisionner";
            //
            // enTeteAlertes
            //
            this.enTeteAlertes.Couleur = System.Drawing.Color.FromArgb(217, 119, 6);
            this.enTeteAlertes.Dock = System.Windows.Forms.DockStyle.Top;
            this.enTeteAlertes.Icone = "";
            this.enTeteAlertes.Name = "enTeteAlertes";
            this.enTeteAlertes.Size = new System.Drawing.Size(300, 52);
            this.enTeteAlertes.SousTitre = "Articles au niveau ou sous le stock minimum";
            this.enTeteAlertes.TabIndex = 0;
            this.enTeteAlertes.Text = "À réapprovisionner";
            //
            // carteMouvements
            //
            this.carteMouvements.Controls.Add(this.grilleMouvements);
            this.carteMouvements.Controls.Add(this.enTeteMouvements);
            this.carteMouvements.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteMouvements.Margin = new System.Windows.Forms.Padding(0);
            this.carteMouvements.Name = "carteMouvements";
            this.carteMouvements.TabIndex = 3;
            //
            // grilleMouvements
            //
            this.grilleMouvements.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grilleMouvements.Name = "grilleMouvements";
            this.grilleMouvements.TabIndex = 1;
            //
            // enTeteMouvements
            //
            this.enTeteMouvements.Controls.Add(this.lnkHistorique);
            this.enTeteMouvements.Couleur = System.Drawing.Color.FromArgb(124, 58, 237);
            this.enTeteMouvements.Dock = System.Windows.Forms.DockStyle.Top;
            this.enTeteMouvements.Icone = "";
            this.enTeteMouvements.Name = "enTeteMouvements";
            this.enTeteMouvements.Size = new System.Drawing.Size(1096, 52);
            this.enTeteMouvements.SousTitre = "Les 8 dernières entrées et sorties";
            this.enTeteMouvements.TabIndex = 0;
            this.enTeteMouvements.Text = "Derniers mouvements";
            //
            // lnkHistorique
            //
            this.lnkHistorique.ActiveLinkColor = System.Drawing.Color.FromArgb(29, 78, 216);
            this.lnkHistorique.Dock = System.Windows.Forms.DockStyle.Right;
            this.lnkHistorique.AutoSize = true;
            this.lnkHistorique.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lnkHistorique.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkHistorique.LinkColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lnkHistorique.Name = "lnkHistorique";
            this.lnkHistorique.Size = new System.Drawing.Size(150, 17);
            this.lnkHistorique.TabIndex = 0;
            this.lnkHistorique.TabStop = true;
            this.lnkHistorique.Text = "Voir tout l\'historique →";
            //
            // PageTableauBord
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoScrollMinSize = new System.Drawing.Size(980, 760);
            this.Controls.Add(this.tlpRacine);
            this.Name = "PageTableauBord";
            this.Padding = new System.Windows.Forms.Padding(24, 20, 24, 24);
            this.Size = new System.Drawing.Size(1184, 765);
            this.tlpRacine.ResumeLayout(false);
            this.tlpKpis.ResumeLayout(false);
            this.tlpMilieu.ResumeLayout(false);
            this.carteGraphique.ResumeLayout(false);
            this.carteAlertes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grilleAlertes)).EndInit();
            this.carteMouvements.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grilleMouvements)).EndInit();
            this.enTeteMouvements.ResumeLayout(false);
            this.enTeteMouvements.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpRacine;
        private System.Windows.Forms.Label lblSalutation;
        private System.Windows.Forms.TableLayoutPanel tlpKpis;
        private GestionStock.Ui.Controles.CarteKpi kpiValeur;
        private GestionStock.Ui.Controles.CarteKpi kpiArticles;
        private GestionStock.Ui.Controles.CarteKpi kpiAlertes;
        private GestionStock.Ui.Controles.CarteKpi kpiService;
        private System.Windows.Forms.TableLayoutPanel tlpMilieu;
        private GestionStock.Ui.Controles.Carte carteGraphique;
        private GestionStock.Ui.Controles.GraphiqueBarres graphique;
        private GestionStock.Ui.Controles.EnTeteCarte enTeteGraphique;
        private GestionStock.Ui.Controles.Carte carteAlertes;
        private GestionStock.Ui.Controles.Grille grilleAlertes;
        private GestionStock.Ui.Controles.EnTeteCarte enTeteAlertes;
        private GestionStock.Ui.Controles.Carte carteMouvements;
        private GestionStock.Ui.Controles.Grille grilleMouvements;
        private GestionStock.Ui.Controles.EnTeteCarte enTeteMouvements;
        private System.Windows.Forms.LinkLabel lnkHistorique;
    }
}
