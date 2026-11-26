// =====================================================================
//  Fichier : Ui/Controles/Navigation.cs
//  Rôle    : Composants de navigation : élément du menu latéral, onglets « pilule »,
//            bouton-icône, logo, carte utilisateur et en-tête de page.
// =====================================================================

using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace GestionStock.Ui.Controles;

/// <summary>Élément du menu latéral (icône + libellé + indicateur de page active).</summary>
public class BoutonNav : Control
{
    private bool _survol, _actif;
    private string? _icone = Icones.Accueil;

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public BoutonNav()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        Size = new Size(240, 40);
        Cursor = Cursors.Hand;
        TabStop = true;
    }

    [Category("Apparence"), DefaultValue("")]
    public string? Icone { get => _icone; set { _icone = value; Invalidate(); } }

    [Category("Apparence"), DefaultValue(false), Description("Page actuellement affichée")]
    public bool Actif { get => _actif; set { _actif = value; Invalidate(); } }

    protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }
    protected override void OnMouseEnter(EventArgs e) { _survol = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _survol = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

    // Gestion du clavier (Échap pour fermer, Entrée/Espace pour activer).
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode is Keys.Enter or Keys.Space) OnClick(EventArgs.Empty);
        base.OnKeyDown(e);
    }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Theme.Barre);
        Theme.Qualite(g);
        var r = new RectangleF(Theme.Px(12), Theme.Px(2), Width - Theme.Px(24), Height - Theme.Px(4));

        if (_actif) Theme.RemplirArrondi(g, Theme.Primaire, r, Theme.Px(8));
        else if (_survol || Focused) Theme.RemplirArrondi(g, Theme.BarreSurvol, r, Theme.Px(8));

        Color c = _actif ? Color.White : _survol ? Theme.Hex("#E2E8F0") : Theme.BarreTexte;
        if (!string.IsNullOrEmpty(_icone)) Theme.Glyphe(g, _icone, 12f, c, new Rectangle((int)r.X + Theme.Px(10), 0, Theme.Px(24), Height));
        Theme.Ecrire(g, Text, _actif ? Theme.PoliceSemi(10f) : Theme.Police(10f), c,
            new Rectangle((int)r.X + Theme.Px(44), 0, (int)r.Width - Theme.Px(48), Height));
    }
}

/// <summary>Sélecteur à onglets « pilule » (ex. Tous / À commander / Ruptures). Sa largeur suit ses éléments.</summary>
[DefaultEvent("SelectionChangee")]
public class OngletsSegment : Control
{
    private string[] _elements = { "Onglet 1", "Onglet 2" };
    private int _selection, _survol = -1;

