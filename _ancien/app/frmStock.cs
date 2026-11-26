using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace sln_prj_gest_stock
{
    public partial class frmStock : Form
    {
        private DataTable dtStock = new DataTable();
        private bool filtreAlertesSeulement = false;

        public frmStock()
        {
            InitializeComponent();
        }

        private void frmStock_Load(object sender, EventArgs e)
        {
            ChargerStock();
        }

        private void ChargerStock()
        {
            try
            {
                dtStock = DatabaseHelper.ExecuteQuery("SELECT * FROM dbo.v_stock ORDER BY reference_constructeur;");
                dgvStock.DataSource = dtStock;

                // En-têtes conviviaux
                if (dgvStock.Columns["reference_constructeur"] is DataGridViewColumn cRefC)
                    cRefC.HeaderText = "Réf. Constructeur";
                if (dgvStock.Columns["reference_suite_financiere"] is DataGridViewColumn cRefF)
                    cRefF.HeaderText = "Réf. Fin.";
                if (dgvStock.Columns["designation"] is DataGridViewColumn cDesig)
                    cDesig.HeaderText = "Désignation";
                if (dgvStock.Columns["code_casier"] is DataGridViewColumn cCasier)
                    cCasier.HeaderText = "Casier";
                if (dgvStock.Columns["stock_initial"] is DataGridViewColumn cInit)
                    cInit.HeaderText = "Stock Init.";
                if (dgvStock.Columns["total_entrees"] is DataGridViewColumn cEntrees)
                    cEntrees.HeaderText = "Entrées";
                if (dgvStock.Columns["total_sorties"] is DataGridViewColumn cSorties)
                    cSorties.HeaderText = "Sorties";
                if (dgvStock.Columns["stock_final"] is DataGridViewColumn cFinal)
                    cFinal.HeaderText = "Stock Final";
                if (dgvStock.Columns["stock_mini"] is DataGridViewColumn cMini)
                    cMini.HeaderText = "Stock Mini";
                if (dgvStock.Columns["prix_unitaire"] is DataGridViewColumn cPrix)
                {
                    cPrix.HeaderText = "Prix U. (€)";
                    cPrix.DefaultCellStyle.Format = "N2";
                }
                if (dgvStock.Columns["alerte_stock"] is DataGridViewColumn cAlerte)
                    cAlerte.HeaderText = "Statut";
                if (dgvStock.Columns["valeur_stock"] is DataGridViewColumn cValeur)
                {
                    cValeur.HeaderText = "Valeur (€)";
                    cValeur.DefaultCellStyle.Format = "N2";
                }

                // Statistiques
                int nbArticles = dtStock.Rows.Count;
                int nbAlertes = 0;
                foreach (DataRow r in dtStock.Rows)
                {
                    if (r["alerte_stock"]?.ToString()?.Contains("ALERTE") == true)
                        nbAlertes++;
                }

                object? valTotale = DatabaseHelper.ExecuteScalar("SELECT valeur_totale_stock FROM dbo.v_valeur_totale_stock;");
                decimal val = (valTotale != null && valTotale != DBNull.Value) ? Convert.ToDecimal(valTotale) : 0;

                lblStats.Text = $"Total : {nbArticles} articles | Alertes de stock : {nbAlertes} | Valeur totale : {val:N2} €";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement de l'état du stock : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            AppliquerFiltre();
        }

        private void btnFiltrerAlertes_Click(object sender, EventArgs e)
        {
            filtreAlertesSeulement = !filtreAlertesSeulement;
            btnRechercher.Text = filtreAlertesSeulement ? "Voir Tout" : "Filtrer Alertes";
            AppliquerFiltre();
        }

        private void AppliquerFiltre()
        {
            if (dtStock == null) return;
            string txt = txtRecherche.Text.Trim().Replace("'", "''");

            string filter = "";
            if (!string.IsNullOrEmpty(txt))
            {
                filter = $"reference_constructeur LIKE '%{txt}%' OR designation LIKE '%{txt}%' OR code_casier LIKE '%{txt}%'";
            }

            if (filtreAlertesSeulement)
            {
                if (!string.IsNullOrEmpty(filter))
                    filter += " AND ";
                filter += "alerte_stock LIKE '%ALERTE%'";
            }

            dtStock.DefaultView.RowFilter = filter;
        }

        private void dgvStock_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvStock.Rows.Count) return;

            DataGridViewRow row = dgvStock.Rows[e.RowIndex];
            string? statut = row.Cells["alerte_stock"]?.Value?.ToString();

            if (statut != null && statut.Contains("ALERTE"))
            {
                if (dgvStock.Columns[e.ColumnIndex].Name == "alerte_stock" || dgvStock.Columns[e.ColumnIndex].Name == "stock_final")
                {
                    e.CellStyle.ForeColor = Color.Red;
                    e.CellStyle.Font = new Font(dgvStock.Font, FontStyle.Bold);
                }
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            txtRecherche.Clear();
            filtreAlertesSeulement = false;
            btnRechercher.Text = "Filtrer Alertes";
            ChargerStock();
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
