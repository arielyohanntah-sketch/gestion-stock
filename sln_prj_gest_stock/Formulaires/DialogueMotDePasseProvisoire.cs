// =====================================================================
//  Fichier : Formulaires/DialogueMotDePasseProvisoire.cs
//  Rôle    : Logique du dialogue où l'administrateur attribue un mot de passe
//            provisoire (avec générateur aléatoire cryptographique).
// =====================================================================

using System.Security.Cryptography;
using GestionStock.Ui;

namespace GestionStock.Formulaires;

/// <summary>Saisie d'un mot de passe provisoire par l'administrateur (avec générateur).
/// (Disposition : DialogueMotDePasseProvisoire.Designer.cs)</summary>
public partial class DialogueMotDePasseProvisoire : FenetreSansBordure
{
    public string MotDePasse => txtMotDePasse.Text;

    /// <summary>Constructeur utilisé par le Concepteur.</summary>
    public DialogueMotDePasseProvisoire() : this("identifiant") { }

    // Constructeur : affiche le compte concerné et propose d'emblée un mot de passe généré.
    public DialogueMotDePasseProvisoire(string login)
    {
        InitializeComponent();
        RendreDeplacable(enTete);
        btnFermer.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        enTete.SousTitre = $"Compte : {login}";
        txtMotDePasse.Text = Generer();
        btnGenerer.Click += (_, _) => txtMotDePasse.Text = Generer();
        btnAppliquer.Click += (_, _) =>
        {
            string m = txtMotDePasse.Text;
            if (m.Length < 8 || !m.Any(char.IsLetter) || !m.Any(char.IsDigit)) { txtMotDePasse.Erreur = true; return; }
            DialogResult = DialogResult.OK;
            Close();
        };
        Load += (_, _) => AjusterHauteur(panCorps, enTete, pied);
    }

    // Génère un mot de passe aléatoire (6 lettres + 3 chiffres) avec un générateur cryptographique.
    private static string Generer()
    {
        const string lettres = "abcdefghjkmnpqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ";
        const string chiffres = "23456789";
        var c = Enumerable.Range(0, 6).Select(_ => lettres[RandomNumberGenerator.GetInt32(lettres.Length)])
            .Concat(Enumerable.Range(0, 3).Select(_ => chiffres[RandomNumberGenerator.GetInt32(chiffres.Length)])).ToArray();
        return new string(c.OrderBy(_ => RandomNumberGenerator.GetInt32(1000)).ToArray());
    }
}