    public event EventHandler? SelectionChangee;

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public OngletsSegment()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Font = Theme.PoliceSemi(9.5f);
        Size = new Size(200, 38);
        Cursor = Cursors.Hand;
    }

    [Category("Apparence"), DefaultValue(null), Description("Libellés des onglets")]
    public string[] Elements
    {
        get => _elements;
        set { _elements = value ?? Array.Empty<string>(); _selection = 0; AjusterLargeur(); Invalidate(); }
    }

    [Category("Comportement"), DefaultValue(0)]
    public int Selection
    {
        get => _selection;
        set
        {
            if (value == _selection || value < 0 || value >= _elements.Length) return;
            _selection = value;
            Invalidate();
            SelectionChangee?.Invoke(this, EventArgs.Empty);
        }
    }

    // Largeur d'un onglet (texte + marges).
    private int LargeurElement(int i) => TextRenderer.MeasureText(_elements[i], Font).Width + Theme.Px(28);

    // Adapte la largeur du contrôle à son contenu.
    private void AjusterLargeur()
    {
        if (_elements.Length > 0) Width = _elements.Select((_, i) => LargeurElement(i)).Sum() + Theme.Px(8);
    }

    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); AjusterLargeur(); }

    // Rectangle occupé par l'onglet n° i.
    private Rectangle Zone(int i)
    {
        int x = Theme.Px(4);
        for (int k = 0; k < i; k++) x += LargeurElement(k);
        return new Rectangle(x, Theme.Px(4), LargeurElement(i), Height - Theme.Px(8));
    }

    // Numéro de l'onglet situé sous le point donné (-1 si aucun).
    private int IndexA(Point p)
    {
        for (int i = 0; i < _elements.Length; i++) if (Zone(i).Contains(p)) return i;
        return -1;
    }

    // Survol à la souris : met en évidence l'élément pointé.
    protected override void OnMouseMove(MouseEventArgs e)
    {
        int i = IndexA(e.Location);
        if (i != _survol) { _survol = i; Invalidate(); }
        base.OnMouseMove(e);
    }

    protected override void OnMouseLeave(EventArgs e) { _survol = -1; Invalidate(); base.OnMouseLeave(e); }

    // Clic : sélectionne l'onglet cliqué.
    protected override void OnMouseClick(MouseEventArgs e)
    {
        int i = IndexA(e.Location);
        if (i >= 0) Selection = i;
        base.OnMouseClick(e);
    }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Theme.FondParent(this));
        Theme.Qualite(g);
        Theme.RemplirArrondi(g, Theme.Hex("#E9EEF5"), new RectangleF(0, 0, Width - 1, Height - 1), Theme.Px(10));
        for (int i = 0; i < _elements.Length; i++)
        {
            var z = Zone(i);
            if (i == _selection)
            {
                Theme.RemplirArrondi(g, Theme.Surface, z, Theme.Px(8));
                Theme.TracerArrondi(g, Theme.Bordure, z, Theme.Px(8));
            }
            Color c = i == _selection ? Theme.Primaire : i == _survol ? Theme.Texte : Theme.TexteSecondaire;
            Theme.Ecrire(g, _elements[i], Font, c, z, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}

/// <summary>Bouton-icône plat (barre de titre, carte utilisateur…) avec couleurs de survol.</summary>
public class BoutonIcone : Label
{
    private Color _normal = Theme.TexteSecondaire;

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public BoutonIcone()
    {
        Font = Theme.Icone(9f);
        TextAlign = ContentAlignment.MiddleCenter;
        Cursor = Cursors.Hand;
        AutoSize = false;
        Size = new Size(46, 36);
        BackColor = Color.Transparent;
        ForeColor = _normal;
        Text = Icones.Fermer;
    }

    [Category("Apparence"), DefaultValue(typeof(Color), "Transparent")]
    public override Color BackColor { get => base.BackColor; set => base.BackColor = value; }

    [Category("Apparence"), DefaultValue(typeof(Color), "220, 38, 38")]
    public Color FondSurvol { get; set; } = Theme.Danger;

    [Category("Apparence"), DefaultValue(typeof(Color), "White")]
    public Color TexteSurvol { get; set; } = Color.White;

    private Color _fondNormal;

    protected override void OnMouseEnter(EventArgs e)
    {
        _normal = ForeColor;
        _fondNormal = BackColor;
        BackColor = FondSurvol;
        ForeColor = TexteSurvol;
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        BackColor = _fondNormal;
        ForeColor = _normal;
        base.OnMouseLeave(e);
    }
}

/// <summary>Logo de l'application : carré dégradé + nom + sous-titre.</summary>
public class LogoApplication : Control
{
    private string _sousTitre = "Pièces de rechange";
    private Color _couleurSousTitre = Theme.BarreTexte;

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public LogoApplication()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        Text = "GestStock";
        ForeColor = Color.White;
        BackColor = Theme.Barre;
        Padding = new Padding(24, 0, 0, 0);
        Size = new Size(240, 80);
    }

    [Category("Apparence"), DefaultValue("Pièces de rechange")]
    public string SousTitre { get => _sousTitre; set { _sousTitre = value ?? ""; Invalidate(); } }

    [Category("Apparence"), DefaultValue(typeof(Color), "148, 163, 184")]
    public Color CouleurSousTitre { get => _couleurSousTitre; set { _couleurSousTitre = value; Invalidate(); } }

    protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        if (BackColor.A == 255) g.Clear(BackColor);
        Theme.Qualite(g);
        int t = Theme.Px(42);
        var r = new Rectangle(Padding.Left, (Height - t) / 2, t, t);
        using (var b = new LinearGradientBrush(r, Theme.Hex("#60A5FA"), Theme.Primaire, 45f))
        using (var p = Theme.Arrondi(r, Theme.Px(11)))
            g.FillPath(b, p);
        Theme.Glyphe(g, Icones.Article, 14f, Color.White, r);
        int x = r.Right + Theme.Px(12);
        Theme.Ecrire(g, Text, Theme.PoliceSemi(14f), ForeColor, new Rectangle(x, r.Top - Theme.Px(4), Width - x, Theme.Px(28)));
        Theme.Ecrire(g, _sousTitre, Theme.Police(8.5f), _couleurSousTitre, new Rectangle(x, r.Top + Theme.Px(22), Width - x, Theme.Px(20)));
    }
}

