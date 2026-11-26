// =====================================================================
//  Fichier : Formulaires/DialogueMotDePasseProvisoire.Designer.cs
//  Rôle    : Disposition visuelle du dialogue de mot de passe provisoire (Concepteur Windows Forms).
//            Contient InitializeComponent() : création et placement des contrôles.
//            Pour modifier l'écran, ouvrir DialogueMotDePasseProvisoire.cs dans le Concepteur (Maj+F7)
//            plutôt que d'éditer ce fichier à la main. La logique est dans DialogueMotDePasseProvisoire.cs.
// =====================================================================

namespace GestionStock.Formulaires
{
    partial class DialogueMotDePasseProvisoire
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
            this.btnGenerer = new GestionStock.Ui.Controles.BoutonModerne();
            this.btnAppliquer = new GestionStock.Ui.Controles.BoutonModerne();
            this.panEspace = new System.Windows.Forms.Panel();
            this.btnAnnuler = new GestionStock.Ui.Controles.BoutonModerne();
            this.panCorps = new System.Windows.Forms.Panel();
            this.chMotDePasse = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtMotDePasse = new GestionStock.Ui.Controles.ChampTexte();
            this.bandeauInfo = new GestionStock.Ui.Controles.Bandeau();
            this.enTete.SuspendLayout();
            this.pied.SuspendLayout();
            this.panCorps.SuspendLayout();
            this.chMotDePasse.SuspendLayout();
            this.SuspendLayout();
            //
            // enTete
            //
            this.enTete.Controls.Add(this.btnFermer);
            this.enTete.Dock = System.Windows.Forms.DockStyle.Top;
            this.enTete.Icone = "";
            this.enTete.Name = "enTete";
            this.enTete.Size = new System.Drawing.Size(480, 84);
            this.enTete.SousTitre = "Compte : identifiant";
            this.enTete.TabIndex = 0;
            this.enTete.Text = "Mot de passe provisoire";
            //
            // btnFermer
            //
            this.btnFermer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFermer.Location = new System.Drawing.Point(433, 1);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(46, 36);
            this.btnFermer.TabIndex = 0;
            this.btnFermer.Text = "";
            //
            // pied
            //
            this.pied.Controls.Add(this.btnGenerer);
            this.pied.Controls.Add(this.btnAppliquer);
            this.pied.Controls.Add(this.panEspace);
            this.pied.Controls.Add(this.btnAnnuler);
            this.pied.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pied.Name = "pied";
            this.pied.Size = new System.Drawing.Size(480, 70);
            this.pied.TabIndex = 2;
            //
            // btnGenerer
            //
            this.btnGenerer.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnGenerer.Icone = "";
            this.btnGenerer.Name = "btnGenerer";
            this.btnGenerer.Size = new System.Drawing.Size(120, 40);
            this.btnGenerer.TabIndex = 2;
            this.btnGenerer.Text = "Générer";
            this.btnGenerer.Variante = GestionStock.Ui.Controles.VarianteBouton.Fantome;
            //
            // btnAppliquer
            //
            this.btnAppliquer.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnAppliquer.Icone = "";
            this.btnAppliquer.Name = "btnAppliquer";
            this.btnAppliquer.Size = new System.Drawing.Size(130, 40);
            this.btnAppliquer.TabIndex = 0;
            this.btnAppliquer.Text = "Appliquer";
            //
            // panEspace
            //
            this.panEspace.Dock = System.Windows.Forms.DockStyle.Right;
            this.panEspace.Name = "panEspace";
            this.panEspace.Size = new System.Drawing.Size(10, 40);
            this.panEspace.TabIndex = 3;
            //
            // btnAnnuler
            //
            this.btnAnnuler.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAnnuler.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(110, 40);
            this.btnAnnuler.TabIndex = 1;
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.Variante = GestionStock.Ui.Controles.VarianteBouton.Secondaire;
            //
            // panCorps
            //
            this.panCorps.Controls.Add(this.chMotDePasse);
            this.panCorps.Controls.Add(this.bandeauInfo);
            this.panCorps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panCorps.Name = "panCorps";
            this.panCorps.Padding = new System.Windows.Forms.Padding(24, 20, 24, 8);
            this.panCorps.Size = new System.Drawing.Size(480, 200);
            this.panCorps.TabIndex = 1;
            //
            // bandeauInfo
            //
            this.bandeauInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.bandeauInfo.EspaceBas = 16;
            this.bandeauInfo.Message = "Communiquez ce mot de passe à l\'utilisateur : il devra le remplacer à sa prochaine connexion. Le compte est aussi déverrouillé.";
            this.bandeauInfo.Name = "bandeauInfo";
            this.bandeauInfo.Size = new System.Drawing.Size(432, 76);
            this.bandeauInfo.TabIndex = 0;
            //
            // chMotDePasse
            //
            this.chMotDePasse.Aide = "8 caractères minimum, dont une lettre et un chiffre";
            this.chMotDePasse.Controls.Add(this.txtMotDePasse);
            this.chMotDePasse.Dock = System.Windows.Forms.DockStyle.Top;
            this.chMotDePasse.Libelle = "Mot de passe provisoire";
            this.chMotDePasse.Name = "chMotDePasse";
            this.chMotDePasse.Size = new System.Drawing.Size(432, 96);
            this.chMotDePasse.TabIndex = 1;
            //
            // txtMotDePasse
            //
            this.txtMotDePasse.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtMotDePasse.Icone = "";
            this.txtMotDePasse.Name = "txtMotDePasse";
            this.txtMotDePasse.Size = new System.Drawing.Size(432, 42);
            this.txtMotDePasse.TabIndex = 0;
            //
            // DialogueMotDePasseProvisoire
            //
            this.AcceptButton = this.btnAppliquer;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnAnnuler;
            this.ClientSize = new System.Drawing.Size(480, 354);
            this.Controls.Add(this.panCorps);
            this.Controls.Add(this.pied);
            this.Controls.Add(this.enTete);
            this.Name = "DialogueMotDePasseProvisoire";
            this.Text = "Mot de passe provisoire";
            this.enTete.ResumeLayout(false);
            this.pied.ResumeLayout(false);
            this.chMotDePasse.ResumeLayout(false);
            this.panCorps.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private GestionStock.Ui.Controles.EnTeteDialogue enTete;
        private GestionStock.Ui.Controles.BoutonIcone btnFermer;
        private GestionStock.Ui.Controles.PiedDialogue pied;
        private GestionStock.Ui.Controles.BoutonModerne btnGenerer;
        private GestionStock.Ui.Controles.BoutonModerne btnAppliquer;
        private System.Windows.Forms.Panel panEspace;
        private GestionStock.Ui.Controles.BoutonModerne btnAnnuler;
        private System.Windows.Forms.Panel panCorps;
        private GestionStock.Ui.Controles.Bandeau bandeauInfo;
        private GestionStock.Ui.Controles.ChampFormulaire chMotDePasse;
        private GestionStock.Ui.Controles.ChampTexte txtMotDePasse;
    }
}
