// =====================================================================
//  Fichier : Ui/Controles/Cartes.cs
//  Rôle    : Composants de mise en page : carte, en-tête de carte, carte d'indicateur,
//            bandeau de message, champ de formulaire, en-tête et pied de dialogue, pastille.
// =====================================================================

using System.ComponentModel;

namespace GestionStock.Ui.Controles;

/// <summary>Panneau blanc aux coins arrondis (« carte »). Accepte des contrôles enfants dans le Concepteur.</summary>
public class Carte : Panel
{
    private int _rayon = 12;

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public Carte()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Surface;
        Padding = new Padding(20);
    }

    [Category("Apparence"), DefaultValue(12)]
    public int Rayon { get => _rayon; set { _rayon = value; Invalidate(); } }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Theme.FondParent(this));
        Theme.Qualite(g);
        var r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        Theme.RemplirArrondi(g, BackColor, r, Theme.Px(_rayon));
        Theme.TracerArrondi(g, Theme.Bordure, r, Theme.Px(_rayon));
    }
}

/// <summary>En-tête de carte : pastille d'icône, titre et sous-titre.</summary>
public class EnTeteCarte : Control
{
    private string _sousTitre = "";
    private string? _icone;
    private Color _couleur = Theme.Primaire;

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public EnTeteCarte()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Size = new Size(300, 52);
    }

    [Category("Apparence"), DefaultValue("")]
    public string SousTitre { get => _sousTitre; set { _sousTitre = value ?? ""; Invalidate(); } }

    [Category("Apparence"), DefaultValue(null)]
    public string? Icone { get => _icone; set { _icone = value; Invalidate(); } }

    [Category("Apparence"), DefaultValue(typeof(Color), "37, 99, 235")]
    public Color Couleur { get => _couleur; set { _couleur = value; Invalidate(); } }

    protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Theme.Qualite(g);
        int x = 0;
        if (!string.IsNullOrEmpty(_icone))
        {
            var rc = new Rectangle(0, Theme.Px(2), Theme.Px(30), Theme.Px(30));
            Theme.RemplirArrondi(g, Color.FromArgb(28, _couleur), rc, Theme.Px(8));
            Theme.Glyphe(g, _icone, 11f, _couleur, rc);
            x = Theme.Px(40);
        }
        Theme.Ecrire(g, Text, Theme.PoliceSemi(12f), Theme.Texte, new Rectangle(x, 0, Width - x, Theme.Px(32)));
        if (_sousTitre.Length > 0)
            Theme.Ecrire(g, _sousTitre, Theme.Police(9f), Theme.TexteDiscret, new Rectangle(x, Theme.Px(28), Width - x, Theme.Px(20)));
    }
}

/// <summary>Carte d'indicateur clé (KPI) : icône, libellé, valeur et commentaire.</summary>
public class CarteKpi : Control
{
    private string _libelle = "Indicateur", _valeur = "—", _commentaire = "";
    private string? _icone = Icones.Graphique;
    private Color _couleur = Theme.Primaire;

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public CarteKpi()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(260, 118);
    }

    [Category("Apparence"), DefaultValue("Indicateur")]
    public string Libelle { get => _libelle; set { _libelle = value ?? ""; Invalidate(); } }

    [Category("Apparence"), DefaultValue("—")]
    public string Valeur { get => _valeur; set { _valeur = value ?? ""; Invalidate(); } }

    [Category("Apparence"), DefaultValue("")]
    public string Commentaire { get => _commentaire; set { _commentaire = value ?? ""; Invalidate(); } }

    [Category("Apparence"), DefaultValue("")]
    public string? Icone { get => _icone; set { _icone = value; Invalidate(); } }

    [Category("Apparence"), DefaultValue(typeof(Color), "37, 99, 235")]
    public Color Couleur { get => _couleur; set { _couleur = value; Invalidate(); } }

    // Met à jour les valeurs affichées et redessine.
    public void Definir(string valeur, string commentaire, Color? couleur = null)
    {
        _valeur = valeur;
        _commentaire = commentaire;
        if (couleur.HasValue) _couleur = couleur.Value;
        Invalidate();
    }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Theme.FondParent(this));
        Theme.Qualite(g);
        var r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        Theme.RemplirArrondi(g, Theme.Surface, r, Theme.Px(12));
        Theme.TracerArrondi(g, Theme.Bordure, r, Theme.Px(12));

        using (var clip = Theme.Arrondi(r, Theme.Px(12)))
        {
            g.SetClip(clip);
            using var b = new SolidBrush(_couleur);
            g.FillRectangle(b, 0, 0, Theme.Px(4), Height);
            g.ResetClip();
        }

        int p = Theme.Px(20);
        var rIcone = new Rectangle(Width - p - Theme.Px(40), p, Theme.Px(40), Theme.Px(40));
        Theme.RemplirArrondi(g, Color.FromArgb(30, _couleur), rIcone, Theme.Px(10));
        if (!string.IsNullOrEmpty(_icone)) Theme.Glyphe(g, _icone, 14f, _couleur, rIcone);

        int l = rIcone.Left - p - Theme.Px(8);
        Theme.Ecrire(g, _libelle.ToUpperInvariant(), Theme.PoliceSemi(8.5f), Theme.TexteDiscret, new Rectangle(p, p, l, Theme.Px(18)));
        Theme.Ecrire(g, _valeur, Theme.PoliceSemi(20f), Theme.Texte, new Rectangle(p, p + Theme.Px(20), Width - 2 * p, Theme.Px(42)));
        Theme.Ecrire(g, _commentaire, Theme.Police(9f), Theme.TexteSecondaire, new Rectangle(p, Height - p - Theme.Px(18), Width - 2 * p, Theme.Px(20)));
    }
}