/// <summary>Carte de l'utilisateur connecté (bas du menu) : avatar, nom, rôle. Accueille des boutons-icônes à droite.</summary>
public class CarteUtilisateur : Panel
{
    private string _nom = "Nom de l'utilisateur", _detail = "Rôle · identifiant", _initiales = "NU";

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public CarteUtilisateur()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Barre;
        Padding = new Padding(14, 10, 10, 12);
        Size = new Size(240, 76);
    }

    [Category("Apparence"), DefaultValue("Nom de l'utilisateur")]
    public string NomComplet { get => _nom; set { _nom = value ?? ""; Invalidate(); } }

    [Category("Apparence"), DefaultValue("Rôle · identifiant")]
    public string Detail { get => _detail; set { _detail = value ?? ""; Invalidate(); } }

    [Category("Apparence"), DefaultValue("NU")]
    public string Initiales { get => _initiales; set { _initiales = value ?? ""; Invalidate(); } }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        Theme.Qualite(g);
        using (var pen = new Pen(Theme.BarreSurvol)) g.DrawLine(pen, 0, 0, Width, 0);
        int droite = Controls.Cast<Control>().Where(c => c.Visible).Select(c => c.Left).DefaultIfEmpty(Width).Min() - Theme.Px(4);
        int t = Theme.Px(38);
        var ra = new Rectangle(Padding.Left, (Height - t) / 2, t, t);
        using (var b = new LinearGradientBrush(ra, Theme.Hex("#A78BFA"), Theme.Primaire, 45f))
            g.FillEllipse(b, ra);
        Theme.Ecrire(g, _initiales, Theme.PoliceSemi(10.5f), Color.White, ra, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        int x = ra.Right + Theme.Px(10);
        Theme.Ecrire(g, _nom, Theme.PoliceSemi(9.5f), Color.White, new Rectangle(x, ra.Top, droite - x, Theme.Px(20)));
        Theme.Ecrire(g, _detail, Theme.Police(8.5f), Theme.BarreTexte, new Rectangle(x, ra.Top + Theme.Px(20), droite - x, Theme.Px(18)));
    }
}

/// <summary>
/// En-tête de la fenêtre principale : icône, titre et sous-titre de la page à gauche ;
/// date et serveur connecté à droite (à gauche des boutons déposés dedans).
/// </summary>
public class EnTetePage : Panel
{
    private string _sousTitre = "Sous-titre de la page", _serveur = @"(localdb)\MSSQLLocalDB · gestion_stock";
    private string? _icone = Icones.TableauBord;

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public EnTetePage()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Surface;
        Size = new Size(1000, 76);
        Text = "Titre de la page";
    }

    [System.Diagnostics.CodeAnalysis.AllowNull, Browsable(true), EditorBrowsable(EditorBrowsableState.Always), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public override string Text { get => base.Text; set { base.Text = value; Invalidate(); } }

    [Category("Apparence"), DefaultValue("Sous-titre de la page")]
    public string SousTitre { get => _sousTitre; set { _sousTitre = value ?? ""; Invalidate(); } }

    [Category("Apparence"), DefaultValue("")]
    public string? Icone { get => _icone; set { _icone = value; Invalidate(); } }

    [Category("Apparence"), DefaultValue(@"(localdb)\MSSQLLocalDB · gestion_stock")]
    public string Serveur { get => _serveur; set { _serveur = value ?? ""; Invalidate(); } }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        Theme.Qualite(g);
        using (var pen = new Pen(Theme.Bordure)) g.DrawLine(pen, 0, Height - 1, Width, Height - 1);

        int droite = Controls.Cast<Control>().Where(c => c.Visible).Select(c => c.Left).DefaultIfEmpty(Width - Theme.Px(4)).Min() - Theme.Px(20);
        int largeurInfo = Theme.Px(320);
        int largeurTitre = Math.Max(Theme.Px(120), droite - largeurInfo - Theme.Px(100));

        var ri = new Rectangle(Theme.Px(24), (Height - Theme.Px(40)) / 2, Theme.Px(40), Theme.Px(40));
        Theme.RemplirArrondi(g, Theme.PrimaireTresClair, ri, Theme.Px(10));
        if (!string.IsNullOrEmpty(_icone)) Theme.Glyphe(g, _icone, 13f, Theme.Primaire, ri);
        Theme.Ecrire(g, Text, Theme.PoliceSemi(15f), Theme.Texte, new Rectangle(Theme.Px(78), ri.Top - Theme.Px(4), largeurTitre, Theme.Px(28)));
        Theme.Ecrire(g, _sousTitre, Theme.Police(9.5f), Theme.TexteSecondaire, new Rectangle(Theme.Px(78), ri.Top + Theme.Px(24), largeurTitre, Theme.Px(20)));

        var culture = System.Globalization.CultureInfo.GetCultureInfo("fr-FR");
        string date = culture.TextInfo.ToTitleCase(DateTime.Now.ToString("dddd d MMMM yyyy", culture));
        Theme.Ecrire(g, date, Theme.PoliceSemi(9.5f), Theme.Texte, new Rectangle(droite - largeurInfo, ri.Top - Theme.Px(2), largeurInfo, Theme.Px(22)), TextFormatFlags.Right);
        var fs = Theme.Police(8.5f);
        int ls = Math.Min(largeurInfo, TextRenderer.MeasureText(_serveur, fs).Width);
        Theme.Ecrire(g, _serveur, fs, Theme.TexteSecondaire, new Rectangle(droite - largeurInfo, ri.Top + Theme.Px(22), largeurInfo, Theme.Px(20)), TextFormatFlags.Right);
        using var bp = new SolidBrush(Theme.Succes);
        g.FillEllipse(bp, droite - ls - Theme.Px(14), ri.Top + Theme.Px(28), Theme.Px(8), Theme.Px(8));
    }
}
