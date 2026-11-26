// =====================================================================
//  Fichier : Ui/Boite.Designer.cs
//  Rôle    : Disposition visuelle de la boîte de message (Concepteur Windows Forms).
//            Contient InitializeComponent() : création et placement des contrôles.
//            Pour modifier l'écran, ouvrir Boite.cs dans le Concepteur (Maj+F7)
//            plutôt que d'éditer ce fichier à la main. La logique est dans Boite.cs.
// =====================================================================

namespace GestionStock.Ui
{
    partial class Boite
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
            this.corps = new GestionStock.Ui.Controles.CorpsMessage();
            this.pied = new GestionStock.Ui.Controles.PiedDialogue();
            this.btnOk = new GestionStock.Ui.Controles.BoutonModerne();
            this.panEspace = new System.Windows.Forms.Panel();
            this.btnAnnuler = new GestionStock.Ui.Controles.BoutonModerne();
            this.pied.SuspendLayout();
            this.SuspendLayout();
            //
            // corps
            //
            this.corps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.corps.Name = "corps";
            this.corps.Size = new System.Drawing.Size(460, 142);
            this.corps.TabIndex = 0;
            //
            // pied
            //
            this.pied.Controls.Add(this.btnOk);
            this.pied.Controls.Add(this.panEspace);
            this.pied.Controls.Add(this.btnAnnuler);
            this.pied.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pied.Name = "pied";
            this.pied.Padding = new System.Windows.Forms.Padding(0, 14, 20, 14);
            this.pied.Size = new System.Drawing.Size(460, 68);
            this.pied.TabIndex = 1;
            //
            // btnOk
            //
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(120, 40);
            this.btnOk.TabIndex = 0;
            this.btnOk.Text = "Confirmer";
            //
            // panEspace
            //
            this.panEspace.Dock = System.Windows.Forms.DockStyle.Right;
            this.panEspace.Name = "panEspace";
            this.panEspace.Size = new System.Drawing.Size(10, 40);
            this.panEspace.TabIndex = 2;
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
            // Boite
            //
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.btnAnnuler;
            this.ClientSize = new System.Drawing.Size(460, 210);
            this.Controls.Add(this.corps);
            this.Controls.Add(this.pied);
            this.Name = "Boite";
            this.Text = "Message";
            this.pied.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private GestionStock.Ui.Controles.CorpsMessage corps;
        private GestionStock.Ui.Controles.PiedDialogue pied;
        private GestionStock.Ui.Controles.BoutonModerne btnOk;
        private System.Windows.Forms.Panel panEspace;
        private GestionStock.Ui.Controles.BoutonModerne btnAnnuler;
    }
}
