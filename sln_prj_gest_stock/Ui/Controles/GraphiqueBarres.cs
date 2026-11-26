// =====================================================================
//  Fichier : Ui/Controles/GraphiqueBarres.cs
//  Rôle    : Composant « histogramme » entrées / sorties par mois, dessiné en GDI+
//            (utilisé par le tableau de bord).
// =====================================================================

namespace GestionStock.Ui.Controles;

/// <summary>Histogramme groupé « entrées / sorties » par mois, dessiné en GDI+.</summary>
public class GraphiqueBarres : Control
{
    // Une barre double du graphique : libellé du mois, entrées, sorties.
    public record Point(string Libelle, int ValeurA, int ValeurB);

    private List<Point> _points = new();
    private int _survol = -1;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public string SerieA { get; set; } = "Entrées";
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public string SerieB { get; set; } = "Sorties";
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Color CouleurA { get; set; } = Theme.Primaire;
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Color CouleurB { get; set; } = Theme.Hex("#F59E0B");

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public GraphiqueBarres()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Surface;
    }

    // Met à jour les valeurs affichées et redessine.
    public void Definir(IEnumerable<Point> points)
    {
        _points = points.ToList();
        Invalidate();
    }

    private Rectangle ZoneTrace => new(Theme.Px(44), Theme.Px(36), Width - Theme.Px(56), Height - Theme.Px(70));

    // Survol à la souris : met en évidence l'élément pointé.
    protected override void OnMouseMove(MouseEventArgs e)
    {
        int i = -1;
        if (_points.Count > 0 && ZoneTrace.Contains(e.Location))
            i = Math.Min(_points.Count - 1, (e.X - ZoneTrace.Left) * _points.Count / Math.Max(1, ZoneTrace.Width));
        if (i != _survol) { _survol = i; Invalidate(); }
        base.OnMouseMove(e);
    }

    protected override void OnMouseLeave(EventArgs e) { _survol = -1; Invalidate(); base.OnMouseLeave(e); }

    // Arrondit le maximum de l'axe à une valeur « ronde » (5, 10, 25, 50, 100…).
    private static int Arrondir(int max)
    {
        if (max <= 5) return 5;
        double p = Math.Pow(10, Math.Floor(Math.Log10(max)));
        foreach (var m in new[] { 1, 2, 2.5, 5, 10 })
            if (m * p >= max) return (int)(m * p);
        return max;
    }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        Theme.Qualite(g);

        // Légende
        int lx = Theme.Px(44);
        foreach (var (nom, couleur) in new[] { (SerieA, CouleurA), (SerieB, CouleurB) })
        {
            Theme.RemplirArrondi(g, couleur, new RectangleF(lx, Theme.Px(8), Theme.Px(12), Theme.Px(12)), Theme.Px(3));
            Theme.Ecrire(g, nom, Theme.Police(9f), Theme.TexteSecondaire, new Rectangle(lx + Theme.Px(18), Theme.Px(4), Theme.Px(90), Theme.Px(20)));
            lx += Theme.Px(100);
        }

        var z = ZoneTrace;
        if (_points.Count == 0 || z.Width < 20 || z.Height < 20)
        {
            Theme.Ecrire(g, "Aucun mouvement sur la période", Theme.Police(10f), Theme.TexteDiscret, z,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        int max = Arrondir(Math.Max(1, _points.Max(p => Math.Max(p.ValeurA, p.ValeurB))));

        // Grille horizontale + graduations
        using (var pen = new Pen(Theme.Bordure) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
        {
            for (int k = 0; k <= 4; k++)
            {
                int y = z.Bottom - z.Height * k / 4;
                g.DrawLine(pen, z.Left, y, z.Right, y);
                Theme.Ecrire(g, (max * k / 4).ToString("N0"), Theme.Police(8.5f), Theme.TexteDiscret,
                    new Rectangle(0, y - Theme.Px(10), z.Left - Theme.Px(8), Theme.Px(20)), TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
        }

        float groupe = z.Width / (float)_points.Count;
        float barre = Math.Min(Theme.Px(26), groupe * 0.28f);
        float ecart = Theme.Px(4);

        for (int i = 0; i < _points.Count; i++)
        {
            var p = _points[i];
            float cx = z.Left + groupe * i + groupe / 2;

            if (i == _survol)
                Theme.RemplirArrondi(g, Theme.SurfaceDouce, new RectangleF(z.Left + groupe * i + 2, z.Top, groupe - 4, z.Height), Theme.Px(6));

            DessinerBarre(g, cx - barre - ecart / 2, barre, p.ValeurA, max, z, CouleurA, i == _survol);
            DessinerBarre(g, cx + ecart / 2, barre, p.ValeurB, max, z, CouleurB, i == _survol);

            Theme.Ecrire(g, p.Libelle, i == _survol ? Theme.PoliceSemi(9f) : Theme.Police(9f), i == _survol ? Theme.Texte : Theme.TexteSecondaire,
                new Rectangle((int)(cx - groupe / 2), z.Bottom + Theme.Px(6), (int)groupe, Theme.Px(20)), TextFormatFlags.HorizontalCenter);
        }
    }

    // Dessine une barre de l'histogramme et sa valeur au-dessus.
    private static void DessinerBarre(Graphics g, float x, float l, int valeur, int max, Rectangle z, Color c, bool survol)
    {
        float h = valeur <= 0 ? 0 : Math.Max(Theme.Px(3), z.Height * valeur / (float)max);
        if (h > 0)
        {
            var r = new RectangleF(x, z.Bottom - h, l, h + Theme.Px(4)); // le bas est masqué par la ligne de base
            var region = g.Clip;
            g.SetClip(new RectangleF(x, z.Top - 2, l, z.Height + 2));
            Theme.RemplirArrondi(g, survol ? c : Color.FromArgb(220, c), r, Theme.Px(4));
            g.Clip = region;
        }
        if (survol || valeur > 0)
            Theme.Ecrire(g, valeur.ToString("N0"), Theme.PoliceSemi(8.5f), survol ? Theme.Texte : Theme.TexteDiscret,
                new Rectangle((int)(x - Theme.Px(10)), (int)(z.Bottom - h - Theme.Px(20)), (int)l + Theme.Px(20), Theme.Px(18)),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Bottom);
    }
}
