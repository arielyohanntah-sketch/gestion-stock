// =====================================================================
//  Fichier : Ui/Controles/Grille.cs
//  Rôle    : Composant « grille de données » : style moderne, pastilles colorées,
//            colonnes configurables, filtre texte et export CSV.
// =====================================================================

using System.Data;
using System.Reflection;
using System.Text;

namespace GestionStock.Ui.Controles;

/// <summary>Colonne affichée dans une grille : nom SQL, en-tête, format et largeur relative.</summary>
public record Col(string Nom, string Entete, string? Format = null, float Poids = 100,
                  DataGridViewContentAlignment Alignement = DataGridViewContentAlignment.MiddleLeft, int Min = 0);

/// <summary>Grille de données au style moderne, avec badges colorés et filtre texte.</summary>
public class Grille : DataGridView
{
    private readonly Dictionary<string, Func<string, (Color Fond, Color Texte)?>> _badges = new();
    private readonly Dictionary<string, Func<string, string>> _libellesBadges = new();
    private readonly Dictionary<string, Func<object?, Color?>> _couleurs = new();

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public Grille()
    {
        typeof(DataGridView).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)?.SetValue(this, true);
        Dock = DockStyle.Fill;
        AppliquerStyle();
        CellPainting += PeindreBadge;
        CellFormatting += ColorerCellule;
        DataError += (_, e) => e.ThrowException = false;
    }

    /// <summary>Style de la grille (réappliqué après le Concepteur, qui fige des valeurs à 96 ppp).</summary>
    private void AppliquerStyle()
    {
        BorderStyle = BorderStyle.None;
        BackgroundColor = Theme.Surface;
        GridColor = Theme.Bordure;
        CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        EnableHeadersVisualStyles = false;
        RowHeadersVisible = false;
        AllowUserToAddRows = false;
        AllowUserToDeleteRows = false;
        AllowUserToResizeRows = false;
        ReadOnly = true;
        MultiSelect = false;
        SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        ColumnHeadersHeight = Theme.Px(42);
        RowTemplate.Height = Theme.Px(38);
        StandardTab = true;

        ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Theme.SurfaceDouce,
            ForeColor = Theme.TexteSecondaire,
            SelectionBackColor = Theme.SurfaceDouce,
            SelectionForeColor = Theme.TexteSecondaire,
            Font = Theme.PoliceSemi(9f),
            Padding = new Padding(Theme.Px(8), 0, Theme.Px(4), 0),
            Alignment = DataGridViewContentAlignment.MiddleLeft
        };
        DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Theme.Surface,
            ForeColor = Theme.Texte,
            SelectionBackColor = Theme.PrimaireTresClair,
            SelectionForeColor = Theme.Texte,
            Font = Theme.Police(9.5f),
            Padding = new Padding(Theme.Px(8), 0, Theme.Px(4), 0)
        };
        AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Theme.Hex("#FCFDFE") };
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        AppliquerStyle();
    }

    /// <summary>Texte affiché quand la grille est vide.</summary>
    [System.ComponentModel.DefaultValue("Aucune donnée à afficher")]
    public string TexteVide { get; set; } = "Aucune donnée à afficher";

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Rows.Count > 0) return;
        var r = new Rectangle(0, ColumnHeadersVisible && Columns.Count > 0 ? ColumnHeadersHeight : 0, Width, Math.Min(Height, Theme.Px(120)));
        Theme.Ecrire(e.Graphics, DesignMode ? "Grille de données — remplie à l'exécution" : TexteVide, Theme.Police(9.5f), Theme.TexteDiscret, r,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    /// <summary>Affiche les colonnes demandées, dans l'ordre, et masque les autres.</summary>
    public void Colonnes(params Col[] colonnes)
    {
        foreach (DataGridViewColumn c in Columns) c.Visible = false;
        int i = 0;
        foreach (var col in colonnes)
        {
            if (Columns[col.Nom] is not DataGridViewColumn c) continue;
            c.Visible = true;
            c.HeaderText = col.Entete;
            c.DisplayIndex = i++;
            c.FillWeight = col.Poids;
            int entete = TextRenderer.MeasureText(col.Entete, ColumnHeadersDefaultCellStyle.Font).Width + Theme.Px(30);
            c.MinimumWidth = Math.Max(_badges.ContainsKey(col.Nom) ? Theme.Px(96) : Theme.Px(44), Math.Max(entete, Theme.Px(col.Min)));
            if (col.Format is string fmt && (fmt.Contains('€') || fmt.StartsWith("dd"))) c.MinimumWidth = Math.Max(c.MinimumWidth, Theme.Px(88));
            c.SortMode = DataGridViewColumnSortMode.Automatic;
            c.DefaultCellStyle.Alignment = col.Alignement;
            c.HeaderCell.Style.Alignment = col.Alignement;
            if (col.Format != null) c.DefaultCellStyle.Format = col.Format;
        }
    }

    /// <summary>Affiche une colonne sous forme de pastille colorée.</summary>
    public void Badge(string colonne, Func<string, (Color Fond, Color Texte)?> style, Func<string, string>? libelle = null)
    {
        _badges[colonne] = style;
        if (libelle != null) _libellesBadges[colonne] = libelle;
    }

    /// <summary>Colore le texte d'une colonne selon sa valeur.</summary>
    public void CouleurTexte(string colonne, Func<object?, Color?> regle) => _couleurs[colonne] = regle;

    public DataRow? LigneSelectionnee =>
        SelectedRows.Count > 0 && SelectedRows[0].DataBoundItem is DataRowView v ? v.Row : null;

    /// <summary>Sélectionne la ligne dont la colonne <paramref name="colonne"/> vaut <paramref name="valeur"/>.</summary>
    public bool Selectionner(string colonne, object? valeur)
    {
        ClearSelection();
        if (valeur == null) return false;
        foreach (DataGridViewRow r in Rows)
        {
            if (r.DataBoundItem is DataRowView v && Equals(v[colonne], valeur))
            {
                CurrentCell = r.Cells.Cast<DataGridViewCell>().First(c => c.Visible);
                r.Selected = true;
                return true;
            }
        }
        return false;
    }

    // Colore le texte d'une cellule selon la règle définie pour sa colonne.
    private void ColorerCellule(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.CellStyle == null) return;
        if (_couleurs.TryGetValue(Columns[e.ColumnIndex].Name, out var regle) && regle(e.Value) is Color c)
        {
            e.CellStyle.ForeColor = c;
            e.CellStyle.SelectionForeColor = c;
            e.CellStyle.Font = Theme.PoliceSemi(9.5f);
        }
    }

    // Dessine une cellule sous forme de pastille colorée (statut, rôle, type…).
    private void PeindreBadge(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics == null) return;
        if (!_badges.TryGetValue(Columns[e.ColumnIndex].Name, out var regle)) return;
        string texte = Convert.ToString(e.FormattedValue) ?? "";
        if (regle(texte) is not var (fond, couleur)) return;
        if (_libellesBadges.TryGetValue(Columns[e.ColumnIndex].Name, out var lib)) texte = lib(texte);

        e.PaintBackground(e.ClipBounds, (e.State & DataGridViewElementStates.Selected) != 0);
        var g = e.Graphics;
        Theme.Qualite(g);
        var f = Theme.PoliceSemi(8.5f);
        int l = TextRenderer.MeasureText(texte, f).Width + Theme.Px(16);
        int h = Theme.Px(24);
        var r = new Rectangle(e.CellBounds.X + Theme.Px(10), e.CellBounds.Y + (e.CellBounds.Height - h) / 2,
                              Math.Min(l, e.CellBounds.Width - Theme.Px(14)), h);
        Theme.RemplirArrondi(g, fond, r, h / 2f);
        Theme.Ecrire(g, texte, f, couleur, r, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        e.Handled = true;
    }

    /// <summary>Filtre la grille (DataView) sur plusieurs colonnes à la fois.</summary>
    public static string FiltreTexte(string saisie, params string[] colonnes)
    {
        saisie = saisie.Trim();
        if (saisie.Length == 0) return "";
        var sb = new StringBuilder();
        foreach (char ch in saisie)
            sb.Append(ch switch { '\'' => "''", '[' => "[[]", ']' => "[]]", '*' => "[*]", '%' => "[%]", _ => ch.ToString() });
        string motif = sb.ToString();
        return "(" + string.Join(" OR ", colonnes.Select(c => $"CONVERT([{c}], 'System.String') LIKE '%{motif}%'")) + ")";
    }

    /// <summary>Exporte les colonnes visibles au format CSV (lisible par Excel).</summary>
    public void ExporterCsv(IWin32Window proprietaire, string nomParDefaut)
    {
        using var dlg = new SaveFileDialog
        {
            Filter = "Fichier CSV (*.csv)|*.csv",
            FileName = $"{nomParDefaut}_{DateTime.Now:yyyyMMdd_HHmm}.csv",
            Title = "Exporter vers Excel (CSV)"
        };
        if (dlg.ShowDialog(proprietaire) != DialogResult.OK) return;

        var cols = Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).OrderBy(c => c.DisplayIndex).ToList();
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(";", cols.Select(c => Csv(c.HeaderText))));
        foreach (DataGridViewRow r in Rows)
            sb.AppendLine(string.Join(";", cols.Select(c => Csv(Convert.ToString(r.Cells[c.Index].FormattedValue)))));
        File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(true));
        Toast.Afficher(FindForm(), $"Export terminé : {Path.GetFileName(dlg.FileName)}", TypeToast.Succes);
    }

    // Protège une valeur pour le format CSV (guillemets si elle contient « ; »).
    private static string Csv(string? v)
    {
        v ??= "";
        return v.IndexOfAny(new[] { ';', '"', '\n', '\r' }) >= 0 ? "\"" + v.Replace("\"", "\"\"") + "\"" : v;
    }
}

