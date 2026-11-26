// =====================================================================
//  Fichier : Pages/PageBase.cs
//  Rôle    : Classe de base de toutes les pages affichées dans la fenêtre principale :
//            titre, rechargement des données, notifications et gestion des erreurs.
// =====================================================================

using System.ComponentModel;
using GestionStock.Data;
using GestionStock.Ui;
using GestionStock.Ui.Controles;

namespace GestionStock.Pages;

/// <summary>
/// Base de toutes les pages affichées dans la fenêtre principale.
/// (Non abstraite : le Concepteur de Visual Studio doit pouvoir l'instancier.)
/// </summary>
public class PageBase : UserControl
{
    // Constructeur : couleurs et police communes à toutes les pages (pas de contrôles propres).
    public PageBase()
    {
        BackColor = Theme.Fond;
        Font = Theme.Police(10f);
        DoubleBuffered = true;
    }

    [Browsable(false)] public virtual string Titre => "Page";
    [Browsable(false)] public virtual string SousTitre => "";
    [Browsable(false)] public virtual string Icone => Icones.Accueil;

    /// <summary>Recharge les données depuis la base (appelé à chaque affichage et par F5).</summary>
    public virtual void Rafraichir() { }

    // Affiche une notification temporaire en bas à droite.
    protected void Notifier(string message, TypeToast type = TypeToast.Succes) => Toast.Afficher(FindForm(), message, type);

    protected void AfficherErreur(Exception ex, string titre = "Opération impossible") =>
        Boite.Erreur(FindForm(), titre, ErreurSql.Message(ex));

    protected bool Confirmer(string titre, string message, string ok = "Supprimer", bool danger = true) =>
        Boite.Confirmer(FindForm(), titre, message, ok, danger);

    /// <summary>Exécute une action en affichant le curseur d'attente et les erreurs proprement.</summary>
    protected bool Essayer(Action action, string titreErreur = "Opération impossible")
    {
        Cursor = Cursors.WaitCursor;
        try { action(); return true; }
        catch (Exception ex) { AfficherErreur(ex, titreErreur); return false; }
        finally { Cursor = Cursors.Default; }
    }

    /// <summary>Texte du compteur sous une liste (« 12 articles », « 3 sur 12 articles (filtre actif) »).</summary>
    protected static string Compteur(int affiches, int total, string unite)
    {
        string pluriel = total > 1 ? "s" : "";
        return affiches == total ? $"{total} {unite}{pluriel}" : $"{affiches} sur {total} {unite}{pluriel} (filtre actif)";
    }
}
