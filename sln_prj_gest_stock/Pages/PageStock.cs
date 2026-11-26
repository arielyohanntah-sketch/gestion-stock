// =====================================================================
//  Fichier : Pages/PageStock.cs
//  Rôle    : Logique de l'écran « État du stock » : lecture de v_stock,
//            indicateurs par statut, filtres et export CSV.
// =====================================================================

using System.Data;
using GestionStock.Data;
using GestionStock.Ui;
using GestionStock.Ui.Controles;

namespace GestionStock.Pages;

/// <summary>État du stock : stock final, statut, valeur ; filtres et export. (Disposition : PageStock.Designer.cs)</summary>
public partial class PageStock : PageBase
{
    private DataTable _donnees = new();

    // Constructeur : crée les contrôles (InitializeComponent) puis branche les événements.
    public PageStock()
    {
        InitializeComponent();
        grille.Badge("alerte_stock", Pastilles.Statut, Pastilles.LibelleStatut);
        grille.CouleurTexte("stock_final", v => v is int n && n <= 0 ? Theme.Danger : null);

        kpiCommander.Click += (_, _) => onglets.Selection = 1;
        kpiRuptures.Click += (_, _) => onglets.Selection = 2;
        kpiOk.Click += (_, _) => onglets.Selection = 3;
        onglets.SelectionChangee += (_, _) => Filtrer();
        txtRecherche.TextChanged += (_, _) => Filtrer();
        btnExporter.Click += (_, _) => grille.ExporterCsv(FindForm()!, "etat_stock");
    }

    public override string Titre => "État du stock";
    public override string SousTitre => "Stock final = stock initial + entrées − sorties · statut calculé par rapport au stock minimum";
    public override string Icone => Icones.Stock;

    // Recharge les données depuis la base (à l'affichage de la page et par F5).
    public override void Rafraichir()
    {
        _donnees = Db.Requete("SELECT * FROM dbo.v_stock ORDER BY reference_constructeur");
        grille.DataSource = _donnees;
        grille.Colonnes(
            new Col("reference_constructeur", "Réf. constructeur", Poids: 90),
            new Col("reference_suite_financiere", "Réf. SF", Poids: 60),
            new Col("designation", "Désignation", Poids: 150),
            new Col("code_casier", "Casier", Poids: 55),
            new Col("stock_initial", "Initial", "N0", 55, DataGridViewContentAlignment.MiddleRight),
            new Col("total_entrees", "Entrées", "N0", 55, DataGridViewContentAlignment.MiddleRight),
            new Col("total_sorties", "Sorties", "N0", 55, DataGridViewContentAlignment.MiddleRight),
            new Col("stock_final", "Stock final", "N0", 65, DataGridViewContentAlignment.MiddleRight),
            new Col("stock_mini", "Mini", "N0", 45, DataGridViewContentAlignment.MiddleRight),
            new Col("prix_unitaire", "Prix U.", "#,##0.00 €", 65, DataGridViewContentAlignment.MiddleRight),
            new Col("valeur_stock", "Valeur", "#,##0.00 €", 75, DataGridViewContentAlignment.MiddleRight),
            new Col("alerte_stock", "Statut", Poids: 85));

        int nb(string s) => _donnees.Rows.Cast<DataRow>().Count(r => (string)r["alerte_stock"] == s);
        decimal valeur = _donnees.Rows.Cast<DataRow>().Sum(r => (decimal)r["valeur_stock"]);
        kpiValeur.Definir($"{valeur:N2} €", $"{_donnees.Rows.Count} articles en catalogue");
        kpiOk.Definir(nb("OK").ToString(), "au-dessus du stock minimum");
        kpiCommander.Definir(nb("A COMMANDER").ToString(), "stock ≤ stock minimum");
        kpiRuptures.Definir(nb("RUPTURE").ToString(), "plus aucune pièce disponible");
        Filtrer();
    }

    // Applique la recherche / les filtres à la liste affichée, sans relire la base.
    private void Filtrer()
    {
        var filtres = new List<string>();
        string statut = onglets.Selection switch { 1 => "A COMMANDER", 2 => "RUPTURE", 3 => "OK", _ => "" };
        if (statut.Length > 0) filtres.Add($"alerte_stock = '{statut}'");
        string texte = Grille.FiltreTexte(txtRecherche.Text, "reference_constructeur", "reference_suite_financiere", "designation", "code_casier");
        if (texte.Length > 0) filtres.Add(texte);
        _donnees.DefaultView.RowFilter = string.Join(" AND ", filtres);
        lblCompteur.Text = Compteur(_donnees.DefaultView.Count, _donnees.Rows.Count, "article");
    }
}
