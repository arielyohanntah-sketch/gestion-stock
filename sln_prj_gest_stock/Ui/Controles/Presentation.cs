// =====================================================================
//  Fichier : Ui/Controles/Presentation.cs
//  Rôle    : Composants de l'écran de connexion et des messages : panneau de présentation,
//            état du serveur, règles du mot de passe, corps des boîtes de message.
// =====================================================================

using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace GestionStock.Ui.Controles;

/// <summary>
/// Panneau de gauche de l'écran de connexion : présentation de l'application
/// et explication du fonctionnement de la connexion sécurisée.
/// </summary>
public class PanneauPresentation : Control
{
    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    private static readonly (string Icone, string Titre, string Texte)[] Points =
    {
        (Icones.Cadenas, "Mot de passe protégé",
            "Il est haché (SHA-512 + sel aléatoire) dans la base : personne ne peut le relire, pas même l'administrateur."),
        (Icones.Utilisateurs, "Accès selon votre rôle",
            "Administrateur, magasinier ou consultant : chacun ne voit que les écrans qui le concernent."),
        (Icones.Bouclier, "Protection anti-intrusion",
            "Après 5 essais erronés, le compte est verrouillé 15 minutes."),
        (Icones.Journal, "Connexions tracées",
            "Chaque tentative, réussie ou non, est inscrite dans le journal avec la date et le poste.")
    };

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public PanneauPresentation()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(450, 660);
    }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        Theme.Qualite(g);
        int l = Width, h = Height;
        if (l <= 0 || h <= 0) return;

        using (var fond = new LinearGradientBrush(new Rectangle(0, 0, l, h), Theme.Hex("#0B1220"), Theme.Hex("#1E3A8A"), 65f))
            g.FillRectangle(fond, 0, 0, l, h);

        using (var b = new SolidBrush(Color.FromArgb(16, Color.White)))
        {
            g.FillEllipse(b, l - Theme.Px(170), -Theme.Px(130), Theme.Px(340), Theme.Px(340));
            g.FillEllipse(b, -Theme.Px(150), h - Theme.Px(170), Theme.Px(300), Theme.Px(300));
        }
        using (var pts = new SolidBrush(Color.FromArgb(28, Color.White)))
            for (int i = 0; i < 6; i++)
                for (int j = 0; j < 4; j++)
                    g.FillEllipse(pts, l - Theme.Px(120) + i * Theme.Px(16), h - Theme.Px(250) + j * Theme.Px(16), Theme.Px(3), Theme.Px(3));

        int x = Theme.Px(44), y = Theme.Px(40), largeur = l - 2 * x;

        var rLogo = new Rectangle(x, y, Theme.Px(46), Theme.Px(46));
        using (var bl = new LinearGradientBrush(rLogo, Theme.Hex("#60A5FA"), Theme.Primaire, 45f))
        using (var path = Theme.Arrondi(rLogo, Theme.Px(12)))
            g.FillPath(bl, path);
        Theme.Glyphe(g, Icones.Article, 16f, Color.White, rLogo);
        Theme.Ecrire(g, "GestStock", Theme.PoliceSemi(15f), Color.White, new Rectangle(x + Theme.Px(60), y - Theme.Px(2), largeur, Theme.Px(28)));
        Theme.Ecrire(g, "Pièces de rechange · Magasin", Theme.Police(9f), Theme.Hex("#93C5FD"), new Rectangle(x + Theme.Px(60), y + Theme.Px(24), largeur, Theme.Px(20)));
        y += Theme.Px(90);

        y += Ecrire(g, "Votre magasin de pièces, sous contrôle.", Theme.PoliceSemi(21f), Color.White, x, y, largeur) + Theme.Px(10);
        y += Ecrire(g, "Entrées fournisseurs, sorties vers les dépôts et alertes de réapprovisionnement, centralisées dans une base SQL Server.",
                    Theme.Police(10f), Theme.Hex("#CBD5E1"), x, y, largeur) + Theme.Px(30);

        Theme.Ecrire(g, "COMMENT FONCTIONNE LA CONNEXION ?", Theme.PoliceSemi(8.5f), Theme.Hex("#93C5FD"), new Rectangle(x, y, largeur, Theme.Px(18)));
        y += Theme.Px(30);

        foreach (var (icone, titre, texte) in Points)
        {
            var rIcone = new Rectangle(x, y, Theme.Px(36), Theme.Px(36));
            Theme.RemplirArrondi(g, Color.FromArgb(26, Color.White), rIcone, Theme.Px(9));
            Theme.Glyphe(g, icone, 12f, Theme.Hex("#BFDBFE"), rIcone);
            int xt = x + Theme.Px(52), lt = largeur - Theme.Px(52);
            Theme.Ecrire(g, titre, Theme.PoliceSemi(10f), Color.White, new Rectangle(xt, y - Theme.Px(1), lt, Theme.Px(20)));
            int ht = Ecrire(g, texte, Theme.Police(9f), Theme.Hex("#94A3B8"), xt, y + Theme.Px(20), lt);
            y += Math.Max(Theme.Px(40), Theme.Px(20) + ht) + Theme.Px(16);
        }

        Theme.Ecrire(g, "Projet L2 · Base de données · SQL Server 2022", Theme.Police(8.5f), Theme.Hex("#64748B"),
            new Rectangle(x, h - Theme.Px(44), largeur, Theme.Px(20)));
    }

    // Écrit un texte sur plusieurs lignes et renvoie la hauteur occupée.
    private static int Ecrire(Graphics g, string texte, Font f, Color c, int x, int y, int largeur)
    {
        const TextFormatFlags drapeaux = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
        int h = TextRenderer.MeasureText(g, texte, f, new Size(largeur, 0), drapeaux).Height;
        TextRenderer.DrawText(g, texte, f, new Rectangle(x, y, largeur, h + 2), c, drapeaux);
        return h;
    }
}

