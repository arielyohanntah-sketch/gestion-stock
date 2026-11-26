// =====================================================================
//  Fichier : Ui/Controles/ChampHote.cs
//  Rôle    : Composants « liste déroulante » et « sélecteur de date » habillés
//            du même cadre arrondi que ChampTexte.
// =====================================================================

using System.ComponentModel;

namespace GestionStock.Ui.Controles;

/// <summary>
/// Cadre arrondi qui habille une liste déroulante ou un sélecteur de date
/// avec le même style que <see cref="ChampTexte"/> (la bordure native est masquée).
/// </summary>
public class CadreSaisie : Panel
{
    private readonly Panel _decoupe = new() { BackColor = Theme.Surface };
    private bool _focus, _erreur;

    [Browsable(false)] public Control Interieur { get; }

    // Constructeur : place le contrôle natif (liste ou date) dans un panneau qui masque sa bordure.
    protected CadreSaisie(Control interieur)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Surface;
        Interieur = interieur;
        interieur.Font = Theme.Police(10.5f);
        interieur.GotFocus += (_, _) => { _focus = true; Invalidate(); };
        interieur.LostFocus += (_, _) => { _focus = false; Invalidate(); };
        _decoupe.Controls.Add(interieur);
        Controls.Add(_decoupe);
        Size = new Size(240, 42);
        Click += (_, _) => interieur.Focus();
    }

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool Erreur { get => _erreur; set { _erreur = value; Invalidate(); } }

    // Positionne les contrôles internes à partir de constantes (insensible à la mise à l'échelle).
    protected override void OnLayout(LayoutEventArgs levent)
    {
        base.OnLayout(levent);
        if (Interieur == null) return; // appelé pendant la construction de la classe de base
        // Hauteur naturelle du contrôle (la mise à l'échelle automatique ne doit pas l'étirer)
        int hauteur = Interieur is DateTimePicker dtp ? dtp.PreferredHeight : Interieur.Height;
        int h = Math.Max(10, hauteur - 4);
        int marge = Theme.Px(9);
        _decoupe.SetBounds(marge, (Height - h) / 2, Math.Max(10, Width - 2 * marge), h);
        Interieur.SetBounds(-2, -2, _decoupe.Width + 3, hauteur);
    }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(Theme.FondParent(this));
        Theme.Qualite(e.Graphics);
        ChampTexte.DessinerCadre(e.Graphics, this, _focus, _erreur, Theme.Surface);
    }
}

/// <summary>Liste déroulante au style de l'application.</summary>
[DefaultEvent("SelectionChangee")]
public class ListeDeroulante : CadreSaisie
{
    // Constructeur : le contrôle intérieur est une liste déroulante dessinée.
    public ListeDeroulante() : base(new ComboModerne()) { }

    [Browsable(false)] public ComboModerne Liste => (ComboModerne)Interieur;

    /// <summary>Autorise la saisie avec complétion automatique (recherche par le début du texte).</summary>
    [Category("Comportement"), DefaultValue(false)]
    public bool Modifiable
    {
        get => Liste.DropDownStyle == ComboBoxStyle.DropDown;
        set
        {
            Liste.DropDownStyle = value ? ComboBoxStyle.DropDown : ComboBoxStyle.DropDownList;
            Liste.AutoCompleteMode = value ? AutoCompleteMode.SuggestAppend : AutoCompleteMode.None;
            Liste.AutoCompleteSource = value ? AutoCompleteSource.ListItems : AutoCompleteSource.None;
        }
    }
}

/// <summary>Sélecteur de date au style de l'application.</summary>
public class SelecteurDate : CadreSaisie
{
    // Constructeur : le contrôle intérieur est un sélecteur de date au format court (jj/mm/aaaa).
    public SelecteurDate() : base(new DateTimePicker { Format = DateTimePickerFormat.Short }) { }

    [Browsable(false)] public DateTimePicker Date => (DateTimePicker)Interieur;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public DateTime Valeur { get => Date.Value; set => Date.Value = value; }
}

/// <summary>Liste déroulante dessinée (éléments plus hauts, sélection colorée).</summary>
[ToolboxItem(false)]
public class ComboModerne : ComboBox
{
    // Constructeur : éléments dessinés à la main, plus hauts que la normale.
    public ComboModerne()
    {
        DrawMode = DrawMode.OwnerDrawFixed;
        DropDownStyle = ComboBoxStyle.DropDownList;
        FlatStyle = FlatStyle.Flat;
        BackColor = Theme.Surface;
        ForeColor = Theme.Texte;
        ItemHeight = Theme.Px(28);
        MaxDropDownItems = 12;
    }

    // Dessine un élément de la liste (fond bleu clair s'il est sélectionné).
    protected override void OnDrawItem(DrawItemEventArgs e)
    {
        if (e.Index < 0) { e.DrawBackground(); return; }
        bool selection = (e.State & DrawItemState.Selected) != 0 && (e.State & DrawItemState.ComboBoxEdit) == 0;
        using (var b = new SolidBrush(selection ? Theme.PrimaireClair : Theme.Surface))
            e.Graphics.FillRectangle(b, e.Bounds);
        var r = e.Bounds;
        r.X += Theme.Px(8);
        r.Width -= Theme.Px(8);
        Theme.Ecrire(e.Graphics, GetItemText(Items[e.Index]), Font, Theme.Texte, r);
    }
}
