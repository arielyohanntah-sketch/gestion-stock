// =====================================================================
//  Fichier : Ui/Controles/BoutonModerne.cs
//  Rôle    : Composant « bouton » : coins arrondis, icône, variantes de couleur,
//            états survol / appui / désactivé / chargement.
// =====================================================================

using System.ComponentModel;

namespace GestionStock.Ui.Controles;

public enum VarianteBouton { Primaire, Secondaire, Danger, DangerPlein, Fantome, Succes }

/// <summary>Bouton plat aux coins arrondis, avec icône et états survol / appui / chargement.</summary>
public class BoutonModerne : Button
{
    private bool _survol, _appui, _chargement;
    private VarianteBouton _variante = VarianteBouton.Primaire;
    private string? _icone;
    private string _texteAvantChargement = "";

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public BoutonModerne()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                 ControlStyles.SupportsTransparentBackColor, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Font = Theme.PoliceSemi(10f);
        Cursor = Cursors.Hand;
        Size = Theme.Taille(140, 40);
        UseVisualStyleBackColor = false;
    }

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public BoutonModerne(string texte, VarianteBouton variante = VarianteBouton.Primaire, string? icone = null) : this()
    {
        Text = texte;
        _variante = variante;
        _icone = icone;
        AjusterLargeur();
    }

    [Category("Apparence"), DefaultValue(VarianteBouton.Primaire), Description("Style du bouton")]
    public VarianteBouton Variante { get => _variante; set { _variante = value; Invalidate(); } }

    [Category("Apparence"), DefaultValue(null), Description("Glyphe de la police Segoe Fluent Icons")]
    public string? Icone { get => _icone; set { _icone = value; Invalidate(); } }

    [Category("Apparence"), DefaultValue(8)]
    public int Rayon { get => _rayon; set { _rayon = value; Invalidate(); } }
    private int _rayon = 8;

    /// <summary>Affiche un texte d'attente et désactive le bouton.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Chargement
    {
        get => _chargement;
        set
        {
            if (_chargement == value) return;
            _chargement = value;
            if (value) { _texteAvantChargement = Text; Text = "Veuillez patienter…"; Enabled = false; }
            else { Text = _texteAvantChargement; Enabled = true; }
            Invalidate();
        }
    }

    /// <summary>Calcule la largeur idéale à partir du texte et de l'icône.</summary>
    public void AjusterLargeur()
    {
        int l = TextRenderer.MeasureText(Text, Font).Width + Theme.Px(36);
        if (!string.IsNullOrEmpty(_icone)) l += Theme.Px(26);
        Width = Math.Max(l, Theme.Px(96));
    }

    protected override void OnMouseEnter(EventArgs e) { _survol = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _survol = _appui = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { _appui = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _appui = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

    private (Color fond, Color texte, Color bordure) Couleurs()
    {
        Color parent = Theme.FondParent(this);
        if (!Enabled && !_chargement)
            return (Theme.Bordure, Theme.TexteDiscret, Color.Empty);

        return _variante switch
        {
            VarianteBouton.Primaire => (_appui ? Theme.Hex("#1E40AF") : _survol ? Theme.PrimaireFonce : Theme.Primaire,
                                        Color.White, Color.Empty),
            VarianteBouton.Succes => (_appui ? Theme.Hex("#166534") : _survol ? Theme.Hex("#15803D") : Theme.Succes,
                                      Color.White, Color.Empty),
            VarianteBouton.DangerPlein => (_appui ? Theme.Hex("#991B1B") : _survol ? Theme.Hex("#B91C1C") : Theme.Danger,
                                           Color.White, Color.Empty),
            VarianteBouton.Danger => (_appui ? Theme.Hex("#FECACA") : _survol ? Theme.DangerClair : Theme.Surface,
                                      Theme.Danger, Theme.Hex("#FCA5A5")),
            VarianteBouton.Fantome => (_appui ? Theme.Bordure : _survol ? Theme.Hex("#EEF2F7") : parent,
                                       Theme.TexteSecondaire, Color.Empty),
            _ => (_appui ? Theme.Bordure : _survol ? Theme.SurfaceDouce : Theme.Surface,
                  Theme.Texte, Theme.BordureForte)
        };
    }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Theme.FondParent(this));
        Theme.Qualite(g);

        var (fond, texte, bordure) = Couleurs();
        if (_chargement) fond = Theme.Melanger(fond, Color.White, 0.25f);

        var r = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        float rayon = Theme.Px(Rayon);
        Theme.RemplirArrondi(g, fond, r, rayon);
        if (bordure != Color.Empty) Theme.TracerArrondi(g, bordure, r, rayon);

        if (Focused && ShowFocusCues)
        {
            var rf = RectangleF.Inflate(r, -Theme.Px(2), -Theme.Px(2));
            Theme.TracerArrondi(g, Color.FromArgb(140, _variante is VarianteBouton.Primaire or VarianteBouton.Succes or VarianteBouton.DangerPlein ? Color.White : Theme.Primaire), rf, rayon - 2, 1.5f);
        }

        // Contenu centré : icône + texte
        bool avecIcone = !string.IsNullOrEmpty(_icone);
        int largeurTexte = string.IsNullOrEmpty(Text) ? 0 : TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.NoPadding).Width;
        int largeurIcone = avecIcone ? Theme.Px(18) : 0;
        int ecart = avecIcone && largeurTexte > 0 ? Theme.Px(8) : 0;
        int total = largeurTexte + largeurIcone + ecart;
        int x = Math.Max(Theme.Px(8), (Width - total) / 2);

        if (avecIcone)
        {
            Theme.Glyphe(g, _icone!, 11f, texte, new Rectangle(x, 0, largeurIcone, Height));
            x += largeurIcone + ecart;
        }
        if (largeurTexte > 0)
            Theme.Ecrire(g, Text, Font, texte, new Rectangle(x, 0, Width - x - Theme.Px(6), Height));
    }
}
