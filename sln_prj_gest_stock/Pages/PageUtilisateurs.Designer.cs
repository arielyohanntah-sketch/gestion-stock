// =====================================================================
//  Fichier : Pages/PageUtilisateurs.Designer.cs
//  Rôle    : Disposition visuelle de la gestion des utilisateurs (Concepteur Windows Forms).
//            Contient InitializeComponent() : création et placement des contrôles.
//            Pour modifier l'écran, ouvrir PageUtilisateurs.cs dans le Concepteur (Maj+F7)
//            plutôt que d'éditer ce fichier à la main. La logique est dans PageUtilisateurs.cs.
// =====================================================================

namespace GestionStock.Pages
{
    partial class PageUtilisateurs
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
            this.chMotDePasse = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtMotDePasse = new GestionStock.Ui.Controles.ChampTexte();
            this.chRole = new GestionStock.Ui.Controles.ChampFormulaire();
            this.lstRole = new GestionStock.Ui.Controles.ListeDeroulante();
            this.lblDescriptionRole = new System.Windows.Forms.Label();
            this.chkActif = new System.Windows.Forms.CheckBox();
            this.chNom = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtNom = new GestionStock.Ui.Controles.ChampTexte();
            this.chLogin = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtLogin = new GestionStock.Ui.Controles.ChampTexte();
            this.flpBoutons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnEnregistrer = new GestionStock.Ui.Controles.BoutonModerne();
            this.btnSupprimer = new GestionStock.Ui.Controles.BoutonModerne();
            this.btnAnnuler = new GestionStock.Ui.Controles.BoutonModerne();
            this.btnReinitialiser = new GestionStock.Ui.Controles.BoutonModerne();
            this.btnDeverrouiller = new GestionStock.Ui.Controles.BoutonModerne();
            this.lblSousTitreFiche = new System.Windows.Forms.Label();
            this.lblTitreFiche = new System.Windows.Forms.Label();
            this.tlpPrincipal.SuspendLayout();
            this.carteListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grille)).BeginInit();
            this.panOutils.SuspendLayout();
            this.carteFiche.SuspendLayout();
            this.panChamps.SuspendLayout();
            this.chMotDePasse.SuspendLayout();
            this.chRole.SuspendLayout();
            this.chNom.SuspendLayout();
            this.chLogin.SuspendLayout();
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
            this.btnNouveau.Text = "Nouveau compte";
            //
            // txtRecherche
            //
            this.txtRecherche.Icone = "";
            this.txtRecherche.Indication = "Identifiant, nom, rôle…";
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
            this.lblCompteur.Text = "0 compte";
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
            this.panChamps.Controls.Add(this.chMotDePasse);
            this.panChamps.Controls.Add(this.chkActif);
            this.panChamps.Controls.Add(this.lblDescriptionRole);
            this.panChamps.Controls.Add(this.chRole);
            this.panChamps.Controls.Add(this.chNom);
            this.panChamps.Controls.Add(this.chLogin);
            this.panChamps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panChamps.Name = "panChamps";
            this.panChamps.Padding = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this.panChamps.TabIndex = 0;
            //
            // chLogin
            //
            this.chLogin.Aide = "Identifiant de l\'article (non modifiable ensuite)";
            this.chLogin.Controls.Add(this.txtLogin);
            this.chLogin.Dock = System.Windows.Forms.DockStyle.Top;
            this.chLogin.Libelle = "Identifiant de connexion *";
            this.chLogin.Name = "chLogin";
            this.chLogin.Size = new System.Drawing.Size(384, 96);
            this.chLogin.TabIndex = 0;
            //
            // txtLogin
            //
            this.txtLogin.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtLogin.Icone = "E77B";
            this.txtLogin.Indication = "ex : jdupont";
            this.txtLogin.LongueurMax = 50;
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(384, 42);
            this.txtLogin.TabIndex = 0;
            //
            // chNom
            //
            this.chNom.Controls.Add(this.txtNom);
            this.chNom.Dock = System.Windows.Forms.DockStyle.Top;
            this.chNom.Libelle = "Nom complet *";
            this.chNom.Name = "chNom";
            this.chNom.Size = new System.Drawing.Size(384, 78);
            this.chNom.TabIndex = 1;
            //
            // txtNom
            //
            this.txtNom.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtNom.Indication = "Prénom et nom";
            this.txtNom.LongueurMax = 100;
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(384, 42);
            this.txtNom.TabIndex = 0;
            //
            //
            //
            //
            //
            // chRole
            //
            this.chRole.Controls.Add(this.lstRole);
            this.chRole.Dock = System.Windows.Forms.DockStyle.Top;
            this.chRole.Libelle = "Rôle *";
            this.chRole.Name = "chRole";
            this.chRole.Size = new System.Drawing.Size(384, 78);
            this.chRole.TabIndex = 3;
            //
            // lstRole
            //
            this.lstRole.Dock = System.Windows.Forms.DockStyle.Top;
            this.lstRole.Name = "lstRole";
            this.lstRole.Size = new System.Drawing.Size(384, 42);
            this.lstRole.TabIndex = 0;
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
            // chMotDePasse
            //
            this.chMotDePasse.Aide = "L'utilisateur devra le changer à sa première connexion";
            this.chMotDePasse.Controls.Add(this.txtMotDePasse);
            this.chMotDePasse.Dock = System.Windows.Forms.DockStyle.Top;
            this.chMotDePasse.Libelle = "Mot de passe provisoire *";
            this.chMotDePasse.Name = "chMotDePasse";
            this.chMotDePasse.Size = new System.Drawing.Size(384, 96);
            this.chMotDePasse.TabIndex = 5;
            //
            // txtMotDePasse
            //
            this.txtMotDePasse.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtMotDePasse.Icone = "E8D7";
            this.txtMotDePasse.MotDePasse = true;
            this.txtMotDePasse.Name = "txtMotDePasse";
            this.txtMotDePasse.Size = new System.Drawing.Size(384, 42);
            this.txtMotDePasse.TabIndex = 0;
            // 
            // lblDescriptionRole
            // 
            this.lblDescriptionRole.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDescriptionRole.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDescriptionRole.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblDescriptionRole.Name = "lblDescriptionRole";
            this.lblDescriptionRole.Size = new System.Drawing.Size(384, 26);
            this.lblDescriptionRole.TabIndex = 3;
            this.lblDescriptionRole.Text = "Description du rôle choisi";
            // 
            // chkActif
            // 
            this.chkActif.Checked = true;
            this.chkActif.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActif.Dock = System.Windows.Forms.DockStyle.Top;
            this.chkActif.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkActif.Name = "chkActif";
            this.chkActif.Size = new System.Drawing.Size(384, 34);
            this.chkActif.TabIndex = 4;
            this.chkActif.Text = "Compte actif (autorisé à se connecter)";
            this.chkActif.UseVisualStyleBackColor = true;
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
            this.flpBoutons.Controls.Add(this.btnReinitialiser);
            this.flpBoutons.Controls.Add(this.btnDeverrouiller);
            this.flpBoutons.Controls.Add(this.btnAnnuler);
            this.flpBoutons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flpBoutons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpBoutons.Name = "flpBoutons";
            this.flpBoutons.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.flpBoutons.Size = new System.Drawing.Size(388, 106);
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
            // btnReinitialiser
            // 
            this.btnReinitialiser.Icone = "\uE8D7";
            this.btnReinitialiser.Margin = new System.Windows.Forms.Padding(8, 0, 0, 6);
            this.btnReinitialiser.Name = "btnReinitialiser";
            this.btnReinitialiser.Size = new System.Drawing.Size(150, 40);
            this.btnReinitialiser.TabIndex = 3;
            this.btnReinitialiser.Text = "Mot de passe…";
            this.btnReinitialiser.Variante = GestionStock.Ui.Controles.VarianteBouton.Secondaire;
            // 
            // btnDeverrouiller
            // 
            this.btnDeverrouiller.Icone = "\uE72E";
            this.btnDeverrouiller.Margin = new System.Windows.Forms.Padding(8, 0, 0, 6);
            this.btnDeverrouiller.Name = "btnDeverrouiller";
            this.btnDeverrouiller.Size = new System.Drawing.Size(150, 40);
            this.btnDeverrouiller.TabIndex = 4;
            this.btnDeverrouiller.Text = "Déverrouiller";
            this.btnDeverrouiller.Variante = GestionStock.Ui.Controles.VarianteBouton.Secondaire;
            //
            // lblSousTitreFiche
            //
            this.lblSousTitreFiche.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSousTitreFiche.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSousTitreFiche.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblSousTitreFiche.Name = "lblSousTitreFiche";
            this.lblSousTitreFiche.Size = new System.Drawing.Size(388, 30);
            this.lblSousTitreFiche.TabIndex = 2;
            this.lblSousTitreFiche.Text = "Le mot de passe est haché par SQL Server (SHA-512 + sel)";
            //
            // lblTitreFiche
            //
            this.lblTitreFiche.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitreFiche.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.lblTitreFiche.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblTitreFiche.Name = "lblTitreFiche";
            this.lblTitreFiche.Size = new System.Drawing.Size(388, 30);
            this.lblTitreFiche.TabIndex = 3;
            this.lblTitreFiche.Text = "Nouveau compte";
            //
            // PageUtilisateurs
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Controls.Add(this.tlpPrincipal);
            this.Name = "PageUtilisateurs";
            this.Padding = new System.Windows.Forms.Padding(24, 20, 24, 24);
            this.Size = new System.Drawing.Size(1184, 765);
            this.tlpPrincipal.ResumeLayout(false);
            this.carteListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grille)).EndInit();
            this.panOutils.ResumeLayout(false);
            this.carteFiche.ResumeLayout(false);
            this.panChamps.ResumeLayout(false);
            this.chMotDePasse.ResumeLayout(false);
            this.chRole.ResumeLayout(false);
            this.chNom.ResumeLayout(false);
            this.chLogin.ResumeLayout(false);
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
        private GestionStock.Ui.Controles.ChampFormulaire chMotDePasse;
        private GestionStock.Ui.Controles.ChampTexte txtMotDePasse;
        private GestionStock.Ui.Controles.ChampFormulaire chRole;
        private GestionStock.Ui.Controles.ListeDeroulante lstRole;
        private GestionStock.Ui.Controles.ChampFormulaire chNom;
        private GestionStock.Ui.Controles.ChampTexte txtNom;
        private GestionStock.Ui.Controles.ChampFormulaire chLogin;
        private GestionStock.Ui.Controles.ChampTexte txtLogin;
        private System.Windows.Forms.FlowLayoutPanel flpBoutons;
        private GestionStock.Ui.Controles.BoutonModerne btnEnregistrer;
        private GestionStock.Ui.Controles.BoutonModerne btnSupprimer;
        private GestionStock.Ui.Controles.BoutonModerne btnAnnuler;
        private System.Windows.Forms.Label lblSousTitreFiche;
        private System.Windows.Forms.Label lblTitreFiche;
        private System.Windows.Forms.Label lblDescriptionRole;
        private System.Windows.Forms.CheckBox chkActif;
        private GestionStock.Ui.Controles.BoutonModerne btnReinitialiser;
        private GestionStock.Ui.Controles.BoutonModerne btnDeverrouiller;
    }
}
