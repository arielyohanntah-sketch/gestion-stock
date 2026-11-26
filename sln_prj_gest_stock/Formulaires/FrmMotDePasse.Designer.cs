// =====================================================================
//  Fichier : Formulaires/FrmMotDePasse.Designer.cs
//  Rôle    : Disposition visuelle de l'écran de changement de mot de passe (Concepteur Windows Forms).
//            Contient InitializeComponent() : création et placement des contrôles.
//            Pour modifier l'écran, ouvrir FrmMotDePasse.cs dans le Concepteur (Maj+F7)
//            plutôt que d'éditer ce fichier à la main. La logique est dans FrmMotDePasse.cs.
// =====================================================================

namespace GestionStock.Formulaires
{
    partial class FrmMotDePasse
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
            this.btnValider = new GestionStock.Ui.Controles.BoutonModerne();
            this.panCorps = new System.Windows.Forms.Panel();
            this.bandeauErreur = new GestionStock.Ui.Controles.Bandeau();
            this.regles = new GestionStock.Ui.Controles.ReglesMotDePasse();
            this.chConfirmation = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtConfirmation = new GestionStock.Ui.Controles.ChampTexte();
            this.chNouveau = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtNouveau = new GestionStock.Ui.Controles.ChampTexte();
            this.chAncien = new GestionStock.Ui.Controles.ChampFormulaire();
            this.txtAncien = new GestionStock.Ui.Controles.ChampTexte();
            this.bandeauObligatoire = new GestionStock.Ui.Controles.Bandeau();
            this.enTete.SuspendLayout();
            this.pied.SuspendLayout();
            this.panCorps.SuspendLayout();
            this.chConfirmation.SuspendLayout();
            this.chNouveau.SuspendLayout();
            this.chAncien.SuspendLayout();
            this.SuspendLayout();
            //
            // enTete
            //
            this.enTete.Controls.Add(this.btnFermer);
            this.enTete.Dock = System.Windows.Forms.DockStyle.Top;
            this.enTete.Icone = "";
            this.enTete.Name = "enTete";
            this.enTete.Size = new System.Drawing.Size(500, 84);
            this.enTete.SousTitre = "Compte : identifiant · rôle";
            this.enTete.TabIndex = 0;
            this.enTete.Text = "Changer mon mot de passe";
            //
            // btnFermer
            //
            this.btnFermer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFermer.Location = new System.Drawing.Point(453, 1);
            this.btnFermer.Name = "btnFermer";
            this.btnFermer.Size = new System.Drawing.Size(46, 36);
            this.btnFermer.TabIndex = 0;
            this.btnFermer.Text = "";
            //
            // pied
            //
            this.pied.Controls.Add(this.btnValider);
            this.pied.Controls.Add(this.panEspace);
            this.pied.Controls.Add(this.btnAnnuler);
            this.pied.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pied.Name = "pied";
            this.pied.Size = new System.Drawing.Size(500, 70);
            this.pied.TabIndex = 2;
            //
            // btnAnnuler
            //
            this.btnAnnuler.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnAnnuler.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(150, 40);
            this.btnAnnuler.TabIndex = 1;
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
            // btnValider
            //
            this.btnValider.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnValider.Enabled = false;
            this.btnValider.Icone = "";
            this.btnValider.Name = "btnValider";
            this.btnValider.Size = new System.Drawing.Size(130, 40);
            this.btnValider.TabIndex = 0;
            this.btnValider.Text = "Valider";
            //
            // panCorps
            //
            this.panCorps.Controls.Add(this.bandeauErreur);
            this.panCorps.Controls.Add(this.regles);
            this.panCorps.Controls.Add(this.chConfirmation);
            this.panCorps.Controls.Add(this.chNouveau);
            this.panCorps.Controls.Add(this.chAncien);
            this.panCorps.Controls.Add(this.bandeauObligatoire);
            this.panCorps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panCorps.Name = "panCorps";
            this.panCorps.Padding = new System.Windows.Forms.Padding(24, 20, 24, 8);
            this.panCorps.Size = new System.Drawing.Size(500, 438);
            this.panCorps.TabIndex = 1;
            //
            // bandeauObligatoire
            //
            this.bandeauObligatoire.Dock = System.Windows.Forms.DockStyle.Top;
            this.bandeauObligatoire.EspaceBas = 16;
            this.bandeauObligatoire.Message = "Vous utilisez un mot de passe provisoire. Pour sécuriser votre compte, choisissez un mot de passe personnel avant de continuer.";
            this.bandeauObligatoire.Name = "bandeauObligatoire";
            this.bandeauObligatoire.Size = new System.Drawing.Size(452, 76);
            this.bandeauObligatoire.TabIndex = 0;
            //
            // chAncien
            //
            this.chAncien.Controls.Add(this.txtAncien);
            this.chAncien.Dock = System.Windows.Forms.DockStyle.Top;
            this.chAncien.Libelle = "Mot de passe actuel";
            this.chAncien.Name = "chAncien";
            this.chAncien.Size = new System.Drawing.Size(452, 78);
            this.chAncien.TabIndex = 1;
            //
            // txtAncien
            //
            this.txtAncien.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtAncien.Icone = "";
            this.txtAncien.MotDePasse = true;
            this.txtAncien.Name = "txtAncien";
            this.txtAncien.Size = new System.Drawing.Size(452, 42);
            this.txtAncien.TabIndex = 0;
            //
            // chNouveau
            //
            this.chNouveau.Controls.Add(this.txtNouveau);
            this.chNouveau.Dock = System.Windows.Forms.DockStyle.Top;
            this.chNouveau.Libelle = "Nouveau mot de passe";
            this.chNouveau.Name = "chNouveau";
            this.chNouveau.Size = new System.Drawing.Size(452, 78);
            this.chNouveau.TabIndex = 2;
            //
            // txtNouveau
            //
            this.txtNouveau.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtNouveau.Icone = "";
            this.txtNouveau.MotDePasse = true;
            this.txtNouveau.Name = "txtNouveau";
            this.txtNouveau.Size = new System.Drawing.Size(452, 42);
            this.txtNouveau.TabIndex = 0;
            //
            // chConfirmation
            //
            this.chConfirmation.Controls.Add(this.txtConfirmation);
            this.chConfirmation.Dock = System.Windows.Forms.DockStyle.Top;
            this.chConfirmation.Libelle = "Confirmer le nouveau mot de passe";
            this.chConfirmation.Name = "chConfirmation";
            this.chConfirmation.Size = new System.Drawing.Size(452, 78);
            this.chConfirmation.TabIndex = 3;
            //
            // txtConfirmation
            //
            this.txtConfirmation.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtConfirmation.Icone = "";
            this.txtConfirmation.MotDePasse = true;
            this.txtConfirmation.Name = "txtConfirmation";
            this.txtConfirmation.Size = new System.Drawing.Size(452, 42);
            this.txtConfirmation.TabIndex = 0;
            //
            // regles
            //
            this.regles.Dock = System.Windows.Forms.DockStyle.Top;
            this.regles.Name = "regles";
            this.regles.Size = new System.Drawing.Size(452, 104);
            this.regles.TabIndex = 4;
            //
            // bandeauErreur
            //
            this.bandeauErreur.Dock = System.Windows.Forms.DockStyle.Top;
            this.bandeauErreur.Message = "Message d\'erreur";
            this.bandeauErreur.Name = "bandeauErreur";
            this.bandeauErreur.Size = new System.Drawing.Size(452, 56);
            this.bandeauErreur.TabIndex = 5;
            this.bandeauErreur.Visible = false;
            //
            // FrmMotDePasse
            //
            this.AcceptButton = this.btnValider;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnAnnuler;
            this.ClientSize = new System.Drawing.Size(500, 592);
            this.Controls.Add(this.panCorps);
            this.Controls.Add(this.pied);
            this.Controls.Add(this.enTete);
            this.Name = "FrmMotDePasse";
            this.Text = "Mot de passe";
            this.enTete.ResumeLayout(false);
            this.pied.ResumeLayout(false);
            this.chConfirmation.ResumeLayout(false);
            this.chNouveau.ResumeLayout(false);
            this.chAncien.ResumeLayout(false);
            this.panCorps.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private GestionStock.Ui.Controles.EnTeteDialogue enTete;
        private GestionStock.Ui.Controles.BoutonIcone btnFermer;
        private GestionStock.Ui.Controles.PiedDialogue pied;
        private GestionStock.Ui.Controles.BoutonModerne btnAnnuler;
        private System.Windows.Forms.Panel panEspace;
        private GestionStock.Ui.Controles.BoutonModerne btnValider;
        private System.Windows.Forms.Panel panCorps;
        private GestionStock.Ui.Controles.Bandeau bandeauObligatoire;
        private GestionStock.Ui.Controles.ChampFormulaire chAncien;
        private GestionStock.Ui.Controles.ChampTexte txtAncien;
        private GestionStock.Ui.Controles.ChampFormulaire chNouveau;
        private GestionStock.Ui.Controles.ChampTexte txtNouveau;
        private GestionStock.Ui.Controles.ChampFormulaire chConfirmation;
        private GestionStock.Ui.Controles.ChampTexte txtConfirmation;
        private GestionStock.Ui.Controles.ReglesMotDePasse regles;
        private GestionStock.Ui.Controles.Bandeau bandeauErreur;
    }
}