/// <summary>Bandeau d'information coloré (succès, alerte, erreur, info) dont la hauteur suit le message.</summary>
public class Bandeau : Control
{
    private Color _fond = Theme.PrimaireTresClair, _texte = Theme.PrimaireFonce;
    private string _icone = Icones.Info;
    private string _message = "Message d'information";
    private int _espaceBas = 12, _derniereLargeur;

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public Bandeau()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(300, 56);
        Font = Theme.Police(9.5f);
    }

    /// <summary>Message affiché (stocké à part : Control.Text est perdu si la fenêtre est créée plus tard).</summary>
    [Category("Apparence"), DefaultValue("Message d'information")]
    public string Message { get => _message; set { _message = value ?? ""; AjusterHauteur(); Invalidate(); } }

    /// <summary>Espace laissé sous le bandeau (pour l'empiler avec d'autres champs).</summary>
    [Category("Disposition"), DefaultValue(12)]
    public int EspaceBas { get => _espaceBas; set { _espaceBas = value; AjusterHauteur(); Invalidate(); } }

    // Affiche un message d'information (bleu).
    public void Info(string m) => Definir(m, Theme.PrimaireTresClair, Theme.PrimaireFonce, Icones.Info);
    // Affiche un message de réussite (vert).
    public void Succes(string m) => Definir(m, Theme.SuccesClair, Theme.Hex("#166534"), Icones.Valider);
    // Affiche un avertissement (orange).
    public void Alerte(string m) => Definir(m, Theme.AlerteClair, Theme.Hex("#92400E"), Icones.Avertissement);
    // Affiche un message d'erreur (rouge).
    public void Erreur(string m) => Definir(m, Theme.DangerClair, Theme.Hex("#991B1B"), Icones.Erreur);

    // Met à jour les valeurs affichées et redessine.
    private void Definir(string message, Color fond, Color texte, string icone)
    {
        _message = message;
        _fond = fond;
        _texte = texte;
        _icone = icone;
        AjusterHauteur();
        Visible = true;
        Invalidate();
    }

    private int Bas => Theme.Px(_espaceBas);

    // Adapte la hauteur à la longueur du message.
    private void AjusterHauteur()
    {
        if (string.IsNullOrEmpty(_message) || Width <= 0) return;
        int l = Math.Max(50, Width - Theme.Px(52));
        int h = TextRenderer.MeasureText(_message, Font, new Size(l, 0), TextFormatFlags.WordBreak).Height;
        int voulu = Math.Max(Theme.Px(44), h + Theme.Px(22)) + Bas;
        if (Height != voulu) Height = voulu;
    }

    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        if (Width != _derniereLargeur) { _derniereLargeur = Width; AjusterHauteur(); Invalidate(); }
    }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Theme.FondParent(this));
        Theme.Qualite(g);
        int h = Height - Bas;
        Theme.RemplirArrondi(g, _fond, new RectangleF(0, 0, Width - 1, h - 1), Theme.Px(8));
        Theme.Glyphe(g, _icone, 11f, _texte, new Rectangle(Theme.Px(10), 0, Theme.Px(24), h));
        TextRenderer.DrawText(g, _message, Font, new Rectangle(Theme.Px(42), Theme.Px(10), Width - Theme.Px(52), h - Theme.Px(20)),
            _texte, TextFormatFlags.WordBreak | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
    }
}

