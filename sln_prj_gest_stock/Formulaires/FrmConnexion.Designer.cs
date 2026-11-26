// =====================================================================
//  Fichier : Formulaires/FrmConnexion.Designer.cs
//  Rôle    : Disposition visuelle de l'écran de connexion (Concepteur Windows Forms).
//            Contient InitializeComponent() : création et placement des contrôles.
//            Pour modifier l'écran, ouvrir FrmConnexion.cs dans le Concepteur (Maj+F7)
//            plutôt que d'éditer ce fichier à la main. La logique est dans FrmConnexion.cs.
// =====================================================================

namespace GestionStock.Formulaires
{
    partial class FrmConnexion
    {
        /// <summary>Variable nécessaire au concepteur.</summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>Nettoyage des ressources utilisées.</summary>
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
            panPresentation = new GestionStock.Ui.Controles.PanneauPresentation();
            panDroite = new Panel();
            flpColonne = new FlowLayoutPanel();
            pastille = new GestionStock.Ui.Controles.PastilleTexte();
            lblTitre = new Label();
            lblSousTitre = new Label();
            lblIdentifiant = new Label();
            txtIdentifiant = new GestionStock.Ui.Controles.ChampTexte();
            panLigneMdp = new Panel();
            lnkOublie = new LinkLabel();
            lblMotDePasse = new Label();
            txtMotDePasse = new GestionStock.Ui.Controles.ChampTexte();
            lblMajuscules = new Label();
            chkSeSouvenir = new CheckBox();
            bandeau = new GestionStock.Ui.Controles.Bandeau();
            btnConnexion = new GestionStock.Ui.Controles.BoutonModerne();
            panSeparateur = new Panel();
            indicateur = new GestionStock.Ui.Controles.IndicateurServeur();
            lnkParametres = new LinkLabel();
            btnReduire = new GestionStock.Ui.Controles.BoutonIcone();
            btnFermer = new GestionStock.Ui.Controles.BoutonIcone();
            panDroite.SuspendLayout();
            flpColonne.SuspendLayout();
            panLigneMdp.SuspendLayout();
            indicateur.SuspendLayout();
            SuspendLayout();
            // 
            // panPresentation
            // 
            panPresentation.Dock = DockStyle.Left;
            panPresentation.Location = new Point(0, 0);
            panPresentation.Margin = new Padding(4);
            panPresentation.Name = "panPresentation";
            panPresentation.Size = new Size(675, 990);
            panPresentation.TabIndex = 0;
            // 
            // panDroite
            // 
            panDroite.BackColor = Color.White;
            panDroite.Controls.Add(flpColonne);
            panDroite.Controls.Add(btnReduire);
            panDroite.Controls.Add(btnFermer);
            panDroite.Dock = DockStyle.Fill;
            panDroite.Location = new Point(675, 0);
            panDroite.Margin = new Padding(4);
            panDroite.Name = "panDroite";
            panDroite.Size = new Size(855, 990);
            panDroite.TabIndex = 1;
            // 
            // flpColonne
            // 
            flpColonne.AutoSize = true;
            flpColonne.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpColonne.BackColor = Color.White;
            flpColonne.Controls.Add(pastille);
            flpColonne.Controls.Add(lblTitre);
            flpColonne.Controls.Add(lblSousTitre);
            flpColonne.Controls.Add(lblIdentifiant);
            flpColonne.Controls.Add(txtIdentifiant);
            flpColonne.Controls.Add(panLigneMdp);
            flpColonne.Controls.Add(txtMotDePasse);
            flpColonne.Controls.Add(lblMajuscules);
            flpColonne.Controls.Add(chkSeSouvenir);
            flpColonne.Controls.Add(bandeau);
            flpColonne.Controls.Add(btnConnexion);
            flpColonne.Controls.Add(panSeparateur);
            flpColonne.Controls.Add(indicateur);
            flpColonne.FlowDirection = FlowDirection.TopDown;
            flpColonne.Location = new Point(158, 75);
            flpColonne.Margin = new Padding(4);
            flpColonne.Name = "flpColonne";
            flpColonne.Size = new Size(540, 886);
            flpColonne.TabIndex = 0;
            flpColonne.WrapContents = false;
            // 
            // pastille
            // 
            pastille.Font = new Font("Segoe UI Semibold", 8.5F);
            pastille.Location = new Point(0, 0);
            pastille.Margin = new Padding(0, 0, 0, 21);
            pastille.Name = "pastille";
            pastille.Size = new Size(255, 42);
            pastille.TabIndex = 0;
            pastille.Text = "ESPACE SÉCURISÉ";
            // 
            // lblTitre
            // 
            lblTitre.Font = new Font("Segoe UI Semibold", 22F);
            lblTitre.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitre.Location = new Point(0, 63);
            lblTitre.Margin = new Padding(0);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(540, 69);
            lblTitre.TabIndex = 1;
            lblTitre.Text = "Connexion à votre espace";
            // 
            // lblSousTitre
            // 
            lblSousTitre.Font = new Font("Segoe UI", 10F);
            lblSousTitre.ForeColor = Color.FromArgb(71, 85, 105);
            lblSousTitre.Location = new Point(0, 132);
            lblSousTitre.Margin = new Padding(0, 0, 0, 36);
            lblSousTitre.Name = "lblSousTitre";
            lblSousTitre.Size = new Size(540, 66);
            lblSousTitre.TabIndex = 2;
            lblSousTitre.Text = "Identifiez-vous avec l'identifiant et le mot de passe fournis par votre administrateur.";
            // 
            // lblIdentifiant
            // 
            lblIdentifiant.Font = new Font("Segoe UI Semibold", 9.5F);
            lblIdentifiant.ForeColor = Color.FromArgb(71, 85, 105);
            lblIdentifiant.Location = new Point(0, 234);
            lblIdentifiant.Margin = new Padding(0, 0, 0, 6);
            lblIdentifiant.Name = "lblIdentifiant";
            lblIdentifiant.Size = new Size(540, 33);
            lblIdentifiant.TabIndex = 3;
            lblIdentifiant.Text = "Identifiant";
            // 
            // txtIdentifiant
            // 
            txtIdentifiant.BackColor = Color.White;
            txtIdentifiant.Icone = "";
            txtIdentifiant.Indication = "ex : magasinier";
            txtIdentifiant.Location = new Point(0, 273);
            txtIdentifiant.LongueurMax = 50;
            txtIdentifiant.Margin = new Padding(0, 0, 0, 24);
            txtIdentifiant.Name = "txtIdentifiant";
            txtIdentifiant.Size = new Size(540, 69);
            txtIdentifiant.TabIndex = 4;
            // 
            // panLigneMdp
            // 
            panLigneMdp.Controls.Add(lnkOublie);
            panLigneMdp.Controls.Add(lblMotDePasse);
            panLigneMdp.Location = new Point(0, 366);
            panLigneMdp.Margin = new Padding(0, 0, 0, 6);
            panLigneMdp.Name = "panLigneMdp";
            panLigneMdp.Size = new Size(540, 36);
            panLigneMdp.TabIndex = 5;
            // 
            // lnkOublie
            // 
            lnkOublie.ActiveLinkColor = Color.FromArgb(29, 78, 216);
            lnkOublie.AutoSize = true;
            lnkOublie.Dock = DockStyle.Right;
            lnkOublie.Font = new Font("Segoe UI", 9F);
            lnkOublie.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkOublie.LinkColor = Color.FromArgb(37, 99, 235);
            lnkOublie.Location = new Point(353, 0);
            lnkOublie.Margin = new Padding(4, 0, 4, 0);
            lnkOublie.Name = "lnkOublie";
            lnkOublie.Size = new Size(187, 25);
            lnkOublie.TabIndex = 1;
            lnkOublie.TabStop = true;
            lnkOublie.Text = "Mot de passe oublié ?";
            // 
            // lblMotDePasse
            // 
            lblMotDePasse.AutoSize = true;
            lblMotDePasse.Font = new Font("Segoe UI Semibold", 9.5F);
            lblMotDePasse.ForeColor = Color.FromArgb(71, 85, 105);
            lblMotDePasse.Location = new Point(0, 0);
            lblMotDePasse.Margin = new Padding(4, 0, 4, 0);
            lblMotDePasse.Name = "lblMotDePasse";
            lblMotDePasse.Size = new Size(126, 25);
            lblMotDePasse.TabIndex = 0;
            lblMotDePasse.Text = "Mot de passe";
            // 
            // txtMotDePasse
            // 
            txtMotDePasse.BackColor = Color.White;
            txtMotDePasse.Icone = "";
            txtMotDePasse.Indication = "Votre mot de passe";
            txtMotDePasse.Location = new Point(0, 408);
            txtMotDePasse.LongueurMax = 128;
            txtMotDePasse.Margin = new Padding(0, 0, 0, 6);
            txtMotDePasse.MotDePasse = true;
            txtMotDePasse.Name = "txtMotDePasse";
            txtMotDePasse.Size = new Size(540, 69);
            txtMotDePasse.TabIndex = 6;
            // 
            // lblMajuscules
            // 
            lblMajuscules.Font = new Font("Segoe UI", 9F);
            lblMajuscules.ForeColor = Color.FromArgb(217, 119, 6);
            lblMajuscules.Location = new Point(0, 483);
            lblMajuscules.Margin = new Padding(0);
            lblMajuscules.Name = "lblMajuscules";
            lblMajuscules.Size = new Size(540, 30);
            lblMajuscules.TabIndex = 7;
            lblMajuscules.Text = "⚠  La touche Verr. Maj est activée";
            lblMajuscules.Visible = false;
            // 
            // chkSeSouvenir
            // 
            chkSeSouvenir.AutoSize = true;
            chkSeSouvenir.Checked = true;
            chkSeSouvenir.CheckState = CheckState.Checked;
            chkSeSouvenir.Cursor = Cursors.Hand;
            chkSeSouvenir.Font = new Font("Segoe UI", 9.5F);
            chkSeSouvenir.ForeColor = Color.FromArgb(71, 85, 105);
            chkSeSouvenir.Location = new Point(0, 525);
            chkSeSouvenir.Margin = new Padding(0, 12, 0, 24);
            chkSeSouvenir.Name = "chkSeSouvenir";
            chkSeSouvenir.Size = new Size(295, 29);
            chkSeSouvenir.TabIndex = 8;
            chkSeSouvenir.Text = "Se souvenir de mon identifiant";
            chkSeSouvenir.UseVisualStyleBackColor = true;
            // 
            // bandeau
            // 
            bandeau.Font = new Font("Segoe UI", 9.5F);
            bandeau.Location = new Point(0, 578);
            bandeau.Margin = new Padding(0, 0, 0, 3);
            bandeau.Message = "Message d'erreur de connexion";
            bandeau.Name = "bandeau";
            bandeau.Size = new Size(540, 84);
            bandeau.TabIndex = 9;
            bandeau.Visible = false;
            // 
            // btnConnexion
            // 
            btnConnexion.FlatStyle = FlatStyle.Flat;
            btnConnexion.Font = new Font("Segoe UI Semibold", 11F);
            btnConnexion.Icone = "";
            btnConnexion.Location = new Point(0, 665);
            btnConnexion.Margin = new Padding(0, 0, 0, 36);
            btnConnexion.Name = "btnConnexion";
            btnConnexion.Rayon = 10;
            btnConnexion.Size = new Size(540, 72);
            btnConnexion.TabIndex = 10;
            btnConnexion.Text = "Se connecter";
            btnConnexion.UseVisualStyleBackColor = false;
            // 
            // panSeparateur
            // 
            panSeparateur.BackColor = Color.FromArgb(226, 232, 240);
            panSeparateur.Location = new Point(0, 773);
            panSeparateur.Margin = new Padding(0, 0, 0, 24);
            panSeparateur.Name = "panSeparateur";
            panSeparateur.Size = new Size(540, 2);
            panSeparateur.TabIndex = 11;
            // 
            // indicateur
            // 
            indicateur.BackColor = Color.White;
            indicateur.Controls.Add(lnkParametres);
            indicateur.Location = new Point(0, 799);
            indicateur.Margin = new Padding(0);
            indicateur.Name = "indicateur";
            indicateur.Size = new Size(540, 87);
            indicateur.TabIndex = 12;
            // 
            // lnkParametres
            // 
            lnkParametres.ActiveLinkColor = Color.FromArgb(29, 78, 216);
            lnkParametres.AutoSize = true;
            lnkParametres.Dock = DockStyle.Right;
            lnkParametres.Font = new Font("Segoe UI", 9F);
            lnkParametres.LinkBehavior = LinkBehavior.HoverUnderline;
            lnkParametres.LinkColor = Color.FromArgb(37, 99, 235);
            lnkParametres.Location = new Point(330, 0);
            lnkParametres.Margin = new Padding(4, 0, 4, 0);
            lnkParametres.Name = "lnkParametres";
            lnkParametres.Size = new Size(210, 25);
            lnkParametres.TabIndex = 0;
            lnkParametres.TabStop = true;
            lnkParametres.Text = "Paramètres de connexion";
            // 
            // btnReduire
            // 
            btnReduire.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReduire.FondSurvol = Color.FromArgb(241, 245, 249);
            btnReduire.Font = new Font("Segoe Fluent Icons", 9F);
            btnReduire.ForeColor = Color.FromArgb(71, 85, 105);
            btnReduire.Location = new Point(717, 0);
            btnReduire.Margin = new Padding(4, 0, 4, 0);
            btnReduire.Name = "btnReduire";
            btnReduire.Size = new Size(69, 54);
            btnReduire.TabIndex = 1;
            btnReduire.Text = "";
            btnReduire.TextAlign = ContentAlignment.MiddleCenter;
            btnReduire.TexteSurvol = Color.FromArgb(15, 23, 42);
            // 
            // btnFermer
            // 
            btnFermer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnFermer.Font = new Font("Segoe Fluent Icons", 9F);
            btnFermer.ForeColor = Color.FromArgb(71, 85, 105);
            btnFermer.Location = new Point(786, 0);
            btnFermer.Margin = new Padding(4, 0, 4, 0);
            btnFermer.Name = "btnFermer";
            btnFermer.Size = new Size(69, 54);
            btnFermer.TabIndex = 2;
            btnFermer.Text = "";
            btnFermer.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmConnexion
            // 
            AcceptButton = btnConnexion;
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1530, 990);
            Controls.Add(panDroite);
            Controls.Add(panPresentation);
            FermerParEchap = false;
            Margin = new Padding(4);
            Name = "FrmConnexion";
            ShowInTaskbar = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Connexion · Gestion de stock";
            panDroite.ResumeLayout(false);
            panDroite.PerformLayout();
            flpColonne.ResumeLayout(false);
            flpColonne.PerformLayout();
            panLigneMdp.ResumeLayout(false);
            panLigneMdp.PerformLayout();
            indicateur.ResumeLayout(false);
            indicateur.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GestionStock.Ui.Controles.PanneauPresentation panPresentation;
        private System.Windows.Forms.Panel panDroite;
        private GestionStock.Ui.Controles.BoutonIcone btnFermer;
        private GestionStock.Ui.Controles.BoutonIcone btnReduire;
        private System.Windows.Forms.FlowLayoutPanel flpColonne;
        private GestionStock.Ui.Controles.PastilleTexte pastille;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblSousTitre;
        private System.Windows.Forms.Label lblIdentifiant;
        private GestionStock.Ui.Controles.ChampTexte txtIdentifiant;
        private System.Windows.Forms.Panel panLigneMdp;
        private System.Windows.Forms.LinkLabel lnkOublie;
        private System.Windows.Forms.Label lblMotDePasse;
        private GestionStock.Ui.Controles.ChampTexte txtMotDePasse;
        private System.Windows.Forms.Label lblMajuscules;
        private System.Windows.Forms.CheckBox chkSeSouvenir;
        private GestionStock.Ui.Controles.Bandeau bandeau;
        private GestionStock.Ui.Controles.BoutonModerne btnConnexion;
        private System.Windows.Forms.Panel panSeparateur;
        private GestionStock.Ui.Controles.IndicateurServeur indicateur;
        private System.Windows.Forms.LinkLabel lnkParametres;
    }
}