public enum EtatServeur { Verification, Connecte, HorsLigne }

/// <summary>État de la connexion au serveur SQL (pastille colorée + description). Accueille le lien « Paramètres ».</summary>
public class IndicateurServeur : Panel
{
    private EtatServeur _etat = EtatServeur.Verification;
    private string _description = @"(localdb)\MSSQLLocalDB · gestion_stock", _detail = "";

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public IndicateurServeur()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Surface;
        Size = new Size(360, 58);
    }

    [Category("Apparence"), DefaultValue(EtatServeur.Verification)]
    public EtatServeur Etat { get => _etat; set { _etat = value; Invalidate(); } }

    [Category("Apparence"), DefaultValue(@"(localdb)\MSSQLLocalDB · gestion_stock")]
    public string Description { get => _description; set { _description = value ?? ""; Invalidate(); } }

    [Category("Apparence"), DefaultValue("")]
    public string Detail { get => _detail; set { _detail = value ?? ""; Invalidate(); } }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        Theme.Qualite(g);
        var (couleur, libelle) = _etat switch
        {
            EtatServeur.Connecte => (Theme.Succes, "Serveur connecté"),
            EtatServeur.HorsLigne => (Theme.Danger, "Serveur injoignable"),
            _ => (Theme.TexteDiscret, "Vérification du serveur…")
        };

        var rIcone = new Rectangle(0, 0, Theme.Px(38), Theme.Px(38));
        Theme.RemplirArrondi(g, Theme.SurfaceDouce, rIcone, Theme.Px(9));
        Theme.TracerArrondi(g, Theme.Bordure, rIcone, Theme.Px(9));
        Theme.Glyphe(g, Icones.BaseDonnees, 12f, Theme.TexteSecondaire, rIcone);
        var rp = new Rectangle(rIcone.Right - Theme.Px(10), rIcone.Bottom - Theme.Px(10), Theme.Px(10), Theme.Px(10));
        using (var b = new SolidBrush(couleur)) g.FillEllipse(b, rp);
        using (var pen = new Pen(BackColor, 2)) g.DrawEllipse(pen, rp);

        int x = Theme.Px(50);
        Theme.Ecrire(g, libelle, Theme.PoliceSemi(9.5f), _etat == EtatServeur.Verification ? Theme.TexteSecondaire : couleur,
            new Rectangle(x, 0, Theme.Px(170), Theme.Px(20)));
        Theme.Ecrire(g, _description, Theme.Police(8.5f), Theme.TexteDiscret, new Rectangle(x, Theme.Px(20), Width - x, Theme.Px(18)));
        if (_detail.Length > 0)
            Theme.Ecrire(g, _detail, Theme.Police(8.5f), Theme.TexteDiscret, new Rectangle(x, Theme.Px(38), Width - x, Theme.Px(18)));
    }
}

