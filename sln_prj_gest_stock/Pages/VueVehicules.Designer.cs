// =====================================================================
//  Fichier : Pages/VueVehicules.Designer.cs
//  Rôle    : Disposition visuelle du référentiel des véhicules (Concepteur Windows Forms).
//            Contient InitializeComponent() : création et placement des contrôles.
//            Pour modifier l'écran, ouvrir VueVehicules.cs dans le Concepteur (Maj+F7)
//            plutôt que d'éditer ce fichier à la main. La logique est dans VueVehicules.cs.
// =====================================================================

namespace GestionStock.Pages
{
    partial class VueVehicules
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
            this.chDescription = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtDescription = new GestionStock.Ui.Controles.ChampTexte();
            this.chNumero = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtNumero = new GestionStock.Ui.Controles.ChampTexte();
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
            this.chDescription.SuspendLayout();
            this.chNumero.SuspendLayout();
            this.flpBoutons.SuspendLayout();
            this.SuspendLayout();
            //
            // tlpPrincipal
            //
            this.tlpPrincipal.ColumnCount = 2;
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.tlpPrincipal.Controls.Add(this.carteListe, 0, 0);
            this.tlpPrincipal.Controls.Add(this.carteFiche, 1, 0);
            this.tlpPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPrincipal.Location = new System.Drawing.Point(0, 0);
            this.tlpPrincipal.Name = "tlpPrincipal";
            this.tlpPrincipal.RowCount = 1;
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.Size = new System.Drawing.Size(1136, 650);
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
            this.btnNouveau.Text = "Ajouter";
            //
            // txtRecherche
            //
            this.txtRecherche.Icone = "";
            this.txtRecherche.Indication = "Rechercher…";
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
            this.lblCompteur.Text = "0 véhicule";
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
            this.panChamps.Controls.Add(this.chDescription);
            this.panChamps.Controls.Add(this.chNumero);
            this.panChamps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panChamps.Name = "panChamps";
            this.panChamps.Padding = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this.panChamps.TabIndex = 0;
            //
            // chNumero
            //
            this.chNumero.Aide = "Une correction est répercutée sur toutes les sorties liées";
            this.chNumero.Controls.Add(this.txtNumero);
            this.chNumero.Dock = System.Windows.Forms.DockStyle.Top;
            this.chNumero.Libelle = "Numéro du véhicule *";
            this.chNumero.Name = "chNumero";
            this.chNumero.Size = new System.Drawing.Size(384, 96);
            this.chNumero.TabIndex = 0;
            //
            // txtNumero
            //
            this.txtNumero.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtNumero.Icone = "E804";
            this.txtNumero.Indication = "ex : 10764-8";
            this.txtNumero.LongueurMax = 30;
            this.txtNumero.Name = "txtNumero";
            this.txtNumero.Size = new System.Drawing.Size(384, 42);
            this.txtNumero.TabIndex = 0;
            //
            // chDescription
            //
            this.chDescription.Controls.Add(this.txtDescription);
            this.chDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.chDescription.Libelle = "Description";
            this.chDescription.Name = "chDescription";
            this.chDescription.Size = new System.Drawing.Size(384, 78);
            this.chDescription.TabIndex = 1;
            //
            // txtDescription
            //
            this.txtDescription.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtDescription.Indication = "ex : Tracteur routier";
            this.txtDescription.LongueurMax = 100;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(384, 42);
            this.txtDescription.TabIndex = 0;
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
            //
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
            this.lblTitreFiche.Text = "Nouveau véhicule";
            //
            // VueVehicules
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tlpPrincipal);
            this.Name = "VueVehicules";
            this.Padding = new System.Windows.Forms.Padding(0);
            this.Size = new System.Drawing.Size(1136, 650);
            this.tlpPrincipal.ResumeLayout(false);
            this.carteListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grille)).EndInit();
            this.panOutils.ResumeLayout(false);
            this.carteFiche.ResumeLayout(false);
            this.panChamps.ResumeLayout(false);
            this.chDescription.ResumeLayout(false);
            this.chNumero.ResumeLayout(false);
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
        private GestionStock.Ui.Controles.ChampFormulaire chDescription;
        private GestionStock.Ui.Controles.ChampTexte txtDescription;
        private GestionStock.Ui.Controles.ChampFormulaire chNumero;
        private GestionStock.Ui.Controles.ChampTexte txtNumero;
        private System.Windows.Forms.FlowLayoutPanel flpBoutons;
        private GestionStock.Ui.Controles.BoutonModerne btnEnregistrer;
        private GestionStock.Ui.Controles.BoutonModerne btnSupprimer;
        private GestionStock.Ui.Controles.BoutonModerne btnAnnuler;
        private System.Windows.Forms.Label lblSousTitreFiche;
        private System.Windows.Forms.Label lblTitreFiche;
    }
}
