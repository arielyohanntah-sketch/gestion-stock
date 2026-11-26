// =====================================================================
//  Fichier : Pages/VueFournisseurs.Designer.cs
//  Rôle    : Disposition visuelle du référentiel des fournisseurs (Concepteur Windows Forms).
//            Contient InitializeComponent() : création et placement des contrôles.
//            Pour modifier l'écran, ouvrir VueFournisseurs.cs dans le Concepteur (Maj+F7)
//            plutôt que d'éditer ce fichier à la main. La logique est dans VueFournisseurs.cs.
// =====================================================================

namespace GestionStock.Pages
{
    partial class VueFournisseurs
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
            this.tlpContact = new System.Windows.Forms.TableLayoutPanel();
            this.chTelephone = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtTelephone = new GestionStock.Ui.Controles.ChampTexte();
            this.chEmail = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtEmail = new GestionStock.Ui.Controles.ChampTexte();
            this.chNom = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtNom = new GestionStock.Ui.Controles.ChampTexte();
            this.chCode = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtCode = new GestionStock.Ui.Controles.ChampTexte();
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
            this.tlpContact.SuspendLayout();
            this.chTelephone.SuspendLayout();
            this.chEmail.SuspendLayout();
            this.chNom.SuspendLayout();
            this.chCode.SuspendLayout();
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
            this.lblCompteur.Text = "0 fournisseur";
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
            this.panChamps.Controls.Add(this.tlpContact);
            this.panChamps.Controls.Add(this.chNom);
            this.panChamps.Controls.Add(this.chCode);
            this.panChamps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panChamps.Name = "panChamps";
            this.panChamps.Padding = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this.panChamps.TabIndex = 0;
            //
            // chCode
            //
            this.chCode.Aide = "ex : F004";
            this.chCode.Controls.Add(this.txtCode);
            this.chCode.Dock = System.Windows.Forms.DockStyle.Top;
            this.chCode.Libelle = "Code fournisseur *";
            this.chCode.Name = "chCode";
            this.chCode.Size = new System.Drawing.Size(384, 96);
            this.chCode.TabIndex = 0;
            //
            // txtCode
            //
            this.txtCode.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtCode.Indication = "ex : F004";
            this.txtCode.LongueurMax = 20;
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(384, 42);
            this.txtCode.TabIndex = 0;
            //
            // chNom
            //
            this.chNom.Controls.Add(this.txtNom);
            this.chNom.Dock = System.Windows.Forms.DockStyle.Top;
            this.chNom.Libelle = "Raison sociale *";
            this.chNom.Name = "chNom";
            this.chNom.Size = new System.Drawing.Size(384, 78);
            this.chNom.TabIndex = 1;
            //
            // txtNom
            //
            this.txtNom.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtNom.Indication = "Nom du fournisseur";
            this.txtNom.LongueurMax = 150;
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(384, 42);
            this.txtNom.TabIndex = 0;
            //
            //
            //
            //
            //
            //
            //
            //
            //
            // tlpContact
            //
            this.tlpContact.ColumnCount = 2;
            this.tlpContact.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpContact.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpContact.Controls.Add(this.chTelephone, 0, 0);
            this.tlpContact.Controls.Add(this.chEmail, 1, 0);
            this.tlpContact.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpContact.Name = "tlpContact";
            this.tlpContact.RowCount = 1;
            this.tlpContact.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpContact.Size = new System.Drawing.Size(384, 78);
            this.tlpContact.TabIndex = 4;
            //
            // chTelephone
            //
            this.chTelephone.Controls.Add(this.txtTelephone);
            this.chTelephone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chTelephone.Libelle = "Téléphone";
            this.chTelephone.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.chTelephone.Name = "chTelephone";
            this.chTelephone.TabIndex = 0;
            //
            // txtTelephone
            //
            this.txtTelephone.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtTelephone.Indication = "01 23 45 67 89";
            this.txtTelephone.LongueurMax = 30;
            this.txtTelephone.Name = "txtTelephone";
            this.txtTelephone.Size = new System.Drawing.Size(186, 42);
            this.txtTelephone.TabIndex = 0;
            //
            // chEmail
            //
            this.chEmail.Controls.Add(this.txtEmail);
            this.chEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chEmail.Libelle = "E-mail";
            this.chEmail.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.chEmail.Name = "chEmail";
            this.chEmail.TabIndex = 1;
            //
            // txtEmail
            //
            this.txtEmail.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtEmail.Indication = "contact@exemple.com";
            this.txtEmail.LongueurMax = 150;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(186, 42);
            this.txtEmail.TabIndex = 0;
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
            this.lblTitreFiche.Text = "Nouveau fournisseur";
            //
            // VueFournisseurs
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tlpPrincipal);
            this.Name = "VueFournisseurs";
            this.Padding = new System.Windows.Forms.Padding(0);
            this.Size = new System.Drawing.Size(1136, 650);
            this.tlpPrincipal.ResumeLayout(false);
            this.carteListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grille)).EndInit();
            this.panOutils.ResumeLayout(false);
            this.carteFiche.ResumeLayout(false);
            this.panChamps.ResumeLayout(false);
            this.tlpContact.ResumeLayout(false);
            this.chTelephone.ResumeLayout(false);
            this.chEmail.ResumeLayout(false);
            this.chNom.ResumeLayout(false);
            this.chCode.ResumeLayout(false);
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
        private System.Windows.Forms.TableLayoutPanel tlpContact;
        private GestionStock.Ui.Controles.ChampFormulaire chTelephone;
        private GestionStock.Ui.Controles.ChampTexte txtTelephone;
        private GestionStock.Ui.Controles.ChampFormulaire chEmail;
        private GestionStock.Ui.Controles.ChampTexte txtEmail;
        private GestionStock.Ui.Controles.ChampFormulaire chNom;
        private GestionStock.Ui.Controles.ChampTexte txtNom;
        private GestionStock.Ui.Controles.ChampFormulaire chCode;
        private GestionStock.Ui.Controles.ChampTexte txtCode;
        private System.Windows.Forms.FlowLayoutPanel flpBoutons;
        private GestionStock.Ui.Controles.BoutonModerne btnEnregistrer;
        private GestionStock.Ui.Controles.BoutonModerne btnSupprimer;
        private GestionStock.Ui.Controles.BoutonModerne btnAnnuler;
        private System.Windows.Forms.Label lblSousTitreFiche;
        private System.Windows.Forms.Label lblTitreFiche;
    }
}
