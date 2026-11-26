// =====================================================================
//  Fichier : Ui/Theme.cs
//  Rôle    : Charte graphique : couleurs, polices, mise à l'échelle (écrans 125 %,
//            150 %…), outils de dessin (coins arrondis) et liste des icônes.
// =====================================================================

using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace GestionStock.Ui;

/// <summary>Charte graphique : couleurs, polices, mise à l'échelle et outils de dessin.</summary>
public static class Theme
{
    // ---- Couleurs -------------------------------------------------------
    public static readonly Color Fond = Hex("#F1F5F9");
    public static readonly Color Surface = Color.White;
    public static readonly Color SurfaceDouce = Hex("#F8FAFC");
    public static readonly Color Bordure = Hex("#E2E8F0");
    public static readonly Color BordureForte = Hex("#CBD5E1");

    public static readonly Color Texte = Hex("#0F172A");
    public static readonly Color TexteSecondaire = Hex("#475569");
    public static readonly Color TexteDiscret = Hex("#94A3B8");

    public static readonly Color Primaire = Hex("#2563EB");
    public static readonly Color PrimaireFonce = Hex("#1D4ED8");
    public static readonly Color PrimaireClair = Hex("#DBEAFE");
    public static readonly Color PrimaireTresClair = Hex("#EFF6FF");

    public static readonly Color Succes = Hex("#16A34A");
    public static readonly Color SuccesClair = Hex("#DCFCE7");
    public static readonly Color Alerte = Hex("#D97706");
    public static readonly Color AlerteClair = Hex("#FEF3C7");
    public static readonly Color Danger = Hex("#DC2626");
    public static readonly Color DangerClair = Hex("#FEE2E2");
    public static readonly Color Violet = Hex("#7C3AED");
    public static readonly Color VioletClair = Hex("#EDE9FE");

    public static readonly Color Barre = Hex("#0B1220");
    public static readonly Color BarreSurvol = Hex("#172033");
    public static readonly Color BarreTexte = Hex("#94A3B8");
    public static readonly Color BarreSection = Hex("#475569");

    // Convertit une couleur « #RRGGBB » en Color.
    public static Color Hex(string h) => ColorTranslator.FromHtml(h);

    // ---- Mise à l'échelle (écrans 125 %, 150 %…) ------------------------
    private static readonly float Echelle = CalculerEchelle();

    // Facteur d'agrandissement de l'écran (1,0 à 100 %, 1,5 à 150 %…).
    private static float CalculerEchelle()
    {
        using var g = Graphics.FromHwnd(IntPtr.Zero);
        return g.DpiX / 96f;
    }

    // Convertit une taille en pixels « 96 ppp » vers la taille réelle à l'écran.
    public static int Px(int v) => (int)Math.Round(v * Echelle);
    // Taille (largeur, hauteur) mise à l'échelle de l'écran.
    public static Size Taille(int l, int h) => new(Px(l), Px(h));
    // Marge intérieure/extérieure mise à l'échelle de l'écran.
    public static Padding Marge(int tout) => new(Px(tout));
    // Marge intérieure/extérieure mise à l'échelle de l'écran.
    public static Padding Marge(int g, int h, int d, int b) => new(Px(g), Px(h), Px(d), Px(b));

    // ---- Polices --------------------------------------------------------
    private static readonly Dictionary<(string, float, FontStyle), Font> Cache = new();

    public static readonly string PoliceIcones =
        new InstalledFontCollection().Families.Any(f => f.Name == "Segoe Fluent Icons")
            ? "Segoe Fluent Icons" : "Segoe MDL2 Assets";

    // Renvoie une police depuis le cache (évite de recréer des objets GDI à chaque dessin).
    private static Font Obtenir(string famille, float taille, FontStyle style)
    {
        var cle = (famille, taille, style);
        if (!Cache.TryGetValue(cle, out var f))
        {
            f = new Font(famille, taille, style, GraphicsUnit.Point);
            Cache[cle] = f;
        }
        return f;
    }

    // Police Segoe UI (taille en points).
    public static Font Police(float taille = 10f, FontStyle style = FontStyle.Regular) => Obtenir("Segoe UI", taille, style);
    // Police Segoe UI Semibold (titres, libellés).
    public static Font PoliceSemi(float taille = 10f) => Obtenir("Segoe UI Semibold", taille, FontStyle.Regular);
    // Police Segoe UI en gras.
    public static Font PoliceGras(float taille = 10f) => Obtenir("Segoe UI", taille, FontStyle.Bold);
    // Police d'icônes de Windows (Segoe Fluent Icons ou MDL2).
    public static Font Icone(float taille = 12f) => Obtenir(PoliceIcones, taille, FontStyle.Regular);

