// =====================================================================
//  Fichier : Program.cs
//  Rôle    : Point d'entrée de l'application.
//            Règle la culture française, la gestion des erreurs, puis enchaîne
//            écran de connexion -> fenêtre principale (et revient à la connexion
//            quand l'utilisateur se déconnecte).
// =====================================================================

using System.Globalization;
using GestionStock.Config;
using GestionStock.Formulaires;
using GestionStock.Ui;

namespace GestionStock;

internal static class Program
{
    /// <summary>
    /// Point d'entrée : écran de connexion, puis fenêtre principale.
    /// « Se déconnecter » ramène à l'écran de connexion.
    /// Options : --serveur "NOM\INSTANCE" --base NomBase (non enregistrées).
    /// </summary>
    [STAThread]
    private static void Main(string[] args)
    {
        var fr = CultureInfo.GetCultureInfo("fr-FR");
        CultureInfo.DefaultThreadCurrentCulture = fr;
        CultureInfo.DefaultThreadCurrentUICulture = fr;
        Thread.CurrentThread.CurrentCulture = fr;
        Thread.CurrentThread.CurrentUICulture = fr;

        ApplicationConfiguration.Initialize();
        // À régler AVANT la création du moindre contrôle (sinon InvalidOperationException)
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
            Boite.Erreur(null, "Erreur inattendue", e.Exception.Message);
        // Les suites des « await » reviennent toujours sur le thread de l'interface
        // (ce contexte crée un contrôle caché : il doit venir après la ligne ci-dessus)
        SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());

        ParametresConnexion.Charger(args);

        while (true)
        {
            using (var connexion = new FrmConnexion())
                if (connexion.ShowDialog() != DialogResult.OK) break;

            var principal = new FrmPrincipal();
            Application.Run(principal);
            if (!principal.DeconnexionDemandee) break;
        }
    }
}
