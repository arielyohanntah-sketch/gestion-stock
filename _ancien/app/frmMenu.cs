using System;
using System.Windows.Forms;

namespace sln_prj_gest_stock
{
    public partial class frmMenu : Form
    {
        public frmMenu()
        {
            InitializeComponent();
        }

        private void btnArticles_Click(object sender, EventArgs e)
        {
            frmArticle f = new frmArticle();
            f.ShowDialog();
        }

        private void btnEntrees_Click(object sender, EventArgs e)
        {
            frmEntree f = new frmEntree();
            f.ShowDialog();
        }

        private void btnSorties_Click(object sender, EventArgs e)
        {
            frmSortie f = new frmSortie();
            f.ShowDialog();
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            frmStock f = new frmStock();
            f.ShowDialog();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sélectionnez une option dans le menu ci-dessus.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnFermer_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            DialogResult res = MessageBox.Show("Voulez-vous vraiment quitter l'application ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