/// <summary>Couleurs des pastilles d'état utilisées dans toute l'application.</summary>
public static class Pastilles
{
    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public static (Color, Color)? Statut(string s) => s switch
    {
        "OK" => (Theme.SuccesClair, Theme.Hex("#166534")),
        "A COMMANDER" => (Theme.AlerteClair, Theme.Hex("#92400E")),
        "RUPTURE" => (Theme.DangerClair, Theme.Hex("#991B1B")),
        _ => null
    };

    // Libellé lisible du statut de stock.
    public static string LibelleStatut(string s) => s switch { "A COMMANDER" => "À commander", "RUPTURE" => "Rupture", _ => s };

    // Libellé lisible du type de mouvement.
    public static string LibelleMouvement(string s) => s switch { "ENTREE" => "Entrée", "SORTIE" => "Sortie", _ => s };

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public static (Color, Color)? Mouvement(string s) => s switch
    {
        "ENTREE" => (Theme.PrimaireClair, Theme.PrimaireFonce),
        "SORTIE" => (Theme.Hex("#FFEDD5"), Theme.Hex("#9A3412")),
        _ => null
    };

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public static (Color, Color)? Role(string s) => s switch
    {
        "Administrateur" => (Theme.VioletClair, Theme.Violet),
        "Magasinier" => (Theme.PrimaireClair, Theme.PrimaireFonce),
        "Consultant" => (Theme.Hex("#E0F2FE"), Theme.Hex("#0369A1")),
        _ => null
    };

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public static (Color, Color)? EtatCompte(string s) => s switch
    {
        "Actif" => (Theme.SuccesClair, Theme.Hex("#166534")),
        "Verrouillé" => (Theme.AlerteClair, Theme.Hex("#92400E")),
        "Désactivé" => (Theme.Bordure, Theme.TexteSecondaire),
        _ => null
    };

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public static (Color, Color)? Evenement(string s) => s switch
    {
        "CONNEXION_REUSSIE" => (Theme.SuccesClair, Theme.Hex("#166534")),
        "DECONNEXION" => (Theme.Bordure, Theme.TexteSecondaire),
        "CHANGEMENT_MDP" => (Theme.PrimaireClair, Theme.PrimaireFonce),
        "ECHEC_MOT_DE_PASSE" or "COMPTE_INCONNU" => (Theme.DangerClair, Theme.Hex("#991B1B")),
        "COMPTE_VERROUILLE" or "COMPTE_DESACTIVE" => (Theme.AlerteClair, Theme.Hex("#92400E")),
        _ => null
    };
}
