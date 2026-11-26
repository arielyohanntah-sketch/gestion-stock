// =====================================================================
//  Fichier : Pages/PageMouvements.cs
//  Rôle    : Logique de l'historique : appel de usp_mouvements_lire avec
//            les filtres de période, de type et de texte.
// =====================================================================

using System.Data;
using GestionStock.Data;
using GestionStock.Ui;
using GestionStock.Ui.Controles;

namespace GestionStock.Pages;

/// <summary>Historique unifié des entrées et sorties, filtrable par période, type et texte.
/// (Disposition : PageMouvements.Designer.cs)</summary>
public partial class PageMouvements : PageBase
{
    private readonly System.Windows.Forms.Timer _minuterie = new() { Interval = 350 };
    private bool _pret;

    // Constructeur : crée les contrôles (InitializeComponent) puis branche les événements.
    public PageMouvements()
    {
        InitializeComponent();
        dateDebut.Valeur = DateTime.Today.AddMonths(-6);
        dateFin.Valeur = DateTime.Today;

        grille.Badge("type_mouvement", Pastilles.Mouvement, Pastilles.LibelleMouvement);
        grille.CouleurTexte("variation_stock", v => v is int n ? (n >= 0 ? Theme.Succes : Theme.Danger) : null);

        dateDebut.Date.ValueChanged += (_, _) => { if (_pret) Rafraichir(); };
        dateFin.Date.ValueChanged += (_, _) => { if (_pret) Rafraichir(); };
        ongletsType.SelectionChangee += (_, _) => Rafraichir();
        _minuterie.Tick += (_, _) => { _minuterie.Stop(); Rafraichir(); };
        txtRecherche.TextChanged += (_, _) => { _minuterie.Stop(); _minuterie.Start(); };
        btnExporter.Click += (_, _) => grille.ExporterCsv(FindForm()!, "mouvements");
    }

    public override string Titre => "Historique des mouvements";
    public override string SousTitre => "Toutes les entrées fournisseurs et sorties vers les dépôts";
    public override string Icone => Icones.Historique;

    // Recharge les données depuis la base (à l'affichage de la page et par F5).
    public override void Rafraichir()
    {
        _pret = true;
        string? type = ongletsType.Selection switch { 1 => "ENTREE", 2 => "SORTIE", _ => null };
        var dt = Db.Procedure("dbo.usp_mouvements_lire",
            Db.P("@date_debut", dateDebut.Valeur.Date),
            Db.P("@date_fin", dateFin.Valeur.Date),
            Db.P("@type", type),
            Db.P("@recherche", txtRecherche.Text));
        grille.DataSource = dt;
        grille.Colonnes(
            new Col("type_mouvement", "Type", Poids: 60),
            new Col("date_mouvement", "Date", "dd/MM/yyyy", 60),
            new Col("reference_constructeur", "Référence", Poids: 70),
            new Col("designation", "Désignation", Poids: 130),
            new Col("tiers", "Fournisseur / Dépôt", Poids: 100),
            new Col("variation_stock", "Variation", "+#,##0;-#,##0;0", 55, DataGridViewContentAlignment.MiddleRight),
            new Col("document", "Document", Poids: 85),
            new Col("saisi_par", "Saisi par", Poids: 60));

        int entrees = dt.Rows.Cast<DataRow>().Where(r => (string)r["type_mouvement"] == "ENTREE").Sum(r => (int)r["quantite"]);
        int sorties = dt.Rows.Cast<DataRow>().Where(r => (string)r["type_mouvement"] == "SORTIE").Sum(r => (int)r["quantite"]);
        lblResume.Text = $"{dt.Rows.Count} mouvements   ·   {entrees:N0} pièces entrées   ·   {sorties:N0} pièces sorties   ·   solde {entrees - sorties:+#,##0;-#,##0;0}";
    }
}