    // ---- Dessin ---------------------------------------------------------
    public static void Qualite(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
    }

    // Construit le tracé d'un rectangle aux coins arrondis.
    public static GraphicsPath Arrondi(RectangleF r, float rayon)
    {
        var p = new GraphicsPath();
        float d = Math.Min(rayon * 2, Math.Min(r.Width, r.Height));
        if (d <= 0.5f) { p.AddRectangle(r); return p; }
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }

    // Remplit un rectangle arrondi avec une couleur.
    public static void RemplirArrondi(Graphics g, Color c, RectangleF r, float rayon)
    {
        using var p = Arrondi(r, rayon);
        using var b = new SolidBrush(c);
        g.FillPath(b, p);
    }

    // Trace le contour d'un rectangle arrondi.
    public static void TracerArrondi(Graphics g, Color c, RectangleF r, float rayon, float epaisseur = 1f)
    {
        using var p = Arrondi(r, rayon);
        using var pen = new Pen(c, epaisseur);
        g.DrawPath(pen, p);
    }

    /// <summary>Couleur de fond réelle du premier parent non transparent.</summary>
    public static Color FondParent(Control c)
    {
        for (Control? p = c.Parent; p != null; p = p.Parent)
            if (p.BackColor.A == 255) return p.BackColor;
        return Fond;
    }

    // Mélange deux couleurs (t = 0 : première couleur, t = 1 : seconde).
    public static Color Melanger(Color a, Color b, float t) => Color.FromArgb(
        (int)(a.A + (b.A - a.A) * t), (int)(a.R + (b.R - a.R) * t),
        (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));

    // Écrit un texte dans un rectangle (avec « … » s'il est trop long).
    public static void Ecrire(Graphics g, string? texte, Font f, Color c, Rectangle r,
        TextFormatFlags drapeaux = TextFormatFlags.Left | TextFormatFlags.VerticalCenter)
    {
        TextRenderer.DrawText(g, texte, f, r, c,
            drapeaux | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    // Dessine une icône (caractère de la police d'icônes) centrée dans un rectangle.
    public static void Glyphe(Graphics g, string glyphe, float taille, Color c, Rectangle r)
    {
        TextRenderer.DrawText(g, glyphe, Icone(taille), r, c,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }

    /// <summary>Icône de l'application (dessinée, pas de fichier .ico nécessaire).</summary>
    public static Icon IconeApplication()
    {
        int t = 64;
        using var bmp = new Bitmap(t, t);
        using (var g = Graphics.FromImage(bmp))
        {
            Qualite(g);
            g.Clear(Color.Transparent);
            using var br = new LinearGradientBrush(new Rectangle(0, 0, t, t), Hex("#3B82F6"), Hex("#1E3A8A"), 45f);
            using var p = Arrondi(new RectangleF(2, 2, t - 4, t - 4), 14);
            g.FillPath(br, p);
            TextRenderer.DrawText(g, Icones.Article, new Font(PoliceIcones, 26f, GraphicsUnit.Pixel),
                new Rectangle(0, 0, t, t), Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
        return Icon.FromHandle(bmp.GetHicon());
    }
}

/// <summary>Glyphes de la police d'icônes Windows (Segoe Fluent Icons / MDL2).</summary>
public static class Icones
{
    public const string TableauBord = "";
    public const string Accueil = "";
    public const string Article = "";
    public const string Entree = "";
    public const string Sortie = "";
    public const string Stock = "";
    public const string Historique = "";
    public const string Referentiel = "";
    public const string Utilisateurs = "";
    public const string Utilisateur = "";
    public const string Journal = "";
    public const string Cadenas = "";
    public const string Cle = "";
    public const string Bouclier = "";
    public const string BaseDonnees = "";
    public const string Reseau = "";
    public const string Rechercher = "";
    public const string Ajouter = "";
    public const string Modifier = "";
    public const string Supprimer = "";
    public const string Enregistrer = "";
    public const string Actualiser = "";
    public const string Fermer = "";
    public const string Reduire = "";
    public const string Coche = "";
    public const string Avertissement = "";
    public const string Erreur = "";
    public const string Info = "";
    public const string Deconnexion = "";
    public const string Parametres = "";
    public const string Oeil = "";
    public const string OeilBarre = "";
    public const string Vehicule = "";
    public const string Batiment = "";
    public const string Depot = "";
    public const string Casier = "";
    public const string Exporter = "";
    public const string Echange = "";
    public const string Graphique = "";
    public const string Calendrier = "";
    public const string Valider = "";
    public const string Etoiles = "";
    public const string Poste = "";
}
