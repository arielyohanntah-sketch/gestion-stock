// =====================================================================
//  Fichier : Formulaires/FrmParametresConnexion.cs
//  Rôle    : Logique de l'écran « Paramètres de connexion » : choix du serveur,
//            de la base et du mode d'authentification, test de connexion.
// =====================================================================

using GestionStock.Config;
using GestionStock.Data;
using GestionStock.Ui;

namespace GestionStock.Formulaires;

/// <summary>Choix du serveur SQL Server, de la base et du mode d'authentification, avec test.
/// (Disposition : FrmParametresConnexion.Designer.cs)</summary>
public partial class FrmParametresConnexion : FenetreSansBordure
{
    // Constructeur : crée les contrôles (InitializeComponent) puis branche les événements.
    public FrmParametresConnexion()
    {
        InitializeComponent();
        RendreDeplacable(enTete);
        btnFermer.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        var p = ParametresConnexion.Courant;
        lstServeur.Liste.Items.AddRange(new object[] { @"(localdb)\MSSQLLocalDB", @".\SQLEXPRESS", "localhost", @"(local)" });
        lstServeur.Liste.Text = p.Serveur;
        txtBase.Text = p.Base;
        ongletsAuth.Selection = p.AuthentificationWindows ? 0 : 1;
        txtUtilisateur.Text = p.UtilisateurSql;
        txtMotDePasseSql.Text = p.MotDePasseSql;

        ongletsAuth.SelectionChangee += (_, _) => MajAuth();
        MajAuth();

        btnEnregistrer.Click += (_, _) =>
        {
            if (!Valider()) return;
            ParametresConnexion.Courant.Appliquer(Lire());
            ParametresConnexion.Courant.Enregistrer();
            DialogResult = DialogResult.OK;
            Close();
        };
        btnTester.Click += async (_, _) => await TesterAsync();
        Load += (_, _) => AjusterHauteur(panCorps, enTete, pied);
    }

    // Active les champs du compte SQL seulement si ce mode d'authentification est choisi.
    private void MajAuth()
    {
        bool sql = ongletsAuth.Selection == 1;
        txtUtilisateur.Enabled = txtMotDePasseSql.Enabled = sql;
        txtUtilisateur.LectureSeule = txtMotDePasseSql.LectureSeule = !sql;
    }

    // Vérifie que les champs obligatoires sont remplis (en rouge sinon).
    private bool Valider()
    {
        bool ok = true;
        if (string.IsNullOrWhiteSpace(lstServeur.Liste.Text)) { lstServeur.Erreur = true; ok = false; }
        if (string.IsNullOrWhiteSpace(txtBase.Text)) { txtBase.Erreur = true; ok = false; }
        if (ongletsAuth.Selection == 1 && string.IsNullOrWhiteSpace(txtUtilisateur.Text)) { txtUtilisateur.Erreur = true; ok = false; }
        if (!ok) { bandeauResultat.Alerte("Complétez les champs en rouge."); AjusterHauteur(panCorps, enTete, pied); }
        return ok;
    }

    // Construit des paramètres à partir des champs saisis (sans les appliquer).
    private ParametresConnexion Lire()
    {
        var p = ParametresConnexion.Courant.Copie();
        p.Serveur = lstServeur.Liste.Text.Trim();
        p.Base = txtBase.Text.Trim();
        p.AuthentificationWindows = ongletsAuth.Selection == 0;
        p.UtilisateurSql = txtUtilisateur.Text.Trim();
        p.MotDePasseSql = txtMotDePasseSql.Text;
        return p;
    }

    // Teste la connexion avec les paramètres saisis et affiche le résultat.
    private async Task TesterAsync()
    {
        if (!Valider()) return;
        btnTester.Chargement = true;
        bandeauResultat.Info("Connexion en cours…");
        AjusterHauteur(panCorps, enTete, pied);
        var (ok, message) = await Db.TesterAsync(Lire().ChaineConnexion());
        if (IsDisposed) return;
        btnTester.Chargement = false;
        if (ok) bandeauResultat.Succes($"Connexion réussie — {message}. La base est prête.");
        else bandeauResultat.Erreur(message);
        AjusterHauteur(panCorps, enTete, pied);
    }
}
