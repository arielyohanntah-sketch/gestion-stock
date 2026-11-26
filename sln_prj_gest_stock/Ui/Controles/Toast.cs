// =====================================================================
//  Fichier : Ui/Controles/Toast.cs
//  Rôle    : Notification temporaire affichée en bas à droite de la fenêtre.
// =====================================================================

namespace GestionStock.Ui.Controles;

public enum TypeToast { Succes, Info, Alerte, Erreur }

/// <summary>Petite notification qui apparaît en bas à droite puis disparaît seule.</summary>
public sealed class Toast : Control
{
    private readonly System.Windows.Forms.Timer _minuterie = new() { Interval = 3200 };
    private readonly TypeToast _type;

    // Constructeur privé : on passe toujours par Toast.Afficher(). La largeur suit la longueur du message.
    private Toast(string message, TypeToast type)
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        Text = message;
        _type = type;
        Font = Theme.PoliceSemi(9.75f);
        int l = Math.Min(Theme.Px(620), TextRenderer.MeasureText(message, Font).Width + Theme.Px(76));
        Size = new Size(Math.Max(Theme.Px(260), l), Theme.Px(52));
        Cursor = Cursors.Hand;
        Click += (_, _) => Fermer();
        _minuterie.Tick += (_, _) => Fermer();
    }

    // Affiche une notification dans la fenêtre donnée (remplace la précédente).
    public static void Afficher(Form? hote, string message, TypeToast type = TypeToast.Succes)
    {
        if (hote == null) return;
        foreach (var ancien in hote.Controls.OfType<Toast>().ToList()) ancien.Fermer();

        var t = new Toast(message, type);
        hote.Controls.Add(t);
        t.Location = new Point(hote.ClientSize.Width - t.Width - Theme.Px(24), hote.ClientSize.Height - t.Height - Theme.Px(24));
        t.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        t.BringToFront();
        t._minuterie.Start();
    }

    // Retire la notification de la fenêtre et libère ses ressources.
    private void Fermer()
    {
        _minuterie.Stop();
        _minuterie.Dispose();
        Parent?.Controls.Remove(this);
        Dispose();
    }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Theme.Qualite(g);
        var (couleur, icone) = _type switch
        {
            TypeToast.Succes => (Theme.Succes, Icones.Valider),
            TypeToast.Alerte => (Theme.Alerte, Icones.Avertissement),
            TypeToast.Erreur => (Theme.Danger, Icones.Erreur),
            _ => (Theme.Primaire, Icones.Info)
        };
        g.Clear(Theme.FondParent(this));
        var r = new RectangleF(0, 0, Width - 1, Height - 1);
        Theme.RemplirArrondi(g, Theme.Hex("#0F172A"), r, Theme.Px(10));
        Theme.RemplirArrondi(g, couleur, new RectangleF(Theme.Px(12), Theme.Px(14), Theme.Px(24), Theme.Px(24)), Theme.Px(12));
        Theme.Glyphe(g, icone, 10f, Color.White, new Rectangle(Theme.Px(12), Theme.Px(14), Theme.Px(24), Theme.Px(24)));
        Theme.Ecrire(g, Text, Font, Color.White, new Rectangle(Theme.Px(48), 0, Width - Theme.Px(60), Height));
    }
}
