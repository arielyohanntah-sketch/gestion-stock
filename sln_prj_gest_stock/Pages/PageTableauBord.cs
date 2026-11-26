// =====================================================================
//  Fichier : Pages/PageTableauBord.cs
//  Rôle    : Logique du tableau de bord : indicateurs (v_tableau_bord),
//            graphique mensuel, articles à réapprovisionner, derniers mouvements.
// =====================================================================

using System.ComponentModel;
using System.Data;
using System.Globalization;
using GestionStock.Data;
using GestionStock.Securite;
using GestionStock.Ui;
using GestionStock.Ui.Controles;

namespace GestionStock.Pages;

/// <summary>Vue d'ensemble : indicateurs clés, mouvements mensuels, alertes et derniers mouvements.
/// (Disposition : PageTableauBord.Designer.cs)</summary>
public partial class PageTableauBord : PageBase
{
    /// <summary>Navigation vers une autre page (fournie par la fenêtre principale).</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Action<string>? Naviguer { get; set; }

    // Constructeur : crée les contrôles (InitializeComponent) puis branche les événements.
    public PageTableauBord()
    {
        InitializeComponent();
        grilleAlertes.Badge("alerte_stock", Pastilles.Statut, Pastilles.LibelleStatut);
        grilleMouvements.Badge("type_mouvement", Pastilles.Mouvement, Pastilles.LibelleMouvement);
        grilleMouvements.CouleurTexte("variation_stock", v => v is int n ? (n >= 0 ? Theme.Succes : Theme.Danger) : null);
        kpiAlertes.Click += (_, _) => Naviguer?.Invoke("État du stock");
        lnkHistorique.LinkClicked += (_, _) => Naviguer?.Invoke("Historique");
    }

    public override string Titre => "Tableau de bord";
    public override string SousTitre => "Vue d'ensemble du magasin en temps réel";
    public override string Icone => Icones.TableauBord;

    // Recharge les données depuis la base (à l'affichage de la page et par F5).
    public override void Rafraichir()
    {
        lblSalutation.Text = $"{(DateTime.Now.Hour < 18 ? "Bonjour" : "Bonsoir")} {Session.Prenom}, voici l'état du magasin aujourd'hui.";

        DataRow k = Db.Requete("SELECT * FROM dbo.v_tableau_bord").Rows[0];
        int aCommander = (int)k["nb_a_commander"];
        int ruptures = (int)k["nb_ruptures"];
        kpiValeur.Definir($"{(decimal)k["valeur_totale_stock"]:N2} €", $"{(int)k["quantite_totale_stock"]:N0} pièces en magasin");
        kpiArticles.Definir(((int)k["nb_articles"]).ToString("N0"), $"{k["nb_fournisseurs"]} fournisseurs · {k["nb_depots"]} dépôts clients");
        kpiAlertes.Definir((aCommander + ruptures).ToString("N0"),
            ruptures > 0 ? $"dont {ruptures} en rupture · cliquer pour voir" : "articles à commander · cliquer pour voir",
            ruptures > 0 ? Theme.Danger : aCommander > 0 ? Theme.Alerte : Theme.Succes);
        string taux = k["taux_service_depots"] is decimal t ? $"{t:N1} %" : "—";
        string tauxF = k["taux_livraison_fournisseurs"] is decimal tf ? $"{tf:N1} %" : "—";
        kpiService.Definir(taux, $"Livraison fournisseurs : {tauxF}");

        var culture = CultureInfo.GetCultureInfo("fr-FR");
        var mois = Db.Procedure("dbo.usp_mouvements_mensuels", Db.P("@nb_mois", 6));
        graphique.Definir(mois.Rows.Cast<DataRow>().Select(r =>
            new GraphiqueBarres.Point(
                culture.TextInfo.ToTitleCase(((DateTime)r["mois"]).ToString("MMM yy", culture).Replace(".", "")),
                (int)r["total_entrees"], (int)r["total_sorties"])));

        grilleAlertes.DataSource = Db.Requete(
            "SELECT reference_constructeur, designation, stock_final, stock_mini, alerte_stock " +
            "FROM dbo.v_stock WHERE alerte_stock <> N'OK' ORDER BY stock_final - stock_mini, reference_constructeur");
        grilleAlertes.Colonnes(
            new Col("reference_constructeur", "Référence", Poids: 80),
            new Col("designation", "Désignation", Poids: 120),
            new Col("stock_final", "Stock", Poids: 50, Alignement: DataGridViewContentAlignment.MiddleRight),
            new Col("alerte_stock", "Statut", Poids: 90));

        grilleMouvements.DataSource = Db.Requete(
            "SELECT TOP (8) type_mouvement, date_mouvement, reference_constructeur, designation, tiers, variation_stock, document, saisi_par " +
            "FROM dbo.v_mouvements ORDER BY date_mouvement DESC, id_mouvement DESC");
        grilleMouvements.Colonnes(
            new Col("type_mouvement", "Type", Poids: 60),
            new Col("date_mouvement", "Date", "dd/MM/yyyy", 60),
            new Col("reference_constructeur", "Référence", Poids: 70),
            new Col("designation", "Désignation", Poids: 120),
            new Col("tiers", "Fournisseur / Dépôt", Poids: 100),
            new Col("variation_stock", "Quantité", "+#,##0;-#,##0;0", 55, DataGridViewContentAlignment.MiddleRight),
            new Col("document", "Document", Poids: 80),
            new Col("saisi_par", "Saisi par", Poids: 60));
    }
}
