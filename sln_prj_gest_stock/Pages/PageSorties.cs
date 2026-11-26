// =====================================================================
//  Fichier : Pages/PageSorties.cs
//  Rôle    : Logique des sorties de stock (livraisons aux dépôts) : contrôle
//            du stock disponible en direct, véhicules concernés, correction, suppression.
// =====================================================================

using System.Data;
using GestionStock.Data;
using GestionStock.Securite;
using GestionStock.Ui;
using GestionStock.Ui.Controles;
using Microsoft.Data.SqlClient;

namespace GestionStock.Pages;

/// <summary>Sorties de stock : livraisons aux dépôts demandeurs, avec véhicules concernés.
/// (Disposition : PageSorties.Designer.cs)</summary>
public partial class PageSorties : PageBase
{
    private readonly SelecteurArticle _article;
    private DataTable _donnees = new();
    private int? _idEnCours;
    private string? _refOrigine;
    private int _qteOrigine;

    // Constructeur : crée les contrôles (InitializeComponent) puis branche les événements.
    public PageSorties()
    {
        InitializeComponent();
        _article = new SelecteurArticle(lstArticle, lblInfoArticle);

        _article.ArticleChange += (_, _) => Controler();
        txtQteDemandee.TextChanged += (_, _) => Controler();
        txtQteSortie.TextChanged += (_, _) => Controler();
        grille.SelectionChanged += (_, _) => Charger(grille.LigneSelectionnee);
        txtRecherche.TextChanged += (_, _) => Filtrer();
        btnNouveau.Click += (_, _) => Vider();
        btnAnnuler.Click += (_, _) => Vider();
        btnEnregistrer.Click += (_, _) => Enregistrer();
        btnSupprimer.Click += (_, _) => Supprimer();
    }

    public override string Titre => "Sorties de stock";
    public override string SousTitre => "Livraisons aux dépôts · une sortie ne peut jamais dépasser le stock disponible";
    public override string Icone => Icones.Sortie;

    /// <summary>Stock utilisable pour cette sortie (en modification, la quantité déjà sortie est rendue).</summary>
    private int Disponible => _article.StockDisponible + (_idEnCours != null && _article.Reference == _refOrigine ? _qteOrigine : 0);

    // Recharge les données depuis la base (à l'affichage de la page et par F5).
    public override void Rafraichir()
    {
        _article.Charger();
        lstDepot.Liste.DataSource = Db.Requete("SELECT id_depot, nom_depot FROM dbo.depot ORDER BY nom_depot");
        lstDepot.Liste.DisplayMember = "nom_depot";
        lstDepot.Liste.ValueMember = "id_depot";

        int? id = _idEnCours;
        _donnees = Db.Procedure("dbo.usp_sortie_lire");
        grille.DataSource = _donnees;
        grille.Colonnes(
            new Col("date_sortie", "Date", "dd/MM/yyyy", 62),
            new Col("reference_constructeur", "Référence", Poids: 70),
            new Col("depot_demandeur", "Dépôt", Poids: 80),
            new Col("quantite_demandee", "Dem.", "N0", 40, DataGridViewContentAlignment.MiddleRight),
            new Col("quantite_sortie", "Sortie", "N0", 42, DataGridViewContentAlignment.MiddleRight),
            new Col("numero_transfert_log", "Transfert", Poids: 85),
            new Col("numeros_vehicules", "Véhicules", Poids: 90));
        Filtrer();
        if (!grille.Selectionner("id_sortie", id)) Vider();
    }

    // Applique la recherche / les filtres à la liste affichée, sans relire la base.
    private void Filtrer()
    {
        _donnees.DefaultView.RowFilter = Grille.FiltreTexte(txtRecherche.Text,
            "reference_constructeur", "designation", "depot_demandeur", "numero_transfert_log", "numeros_vehicules", "saisi_par");
        lblCompteur.Text = Compteur(_donnees.DefaultView.Count, _donnees.Rows.Count, "sortie");
    }

    /// <summary>Contrôle en direct : quantité sortie ≤ demandée et ≤ stock disponible.</summary>
    private bool Controler()
    {
        if (_article.Reference == null) { lblControle.Text = ""; return false; }
        bool dOk = txtQteDemandee.EstEntierValide(out int d);
        bool sOk = txtQteSortie.EstEntierValide(out int s);
        if (!dOk || !sOk)
        {
            lblControle.ForeColor = Theme.TexteDiscret;
            lblControle.Text = $"Vous pouvez sortir au maximum {Disponible} pièce(s).";
            return false;
        }
        if (s > Disponible) { lblControle.ForeColor = Theme.Danger; lblControle.Text = $"Stock insuffisant : {Disponible} pièce(s) disponible(s)."; return false; }
        if (s > d) { lblControle.ForeColor = Theme.Danger; lblControle.Text = "La quantité sortie ne peut pas dépasser la quantité demandée."; return false; }
        lblControle.ForeColor = s == d ? Theme.Succes : Theme.Alerte;
        lblControle.Text = s == d ? $"Demande entièrement servie · stock restant après sortie : {Disponible - s}"
                                  : $"Demande servie à {100.0 * s / Math.Max(1, d):N0} % · stock restant : {Disponible - s}";
        return true;
    }

