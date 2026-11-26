// =====================================================================
//  Fichier : Formulaires/FrmPrincipal.Designer.cs
//  Rôle    : Disposition visuelle de la fenêtre principale (Concepteur Windows Forms).
//            Contient InitializeComponent() : création et placement des contrôles.
//            Pour modifier l'écran, ouvrir FrmPrincipal.cs dans le Concepteur (Maj+F7)
//            plutôt que d'éditer ce fichier à la main. La logique est dans FrmPrincipal.cs.
// =====================================================================

namespace GestionStock.Formulaires
{
    partial class FrmPrincipal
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

        #region Code généré par le Concepteur Windows Form

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panBarre = new System.Windows.Forms.Panel();
            this.flpMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSectionPrincipal = new System.Windows.Forms.Label();
            this.navTableauBord = new GestionStock.Ui.Controles.BoutonNav();
            this.navStock = new GestionStock.Ui.Controles.BoutonNav();
            this.navHistorique = new GestionStock.Ui.Controles.BoutonNav();
            this.lblSectionGestion = new System.Windows.Forms.Label();
            this.navArticles = new GestionStock.Ui.Controles.BoutonNav();
            this.navEntrees = new GestionStock.Ui.Controles.BoutonNav();
            this.navSorties = new GestionStock.Ui.Controles.BoutonNav();
            this.navReferentiels = new GestionStock.Ui.Controles.BoutonNav();
            this.lblSectionAdministration = new System.Windows.Forms.Label();
            this.navUtilisateurs = new GestionStock.Ui.Controles.BoutonNav();
            this.navJournal = new GestionStock.Ui.Controles.BoutonNav();
            this.carteUtilisateur = new GestionStock.Ui.Controles.CarteUtilisateur();
            this.btnMotDePasse = new GestionStock.Ui.Controles.BoutonIcone();
            this.btnDeconnexion = new GestionStock.Ui.Controles.BoutonIcone();
            this.logo = new GestionStock.Ui.Controles.LogoApplication();
            this.enTete = new GestionStock.Ui.Controles.EnTetePage();
            this.btnActualiser = new GestionStock.Ui.Controles.BoutonModerne();
            this.panContenu = new System.Windows.Forms.Panel();
            this.infoBulle = new System.Windows.Forms.ToolTip(this.components);
            this.panBarre.SuspendLayout();
            this.flpMenu.SuspendLayout();
            this.carteUtilisateur.SuspendLayout();
            this.enTete.SuspendLayout();
            this.SuspendLayout();
            //
            // panBarre
            //
            this.panBarre.BackColor = System.Drawing.Color.FromArgb(11, 18, 32);
            this.panBarre.Controls.Add(this.flpMenu);
            this.panBarre.Controls.Add(this.carteUtilisateur);
            this.panBarre.Controls.Add(this.logo);
            this.panBarre.Dock = System.Windows.Forms.DockStyle.Left;
            this.panBarre.Location = new System.Drawing.Point(0, 0);
            this.panBarre.Name = "panBarre";
            this.panBarre.Size = new System.Drawing.Size(240, 841);
            this.panBarre.TabIndex = 0;
            //
            // flpMenu
            //
            this.flpMenu.AutoScroll = true;
            this.flpMenu.BackColor = System.Drawing.Color.FromArgb(11, 18, 32);
            this.flpMenu.Controls.Add(this.lblSectionPrincipal);
            this.flpMenu.Controls.Add(this.navTableauBord);
            this.flpMenu.Controls.Add(this.navStock);
            this.flpMenu.Controls.Add(this.navHistorique);
            this.flpMenu.Controls.Add(this.lblSectionGestion);
            this.flpMenu.Controls.Add(this.navArticles);
            this.flpMenu.Controls.Add(this.navEntrees);
            this.flpMenu.Controls.Add(this.navSorties);
            this.flpMenu.Controls.Add(this.navReferentiels);
            this.flpMenu.Controls.Add(this.lblSectionAdministration);
            this.flpMenu.Controls.Add(this.navUtilisateurs);
            this.flpMenu.Controls.Add(this.navJournal);
            this.flpMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMenu.Location = new System.Drawing.Point(0, 80);
            this.flpMenu.Name = "flpMenu";
            this.flpMenu.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.flpMenu.Size = new System.Drawing.Size(240, 685);
            this.flpMenu.TabIndex = 1;
            this.flpMenu.WrapContents = false;
            //
            // lblSectionPrincipal
            //
            this.lblSectionPrincipal.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            this.lblSectionPrincipal.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSectionPrincipal.Margin = new System.Windows.Forms.Padding(0);
            this.lblSectionPrincipal.Name = "lblSectionPrincipal";
            this.lblSectionPrincipal.Padding = new System.Windows.Forms.Padding(26, 10, 0, 0);
            this.lblSectionPrincipal.Size = new System.Drawing.Size(240, 30);
            this.lblSectionPrincipal.TabIndex = 0;
            this.lblSectionPrincipal.Text = "PRINCIPAL";
            //
            // navTableauBord
            //
            this.navTableauBord.Icone = "";
            this.navTableauBord.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.navTableauBord.Name = "navTableauBord";
            this.navTableauBord.Size = new System.Drawing.Size(240, 40);
            this.navTableauBord.TabIndex = 1;
            this.navTableauBord.Text = "Tableau de bord";
            //
            // navStock
            //
            this.navStock.Icone = "";
            this.navStock.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.navStock.Name = "navStock";
            this.navStock.Size = new System.Drawing.Size(240, 40);
            this.navStock.TabIndex = 2;
            this.navStock.Text = "État du stock";
            //
            // navHistorique
            //
            this.navHistorique.Icone = "";
            this.navHistorique.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.navHistorique.Name = "navHistorique";
            this.navHistorique.Size = new System.Drawing.Size(240, 40);
            this.navHistorique.TabIndex = 3;
            this.navHistorique.Text = "Historique";
            //
            // lblSectionGestion
            //
            this.lblSectionGestion.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            this.lblSectionGestion.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSectionGestion.Margin = new System.Windows.Forms.Padding(0);
            this.lblSectionGestion.Name = "lblSectionGestion";
            this.lblSectionGestion.Padding = new System.Windows.Forms.Padding(26, 10, 0, 0);
            this.lblSectionGestion.Size = new System.Drawing.Size(240, 30);
            this.lblSectionGestion.TabIndex = 4;
            this.lblSectionGestion.Text = "GESTION";
            //
            // navArticles
            //
            this.navArticles.Icone = "";
            this.navArticles.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.navArticles.Name = "navArticles";
            this.navArticles.Size = new System.Drawing.Size(240, 40);
            this.navArticles.TabIndex = 5;
            this.navArticles.Text = "Articles";
            //
            // navEntrees
            //
            this.navEntrees.Icone = "";
            this.navEntrees.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.navEntrees.Name = "navEntrees";
            this.navEntrees.Size = new System.Drawing.Size(240, 40);
            this.navEntrees.TabIndex = 6;
            this.navEntrees.Text = "Entrées";
            //
            // navSorties
            //
            this.navSorties.Icone = "";
            this.navSorties.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.navSorties.Name = "navSorties";
            this.navSorties.Size = new System.Drawing.Size(240, 40);
            this.navSorties.TabIndex = 7;
            this.navSorties.Text = "Sorties";
            //
            // navReferentiels
            //
            this.navReferentiels.Icone = "";
            this.navReferentiels.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.navReferentiels.Name = "navReferentiels";
            this.navReferentiels.Size = new System.Drawing.Size(240, 40);
            this.navReferentiels.TabIndex = 8;
            this.navReferentiels.Text = "Référentiels";
            //
            // lblSectionAdministration
            //
            this.lblSectionAdministration.Font = new System.Drawing.Font("Segoe UI Semibold", 8F);
            this.lblSectionAdministration.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSectionAdministration.Margin = new System.Windows.Forms.Padding(0);
            this.lblSectionAdministration.Name = "lblSectionAdministration";
            this.lblSectionAdministration.Padding = new System.Windows.Forms.Padding(26, 10, 0, 0);
            this.lblSectionAdministration.Size = new System.Drawing.Size(240, 30);
            this.lblSectionAdministration.TabIndex = 9;
            this.lblSectionAdministration.Text = "ADMINISTRATION";
            //
            // navUtilisateurs
            //
            this.navUtilisateurs.Icone = "";
            this.navUtilisateurs.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.navUtilisateurs.Name = "navUtilisateurs";
            this.navUtilisateurs.Size = new System.Drawing.Size(240, 40);
            this.navUtilisateurs.TabIndex = 10;
            this.navUtilisateurs.Text = "Utilisateurs";
            //
            // navJournal
            //
            this.navJournal.Icone = "";
            this.navJournal.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.navJournal.Name = "navJournal";
            this.navJournal.Size = new System.Drawing.Size(240, 40);
            this.navJournal.TabIndex = 11;
            this.navJournal.Text = "Journal des connexions";
            //
            // carteUtilisateur
            //
            this.carteUtilisateur.Controls.Add(this.btnMotDePasse);
            this.carteUtilisateur.Controls.Add(this.btnDeconnexion);
            this.carteUtilisateur.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.carteUtilisateur.Location = new System.Drawing.Point(0, 765);
            this.carteUtilisateur.Name = "carteUtilisateur";
            this.carteUtilisateur.Size = new System.Drawing.Size(240, 76);
            this.carteUtilisateur.TabIndex = 2;
            //
            // btnMotDePasse
            //
            this.btnMotDePasse.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnMotDePasse.Font = new System.Drawing.Font("Segoe Fluent Icons", 11F);
            this.btnMotDePasse.FondSurvol = System.Drawing.Color.FromArgb(23, 32, 51);
            this.btnMotDePasse.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.btnMotDePasse.Name = "btnMotDePasse";
            this.btnMotDePasse.Size = new System.Drawing.Size(36, 54);
            this.btnMotDePasse.TabIndex = 0;
            this.btnMotDePasse.Text = "";
            this.infoBulle.SetToolTip(this.btnMotDePasse, "Changer mon mot de passe");
            //
            // btnDeconnexion
            //
            this.btnDeconnexion.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnDeconnexion.Font = new System.Drawing.Font("Segoe Fluent Icons", 11F);
            this.btnDeconnexion.FondSurvol = System.Drawing.Color.FromArgb(23, 32, 51);
            this.btnDeconnexion.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.btnDeconnexion.Name = "btnDeconnexion";
            this.btnDeconnexion.Size = new System.Drawing.Size(36, 54);
            this.btnDeconnexion.TabIndex = 1;
            this.btnDeconnexion.Text = "";
            this.infoBulle.SetToolTip(this.btnDeconnexion, "Se déconnecter");
            //
            // logo
            //
            this.logo.Dock = System.Windows.Forms.DockStyle.Top;
            this.logo.Location = new System.Drawing.Point(0, 0);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(240, 80);
            this.logo.TabIndex = 0;
            this.logo.Text = "GestStock";
            //
            // enTete
            //
            this.enTete.Controls.Add(this.btnActualiser);
            this.enTete.Dock = System.Windows.Forms.DockStyle.Top;
            this.enTete.Location = new System.Drawing.Point(240, 0);
            this.enTete.Name = "enTete";
            this.enTete.Size = new System.Drawing.Size(1184, 76);
            this.enTete.TabIndex = 1;
            this.enTete.Text = "Tableau de bord";
            //
            // btnActualiser
            //
            this.btnActualiser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnActualiser.Icone = "";
            this.btnActualiser.Location = new System.Drawing.Point(1030, 18);
            this.btnActualiser.Name = "btnActualiser";
            this.btnActualiser.Size = new System.Drawing.Size(130, 40);
            this.btnActualiser.TabIndex = 0;
            this.btnActualiser.Text = "Actualiser";
            this.btnActualiser.Variante = GestionStock.Ui.Controles.VarianteBouton.Secondaire;
            this.infoBulle.SetToolTip(this.btnActualiser, "Recharger les données (F5)");
            //
            // panContenu
            //
            this.panContenu.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.panContenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panContenu.Location = new System.Drawing.Point(240, 76);
            this.panContenu.Name = "panContenu";
            this.panContenu.Size = new System.Drawing.Size(1184, 765);
            this.panContenu.TabIndex = 2;
            //
            // FrmPrincipal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1424, 841);
            this.Controls.Add(this.panContenu);
            this.Controls.Add(this.enTete);
            this.Controls.Add(this.panBarre);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(1000, 640);
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GestStock · Gestion de stock des pièces de rechange";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panBarre.ResumeLayout(false);
            this.flpMenu.ResumeLayout(false);
            this.carteUtilisateur.ResumeLayout(false);
            this.enTete.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panBarre;
        private System.Windows.Forms.FlowLayoutPanel flpMenu;
        private System.Windows.Forms.Label lblSectionPrincipal;
        private GestionStock.Ui.Controles.BoutonNav navTableauBord;
        private GestionStock.Ui.Controles.BoutonNav navStock;
        private GestionStock.Ui.Controles.BoutonNav navHistorique;
        private System.Windows.Forms.Label lblSectionGestion;
        private GestionStock.Ui.Controles.BoutonNav navArticles;
        private GestionStock.Ui.Controles.BoutonNav navEntrees;
        private GestionStock.Ui.Controles.BoutonNav navSorties;
        private GestionStock.Ui.Controles.BoutonNav navReferentiels;
        private System.Windows.Forms.Label lblSectionAdministration;
        private GestionStock.Ui.Controles.BoutonNav navUtilisateurs;
        private GestionStock.Ui.Controles.BoutonNav navJournal;
        private GestionStock.Ui.Controles.CarteUtilisateur carteUtilisateur;
        private GestionStock.Ui.Controles.BoutonIcone btnMotDePasse;
        private GestionStock.Ui.Controles.BoutonIcone btnDeconnexion;
        private GestionStock.Ui.Controles.LogoApplication logo;
        private GestionStock.Ui.Controles.EnTetePage enTete;
        private GestionStock.Ui.Controles.BoutonModerne btnActualiser;
        private System.Windows.Forms.Panel panContenu;
        private System.Windows.Forms.ToolTip infoBulle;
    }
}
