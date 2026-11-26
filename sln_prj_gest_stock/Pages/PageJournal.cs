// =====================================================================
//  Fichier : Pages/PageJournal.cs
//  Rôle    : Logique du journal des connexions (administrateur) : indicateurs
//            des dernières 24 h et filtres par type d'événement.
// =====================================================================

using System.Data;
using GestionStock.Data;
using GestionStock.Ui;
using GestionStock.Ui.Controles;

namespace GestionStock.Pages;

/// <summary>Journal des connexions : toutes les tentatives (réussies, échouées, verrouillages…).
/// (Disposition : PageJournal.Designer.cs)</summary>
public partial class PageJournal : PageBase
{
    private DataTable _donnees = new();

    private static readonly Dictionary<string, string> Libelles = new()
    {
        ["CONNEXION_REUSSIE"] = "Connexion réussie",
        ["ECHEC_MOT_DE_PASSE"] = "Mot de passe erroné",
        ["COMPTE_INCONNU"] = "Identifiant inconnu",
        ["COMPTE_VERROUILLE"] = "Compte verrouillé",
        ["COMPTE_DESACTIVE"] = "Compte désactivé",
        ["DECONNEXION"] = "Déconnexion",
        ["CHANGEMENT_MDP"] = "Mot de passe changé"
    };

    // Constructeur : crée les contrôles (InitializeComponent) puis branche les événements.
    public PageJournal()
    {
        InitializeComponent();
        grille.Badge("libelle", s => Pastilles.Evenement(Libelles.FirstOrDefault(kv => kv.Value == s).Key ?? ""));
        onglets.SelectionChangee += (_, _) => Filtrer();
        btnExporter.Click += (_, _) => grille.ExporterCsv(FindForm()!, "journal_connexions");
    }

    public override string Titre => "Journal des connexions";
    public override string SousTitre => "Traçabilité de toutes les tentatives de connexion (500 dernières)";
    public override string Icone => Icones.Journal;

    // Recharge les données depuis la base (à l'affichage de la page et par F5).
    public override void Rafraichir()
    {
        _donnees = Db.Procedure("dbo.usp_journal_connexion_lire", Db.P("@nb_lignes", 500));
        _donnees.Columns.Add("libelle", typeof(string));
        foreach (DataRow r in _donnees.Rows)
            r["libelle"] = Libelles.GetValueOrDefault((string)r["evenement"], (string)r["evenement"]);

        grille.DataSource = _donnees;
        grille.Colonnes(
            new Col("date_evenement", "Date et heure", "dd/MM/yyyy  HH:mm:ss", 90),
            new Col("libelle", "Événement", Poids: 95),
            new Col("login_saisi", "Identifiant saisi", Poids: 80),
            new Col("nom_complet", "Utilisateur", Poids: 100),
            new Col("poste", "Poste", Poids: 80));

        var depuis = DateTime.Now.AddHours(-24);
        var recents = _donnees.Rows.Cast<DataRow>().Where(r => (DateTime)r["date_evenement"] >= depuis).ToList();
        int compte(params string[] e) => recents.Count(r => e.Contains((string)r["evenement"]));
        kpiReussies.Definir(compte("CONNEXION_REUSSIE").ToString(), "sessions ouvertes");
        kpiEchecs.Definir(compte("ECHEC_MOT_DE_PASSE", "COMPTE_INCONNU").ToString(), "mots de passe ou identifiants erronés");
        kpiBlocages.Definir(compte("COMPTE_VERROUILLE", "COMPTE_DESACTIVE").ToString(), "tentatives sur compte bloqué");
        kpiPostes.Definir(recents.Select(r => r["poste"] as string).Where(p => p != null).Distinct().Count().ToString(), "ordinateurs utilisés");
        Filtrer();
    }

    // Applique la recherche / les filtres à la liste affichée, sans relire la base.
    private void Filtrer()
    {
        _donnees.DefaultView.RowFilter = onglets.Selection switch
        {
            1 => "evenement = 'CONNEXION_REUSSIE'",
            2 => "evenement IN ('ECHEC_MOT_DE_PASSE', 'COMPTE_INCONNU')",
            3 => "evenement IN ('COMPTE_VERROUILLE', 'COMPTE_DESACTIVE')",
            4 => "evenement IN ('DECONNEXION', 'CHANGEMENT_MDP')",
            _ => ""
        };
        lblCompteur.Text = $"{_donnees.DefaultView.Count} événement(s) affiché(s)";
    }
}
