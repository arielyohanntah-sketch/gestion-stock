using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace sln_prj_gest_stock
{
    public partial class frmSortie : Form
    {
        public frmSortie()
        {
            InitializeComponent();
        }

        private void frmSortie_Load(object sender, EventArgs e)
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

                DataTable dtDepot = DatabaseHelper.ExecuteQuery(
                    "SELECT id_depot, nom_depot FROM dbo.depot ORDER BY nom_depot;");
                cmbDepot.DataSource = dtDepot;
                cmbDepot.DisplayMember = "nom_depot";
                cmbDepot.ValueMember = "id_depot";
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
                    "SELECT id_sortie, date_sortie, reference_constructeur, designation, depot_demandeur, quantite_demandee, quantite_sortie, numero_transfert_log, numeros_vehicules FROM dbo.v_journal_sorties ORDER BY date_sortie DESC, id_sortie DESC;");
                dgvSorties.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement du journal : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            string? refC = cmbArticle.SelectedValue?.ToString();
            if (cmbDepot.SelectedValue == null)
            {
                MessageBox.Show("Veuillez sélectionner un dépôt demandeur.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int idDepot = Convert.ToInt32(cmbDepot.SelectedValue);

            if (string.IsNullOrEmpty(refC))
            {
                MessageBox.Show("Veuillez sélectionner un article.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtQteDmd.Text.Trim(), out int qteDmd) || qteDmd <= 0)
                qteDmd = 1;

            if (!int.TryParse(txtQteSortie.Text.Trim(), out int qteSortie) || qteSortie <= 0)
            {
                MessageBox.Show("Veuillez indiquer une quantité sortie valide (> 0).", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SqlParameter pId = new SqlParameter("@id_sortie", SqlDbType.Int) { Direction = ParameterDirection.Output };
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@reference_constructeur", refC),
                    new SqlParameter("@id_depot", idDepot),
                    new SqlParameter("@quantite_demandee", qteDmd),
                    new SqlParameter("@quantite_sortie", qteSortie),
                    new SqlParameter("@date_sortie", dtpDate.Value.Date),
                    new SqlParameter("@numero_transfert_log", (object?)txtTransfert.Text.Trim() ?? DBNull.Value),
                    new SqlParameter("@numeros_vehicules", (object?)txtVehicules.Text.Trim() ?? DBNull.Value),
                    pId
                };

                DatabaseHelper.ExecuteStoredProcedureNonQuery("usp_sortie_creer", parameters);
                MessageBox.Show("Sortie de stock enregistrée avec succès !", "OK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnAnnuler_Click(sender, e);
                ChargerJournal();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 50001)
                {
                    MessageBox.Show("Opération refusée : Le stock actuel est insuffisant pour cette sortie !", "Stock insuffisant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Erreur SQL : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'enregistrement : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            txtQteDmd.Clear();
            txtQteSortie.Clear();
            txtTransfert.Clear();
            txtVehicules.Clear();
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
