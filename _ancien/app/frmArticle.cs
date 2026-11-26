using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace sln_prj_gest_stock
{
    public partial class frmArticle : Form
    {
        public frmArticle()
        {
            InitializeComponent();
        }

        private void frmArticle_Load(object sender, EventArgs e)
        {
            ChargerCasiers();
            ChargerArticles();
        }

        private void ChargerCasiers()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery("SELECT code_casier FROM dbo.casier ORDER BY code_casier;");
                cmbCasier.DataSource = dt;
                cmbCasier.DisplayMember = "code_casier";
                cmbCasier.ValueMember = "code_casier";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur chargement des casiers : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerArticles()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteStoredProcedure("usp_article_lire");
                dgvArticles.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur chargement des articles : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvArticles_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvArticles.SelectedRows.Count == 0) return;

            DataGridViewRow row = dgvArticles.SelectedRows[0];
            txtRefConstructeur.Text = row.Cells["reference_constructeur"]?.Value?.ToString() ?? "";
            txtRefFinanciere.Text = row.Cells["reference_suite_financiere"]?.Value?.ToString() ?? "";
            txtDesignation.Text = row.Cells["designation"]?.Value?.ToString() ?? "";
            cmbCasier.SelectedValue = row.Cells["code_casier"]?.Value?.ToString() ?? "";
            txtPrixUnitaire.Text = row.Cells["prix_unitaire"]?.Value?.ToString() ?? "0";
            txtStockInitial.Text = row.Cells["stock_initial"]?.Value?.ToString() ?? "0";
            txtStockMini.Text = row.Cells["stock_mini"]?.Value?.ToString() ?? "0";

            txtRefConstructeur.ReadOnly = true;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string refC = txtRefConstructeur.Text.Trim();
            string desig = txtDesignation.Text.Trim();

            if (string.IsNullOrEmpty(refC) || string.IsNullOrEmpty(desig))
            {
                MessageBox.Show("Veuillez remplir au moins la référence constructeur et la désignation.", "Champs requis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrixUnitaire.Text.Trim(), out decimal prix))
                prix = 0;
            if (!int.TryParse(txtStockInitial.Text.Trim(), out int stockInit))
                stockInit = 0;
            if (!int.TryParse(txtStockMini.Text.Trim(), out int stockMini))
                stockMini = 0;

            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@reference_constructeur", refC),
                    new SqlParameter("@reference_suite_financiere", (object?)txtRefFinanciere.Text.Trim() ?? DBNull.Value),
                    new SqlParameter("@designation", desig),
                    new SqlParameter("@code_casier", cmbCasier.SelectedValue?.ToString() ?? ""),
                    new SqlParameter("@prix_unitaire", prix),
                    new SqlParameter("@stock_initial", stockInit),
                    new SqlParameter("@stock_mini", stockMini)
                };

                DatabaseHelper.ExecuteStoredProcedureNonQuery("usp_article_creer", parameters);
                MessageBox.Show("Article enregistré avec succès !", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnAnnuler_Click(sender, e);
                ChargerArticles();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            string refC = txtRefConstructeur.Text.Trim();
            if (string.IsNullOrEmpty(refC))
            {
                MessageBox.Show("Sélectionnez un article à modifier dans la grille.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrixUnitaire.Text.Trim(), out decimal prix))
                prix = 0;
            if (!int.TryParse(txtStockInitial.Text.Trim(), out int stockInit))
                stockInit = 0;
            if (!int.TryParse(txtStockMini.Text.Trim(), out int stockMini))
                stockMini = 0;

            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@reference_constructeur", refC),
                    new SqlParameter("@reference_suite_financiere", (object?)txtRefFinanciere.Text.Trim() ?? DBNull.Value),
                    new SqlParameter("@designation", txtDesignation.Text.Trim()),
                    new SqlParameter("@code_casier", cmbCasier.SelectedValue?.ToString() ?? ""),
                    new SqlParameter("@prix_unitaire", prix),
                    new SqlParameter("@stock_initial", stockInit),
                    new SqlParameter("@stock_mini", stockMini)
                };

                DatabaseHelper.ExecuteStoredProcedureNonQuery("usp_article_modifier", parameters);
                MessageBox.Show("Article modifié avec succès !", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnAnnuler_Click(sender, e);
                ChargerArticles();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la modification : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            string refC = txtRefConstructeur.Text.Trim();
            if (string.IsNullOrEmpty(refC))
            {
                MessageBox.Show("Sélectionnez un article à supprimer dans la grille.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult res = MessageBox.Show("Voulez-vous supprimer l'article " + refC + " ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res != DialogResult.Yes) return;

            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@reference_constructeur", refC)
                };

                DatabaseHelper.ExecuteStoredProcedureNonQuery("usp_article_supprimer", parameters);
                MessageBox.Show("Article supprimé avec succès !", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnAnnuler_Click(sender, e);
                ChargerArticles();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la suppression : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            txtRefConstructeur.Clear();
            txtRefConstructeur.ReadOnly = false;
            txtRefFinanciere.Clear();
            txtDesignation.Clear();
            txtPrixUnitaire.Clear();
            txtStockInitial.Clear();
            txtStockMini.Clear();
            dgvArticles.ClearSelection();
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
