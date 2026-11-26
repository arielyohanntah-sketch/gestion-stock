// =====================================================================
//  Fichier : Pages/SelecteurArticle.cs
//  Rôle    : Aide à la saisie d'un article (pages Entrées et Sorties) : affiche
//            la réf. suite financière, le casier et le stock dès qu'un article est choisi.
// =====================================================================

using System.Data;
using GestionStock.Data;
using GestionStock.Ui;
using GestionStock.Ui.Controles;

namespace GestionStock.Pages;

/// <summary>
/// Saisie assistée d'un article (pages Entrées et Sorties) : dès qu'une référence
/// constructeur est choisie dans la liste, affiche dans l'étiquette la référence
/// suite financière, le casier et le stock disponible (procédure usp_article_rechercher).
/// Les deux contrôles sont posés dans le Concepteur ; cette classe ne fait que les piloter.
/// </summary>
public sealed class SelecteurArticle
{
    private readonly ListeDeroulante _liste;
    private readonly Label _info;

    public int StockDisponible { get; private set; }
    public event EventHandler? ArticleChange;

    // Constructeur : reçoit la liste et l'étiquette posées dans le Concepteur et écoute les changements de sélection.
    public SelecteurArticle(ListeDeroulante liste, Label info)
    {
        _liste = liste;
        _info = info;
        _liste.Modifiable = true;
        _liste.Liste.SelectedIndexChanged += (_, _) => MajInfo();
        _liste.Liste.Leave += (_, _) => { if (_liste.Liste.SelectedIndex < 0) MajInfo(); };
    }

    public ListeDeroulante Hote => _liste;

    public string? Reference => _liste.Liste.SelectedIndex >= 0 ? _liste.Liste.SelectedValue as string : null;

    // Charge la liste des articles depuis la base (en gardant la sélection actuelle).
    public void Charger()
    {
        object? courant = _liste.Liste.SelectedValue;
        _liste.Liste.DataSource = Db.Requete(
            "SELECT reference_constructeur, reference_constructeur + N'  —  ' + designation AS libelle " +
            "FROM dbo.article ORDER BY reference_constructeur");
        _liste.Liste.DisplayMember = "libelle";
        _liste.Liste.ValueMember = "reference_constructeur";
        if (courant != null) _liste.Liste.SelectedValue = courant;
    }

    // Sélectionne un article dans la liste (le premier si aucune référence).
    public void Choisir(string? reference)
    {
        if (reference == null) { _liste.Liste.SelectedIndex = _liste.Liste.Items.Count > 0 ? 0 : -1; return; }
        _liste.Liste.SelectedValue = reference;
    }

    // Interroge usp_article_rechercher et affiche réf. SF, casier et stock de l'article choisi.
    private void MajInfo()
    {
        StockDisponible = 0;
        string? reference = Reference;
        if (reference == null)
        {
            _info.ForeColor = Theme.Danger;
            _info.Text = "Choisissez un article dans la liste (tapez le début de la référence).";
            ArticleChange?.Invoke(this, EventArgs.Empty);
            return;
        }
        try
        {
            var dt = Db.Procedure("dbo.usp_article_rechercher", Db.P("@reference_constructeur", reference));
            if (dt.Rows.Count == 0) return;
            DataRow r = dt.Rows[0];
            StockDisponible = (int)r["stock_disponible"];
            string statut = (string)r["alerte_stock"];
            _info.ForeColor = statut == "OK" ? Theme.TexteSecondaire : statut == "RUPTURE" ? Theme.Danger : Theme.Alerte;
            _info.Text = $"Réf. SF {r["reference_suite_financiere"]}  ·  Casier {r["code_casier"]} ({r["description_casier"]})\n" +
                         $"Stock disponible : {StockDisponible}  (minimum {r["stock_mini"]})" +
                         (statut == "OK" ? "" : statut == "RUPTURE" ? "  —  RUPTURE" : "  —  à commander");
        }
        catch (Exception ex)
        {
            _info.ForeColor = Theme.Danger;
            _info.Text = ErreurSql.Message(ex);
        }
        ArticleChange?.Invoke(this, EventArgs.Empty);
    }
}
