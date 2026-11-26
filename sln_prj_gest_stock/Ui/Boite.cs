// =====================================================================
//  Fichier : Ui/Boite.cs
//  Rôle    : Boîtes de message au style de l'application (information, alerte,
//            erreur, confirmation) qui remplacent MessageBox.
// =====================================================================

using GestionStock.Ui.Controles;

namespace GestionStock.Ui;

/// <summary>Boîtes de dialogue (information, erreur, confirmation) au style de l'application.
/// (Disposition : Boite.Designer.cs)</summary>
public partial class Boite : FenetreSansBordure
{
    /// <summary>Constructeur utilisé par le Concepteur.</summary>
    public Boite()
    {
        InitializeComponent();
        RendreDeplacable(corps);
    }

    // Constructeur : dessin personnalisé (double tampon) et valeurs par défaut.
    private Boite(string titre, string message, GenreMessage genre, string texteOk, string? texteAnnuler) : this()
    {
        Text = titre;
        corps.Text = titre;
        corps.Message = message;
        corps.Genre = genre;
        btnOk.Text = texteOk;
        btnOk.Variante = genre == GenreMessage.Suppression ? VarianteBouton.DangerPlein : VarianteBouton.Primaire;
        btnOk.AjusterLargeur();
        if (texteAnnuler == null)
        {
            btnAnnuler.Visible = panEspace.Visible = false;
            CancelButton = btnOk;
        }
        else
        {
            btnAnnuler.Text = texteAnnuler;
        }
        Load += (_, _) => ClientSize = new Size(ClientSize.Width, corps.HauteurIdeale() + pied.Height);
        Shown += (_, _) => btnOk.Focus();
    }

    // Affiche la boîte en mode modal et la libère ensuite.
    private static DialogResult Montrer(IWin32Window? parent, Boite b)
    {
        using (b)
        {
            if (parent == null) b.StartPosition = FormStartPosition.CenterScreen;
            return b.ShowDialog(parent);
        }
    }

    public static void Info(IWin32Window? parent, string titre, string message) =>
        Montrer(parent, new Boite(titre, message, GenreMessage.Info, "Compris", null));

    public static void Succes(IWin32Window? parent, string titre, string message) =>
        Montrer(parent, new Boite(titre, message, GenreMessage.Succes, "Parfait", null));

    public static void Alerte(IWin32Window? parent, string titre, string message) =>
        Montrer(parent, new Boite(titre, message, GenreMessage.Alerte, "Compris", null));

    public static void Erreur(IWin32Window? parent, string titre, string message) =>
        Montrer(parent, new Boite(titre, message, GenreMessage.Erreur, "Fermer", null));

    // Demande une confirmation ; renvoie vrai si l'utilisateur accepte.
    public static bool Confirmer(IWin32Window? parent, string titre, string message,
                                 string texteOk = "Confirmer", bool danger = false) =>
        Montrer(parent, new Boite(titre, message, danger ? GenreMessage.Suppression : GenreMessage.Question, texteOk, "Annuler")) == DialogResult.OK;
}