/// <summary>
/// Champ de formulaire : libellé au-dessus, aide facultative en dessous.
/// Déposer dedans un ChampTexte, une ListeDeroulante ou un SelecteurDate (Dock = Top).
/// </summary>
public class ChampFormulaire : Panel
{
    private string _libelle = "Libellé", _aide = "";

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public ChampFormulaire()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
        Padding = new Padding(0, 24, 0, 0);
        Size = new Size(300, 78);
    }

    [Category("Apparence"), DefaultValue("Libellé")]
    public string Libelle { get => _libelle; set { _libelle = value ?? ""; Invalidate(); } }

    [Category("Apparence"), DefaultValue("")]
    public string Aide { get => _aide; set { _aide = value ?? ""; Invalidate(); } }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Theme.Ecrire(g, _libelle, Theme.PoliceSemi(9f), Theme.TexteSecondaire,
            new Rectangle(0, 0, Width, Padding.Top - Theme.Px(2)), TextFormatFlags.Left | TextFormatFlags.Bottom);
        if (_aide.Length > 0)
        {
            int y = Padding.Top + (Controls.Count > 0 ? Controls[0].Height : Theme.Px(42)) + Theme.Px(2);
            Theme.Ecrire(g, _aide, Theme.Police(8.5f), Theme.TexteDiscret, new Rectangle(0, y, Width, Theme.Px(18)));
        }
    }
}

/// <summary>Pied de fenêtre de dialogue (fond gris clair, filet en haut) qui accueille les boutons.</summary>
public class PiedDialogue : Panel
{
    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public PiedDialogue()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.SurfaceDouce;
        Padding = new Padding(24, 15, 24, 15);
        Size = new Size(500, 70);
    }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(BackColor);
        using var pen = new Pen(Theme.Bordure);
        e.Graphics.DrawLine(pen, 0, 0, Width, 0);
    }
}

/// <summary>En-tête de fenêtre de dialogue : icône, titre, sous-titre (accueille le bouton Fermer).</summary>
public class EnTeteDialogue : Panel
{
    private string _sousTitre = "";
    private string? _icone = Icones.Info;

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public EnTeteDialogue()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Surface;
        Size = new Size(500, 84);
    }

    [Category("Apparence"), DefaultValue("")]
    public string SousTitre { get => _sousTitre; set { _sousTitre = value ?? ""; Invalidate(); } }

    [Category("Apparence"), DefaultValue("")]
    public string? Icone { get => _icone; set { _icone = value; Invalidate(); } }

    [System.Diagnostics.CodeAnalysis.AllowNull, Browsable(true), EditorBrowsable(EditorBrowsableState.Always), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public override string Text { get => base.Text; set { base.Text = value; Invalidate(); } }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        Theme.Qualite(g);
        var rc = new Rectangle(Theme.Px(24), Theme.Px(22), Theme.Px(42), Theme.Px(42));
        Theme.RemplirArrondi(g, Theme.PrimaireTresClair, rc, Theme.Px(10));
        if (!string.IsNullOrEmpty(_icone)) Theme.Glyphe(g, _icone, 14f, Theme.Primaire, rc);
        Theme.Ecrire(g, Text, Theme.PoliceSemi(13f), Theme.Texte, new Rectangle(Theme.Px(80), Theme.Px(20), Width - Theme.Px(130), Theme.Px(26)));
        Theme.Ecrire(g, _sousTitre, Theme.Police(9.5f), Theme.TexteSecondaire, new Rectangle(Theme.Px(80), Theme.Px(46), Width - Theme.Px(110), Theme.Px(20)));
        using var pen = new Pen(Theme.Bordure);
        g.DrawLine(pen, 0, Height - 1, Width, Height - 1);
    }
}

/// <summary>Pastille arrondie avec icône et texte (ex. « ESPACE SÉCURISÉ »).</summary>
public class PastilleTexte : Control
{
    private string? _icone = Icones.Cadenas;

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public PastilleTexte()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Font = Theme.PoliceSemi(8.5f);
        Size = new Size(170, 28);
    }

    [Category("Apparence"), DefaultValue("")]
    public string? Icone { get => _icone; set { _icone = value; Invalidate(); } }

    protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Theme.FondParent(this));
        Theme.Qualite(g);
        int lt = TextRenderer.MeasureText(Text, Font).Width;
        var r = new Rectangle(0, 0, Math.Min(Width - 1, lt + Theme.Px(44)), Height - 1);
        Theme.RemplirArrondi(g, Theme.PrimaireTresClair, r, r.Height / 2f);
        if (!string.IsNullOrEmpty(_icone)) Theme.Glyphe(g, _icone, 9f, Theme.Primaire, new Rectangle(Theme.Px(10), 0, Theme.Px(18), r.Height));
        Theme.Ecrire(g, Text, Font, Theme.Primaire, new Rectangle(Theme.Px(32), 0, lt + 4, r.Height));
    }
}
