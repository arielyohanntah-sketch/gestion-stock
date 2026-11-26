// =====================================================================
//  Fichier : Pages/PageArticles.cs
//  Rôle    : Logique de la gestion des articles (création, modification, suppression)
//            via les procédures usp_article_*.
// =====================================================================

using System.Data;
using GestionStock.Data;
using GestionStock.Ui;
using GestionStock.Ui.Controles;

namespace GestionStock.Pages;

/// <summary>Base article : création, modification et suppression des pièces. (Disposition : PageArticles.Designer.cs)</summary>
public partial class PageArticles : PageBase
{
    private DataTable _donnees = new();
    private string? _cleEnCours;

    // Constructeur : crée les contrôles (InitializeComponent) puis branche les événements.
    public PageArticles()
    {
        InitializeComponent();
        grille.Badge("alerte_stock", Pastilles.Statut, Pastilles.LibelleStatut);
        grille.SelectionChanged += (_, _) => Charger(grille.LigneSelectionnee);
        txtRecherche.TextChanged += (_, _) => Filtrer();
        btnNouveau.Click += (_, _) => Vider();
        btnAnnuler.Click += (_, _) => Vider();
        btnEnregistrer.Click += (_, _) => Enregistrer();
        btnSupprimer.Click += (_, _) => Supprimer();
        Vider();
    }

    public override string Titre => "Articles";
    public override string SousTitre => "Base article : référence constructeur, référence suite financière, casier et seuils";
    public override string Icone => Icones.Article;

    // Recharge les données depuis la base (à l'affichage de la page et par F5).
    public override void Rafraichir()
    {
        lstCasier.Liste.DataSource = Db.Procedure("dbo.usp_casier_lire");
        lstCasier.Liste.DisplayMember = "code_casier";
        lstCasier.Liste.ValueMember = "code_casier";

        string? cle = _cleEnCours;
        _donnees = Db.Procedure("dbo.usp_article_lire");
        grille.DataSource = _donnees;
        grille.Colonnes(
            new Col("reference_constructeur", "Réf. constructeur", Poids: 95),
            new Col("reference_suite_financiere", "Réf. SF", Poids: 60),
            new Col("designation", "Désignation", Poids: 150),
            new Col("code_casier", "Casier", Poids: 55),
            new Col("prix_unitaire", "Prix U.", "#,##0.00 €", 70, DataGridViewContentAlignment.MiddleRight),
            new Col("stock_final", "Stock", "N0", 50, DataGridViewContentAlignment.MiddleRight),
            new Col("alerte_stock", "Statut", Poids: 85));
        Filtrer();
        if (!grille.Selectionner("reference_constructeur", cle)) Vider();
    }

    // Applique la recherche / les filtres à la liste affichée, sans relire la base.
    private void Filtrer()
    {
        _donnees.DefaultView.RowFilter = Grille.FiltreTexte(txtRecherche.Text,
            "reference_constructeur", "reference_suite_financiere", "designation", "code_casier");
        lblCompteur.Text = Compteur(_donnees.DefaultView.Count, _donnees.Rows.Count, "article");
    }

    // Remplit la fiche de droite avec la ligne choisie dans la grille : mode « modification ».
    private void Charger(DataRow? r)
    {
        if (r == null) return;
        _cleEnCours = (string)r["reference_constructeur"];
        txtRefC.Text = _cleEnCours;
        txtRefC.LectureSeule = true;
        txtRefSf.Text = (string)r["reference_suite_financiere"];
        txtDesignation.Text = (string)r["designation"];
        lstCasier.Liste.SelectedValue = r["code_casier"];
        txtPrix.Text = ((decimal)r["prix_unitaire"]).ToString("0.00");
        txtStockInitial.Text = r["stock_initial"].ToString();
        txtStockMini.Text = r["stock_mini"].ToString();
        btnSupprimer.Visible = true;
        bandeau.Visible = false;
        lblTitreFiche.Text = "Modifier l'article";
        lblSousTitreFiche.Text = $"Stock actuel : {r["stock_final"]} · {Pastilles.LibelleStatut((string)r["alerte_stock"])}";
    }

    // Remet la fiche à zéro : mode « création ».
    private void Vider()
    {
        _cleEnCours = null;
        grille.ClearSelection();
        foreach (var c in new[] { txtRefC, txtRefSf, txtDesignation, txtPrix, txtStockInitial, txtStockMini }) { c.Text = ""; c.Erreur = false; }
        txtRefC.LectureSeule = false;
        if (lstCasier.Liste.Items.Count > 0) lstCasier.Liste.SelectedIndex = 0;
        btnSupprimer.Visible = false;
        bandeau.Visible = false;
        lblTitreFiche.Text = "Nouvel article";
        lblSousTitreFiche.Text = "Les champs marqués * sont obligatoires";
    }

    // Contrôle la saisie, puis appelle la procédure de création ou de modification.
    private void Enregistrer()
    {
        bool ok = true;
        foreach (var c in new[] { txtRefC, txtRefSf, txtDesignation })
            if (string.IsNullOrWhiteSpace(c.Text)) { c.Erreur = true; ok = false; }
        decimal prix = 0;
        if (txtPrix.Text.Trim().Length > 0 && !txtPrix.EstDecimalValide(out prix)) { txtPrix.Erreur = true; ok = false; }
        if (lstCasier.Liste.SelectedValue == null) { lstCasier.Erreur = true; ok = false; }
        if (!ok) { bandeau.Alerte("Complétez les champs obligatoires (en rouge)."); return; }

        var p = new[]
        {
            Db.P("@reference_constructeur", txtRefC.Text),
            Db.P("@reference_suite_financiere", txtRefSf.Text),
            Db.P("@designation", txtDesignation.Text),
            Db.P("@code_casier", lstCasier.Liste.SelectedValue),
            Db.P("@prix_unitaire", prix),
            Db.P("@stock_initial", txtStockInitial.Entier),
            Db.P("@stock_mini", txtStockMini.Entier)
        };
        bool creation = _cleEnCours == null;
        if (!Essayer(() => Db.Action(creation ? "dbo.usp_article_creer" : "dbo.usp_article_modifier", p))) return;

        _cleEnCours = txtRefC.Text.Trim();
        Notifier(creation ? $"Article {_cleEnCours} créé." : $"Article {_cleEnCours} modifié.");
        Rafraichir();
    }

    // Demande confirmation, puis appelle la procédure de suppression (la base refuse si l'élément est utilisé).
    private void Supprimer()
    {
        if (_cleEnCours == null) return;
        if (!Confirmer("Supprimer l'article", $"L'article {_cleEnCours} sera définitivement supprimé. Cette action est impossible s'il a déjà des entrées ou des sorties.")) return;
        string cle = _cleEnCours;
        if (!Essayer(() => Db.Action("dbo.usp_article_supprimer", Db.P("@reference_constructeur", cle)))) return;
        _cleEnCours = null;
        Notifier($"Article {cle} supprimé.");
        Rafraichir();
    }
}
