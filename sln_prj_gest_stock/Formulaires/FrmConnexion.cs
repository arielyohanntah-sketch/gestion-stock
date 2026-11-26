using System.Data;
using GestionStock.Config;
using GestionStock.Data;
using GestionStock.Securite;
using GestionStock.Ui;
using GestionStock.Ui.Controles;
using Microsoft.Data.SqlClient;

namespace GestionStock.Formulaires;

/// <summary>
/// Écran de connexion : à gauche, la présentation de l'application et du
/// fonctionnement de la connexion sécurisée ; à droite, le formulaire et
/// l'état du serveur SQL Server. (Disposition : FrmConnexion.Designer.cs)
/// </summary>
public partial class FrmConnexion : FenetreSansBordure
{
    public FrmConnexion()
    {
        InitializeComponent();

        RendreDeplacable(panPresentation);
        RendreDeplacable(panDroite);
        btnFermer.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        btnReduire.Click += (_, _) => WindowState = FormWindowState.Minimized;
        panDroite.Resize += (_, _) => CentrerColonne();
        flpColonne.SizeChanged += (_, _) => CentrerColonne();

        txtMotDePasse.KeyUp += (_, _) => MajVerrMaj();
        txtMotDePasse.Saisie.GotFocus += (_, _) => MajVerrMaj();
        txtMotDePasse.Saisie.LostFocus += (_, _) => lblMajuscules.Visible = false;
        btnConnexion.Click += async (_, _) => await ConnecterAsync();

        lnkOublie.LinkClicked += (_, _) => Boite.Info(this, "Mot de passe oublié",
            "Pour des raisons de sécurité, les mots de passe ne sont jamais stockés en clair et ne peuvent pas être récupérés.\n\n" +
            "Demandez à un administrateur de vous attribuer un mot de passe provisoire : vous devrez le remplacer dès votre prochaine connexion.");
        lnkParametres.LinkClicked += async (_, _) =>
        {
            using var f = new FrmParametresConnexion();
            if (f.ShowDialog(this) == DialogResult.OK) await VerifierServeurAsync();
        };

        var p = ParametresConnexion.Courant;
        chkSeSouvenir.Checked = p.SeSouvenirIdentifiant;
        if (p.SeSouvenirIdentifiant) txtIdentifiant.Text = p.DernierIdentifiant;
        indicateur.Description = p.Description;

        Shown += async (_, _) =>
        {
            CentrerColonne();
            (string.IsNullOrEmpty(txtIdentifiant.Text) ? (Control)txtIdentifiant : txtMotDePasse).Focus();
            await VerifierServeurAsync();
        };
    }

    private void CentrerColonne()
    {
        flpColonne.Location = new Point(
            Math.Max(Theme.Px(24), (panDroite.Width - flpColonne.Width) / 2),
            Math.Max(Theme.Px(40), (panDroite.Height - flpColonne.Height) / 2));
    }

    private void MajVerrMaj() => lblMajuscules.Visible = IsKeyLocked(Keys.CapsLock);

    // =====================================================================
    //  État du serveur
    // =====================================================================

    private async Task VerifierServeurAsync()
    {
        indicateur.Etat = EtatServeur.Verification;
        indicateur.Description = ParametresConnexion.Courant.Description;
        indicateur.Detail = "";

        // LocalDB : démarrage explicite (et réparation si besoin) avant le premier essai,
        // pour éviter l'échec du démarrage automatique (erreur 575).
        if (LocalDb.EstLocalDb(ParametresConnexion.Courant.Serveur))
        {
            indicateur.Detail = "Démarrage de LocalDB…";
            string? probleme = await LocalDb.DemarrerAsync(ParametresConnexion.Courant.Serveur);
            if (IsDisposed) return;
            if (probleme != null) indicateur.Detail = probleme;
        }

        var (ok, message) = await Db.TesterAsync(ParametresConnexion.Courant.ChaineConnexion());
        if (IsDisposed) return;

        indicateur.Etat = ok ? EtatServeur.Connecte : EtatServeur.HorsLigne;
        indicateur.Detail = ok ? message : "";

        if (!ok)
            bandeau.Erreur(message.StartsWith("Le serveur LocalDB")
                ? message
                : message + "\nCliquez sur « Paramètres de connexion » pour changer de serveur.");
        else if (bandeau.Visible && bandeau.Message.Contains("serveur", StringComparison.OrdinalIgnoreCase))
            bandeau.Visible = false;
    }

