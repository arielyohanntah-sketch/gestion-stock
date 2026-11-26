// =====================================================================
//  Fichier : Ui/Controles/ChampTexte.cs
//  Rôle    : Composant « zone de saisie » : cadre arrondi, icône, texte indicatif,
//            mode mot de passe (œil), filtres numériques et état d'erreur.
// =====================================================================

using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace GestionStock.Ui.Controles;

public enum TypeSaisie { Texte, Entier, Decimal }

/// <summary>Zone de saisie arrondie avec icône, texte indicatif, état d'erreur et bouton « afficher le mot de passe ».</summary>
[DefaultEvent("TextChanged")]
public class ChampTexte : UserControl
{
    private readonly TextBox _saisie = new();
    private readonly Label _oeil = new();
    private string? _icone;
    private bool _focus, _erreur, _motDePasse;

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public ChampTexte()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Surface;
        Size = new Size(240, 42);
        Cursor = Cursors.IBeam;

        _saisie.BorderStyle = BorderStyle.None;
        _saisie.Font = Theme.Police(10.5f);
        _saisie.BackColor = Theme.Surface;
        _saisie.ForeColor = Theme.Texte;
        _saisie.GotFocus += (_, _) => { _focus = true; Invalidate(); };
        _saisie.LostFocus += (_, _) => { _focus = false; Invalidate(); };
        _saisie.TextChanged += (_, _) => { if (_erreur) Erreur = false; OnTextChanged(EventArgs.Empty); };
        _saisie.KeyDown += (_, e) => OnKeyDown(e);
        _saisie.KeyUp += (_, e) => OnKeyUp(e);
        _saisie.KeyPress += Filtrer;
        Controls.Add(_saisie);

        _oeil.Text = Icones.Oeil;
        _oeil.Font = Theme.Icone(11f);
        _oeil.ForeColor = Theme.TexteDiscret;
        _oeil.Cursor = Cursors.Hand;
        _oeil.TextAlign = ContentAlignment.MiddleCenter;
        _oeil.BackColor = Color.Transparent;
        _oeil.Visible = false;
        _oeil.Click += (_, _) =>
        {
            _saisie.UseSystemPasswordChar = !_saisie.UseSystemPasswordChar;
            _oeil.Text = _saisie.UseSystemPasswordChar ? Icones.Oeil : Icones.OeilBarre;
            _saisie.Focus();
            _saisie.SelectionStart = _saisie.TextLength;
        };
        _oeil.MouseEnter += (_, _) => _oeil.ForeColor = Theme.Primaire;
        _oeil.MouseLeave += (_, _) => _oeil.ForeColor = Theme.TexteDiscret;
        Controls.Add(_oeil);

        Click += (_, _) => _saisie.Focus();
    }

    [Browsable(false)] public TextBox Saisie => _saisie;

    [AllowNull, Browsable(true), DefaultValue("")]
    public override string Text { get => _saisie.Text; set => _saisie.Text = value ?? ""; }

    [Category("Saisie"), DefaultValue(""), Description("Texte gris affiché quand le champ est vide")]
    public string Indication { get => _saisie.PlaceholderText; set => _saisie.PlaceholderText = value; }

    [Category("Saisie"), DefaultValue(32767)]
    public int LongueurMax { get => _saisie.MaxLength; set => _saisie.MaxLength = value; }

    [Category("Saisie"), DefaultValue(TypeSaisie.Texte), Description("Filtre les caractères autorisés")]
    public TypeSaisie Type { get; set; } = TypeSaisie.Texte;

    [Category("Apparence"), DefaultValue(null), Description("Glyphe affiché à gauche")]
    public string? Icone { get => _icone; set { _icone = value; PerformLayout(); Invalidate(); } }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Erreur { get => _erreur; set { _erreur = value; Invalidate(); } }

    [Category("Saisie"), DefaultValue(false)]
    public bool LectureSeule
    {
        get => _saisie.ReadOnly;
        set
        {
            _saisie.ReadOnly = value;
            BackColor = _saisie.BackColor = value ? Theme.SurfaceDouce : Theme.Surface;
            _saisie.ForeColor = value ? Theme.TexteSecondaire : Theme.Texte;
            _saisie.TabStop = !value;
            Invalidate();
        }
    }

    [Category("Saisie"), DefaultValue(false), Description("Masque la saisie et affiche l'œil")]
    public bool MotDePasse
    {
        get => _motDePasse;
        set
        {
            _motDePasse = value;
            _saisie.UseSystemPasswordChar = value;
            _oeil.Visible = value;
            PerformLayout();
        }
    }

    public int Entier => int.TryParse(Text.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out int v) ? v : 0;

    // Vrai si le texte saisi est un nombre entier (renvoyé dans v).
    public bool EstEntierValide(out int v) => int.TryParse(Text.Trim(), out v);

    public bool EstDecimalValide(out decimal v) =>
        decimal.TryParse(Text.Trim().Replace('.', ','), NumberStyles.Number, CultureInfo.GetCultureInfo("fr-FR"), out v);

    // Applique la recherche / les filtres à la liste affichée, sans relire la base.
    private void Filtrer(object? sender, KeyPressEventArgs e)
    {
        if (char.IsControl(e.KeyChar)) return;
        if (Type == TypeSaisie.Entier && !char.IsDigit(e.KeyChar)) e.Handled = true;
        if (Type == TypeSaisie.Decimal && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.') e.Handled = true;
    }

    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); _saisie.Focus(); }

    // Positions calculées à partir de constantes : insensible à la mise à l'échelle automatique
    protected override void OnLayout(LayoutEventArgs e)
    {
        base.OnLayout(e);
        int oeil = Theme.Px(28);
        int gauche = Theme.Px(12) + (string.IsNullOrEmpty(_icone) ? 0 : Theme.Px(26));
        int droite = Theme.Px(12) + (_motDePasse ? oeil : 0);
        _saisie.SetBounds(gauche, (Height - _saisie.PreferredHeight) / 2, Math.Max(10, Width - gauche - droite), _saisie.PreferredHeight);
        _oeil.SetBounds(Width - Theme.Px(8) - oeil, (Height - oeil) / 2, oeil, oeil);
    }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Theme.FondParent(this));
        Theme.Qualite(g);
        DessinerCadre(g, this, _focus, _erreur, BackColor);

        if (!string.IsNullOrEmpty(_icone))
            Theme.Glyphe(g, _icone, 11f, _erreur ? Theme.Danger : _focus ? Theme.Primaire : Theme.TexteDiscret,
                new Rectangle(Theme.Px(10), 0, Theme.Px(24), Height));
    }

    /// <summary>Cadre commun aux champs de saisie (normal / focus / erreur).</summary>
    internal static void DessinerCadre(Graphics g, Control c, bool focus, bool erreur, Color fond)
    {
        float halo = Theme.Px(3);
        var r = new RectangleF(halo, halo, c.Width - 1 - 2 * halo, c.Height - 1 - 2 * halo);
        float rayon = Theme.Px(8);
        Color bord = erreur ? Theme.Danger : focus ? Theme.Primaire : Theme.BordureForte;

        if (focus || erreur)
        {
            var rh = RectangleF.Inflate(r, halo - 1, halo - 1);
            Theme.RemplirArrondi(g, Color.FromArgb(45, bord), rh, rayon + halo);
        }
        Theme.RemplirArrondi(g, fond, r, rayon);
        Theme.TracerArrondi(g, bord, r, rayon, focus ? 1.5f : 1f);
    }
}
