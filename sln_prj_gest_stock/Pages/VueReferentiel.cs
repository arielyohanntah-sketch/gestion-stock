// =====================================================================
//  Fichier : Pages/VueReferentiel.cs
//  Rôle    : Logique commune aux 4 référentiels (liste + fiche) : chargement,
//            filtre, création, modification, suppression, à partir d'une définition.
// =====================================================================

using System.Data;
using GestionStock.Data;
using GestionStock.Ui;
using GestionStock.Ui.Controles;

namespace GestionStock.Pages;

/// <summary>Description d'un champ de référentiel (nom de colonne SQL, obligatoire, clé non modifiable).</summary>
public record ChampDef(string Nom, bool Obligatoire = false, bool CleFixe = false);

/// <summary>Description d'un référentiel : procédures à appeler, colonnes et champs.</summary>
public sealed class DefinitionReferentiel
{
    public required string Unite { get; init; }
    public required string Nouveau { get; init; }
    public required string Cle { get; init; }
    public required string Lire { get; init; }
    public required Col[] Colonnes { get; init; }
    public required ChampDef[] Champs { get; init; }
    public required Action<Dictionary<string, string>> Creer { get; init; }
    public required Action<Dictionary<string, string>, object> Modifier { get; init; }
    public required Action<object> Supprimer { get; init; }
}

/// <summary>
/// Logique commune des écrans de référentiels (liste + fiche). Les contrôles sont
/// posés dans le Concepteur par chaque vue (VueCasiers, VueFournisseurs…) puis confiés
/// à cette classe par <see cref="Configurer"/>.
/// (Non abstraite : le Concepteur doit pouvoir l'instancier.)
/// </summary>
public class VueReferentiel : UserControl
{
    private DefinitionReferentiel? _def;
    private Dictionary<string, ChampTexte> _champs = new();
    private Grille _grille = null!;
    private ChampTexte _recherche = null!;
    private Label _compteur = null!, _titre = null!, _sousTitre = null!;
    private Bandeau _bandeau = null!;
    private BoutonModerne _supprimer = null!;
    private DataTable _donnees = new();
    private object? _cle;

    // Constructeur : couleurs communes ; les contrôles sont fournis ensuite par Configurer().
    public VueReferentiel()
    {
        BackColor = Theme.Fond;
        DoubleBuffered = true;
    }

    // Reçoit la définition du référentiel et les contrôles posés dans le Concepteur, puis branche les événements.
    protected void Configurer(DefinitionReferentiel def, Dictionary<string, ChampTexte> champs, Grille grille,
        ChampTexte recherche, Label compteur, Label titre, Label sousTitre, Bandeau bandeau,
        BoutonModerne nouveau, BoutonModerne enregistrer, BoutonModerne supprimer, BoutonModerne annuler)
    {
        _def = def;
        _champs = champs;
        _grille = grille;
        _recherche = recherche;
        _compteur = compteur;
        _titre = titre;
        _sousTitre = sousTitre;
        _bandeau = bandeau;
        _supprimer = supprimer;

        grille.SelectionChanged += (_, _) => Charger(grille.LigneSelectionnee);
        recherche.TextChanged += (_, _) => Filtrer();
        nouveau.Click += (_, _) => Vider();
        annuler.Click += (_, _) => Vider();
        enregistrer.Click += (_, _) => Enregistrer();
        supprimer.Click += (_, _) => Supprimer();
        Vider();
    }

    // Recharge les données depuis la base (à l'affichage de la page et par F5).
    public void Rafraichir()
    {
        if (_def == null) return;
        object? cle = _cle;
        _donnees = Db.Procedure(_def.Lire);
        _grille.DataSource = _donnees;
        _grille.Colonnes(_def.Colonnes);
        Filtrer();
        if (!_grille.Selectionner(_def.Cle, cle)) Vider();
    }