/// <summary>Liste des règles du mot de passe, cochées en direct.</summary>
public class ReglesMotDePasse : Control
{
    private static readonly string[] Libelles =
        { "Au moins 8 caractères", "Au moins une lettre", "Au moins un chiffre", "Les deux saisies sont identiques" };
    private bool[] _etats = new bool[4];

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public ReglesMotDePasse()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(400, 104);
    }

    /// <summary>Met à jour les règles ; renvoie vrai si toutes sont respectées.</summary>
    public bool Verifier(string nouveau, string confirmation)
    {
        _etats = new[]
        {
            nouveau.Length >= 8,
            nouveau.Any(char.IsLetter),
            nouveau.Any(char.IsDigit),
            nouveau.Length > 0 && nouveau == confirmation
        };
        Invalidate();
        return _etats.All(x => x);
    }

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(Theme.FondParent(this));
        Theme.Qualite(g);
        int y = 0;
        for (int i = 0; i < Libelles.Length; i++)
        {
            bool ok = _etats[i];
            var rc = new Rectangle(0, y + Theme.Px(2), Theme.Px(18), Theme.Px(18));
            using (var b = new SolidBrush(ok ? Theme.SuccesClair : Theme.Fond)) g.FillEllipse(b, rc);
            Theme.Glyphe(g, ok ? Icones.Coche : "", 7f, ok ? Theme.Succes : Theme.TexteDiscret, rc);
            Theme.Ecrire(g, Libelles[i], Theme.Police(9.5f), ok ? Theme.Texte : Theme.TexteDiscret, new Rectangle(Theme.Px(28), y, Width, Theme.Px(22)));
            y += Theme.Px(24);
        }
    }
}

public enum GenreMessage { Info, Succes, Alerte, Erreur, Question, Suppression }

/// <summary>Corps d'une boîte de message : pastille d'icône, titre et texte sur plusieurs lignes.</summary>
public class CorpsMessage : Control
{
    private string _message = "Texte du message.";
    private GenreMessage _genre = GenreMessage.Info;

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    public CorpsMessage()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Theme.Surface;
        Text = "Titre du message";
        Size = new Size(460, 140);
    }

    [Category("Apparence"), DefaultValue("Texte du message.")]
    public string Message { get => _message; set { _message = value ?? ""; Invalidate(); } }

    [Category("Apparence"), DefaultValue(GenreMessage.Info)]
    public GenreMessage Genre { get => _genre; set { _genre = value; Invalidate(); } }

    protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }

    private int XTexte => Theme.Px(88);
    private int LargeurTexte => Width - XTexte - Theme.Px(28);

    /// <summary>Hauteur nécessaire pour afficher tout le message.</summary>
    public int HauteurIdeale() =>
        Theme.Px(96) + TextRenderer.MeasureText(_message, Theme.Police(10f), new Size(LargeurTexte, 0), TextFormatFlags.WordBreak).Height;

    // Dessin du contrôle (GDI+) : fond, cadre arrondi, icône et textes.
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.Clear(BackColor);
        Theme.Qualite(g);
        var (couleur, fond, icone) = _genre switch
        {
            GenreMessage.Succes => (Theme.Succes, Theme.SuccesClair, Icones.Valider),
            GenreMessage.Alerte => (Theme.Alerte, Theme.AlerteClair, Icones.Avertissement),
            GenreMessage.Erreur => (Theme.Danger, Theme.DangerClair, Icones.Erreur),
            GenreMessage.Suppression => (Theme.Danger, Theme.DangerClair, Icones.Supprimer),
            _ => (Theme.Primaire, Theme.PrimaireClair, Icones.Info)
        };
        var rc = new Rectangle(Theme.Px(28), Theme.Px(28), Theme.Px(44), Theme.Px(44));
        using (var br = new SolidBrush(fond)) g.FillEllipse(br, rc);
        Theme.Glyphe(g, icone, 15f, couleur, rc);
        Theme.Ecrire(g, Text, Theme.PoliceSemi(13f), Theme.Texte, new Rectangle(XTexte, Theme.Px(28), LargeurTexte, Theme.Px(28)));
        TextRenderer.DrawText(g, _message, Theme.Police(10f), new Rectangle(XTexte, Theme.Px(62), LargeurTexte, Height - Theme.Px(62)),
            Theme.TexteSecondaire, TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
    }
}