    // Remplit la fiche de droite avec la ligne choisie dans la grille : mode « modification ».
    private void Charger(DataRow? r)
    {
        if (r == null) return;
        _idEnCours = (int)r["id_sortie"];
        _refOrigine = (string)r["reference_constructeur"];
        _qteOrigine = (int)r["quantite_sortie"];
        _article.Choisir(_refOrigine);
        lstDepot.Liste.SelectedValue = r["id_depot"];
        dateSortie.Valeur = (DateTime)r["date_sortie"];
        txtQteDemandee.Text = r["quantite_demandee"].ToString();
        txtQteSortie.Text = _qteOrigine.ToString();
        txtTransfert.Text = r["numero_transfert_log"] as string ?? "";
        txtVehicules.Text = r["numeros_vehicules"] as string ?? "";
        btnSupprimer.Visible = true;
        bandeau.Visible = false;
        lblTitreFiche.Text = $"Sortie n° {_idEnCours}";
        lblSousTitreFiche.Text = $"Saisie le {(DateTime)r["date_saisie"]:dd/MM/yyyy à HH:mm}" + (r["saisi_par"] is string sp ? $" par {sp}" : "");
        Controler();
    }

    // Remet la fiche à zéro : mode « création ».
    private void Vider()
    {
        _idEnCours = null;
        _refOrigine = null;
        _qteOrigine = 0;
        grille.ClearSelection();
        _article.Choisir(null);
        if (lstDepot.Liste.Items.Count > 0) lstDepot.Liste.SelectedIndex = 0;
        dateSortie.Valeur = DateTime.Today;
        foreach (var c in new[] { txtQteDemandee, txtQteSortie, txtTransfert, txtVehicules }) { c.Text = ""; c.Erreur = false; }
        btnSupprimer.Visible = false;
        bandeau.Visible = false;
        lblTitreFiche.Text = "Nouvelle sortie";
        lblSousTitreFiche.Text = "Enregistrer une livraison vers un dépôt";
        Controler();
    }

    // Contrôle la saisie, puis appelle la procédure de création ou de modification.
    private void Enregistrer()
    {
        var erreurs = new List<string>();
        if (_article.Reference == null) { lstArticle.Erreur = true; erreurs.Add("choisissez un article"); }
        if (lstDepot.Liste.SelectedValue == null) erreurs.Add("choisissez un dépôt");
        if (!txtQteDemandee.EstEntierValide(out int dem) || dem <= 0) { txtQteDemandee.Erreur = true; erreurs.Add("la quantité demandée doit être supérieure à 0"); }
        if (!txtQteSortie.EstEntierValide(out int sor) || sor < 0) { txtQteSortie.Erreur = true; erreurs.Add("indiquez la quantité sortie"); }
        if (dateSortie.Valeur.Date > DateTime.Today) erreurs.Add("la date ne peut pas être dans le futur");
        if (erreurs.Count == 0 && !Controler()) { txtQteSortie.Erreur = true; erreurs.Add(lblControle.Text.TrimEnd('.').ToLowerInvariant()); }
        if (erreurs.Count > 0) { bandeau.Alerte("Vérifiez la saisie : " + string.Join(", ", erreurs) + "."); return; }
        lstArticle.Erreur = false;

        bool creation = _idEnCours == null;
        string vehicules = txtVehicules.Text.Trim();
        try
        {
            Cursor = Cursors.WaitCursor;
            if (creation)
            {
                var id = Db.Sortie("@id_sortie", SqlDbType.Int);
                Db.Action("dbo.usp_sortie_creer",
                    Db.P("@reference_constructeur", _article.Reference), Db.P("@id_depot", lstDepot.Liste.SelectedValue),
                    Db.P("@quantite_demandee", dem), Db.P("@quantite_sortie", sor), Db.P("@date_sortie", dateSortie.Valeur.Date),
                    Db.P("@numero_transfert_log", txtTransfert.Text), Db.P("@numeros_vehicules", vehicules),
                    Db.P("@saisi_par", Session.Login), id);
                _idEnCours = (int)id.Value;
            }
            else
            {
                Db.Action("dbo.usp_sortie_modifier",
                    Db.P("@id_sortie", _idEnCours), Db.P("@date_sortie", dateSortie.Valeur.Date),
                    Db.P("@reference_constructeur", _article.Reference), Db.P("@id_depot", lstDepot.Liste.SelectedValue),
                    Db.P("@quantite_demandee", dem), Db.P("@quantite_sortie", sor),
                    Db.P("@numero_transfert_log", txtTransfert.Text),
                    new SqlParameter("@numeros_vehicules", vehicules)); // chaîne vide = retirer les véhicules
            }
        }
        catch (SqlException ex) when (ex.Number == 50001)
        {
            Boite.Alerte(FindForm(), "Stock insuffisant", "La base de données a refusé cette sortie : le stock disponible ne permet pas de servir cette quantité.");
            return;
        }
        catch (Exception ex)
        {
            AfficherErreur(ex, "Enregistrement refusé");
            return;
        }
        finally { Cursor = Cursors.Default; }

        Notifier(creation ? $"Sortie enregistrée : −{sor} × {_article.Reference}" : $"Sortie n° {_idEnCours} modifiée.");
        Rafraichir();
    }

    // Demande confirmation, puis appelle la procédure de suppression (la base refuse si l'élément est utilisé).
    private void Supprimer()
    {
        if (_idEnCours is not int id) return;
        if (!Confirmer("Supprimer la sortie", $"La sortie n° {id} sera supprimée : les {_qteOrigine} pièce(s) reviendront en stock.")) return;
        if (!Essayer(() => Db.Action("dbo.usp_sortie_supprimer", Db.P("@id_sortie", id)))) return;
        _idEnCours = null;
        Notifier($"Sortie n° {id} supprimée.");
        Rafraichir();
    }
}