    // Applique la recherche / les filtres à la liste affichée, sans relire la base.
    private void Filtrer()
    {
        if (_def == null) return;
        _donnees.DefaultView.RowFilter = Grille.FiltreTexte(_recherche.Text, _def.Colonnes.Select(c => c.Nom).ToArray());
        int n = _donnees.DefaultView.Count, total = _donnees.Rows.Count;
        string s = total > 1 ? "s" : "";
        _compteur.Text = n == total ? $"{total} {_def.Unite}{s}" : $"{n} sur {total} {_def.Unite}{s} (filtre actif)";
    }

    // Remplit la fiche de droite avec la ligne choisie dans la grille : mode « modification ».
    private void Charger(DataRow? r)
    {
        if (r == null || _def == null) return;
        _cle = r[_def.Cle];
        foreach (var c in _def.Champs)
        {
            _champs[c.Nom].Text = r[c.Nom] as string ?? "";
            _champs[c.Nom].LectureSeule = c.CleFixe;
            _champs[c.Nom].Erreur = false;
        }
        _supprimer.Visible = true;
        _bandeau.Visible = false;
        _titre.Text = $"Modifier le {_def.Unite}";
        _sousTitre.Text = Convert.ToString(r[_def.Champs[0].Nom]) ?? "";
    }

    // Remet la fiche à zéro : mode « création ».
    private void Vider()
    {
        if (_def == null) return;
        _cle = null;
        _grille.ClearSelection();
        foreach (var c in _def.Champs)
        {
            _champs[c.Nom].Text = "";
            _champs[c.Nom].LectureSeule = false;
            _champs[c.Nom].Erreur = false;
        }
        _supprimer.Visible = false;
        _bandeau.Visible = false;
        _titre.Text = _def.Nouveau;
        _sousTitre.Text = "Les champs marqués * sont obligatoires";
    }

    // Contrôle la saisie, puis appelle la procédure de création ou de modification.
    private void Enregistrer()
    {
        if (_def == null) return;
        bool ok = true;
        foreach (var c in _def.Champs.Where(c => c.Obligatoire))
            if (string.IsNullOrWhiteSpace(_champs[c.Nom].Text)) { _champs[c.Nom].Erreur = true; ok = false; }
        if (!ok) { _bandeau.Alerte("Complétez les champs obligatoires (en rouge)."); return; }

        var valeurs = _def.Champs.ToDictionary(c => c.Nom, c => _champs[c.Nom].Text.Trim());
        bool creation = _cle == null;
        try
        {
            if (creation) _def.Creer(valeurs); else _def.Modifier(valeurs, _cle!);
        }
        catch (Exception ex)
        {
            Boite.Erreur(FindForm(), "Enregistrement refusé", ErreurSql.Message(ex));
            return;
        }

        // Repositionnement sur l'élément enregistré (sauf dépôt créé : clé automatique)
        _cle = _def.Cle == "id_depot" ? _cle : valeurs.GetValueOrDefault(_def.Cle);
        Toast.Afficher(FindForm(), $"{Majuscule(_def.Unite)} {(creation ? "ajouté" : "modifié")}.");
        Rafraichir();
    }

    // Demande confirmation, puis appelle la procédure de suppression (la base refuse si l'élément est utilisé).
    private void Supprimer()
    {
        if (_cle == null || _def == null) return;
        string nom = _champs[_def.Champs[0].Nom].Text;
        if (!Boite.Confirmer(FindForm(), $"Supprimer le {_def.Unite}",
                $"« {nom} » sera définitivement supprimé. La base refusera s'il est encore utilisé.", "Supprimer", true)) return;
        try { _def.Supprimer(_cle); }
        catch (Exception ex) { Boite.Erreur(FindForm(), "Suppression refusée", ErreurSql.Message(ex)); return; }
        _cle = null;
        Toast.Afficher(FindForm(), $"{Majuscule(_def.Unite)} supprimé.");
        Rafraichir();
    }

    // Met la première lettre en majuscule (« dépôt » → « Dépôt »).
    private static string Majuscule(string s) => char.ToUpper(s[0]) + s[1..];
}
