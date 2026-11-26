// =====================================================================
//  Fichier : Pages/PageEntrees.Designer.cs
//  Rôle    : Disposition visuelle des entrées de stock (Concepteur Windows Forms).
//            Contient InitializeComponent() : création et placement des contrôles.
//            Pour modifier l'écran, ouvrir PageEntrees.cs dans le Concepteur (Maj+F7)
//            plutôt que d'éditer ce fichier à la main. La logique est dans PageEntrees.cs.
// =====================================================================

namespace GestionStock.Pages
{
    partial class PageEntrees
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
            this.tlpSage = new System.Windows.Forms.TableLayoutPanel();
            this.chCfm = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtCfm = new GestionStock.Ui.Controles.ChampTexte();
            this.chBrm = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtBrm = new GestionStock.Ui.Controles.ChampTexte();
            this.lblTaux = new System.Windows.Forms.Label();
            this.tlpQuantites = new System.Windows.Forms.TableLayoutPanel();
            this.chQteCommandee = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtQteCommandee = new GestionStock.Ui.Controles.ChampTexte();
            this.chQteRecue = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtQteRecue = new GestionStock.Ui.Controles.ChampTexte();
            this.tlpDate = new System.Windows.Forms.TableLayoutPanel();
            this.chDate = new GestionStock.Ui.Controles.ChampFormulaire();
            this.dateEntree = new GestionStock.Ui.Controles.SelecteurDate();
            this.chDossier = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtDossier = new GestionStock.Ui.Controles.ChampTexte();
            this.chFournisseur = new GestionStock.Ui.Controles.ChampFormulaire();
            this.lstFournisseur = new GestionStock.Ui.Controles.ListeDeroulante();
            this.lblInfoArticle = new System.Windows.Forms.Label();
            this.chArticle = new GestionStock.Ui.Controles.ChampFormulaire();
            this.lstArticle = new GestionStock.Ui.Controles.ListeDeroulante();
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
            this.tlpSage.SuspendLayout();
            this.chCfm.SuspendLayout();
            this.chBrm.SuspendLayout();
            this.tlpQuantites.SuspendLayout();
            this.chQteCommandee.SuspendLayout();
            this.chQteRecue.SuspendLayout();
            this.tlpDate.SuspendLayout();
            this.chDate.SuspendLayout();
            this.chDossier.SuspendLayout();
            this.chFournisseur.SuspendLayout();
            this.chArticle.SuspendLayout();
            this.flpBoutons.SuspendLayout();
            this.SuspendLayout();
            //
            // tlpPrincipal
            //
            this.tlpPrincipal.ColumnCount = 2;
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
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
            this.carteListe.Size = new System.Drawing.Size(671, 721);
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
            this.panEspace.Size = new System.Drawing.Size(639, 6);
            this.panEspace.TabIndex = 1;
            //
            // panOutils
            //
            this.panOutils.Controls.Add(this.btnNouveau);
            this.panOutils.Controls.Add(this.txtRecherche);
            this.panOutils.Dock = System.Windows.Forms.DockStyle.Top;
            this.panOutils.Name = "panOutils";
            this.panOutils.Size = new System.Drawing.Size(639, 50);
            this.panOutils.TabIndex = 0;
            //
            // btnNouveau
            //
            this.btnNouveau.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNouveau.Icone = "";
            this.btnNouveau.Location = new System.Drawing.Point(469, 0);
            this.btnNouveau.Name = "btnNouveau";
            this.btnNouveau.Size = new System.Drawing.Size(170, 42);
            this.btnNouveau.TabIndex = 1;
            this.btnNouveau.Text = "Nouvelle entrée";
            //
            // txtRecherche
            //
            this.txtRecherche.Icone = "";
            this.txtRecherche.Indication = "Référence, fournisseur, dossier, BRM…";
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
            this.lblCompteur.Size = new System.Drawing.Size(639, 30);
            this.lblCompteur.TabIndex = 3;
            this.lblCompteur.Text = "0 entrée";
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
            this.carteFiche.Size = new System.Drawing.Size(455, 721);
            this.carteFiche.TabIndex = 1;
            //
            // panChamps
            //
            this.panChamps.AutoScroll = true;
            this.panChamps.Controls.Add(this.bandeau);
            this.panChamps.Controls.Add(this.tlpSage);
            this.panChamps.Controls.Add(this.lblTaux);
            this.panChamps.Controls.Add(this.tlpQuantites);
            this.panChamps.Controls.Add(this.tlpDate);
            this.panChamps.Controls.Add(this.chFournisseur);
            this.panChamps.Controls.Add(this.lblInfoArticle);
            this.panChamps.Controls.Add(this.chArticle);
            this.panChamps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panChamps.Name = "panChamps";
            this.panChamps.Padding = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this.panChamps.TabIndex = 0;
            //
            // chArticle
            //
            this.chArticle.Controls.Add(this.lstArticle);
            this.chArticle.Dock = System.Windows.Forms.DockStyle.Top;
            this.chArticle.Libelle = "Article reçu *";
            this.chArticle.Name = "chArticle";
            this.chArticle.Size = new System.Drawing.Size(407, 70);
            this.chArticle.TabIndex = 0;
            //
            // lstArticle
            //
            this.lstArticle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lstArticle.Modifiable = true;
            this.lstArticle.Name = "lstArticle";
            this.lstArticle.Size = new System.Drawing.Size(407, 42);
            this.lstArticle.TabIndex = 0;
            //
            // lblInfoArticle
            //
            this.lblInfoArticle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInfoArticle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInfoArticle.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblInfoArticle.Name = "lblInfoArticle";
            this.lblInfoArticle.Size = new System.Drawing.Size(407, 46);
            this.lblInfoArticle.TabIndex = 1;
            this.lblInfoArticle.Text = "Réf. SF · casier · stock disponible de l\'article choisi";
            //
            // chFournisseur
            //
            this.chFournisseur.Controls.Add(this.lstFournisseur);
            this.chFournisseur.Dock = System.Windows.Forms.DockStyle.Top;
            this.chFournisseur.Libelle = "Fournisseur *";
            this.chFournisseur.Name = "chFournisseur";
            this.chFournisseur.Size = new System.Drawing.Size(407, 78);
            this.chFournisseur.TabIndex = 2;
            //
            // lstFournisseur
            //
            this.lstFournisseur.Dock = System.Windows.Forms.DockStyle.Top;
            this.lstFournisseur.Name = "lstFournisseur";
            this.lstFournisseur.Size = new System.Drawing.Size(407, 42);
            this.lstFournisseur.TabIndex = 0;
            //
            // tlpDate
            //
            this.tlpDate.ColumnCount = 2;
            this.tlpDate.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDate.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpDate.Controls.Add(this.chDate, 0, 0);
            this.tlpDate.Controls.Add(this.chDossier, 1, 0);
            this.tlpDate.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpDate.Name = "tlpDate";
            this.tlpDate.RowCount = 1;
            this.tlpDate.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDate.Size = new System.Drawing.Size(407, 78);
            this.tlpDate.TabIndex = 3;
            //
            // chDate
            //
            this.chDate.Controls.Add(this.dateEntree);
            this.chDate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chDate.Libelle = "Date de réception *";
            this.chDate.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.chDate.Name = "chDate";
            this.chDate.TabIndex = 0;
            //
            // dateEntree
            //
            this.dateEntree.Dock = System.Windows.Forms.DockStyle.Top;
            this.dateEntree.Name = "dateEntree";
            this.dateEntree.Size = new System.Drawing.Size(197, 42);
            this.dateEntree.TabIndex = 0;
            //
            // chDossier
            //
            this.chDossier.Controls.Add(this.txtDossier);
            this.chDossier.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chDossier.Libelle = "N° de dossier";
            this.chDossier.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.chDossier.Name = "chDossier";
            this.chDossier.TabIndex = 1;
            //
            // txtDossier
            //
            this.txtDossier.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtDossier.Indication = "Facultatif";
            this.txtDossier.LongueurMax = 50;
            this.txtDossier.Name = "txtDossier";
            this.txtDossier.Size = new System.Drawing.Size(197, 42);
            this.txtDossier.TabIndex = 0;
            //
            // tlpQuantites
            //
            this.tlpQuantites.ColumnCount = 2;
            this.tlpQuantites.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpQuantites.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpQuantites.Controls.Add(this.chQteCommandee, 0, 0);
            this.tlpQuantites.Controls.Add(this.chQteRecue, 1, 0);
            this.tlpQuantites.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpQuantites.Name = "tlpQuantites";
            this.tlpQuantites.RowCount = 1;
            this.tlpQuantites.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpQuantites.Size = new System.Drawing.Size(407, 78);
            this.tlpQuantites.TabIndex = 4;
            //
            // chQteCommandee
            //
            this.chQteCommandee.Controls.Add(this.txtQteCommandee);
            this.chQteCommandee.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chQteCommandee.Libelle = "Quantité commandée *";
            this.chQteCommandee.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.chQteCommandee.Name = "chQteCommandee";
            this.chQteCommandee.TabIndex = 0;
            //
            // txtQteCommandee
            //
            this.txtQteCommandee.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtQteCommandee.Indication = "0";
            this.txtQteCommandee.Name = "txtQteCommandee";
            this.txtQteCommandee.Size = new System.Drawing.Size(197, 42);
            this.txtQteCommandee.TabIndex = 0;
            this.txtQteCommandee.Type = GestionStock.Ui.Controles.TypeSaisie.Entier;
            //
            // chQteRecue
            //
            this.chQteRecue.Controls.Add(this.txtQteRecue);
            this.chQteRecue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chQteRecue.Libelle = "Quantité reçue *";
            this.chQteRecue.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.chQteRecue.Name = "chQteRecue";
            this.chQteRecue.TabIndex = 1;
            //
            // txtQteRecue
            //
            this.txtQteRecue.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtQteRecue.Indication = "0";
            this.txtQteRecue.Name = "txtQteRecue";
            this.txtQteRecue.Size = new System.Drawing.Size(197, 42);
            this.txtQteRecue.TabIndex = 0;
            this.txtQteRecue.Type = GestionStock.Ui.Controles.TypeSaisie.Entier;
            //
            // lblTaux
            //
            this.lblTaux.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTaux.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTaux.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblTaux.Name = "lblTaux";
            this.lblTaux.Size = new System.Drawing.Size(407, 28);
            this.lblTaux.TabIndex = 5;
            this.lblTaux.Text = "Le taux de livraison s\'affichera ici.";
            //
            // tlpSage
            //
            this.tlpSage.ColumnCount = 2;
            this.tlpSage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSage.Controls.Add(this.chCfm, 0, 0);
            this.tlpSage.Controls.Add(this.chBrm, 1, 0);
            this.tlpSage.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpSage.Name = "tlpSage";
            this.tlpSage.RowCount = 1;
            this.tlpSage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSage.Size = new System.Drawing.Size(407, 78);
            this.tlpSage.TabIndex = 6;
            //
            // chCfm
            //
            this.chCfm.Controls.Add(this.txtCfm);
            this.chCfm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chCfm.Libelle = "Saisie CFM (Sage)";
            this.chCfm.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.chCfm.Name = "chCfm";
            this.chCfm.TabIndex = 0;
            //
            // txtCfm
            //
            this.txtCfm.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtCfm.Indication = "CFM…";
            this.txtCfm.LongueurMax = 30;
            this.txtCfm.Name = "txtCfm";
            this.txtCfm.Size = new System.Drawing.Size(197, 42);
            this.txtCfm.TabIndex = 0;
            //
            // chBrm
            //
            this.chBrm.Controls.Add(this.txtBrm);
            this.chBrm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chBrm.Libelle = "Saisie BRM (Sage)";
            this.chBrm.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.chBrm.Name = "chBrm";
            this.chBrm.TabIndex = 1;
            //
            // txtBrm
            //
            this.txtBrm.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtBrm.Indication = "BRM…";
            this.txtBrm.LongueurMax = 30;
            this.txtBrm.Name = "txtBrm";
            this.txtBrm.Size = new System.Drawing.Size(197, 42);
            this.txtBrm.TabIndex = 0;
            //
            // bandeau
            //
            this.bandeau.Dock = System.Windows.Forms.DockStyle.Top;
            this.bandeau.Message = "Message de validation";
            this.bandeau.Name = "bandeau";
            this.bandeau.Size = new System.Drawing.Size(407, 56);
            this.bandeau.TabIndex = 7;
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
            this.flpBoutons.Size = new System.Drawing.Size(411, 58);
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
            this.lblSousTitreFiche.Size = new System.Drawing.Size(411, 30);
            this.lblSousTitreFiche.TabIndex = 2;
            this.lblSousTitreFiche.Text = "Enregistrer une réception fournisseur";
            //
            // lblTitreFiche
            //
            this.lblTitreFiche.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitreFiche.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblTitreFiche.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTitreFiche.Name = "lblTitreFiche";
            this.lblTitreFiche.Size = new System.Drawing.Size(411, 30);
            this.lblTitreFiche.TabIndex = 3;
            this.lblTitreFiche.Text = "Nouvelle entrée";
            //
            // PageEntrees
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tlpPrincipal);
            this.Name = "PageEntrees";
            this.Padding = new System.Windows.Forms.Padding(24, 20, 24, 24);
            this.Size = new System.Drawing.Size(1184, 765);
            this.tlpPrincipal.ResumeLayout(false);
            this.carteListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grille)).EndInit();
            this.panOutils.ResumeLayout(false);
            this.carteFiche.ResumeLayout(false);
            this.panChamps.ResumeLayout(false);
            this.tlpSage.ResumeLayout(false);
            this.chCfm.ResumeLayout(false);
            this.chBrm.ResumeLayout(false);
            this.tlpQuantites.ResumeLayout(false);
            this.chQteCommandee.ResumeLayout(false);
            this.chQteRecue.ResumeLayout(false);
            this.tlpDate.ResumeLayout(false);
            this.chDate.ResumeLayout(false);
            this.chDossier.ResumeLayout(false);
            this.chFournisseur.ResumeLayout(false);
            this.chArticle.ResumeLayout(false);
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
        private System.Windows.Forms.TableLayoutPanel tlpSage;
        private GestionStock.Ui.Controles.ChampFormulaire chCfm;
        private GestionStock.Ui.Controles.ChampTexte txtCfm;
        private GestionStock.Ui.Controles.ChampFormulaire chBrm;
        private GestionStock.Ui.Controles.ChampTexte txtBrm;
        private System.Windows.Forms.Label lblTaux;
        private System.Windows.Forms.TableLayoutPanel tlpQuantites;
        private GestionStock.Ui.Controles.ChampFormulaire chQteCommandee;
        private GestionStock.Ui.Controles.ChampTexte txtQteCommandee;
        private GestionStock.Ui.Controles.ChampFormulaire chQteRecue;
        private GestionStock.Ui.Controles.ChampTexte txtQteRecue;
        private System.Windows.Forms.TableLayoutPanel tlpDate;
        private GestionStock.Ui.Controles.ChampFormulaire chDate;
        private GestionStock.Ui.Controles.SelecteurDate dateEntree;
        private GestionStock.Ui.Controles.ChampFormulaire chDossier;
        private GestionStock.Ui.Controles.ChampTexte txtDossier;
        private GestionStock.Ui.Controles.ChampFormulaire chFournisseur;
        private GestionStock.Ui.Controles.ListeDeroulante lstFournisseur;
        private System.Windows.Forms.Label lblInfoArticle;
        private GestionStock.Ui.Controles.ChampFormulaire chArticle;
        private GestionStock.Ui.Controles.ListeDeroulante lstArticle;
        private System.Windows.Forms.FlowLayoutPanel flpBoutons;
        private GestionStock.Ui.Controles.BoutonModerne btnEnregistrer;
        private GestionStock.Ui.Controles.BoutonModerne btnSupprimer;
        private GestionStock.Ui.Controles.BoutonModerne btnAnnuler;
        private System.Windows.Forms.Label lblSousTitreFiche;
        private System.Windows.Forms.Label lblTitreFiche;
    }
}