    // =====================================================================
    //  Connexion
    // =====================================================================

    private async Task ConnecterAsync()
    {
        string login = txtIdentifiant.Text.Trim();
        string mdp = txtMotDePasse.Text;

        txtIdentifiant.Erreur = login.Length == 0;
        txtMotDePasse.Erreur = mdp.Length == 0;
        if (login.Length == 0 || mdp.Length == 0)
        {
            bandeau.Alerte("Saisissez votre identifiant et votre mot de passe.");
            (login.Length == 0 ? txtIdentifiant : txtMotDePasse).Focus();
            return;
        }

        bandeau.Visible = false;
        btnConnexion.Chargement = true;
        try
        {
            DataTable dt = await Db.EnFond(() => Db.Procedure("dbo.usp_connexion",
                Db.P("@login", login),
                new SqlParameter("@mot_de_passe", mdp),   // jamais « nettoyé » : les espaces comptent
                Db.P("@poste", Session.Poste)));

            DataRow r = dt.Rows[0];
            string resultat = (string)r["resultat"];
            string message = (string)r["message"];

            if (resultat != "OK")
            {
                if (resultat == "ECHEC") bandeau.Erreur(message); else bandeau.Alerte(message);
                txtMotDePasse.Text = "";
                txtMotDePasse.Erreur = true;
                txtMotDePasse.Focus();
                Secouer();
                return;
            }

            Session.Ouvrir((int)r["id_utilisateur"], (string)r["login"], (string)r["nom_complet"],
                (string)r["code_role"], (string)r["libelle_role"],
                r["derniere_connexion_precedente"] as DateTime?);

            var p = ParametresConnexion.Courant;
            p.SeSouvenirIdentifiant = chkSeSouvenir.Checked;
            p.DernierIdentifiant = chkSeSouvenir.Checked ? login : "";
            p.Enregistrer();

            if ((bool)r["doit_changer_mdp"])
            {
                using var f = new FrmMotDePasse(obligatoire: true);
                if (f.ShowDialog(this) != DialogResult.OK)
                {
                    TryDeconnexion();
                    txtMotDePasse.Text = "";
                    bandeau.Info("Le changement du mot de passe provisoire est obligatoire avant d'accéder à l'application.");
                    return;
                }
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            bandeau.Erreur(ErreurSql.Message(ex));
            Secouer();
        }
        finally
        {
            if (!IsDisposed) btnConnexion.Chargement = false;
        }
    }

    private static void TryDeconnexion()
    {
        try { Db.Action("dbo.usp_deconnexion", Db.P("@id_utilisateur", Session.IdUtilisateur), Db.P("@poste", Session.Poste)); }
        catch { /* sans importance */ }
        Session.Fermer();
    }

    /// <summary>Petite secousse horizontale de la fenêtre en cas d'erreur.</summary>
    private void Secouer()
    {
        int x0 = Left, etape = 0;
        int[] decalages = { 10, -10, 8, -8, 5, -5, 2, 0 };
        var t = new System.Windows.Forms.Timer { Interval = 28 };
        t.Tick += (_, _) =>
        {
            if (etape >= decalages.Length) { t.Stop(); t.Dispose(); Left = x0; return; }
            Left = x0 + Theme.Px(decalages[etape++]);
        };
        t.Start();
    }
}
