// =====================================================================
//  Fichier : Formulaires/FrmParametresConnexion.Designer.cs
//  Rôle    : Disposition visuelle de l'écran Paramètres de connexion (Concepteur Windows Forms).
//            Contient InitializeComponent() : création et placement des contrôles.
//            Pour modifier l'écran, ouvrir FrmParametresConnexion.cs dans le Concepteur (Maj+F7)
//            plutôt que d'éditer ce fichier à la main. La logique est dans FrmParametresConnexion.cs.
// =====================================================================

namespace GestionStock.Formulaires
{
    partial class FrmParametresConnexion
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
            this.enTete = new GestionStock.Ui.Controles.EnTeteDialogue();
            this.btnFermer = new GestionStock.Ui.Controles.BoutonIcone();
            this.pied = new GestionStock.Ui.Controles.PiedDialogue();
            this.btnAnnuler = new GestionStock.Ui.Controles.BoutonModerne();
            this.panEspace = new System.Windows.Forms.Panel();
            this.btnEnregistrer = new GestionStock.Ui.Controles.BoutonModerne();
            this.btnTester = new GestionStock.Ui.Controles.BoutonModerne();
            this.panCorps = new System.Windows.Forms.Panel();
            this.bandeauResultat = new GestionStock.Ui.Controles.Bandeau();
            this.tlpSql = new System.Windows.Forms.TableLayoutPanel();
            this.chUtilisateur = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtUtilisateur = new GestionStock.Ui.Controles.ChampTexte();
            this.chMotDePasseSql = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtMotDePasseSql = new GestionStock.Ui.Controles.ChampTexte();
            this.chAuthentification = new GestionStock.Ui.Controles.ChampFormulaire();
            this.ongletsAuth = new GestionStock.Ui.Controles.OngletsSegment();
            this.chBase = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtBase = new GestionStock.Ui.Controles.ChampTexte();
            this.chServeur = new GestionStock.Ui.Controles.ChampFormulaire();
            this.lstServeur = new GestionStock.Ui.Controles.ListeDeroulante();
            this.bandeauIntro = new GestionStock.Ui.Controles.Bandeau();
            this.enTete.SuspendLayout();
            this.pied.SuspendLayout();
            this.panCorps.SuspendLayout();
            this.tlpSql.SuspendLayout();
            this.chUtilisateur.SuspendLayout();
            this.chMotDePasseSql.SuspendLayout();
            this.chAuthentification.SuspendLayout();
            this.chBase.SuspendLayout();
            this.chServeur.SuspendLayout();
            this.SuspendLayout();
            //
            // enTete
            //
            this.enTete.Controls.Add(this.btnFermer);
            this.enTete.Dock = System.Windows.Forms.DockStyle.Top;
            this.enTete.Icone = "";
            this.enTete.Location = new System.Drawing.Point(0, 0);
            this.enTete.Name = "enTete";
            this.enTete.Size = new System.Drawing.Size(560, 84);
            this.enTete.SousTitre = "Serveur SQL Server et base de données utilisés par l\'application";
            this.enTete.TabIndex = 0;
            this.enTete.Text = "Paramètres de connexion";
            //
            // btnFermer
            //
            this.btnFermer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFermer.Location = new System.Drawing.Point(513, 1);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(46, 36);
            this.btnFermer.TabIndex = 0;
            this.btnFermer.Text = "";
            //
            // pied
            //
            this.pied.Controls.Add(this.btnTester);
            this.pied.Controls.Add(this.btnEnregistrer);
            this.pied.Controls.Add(this.panEspace);
            this.pied.Controls.Add(this.btnAnnuler);
            this.pied.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pied.Location = new System.Drawing.Point(0, 520);
            this.pied.Name = "pied";
            this.pied.Size = new System.Drawing.Size(560, 70);
            this.pied.TabIndex = 2;
            //
            // btnAnnuler
            //
            this.btnAnnuler.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAnnuler.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(110, 40);
            this.btnAnnuler.TabIndex = 3;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.Variante = GestionStock.Ui.Controles.VarianteBouton.Secondaire;
            //
            // panEspace
            //
            this.panEspace.Dock = System.Windows.Forms.DockStyle.Right;
            this.panEspace.Name = "panEspace";
            this.panEspace.Size = new System.Drawing.Size(10, 40);
            this.panEspace.TabIndex = 2;
            //
            // btnEnregistrer
            //
            this.btnEnregistrer.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnEnregistrer.Icone = "";
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(150, 40);
            this.btnEnregistrer.TabIndex = 1;
            this.btnEnregistrer.Text = "Enregistrer";
            //
            // btnTester
            //
            this.btnTester.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnTester.Icone = "";
            this.btnTester.Name = "btnTester";
            this.btnTester.Size = new System.Drawing.Size(190, 40);
            this.btnTester.TabIndex = 0;
            this.btnTester.Text = "Tester la connexion";
            this.btnTester.Variante = GestionStock.Ui.Controles.VarianteBouton.Secondaire;
            //
            // panCorps
            //
            this.panCorps.Controls.Add(this.bandeauResultat);
            this.panCorps.Controls.Add(this.tlpSql);
            this.panCorps.Controls.Add(this.chAuthentification);
            this.panCorps.Controls.Add(this.chBase);
            this.panCorps.Controls.Add(this.chServeur);
            this.panCorps.Controls.Add(this.bandeauIntro);
            this.panCorps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panCorps.Location = new System.Drawing.Point(0, 84);
            this.panCorps.Name = "panCorps";
            this.panCorps.Padding = new System.Windows.Forms.Padding(24, 20, 24, 8);
            this.panCorps.Size = new System.Drawing.Size(560, 436);
            this.panCorps.TabIndex = 1;
            //
            // bandeauIntro
            //
            this.bandeauIntro.Dock = System.Windows.Forms.DockStyle.Top;
            this.bandeauIntro.EspaceBas = 16;
            this.bandeauIntro.Message = "L\'application se connecte à SQL Server avec le pilote Microsoft.Data.SqlClient. Par défaut : l\'instance LocalDB installée avec Visual Studio.";
            this.bandeauIntro.Name = "bandeauIntro";
            this.bandeauIntro.Size = new System.Drawing.Size(512, 76);
            this.bandeauIntro.TabIndex = 0;
            //
            // chServeur
            //
            this.chServeur.Aide = "ex : (localdb)\\MSSQLLocalDB, .\\SQLEXPRESS, NOM-PC\\SQL2022";
            this.chServeur.Controls.Add(this.lstServeur);
            this.chServeur.Dock = System.Windows.Forms.DockStyle.Top;
            this.chServeur.Libelle = "Serveur (instance)";
            this.chServeur.Name = "chServeur";
            this.chServeur.Size = new System.Drawing.Size(512, 96);
            this.chServeur.TabIndex = 1;
            //
            // lstServeur
            //
            this.lstServeur.Dock = System.Windows.Forms.DockStyle.Top;
            this.lstServeur.Modifiable = true;
            this.lstServeur.Name = "lstServeur";
            this.lstServeur.Size = new System.Drawing.Size(512, 42);
            this.lstServeur.TabIndex = 0;
            //
            // chBase
            //
            this.chBase.Controls.Add(this.txtBase);
            this.chBase.Dock = System.Windows.Forms.DockStyle.Top;
            this.chBase.Libelle = "Base de données";
            this.chBase.Name = "chBase";
            this.chBase.Size = new System.Drawing.Size(512, 78);
            this.chBase.TabIndex = 2;
            //
            // txtBase
            //
            this.txtBase.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtBase.Icone = "";
            this.txtBase.LongueurMax = 128;
            this.txtBase.Name = "txtBase";
            this.txtBase.Size = new System.Drawing.Size(512, 42);
            this.txtBase.TabIndex = 0;
            //
            // chAuthentification
            //
            this.chAuthentification.Controls.Add(this.ongletsAuth);
            this.chAuthentification.Dock = System.Windows.Forms.DockStyle.Top;
            this.chAuthentification.Libelle = "Mode d\'authentification";
            this.chAuthentification.Name = "chAuthentification";
            this.chAuthentification.Size = new System.Drawing.Size(512, 78);
            this.chAuthentification.TabIndex = 3;
            //
            // ongletsAuth
            //
            this.ongletsAuth.Elements = new string[] { "Authentification Windows", "Compte SQL Server" };
            this.ongletsAuth.Location = new System.Drawing.Point(0, 26);
            this.ongletsAuth.Name = "ongletsAuth";
            this.ongletsAuth.Size = new System.Drawing.Size(340, 38);
            this.ongletsAuth.TabIndex = 0;
            //
            // tlpSql
            //
            this.tlpSql.ColumnCount = 2;
            this.tlpSql.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSql.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpSql.Controls.Add(this.chUtilisateur, 0, 0);
            this.tlpSql.Controls.Add(this.chMotDePasseSql, 1, 0);
            this.tlpSql.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpSql.Name = "tlpSql";
            this.tlpSql.RowCount = 1;
            this.tlpSql.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpSql.Size = new System.Drawing.Size(512, 96);
            this.tlpSql.TabIndex = 4;
            //
            // chUtilisateur
            //
            this.chUtilisateur.Controls.Add(this.txtUtilisateur);
            this.chUtilisateur.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chUtilisateur.Libelle = "Utilisateur SQL";
            this.chUtilisateur.Margin = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.chUtilisateur.Name = "chUtilisateur";
            this.chUtilisateur.TabIndex = 0;
            //
            // txtUtilisateur
            //
            this.txtUtilisateur.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtUtilisateur.Icone = "";
            this.txtUtilisateur.Name = "txtUtilisateur";
            this.txtUtilisateur.Size = new System.Drawing.Size(250, 42);
            this.txtUtilisateur.TabIndex = 0;
            //
            // chMotDePasseSql
            //
            this.chMotDePasseSql.Aide = "Non enregistré sur le disque";
            this.chMotDePasseSql.Controls.Add(this.txtMotDePasseSql);
            this.chMotDePasseSql.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chMotDePasseSql.Libelle = "Mot de passe SQL";
            this.chMotDePasseSql.Margin = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.chMotDePasseSql.Name = "chMotDePasseSql";
            this.chMotDePasseSql.TabIndex = 1;
            //
            // txtMotDePasseSql
            //
            this.txtMotDePasseSql.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtMotDePasseSql.Icone = "";
            this.txtMotDePasseSql.MotDePasse = true;
            this.txtMotDePasseSql.Name = "txtMotDePasseSql";
            this.txtMotDePasseSql.Size = new System.Drawing.Size(250, 42);
            this.txtMotDePasseSql.TabIndex = 0;
            //
            // bandeauResultat
            //
            this.bandeauResultat.Dock = System.Windows.Forms.DockStyle.Top;
            this.bandeauResultat.Message = "Résultat du test de connexion";
            this.bandeauResultat.Name = "bandeauResultat";
            this.bandeauResultat.Size = new System.Drawing.Size(512, 56);
            this.bandeauResultat.TabIndex = 5;
            this.bandeauResultat.Visible = false;
            //
            // FrmParametresConnexion
            //
            this.AcceptButton = this.btnEnregistrer;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnAnnuler;
            this.ClientSize = new System.Drawing.Size(560, 590);
            this.Controls.Add(this.panCorps);
            this.Controls.Add(this.pied);
            this.Controls.Add(this.enTete);
            this.Name = "FrmParametresConnexion";
            this.Text = "Paramètres de connexion";
            this.enTete.ResumeLayout(false);
            this.pied.ResumeLayout(false);
            this.chUtilisateur.ResumeLayout(false);
            this.chMotDePasseSql.ResumeLayout(false);
            this.tlpSql.ResumeLayout(false);
            this.chAuthentification.ResumeLayout(false);
            this.chBase.ResumeLayout(false);
            this.chServeur.ResumeLayout(false);
            this.panCorps.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private GestionStock.Ui.Controles.EnTeteDialogue enTete;
        private GestionStock.Ui.Controles.BoutonIcone btnFermer;
        private GestionStock.Ui.Controles.PiedDialogue pied;
        private GestionStock.Ui.Controles.BoutonModerne btnAnnuler;
        private System.Windows.Forms.Panel panEspace;
        private GestionStock.Ui.Controles.BoutonModerne btnEnregistrer;
        private GestionStock.Ui.Controles.BoutonModerne btnTester;
        private System.Windows.Forms.Panel panCorps;
        private GestionStock.Ui.Controles.Bandeau bandeauIntro;
        private GestionStock.Ui.Controles.ChampFormulaire chServeur;
        private GestionStock.Ui.Controles.ListeDeroulante lstServeur;
        private GestionStock.Ui.Controles.ChampFormulaire chBase;
        private GestionStock.Ui.Controles.ChampTexte txtBase;
        private GestionStock.Ui.Controles.ChampFormulaire chAuthentification;
        private GestionStock.Ui.Controles.OngletsSegment ongletsAuth;
        private System.Windows.Forms.TableLayoutPanel tlpSql;
        private GestionStock.Ui.Controles.ChampFormulaire chUtilisateur;
        private GestionStock.Ui.Controles.ChampTexte txtUtilisateur;
        private GestionStock.Ui.Controles.ChampFormulaire chMotDePasseSql;
        private GestionStock.Ui.Controles.ChampTexte txtMotDePasseSql;
        private GestionStock.Ui.Controles.Bandeau bandeauResultat;
    }
}
