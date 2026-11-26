// =====================================================================
//  Fichier : Pages/PageArticles.Designer.cs
//  Rôle    : Disposition visuelle de la gestion des articles (Concepteur Windows Forms).
//            Contient InitializeComponent() : création et placement des contrôles.
//            Pour modifier l'écran, ouvrir PageArticles.cs dans le Concepteur (Maj+F7)
//            plutôt que d'éditer ce fichier à la main. La logique est dans PageArticles.cs.
// =====================================================================

namespace GestionStock.Pages
{
    partial class PageArticles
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
            this.tlpPrincipal = new System.Windows.Forms.TableLayoutPanel();
            this.carteListe = new GestionStock.Ui.Controles.Carte();
            this.grille = new GestionStock.Ui.Controles.Grille();
            this.panEspace = new System.Windows.Forms.Panel();
            this.panOutils = new System.Windows.Forms.Panel();
            this.btnNouveau = new GestionStock.Ui.Controles.BoutonModerne();
            this.txtRecherche = new GestionStock.Ui.Controles.ChampTexte();
            this.lblCompteur = new System.Windows.Forms.Label();
            this.carteFiche = new GestionStock.Ui.Controles.Carte();
            this.panChamps = new System.Windows.Forms.Panel();
            this.bandeau = new GestionStock.Ui.Controles.Bandeau();
            this.chStockInitial = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtStockInitial = new GestionStock.Ui.Controles.ChampTexte();
            this.tlpPrix = new System.Windows.Forms.TableLayoutPanel();
            this.chPrix = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtPrix = new GestionStock.Ui.Controles.ChampTexte();
            this.chStockMini = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtStockMini = new GestionStock.Ui.Controles.ChampTexte();
            this.chCasier = new GestionStock.Ui.Controles.ChampFormulaire();
            this.lstCasier = new GestionStock.Ui.Controles.ListeDeroulante();
            this.chDesignation = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtDesignation = new GestionStock.Ui.Controles.ChampTexte();
            this.chRefSf = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtRefSf = new GestionStock.Ui.Controles.ChampTexte();
            this.chRefC = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtRefC = new GestionStock.Ui.Controles.ChampTexte();
            this.flpBoutons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnEnregistrer = new GestionStock.Ui.Controles.BoutonModerne();
            this.btnSupprimer = new GestionStock.Ui.Controles.BoutonModerne();
            this.btnAnnuler = new GestionStock.Ui.Controles.BoutonModerne();
            this.lblSousTitreFiche = new System.Windows.Forms.Label();
            this.lblTitreFiche = new System.Windows.Forms.Label();
            this.tlpPrincipal.SuspendLayout();
            this.carteListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grille)).BeginInit();
            this.panOutils.SuspendLayout();
            this.carteFiche.SuspendLayout();
            this.panChamps.SuspendLayout();
            this.chStockInitial.SuspendLayout();
            this.tlpPrix.SuspendLayout();
            this.chPrix.SuspendLayout();
            this.chStockMini.SuspendLayout();
            this.chCasier.SuspendLayout();
            this.chDesignation.SuspendLayout();
            this.chRefSf.SuspendLayout();
            this.chRefC.SuspendLayout();
            this.flpBoutons.SuspendLayout();
            this.SuspendLayout();
            //
            // tlpPrincipal
            //
            this.tlpPrincipal.ColumnCount = 2;
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 62F));
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38F));
            this.tlpPrincipal.Controls.Add(this.carteListe, 0, 0);
            this.tlpPrincipal.Controls.Add(this.carteFiche, 1, 0);
            this.tlpPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPrincipal.Location = new System.Drawing.Point(24, 20);
            this.tlpPrincipal.Name = "tlpPrincipal";
            this.tlpPrincipal.RowCount = 1;
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.Size = new System.Drawing.Size(1136, 721);
            this.tlpPrincipal.TabIndex = 0;
            //
            // carteListe
            //
            this.carteListe.Controls.Add(this.grille);
            this.carteListe.Controls.Add(this.panEspace);
            this.carteListe.Controls.Add(this.panOutils);
            this.carteListe.Controls.Add(this.lblCompteur);
            this.carteListe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteListe.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.carteListe.Name = "carteListe";
            this.carteListe.Padding = new System.Windows.Forms.Padding(16, 16, 16, 8);
            this.carteListe.Size = new System.Drawing.Size(694, 721);
            this.carteListe.TabIndex = 0;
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
            this.panEspace.Size = new System.Drawing.Size(662, 6);
            this.panEspace.TabIndex = 1;
            //
            // panOutils
            //
            this.panOutils.Controls.Add(this.btnNouveau);
            this.panOutils.Controls.Add(this.txtRecherche);
            this.panOutils.Dock = System.Windows.Forms.DockStyle.Top;
            this.panOutils.Name = "panOutils";
            this.panOutils.Size = new System.Drawing.Size(662, 50);
            this.panOutils.TabIndex = 0;
            //
            // btnNouveau
            //
            this.btnNouveau.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNouveau.Icone = "";
            this.btnNouveau.Location = new System.Drawing.Point(492, 0);
            this.btnNouveau.Name = "btnNouveau";
            this.btnNouveau.Size = new System.Drawing.Size(170, 42);
            this.btnNouveau.TabIndex = 1;
            this.btnNouveau.Text = "Nouvel article";
            //
            // txtRecherche
            //
            this.txtRecherche.Icone = "";
            this.txtRecherche.Indication = "Référence, désignation, casier…";
            this.txtRecherche.Location = new System.Drawing.Point(0, 0);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(300, 42);
            this.txtRecherche.TabIndex = 0;
            //
            // lblCompteur
            //
            this.lblCompteur.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblCompteur.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblCompteur.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblCompteur.Name = "lblCompteur";
            this.lblCompteur.Size = new System.Drawing.Size(662, 30);
            this.lblCompteur.TabIndex = 3;
            this.lblCompteur.Text = "0 article";
            this.lblCompteur.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // carteFiche
            //
            this.carteFiche.Controls.Add(this.panChamps);
            this.carteFiche.Controls.Add(this.flpBoutons);
            this.carteFiche.Controls.Add(this.lblSousTitreFiche);
            this.carteFiche.Controls.Add(this.lblTitreFiche);
            this.carteFiche.Dock = System.Windows.Forms.DockStyle.Fill;
            this.carteFiche.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.carteFiche.Name = "carteFiche";
            this.carteFiche.Padding = new System.Windows.Forms.Padding(22, 18, 22, 18);
            this.carteFiche.Size = new System.Drawing.Size(432, 721);
            this.carteFiche.TabIndex = 1;
            //
            // panChamps
            //
            this.panChamps.AutoScroll = true;
            this.panChamps.Controls.Add(this.bandeau);
            this.panChamps.Controls.Add(this.chStockInitial);
            this.panChamps.Controls.Add(this.tlpPrix);
            this.panChamps.Controls.Add(this.chCasier);
            this.panChamps.Controls.Add(this.chDesignation);
            this.panChamps.Controls.Add(this.chRefSf);
            this.panChamps.Controls.Add(this.chRefC);
            this.panChamps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panChamps.Name = "panChamps";
            this.panChamps.Padding = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this.panChamps.TabIndex = 0;
            //
            // chRefC
            //
            this.chRefC.Aide = "Identifiant de l\'article (non modifiable ensuite)";
            this.chRefC.Controls.Add(this.txtRefC);
            this.chRefC.Dock = System.Windows.Forms.DockStyle.Top;
            this.chRefC.Libelle = "Référence constructeur *";
            this.chRefC.Name = "chRefC";
            this.chRefC.Size = new System.Drawing.Size(384, 96);
            this.chRefC.TabIndex = 0;
            //
            // txtRefC
            //
            this.txtRefC.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtRefC.Indication = "ex : REF-1011";
            this.txtRefC.LongueurMax = 50;
            this.txtRefC.Name = "txtRefC";
            this.txtRefC.Size = new System.Drawing.Size(384, 42);
            this.txtRefC.TabIndex = 0;
            //
            // chRefSf
            //
            this.chRefSf.Controls.Add(this.txtRefSf);
            this.chRefSf.Dock = System.Windows.Forms.DockStyle.Top;
            this.chRefSf.Libelle = "Référence suite financière *";
            this.chRefSf.Name = "chRefSf";
            this.chRefSf.Size = new System.Drawing.Size(384, 78);
            this.chRefSf.TabIndex = 1;
            //
            // txtRefSf
            //
            this.txtRefSf.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtRefSf.Indication = "Référence Sage";
            this.txtRefSf.LongueurMax = 50;
            this.txtRefSf.Name = "txtRefSf";
            this.txtRefSf.Size = new System.Drawing.Size(384, 42);
            this.txtRefSf.TabIndex = 0;
            //
            // chDesignation
            //
            this.chDesignation.Controls.Add(this.txtDesignation);
            this.chDesignation.Dock = System.Windows.Forms.DockStyle.Top;
            this.chDesignation.Libelle = "Désignation *";
            this.chDesignation.Name = "chDesignation";
            this.chDesignation.Size = new System.Drawing.Size(384, 78);
            this.chDesignation.TabIndex = 2;
            //
            // txtDesignation
            //
            this.txtDesignation.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtDesignation.LongueurMax = 200;
            this.txtDesignation.Name = "txtDesignation";
            this.txtDesignation.Size = new System.Drawing.Size(384, 42);
            this.txtDesignation.TabIndex = 0;
            //
            // chCasier
            //
            this.chCasier.Controls.Add(this.lstCasier);
            this.chCasier.Dock = System.Windows.Forms.DockStyle.Top;
            this.chCasier.Libelle = "Casier *";
            this.chCasier.Name = "chCasier";
            this.chCasier.Size = new System.Drawing.Size(384, 78);
            this.chCasier.TabIndex = 3;
            //
            // lstCasier
            //
            this.lstCasier.Dock = System.Windows.Forms.DockStyle.Top;
            this.lstCasier.Name = "lstCasier";
            this.lstCasier.Size = new System.Drawing.Size(384, 42);
            this.lstCasier.TabIndex = 0;
            //
            // tlpPrix
            //
            this.tlpPrix.ColumnCount = 2;
            this.tlpPrix.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPrix.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpPrix.Controls.Add(this.chPrix, 0, 0);
            this.tlpPrix.Controls.Add(this.chStockMini, 1, 0);
            this.tlpPrix.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpPrix.Name = "tlpPrix";
            this.tlpPrix.RowCount = 1;
            this.tlpPrix.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrix.Size = new System.Drawing.Size(384, 78);
            this.tlpPrix.TabIndex = 4;
            //
            // chPrix
            //
            this.chPrix.Controls.Add(this.txtPrix);
            this.chPrix.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chPrix.Libelle = "Prix unitaire (€)";
            this.chPrix.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.chPrix.Name = "chPrix";
            this.chPrix.TabIndex = 0;
            //
            // txtPrix
            //
            this.txtPrix.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtPrix.Indication = "0,00";
            this.txtPrix.Name = "txtPrix";
            this.txtPrix.Size = new System.Drawing.Size(186, 42);
            this.txtPrix.TabIndex = 0;
            this.txtPrix.Type = GestionStock.Ui.Controles.TypeSaisie.Decimal;
            //
            // chStockMini
            //
            this.chStockMini.Controls.Add(this.txtStockMini);
            this.chStockMini.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chStockMini.Libelle = "Stock minimum";
            this.chStockMini.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.chStockMini.Name = "chStockMini";
            this.chStockMini.TabIndex = 1;
            //
            // txtStockMini
            //
            this.txtStockMini.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtStockMini.Indication = "0";
            this.txtStockMini.Name = "txtStockMini";
            this.txtStockMini.Size = new System.Drawing.Size(186, 42);
            this.txtStockMini.TabIndex = 0;
            this.txtStockMini.Type = GestionStock.Ui.Controles.TypeSaisie.Entier;
            //
            // chStockInitial
            //
            this.chStockInitial.Aide = "Quantité présente avant la première entrée enregistrée";
            this.chStockInitial.Controls.Add(this.txtStockInitial);
            this.chStockInitial.Dock = System.Windows.Forms.DockStyle.Top;
            this.chStockInitial.Libelle = "Stock initial";
            this.chStockInitial.Name = "chStockInitial";
            this.chStockInitial.Size = new System.Drawing.Size(384, 96);
            this.chStockInitial.TabIndex = 5;
            //
            // txtStockInitial
            //
            this.txtStockInitial.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtStockInitial.Indication = "0";
            this.txtStockInitial.Name = "txtStockInitial";
            this.txtStockInitial.Size = new System.Drawing.Size(384, 42);
            this.txtStockInitial.TabIndex = 0;
            this.txtStockInitial.Type = GestionStock.Ui.Controles.TypeSaisie.Entier;
            //
            // bandeau
            //
            this.bandeau.Dock = System.Windows.Forms.DockStyle.Top;
            this.bandeau.Message = "Message de validation";
            this.bandeau.Name = "bandeau";
            this.bandeau.Size = new System.Drawing.Size(384, 56);
            this.bandeau.TabIndex = 6;
            this.bandeau.Visible = false;
            //
            // flpBoutons
            //
            this.flpBoutons.Controls.Add(this.btnEnregistrer);
            this.flpBoutons.Controls.Add(this.btnSupprimer);
            this.flpBoutons.Controls.Add(this.btnAnnuler);
            this.flpBoutons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flpBoutons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpBoutons.Name = "flpBoutons";
            this.flpBoutons.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.flpBoutons.Size = new System.Drawing.Size(388, 58);
            this.flpBoutons.TabIndex = 1;
            //
            // btnEnregistrer
            //
            this.btnEnregistrer.Icone = "";
            this.btnEnregistrer.Margin = new System.Windows.Forms.Padding(8, 0, 0, 6);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(140, 40);
            this.btnEnregistrer.TabIndex = 0;
            this.btnEnregistrer.Text = "Enregistrer";
            //
            // btnSupprimer
            //
            this.btnSupprimer.Icone = "";
            this.btnSupprimer.Margin = new System.Windows.Forms.Padding(8, 0, 0, 6);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(130, 40);
            this.btnSupprimer.TabIndex = 1;
            this.btnSupprimer.Text = "Supprimer";
            this.btnSupprimer.Variante = GestionStock.Ui.Controles.VarianteBouton.Danger;
            //
            // btnAnnuler
            //
            this.btnAnnuler.Margin = new System.Windows.Forms.Padding(8, 0, 0, 6);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(100, 40);
            this.btnAnnuler.TabIndex = 2;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.Variante = GestionStock.Ui.Controles.VarianteBouton.Fantome;
            //
            // lblSousTitreFiche
            //
            this.lblSousTitreFiche.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSousTitreFiche.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSousTitreFiche.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblSousTitreFiche.Name = "lblSousTitreFiche";
            this.lblSousTitreFiche.Size = new System.Drawing.Size(388, 30);
            this.lblSousTitreFiche.TabIndex = 2;
            this.lblSousTitreFiche.Text = "Les champs marqués * sont obligatoires";
            //
            // lblTitreFiche
            //
            this.lblTitreFiche.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitreFiche.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblTitreFiche.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTitreFiche.Name = "lblTitreFiche";
            this.lblTitreFiche.Size = new System.Drawing.Size(388, 30);
            this.lblTitreFiche.TabIndex = 3;
            this.lblTitreFiche.Text = "Nouvel article";
            //
            // PageArticles
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tlpPrincipal);
            this.Name = "PageArticles";
            this.Padding = new System.Windows.Forms.Padding(24, 20, 24, 24);
            this.Size = new System.Drawing.Size(1184, 765);
            this.tlpPrincipal.ResumeLayout(false);
            this.carteListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grille)).EndInit();
            this.panOutils.ResumeLayout(false);
            this.carteFiche.ResumeLayout(false);
            this.panChamps.ResumeLayout(false);
            this.chStockInitial.ResumeLayout(false);
            this.tlpPrix.ResumeLayout(false);
            this.chPrix.ResumeLayout(false);
            this.chStockMini.ResumeLayout(false);
            this.chCasier.ResumeLayout(false);
            this.chDesignation.ResumeLayout(false);
            this.chRefSf.ResumeLayout(false);
            this.chRefC.ResumeLayout(false);
            this.flpBoutons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpPrincipal;
        private GestionStock.Ui.Controles.Carte carteListe;
        private GestionStock.Ui.Controles.Grille grille;
        private System.Windows.Forms.Panel panEspace;
        private System.Windows.Forms.Panel panOutils;
        private GestionStock.Ui.Controles.BoutonModerne btnNouveau;
        private GestionStock.Ui.Controles.ChampTexte txtRecherche;
        private System.Windows.Forms.Label lblCompteur;
        private GestionStock.Ui.Controles.Carte carteFiche;
        private System.Windows.Forms.Panel panChamps;
        private GestionStock.Ui.Controles.Bandeau bandeau;
        private GestionStock.Ui.Controles.ChampFormulaire chStockInitial;
        private GestionStock.Ui.Controles.ChampTexte txtStockInitial;
        private System.Windows.Forms.TableLayoutPanel tlpPrix;
        private GestionStock.Ui.Controles.ChampFormulaire chPrix;
        private GestionStock.Ui.Controles.ChampTexte txtPrix;
        private GestionStock.Ui.Controles.ChampFormulaire chStockMini;
        private GestionStock.Ui.Controles.ChampTexte txtStockMini;
        private GestionStock.Ui.Controles.ChampFormulaire chCasier;
        private GestionStock.Ui.Controles.ListeDeroulante lstCasier;
        private GestionStock.Ui.Controles.ChampFormulaire chDesignation;
        private GestionStock.Ui.Controles.ChampTexte txtDesignation;
        private GestionStock.Ui.Controles.ChampFormulaire chRefSf;
        private GestionStock.Ui.Controles.ChampTexte txtRefSf;
        private GestionStock.Ui.Controles.ChampFormulaire chRefC;
        private GestionStock.Ui.Controles.ChampTexte txtRefC;
        private System.Windows.Forms.FlowLayoutPanel flpBoutons;
        private GestionStock.Ui.Controles.BoutonModerne btnEnregistrer;
        private GestionStock.Ui.Controles.BoutonModerne btnSupprimer;
        private GestionStock.Ui.Controles.BoutonModerne btnAnnuler;
        private System.Windows.Forms.Label lblSousTitreFiche;
        private System.Windows.Forms.Label lblTitreFiche;
    }
}
