using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace sln_prj_gest_stock
{
    public partial class frmEntree : Form
    {
        public frmEntree()
        {
            InitializeComponent();
        }

        private void frmEntree_Load(object sender, EventArgs e)
        {
            ChargerListes();
            ChargerJournal();
        }

        private void ChargerListes()
        {
            try
            {
                DataTable dtArt = DatabaseHelper.ExecuteQuery(
                    "SELECT reference_constructeur, reference_constructeur + ' - ' + designation AS affichage FROM dbo.article ORDER BY reference_constructeur;");
                cmbArticle.DataSource = dtArt;
                cmbArticle.DisplayMember = "affichage";
                cmbArticle.ValueMember = "reference_constructeur";

                DataTable dtFourn = DatabaseHelper.ExecuteQuery(
                    "SELECT code_fournisseur, nom_fournisseur FROM dbo.fournisseur ORDER BY nom_fournisseur;");
                cmbFournisseur.DataSource = dtFourn;
                cmbFournisseur.DisplayMember = "nom_fournisseur";
                cmbFournisseur.ValueMember = "code_fournisseur";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des listes : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChargerJournal()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    "SELECT id_entree, date_entree, reference_constructeur, designation, nom_fournisseur, quantite_commandee, quantite_recue, dossier, saisie_cfm, saisie_brm FROM dbo.v_journal_entrees ORDER BY date_entree DESC, id_entree DESC;");
                dgvEntrees.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement du journal : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string? refC = cmbArticle.SelectedValue?.ToString();
            string? fourn = cmbFournisseur.SelectedValue?.ToString();

            if (string.IsNullOrEmpty(refC) || string.IsNullOrEmpty(fourn))
            {
                MessageBox.Show("Veuillez sélectionner un article et un fournisseur.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtQteCmd.Text.Trim(), out int qteCmd) || qteCmd <= 0)
                qteCmd = 1;

            if (!int.TryParse(txtQteRecue.Text.Trim(), out int qteRec) || qteRec <= 0)
            {
                MessageBox.Show("Veuillez indiquer une quantité reçue valide (> 0).", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlParameter pId = new SqlParameter("@id_entree", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@reference_constructeur", refC),
                    new SqlParameter("@code_fournisseur", fourn),
                    new SqlParameter("@quantite_commandee", qteCmd),
                    new SqlParameter("@quantite_recue", qteRec),
                    new SqlParameter("@date_entree", dtpDate.Value.Date),
                    new SqlParameter("@dossier", (object?)txtDossier.Text.Trim() ?? DBNull.Value),
                    new SqlParameter("@saisie_cfm", (object?)txtCFM.Text.Trim() ?? DBNull.Value),
                    new SqlParameter("@saisie_brm", (object?)txtBRM.Text.Trim() ?? DBNull.Value),
                    pId
                };

                DatabaseHelper.ExecuteStoredProcedureNonQuery("usp_entree_creer", parameters);
                MessageBox.Show("Entrée de stock enregistrée avec succès !", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnAnnuler_Click(sender, e);
                ChargerJournal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'enregistrement : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            txtQteCmd.Clear();
            txtQteRecue.Clear();
            txtDossier.Clear();
            txtCFM.Clear();
            txtBRM.Clear();
            dtpDate.Value = DateTime.Now;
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
