// =====================================================================
//  Fichier : Formulaires/FrmMotDePasse.cs
//  Rôle    : Logique du changement de mot de passe (volontaire ou obligatoire
//            après un mot de passe provisoire) avec contrôle des règles en direct.
// =====================================================================

using GestionStock.Data;
using GestionStock.Securite;
using GestionStock.Ui;
using Microsoft.Data.SqlClient;

namespace GestionStock.Formulaires;

/// <summary>Changement de mot de passe par l'utilisateur (obligatoire après un mot de passe provisoire).
/// (Disposition : FrmMotDePasse.Designer.cs)</summary>
public partial class FrmMotDePasse : FenetreSansBordure
{
    /// <summary>Constructeur utilisé par le Concepteur.</summary>
    public FrmMotDePasse() : this(false) { }

    // Constructeur : adapte les textes selon que le changement est obligatoire (mot de passe provisoire) ou volontaire.
    public FrmMotDePasse(bool obligatoire)
    {
        InitializeComponent();
        RendreDeplacable(enTete);
        btnFermer.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        enTete.Text = obligatoire ? "Choisissez votre mot de passe" : "Changer mon mot de passe";
        enTete.SousTitre = $"Compte : {Session.Login} · {Session.LibelleRole}";
        chAncien.Libelle = obligatoire ? "Mot de passe provisoire" : "Mot de passe actuel";
        btnAnnuler.Text = obligatoire ? "Se déconnecter" : "Annuler";
        if (obligatoire)
            bandeauObligatoire.Alerte(bandeauObligatoire.Message);
        else
            bandeauObligatoire.Visible = false;

        txtNouveau.TextChanged += (_, _) => MajRegles();
        txtConfirmation.TextChanged += (_, _) => MajRegles();
        btnValider.Click += (_, _) => Valider();

        Load += (_, _) => AjusterHauteur(panCorps, enTete, pied);
        Shown += (_, _) => txtAncien.Focus();
    }

    // Met à jour la liste des règles cochées ; « Valider » n'est actif que si toutes sont respectées.
    private void MajRegles() => btnValider.Enabled = regles.Verifier(txtNouveau.Text, txtConfirmation.Text);

    // Envoie l'ancien et le nouveau mot de passe à usp_utilisateur_changer_mdp.
    private void Valider()
    {
        try
        {
            Db.Action("dbo.usp_utilisateur_changer_mdp",
                Db.P("@id_utilisateur", Session.IdUtilisateur),
                new SqlParameter("@ancien_mdp", txtAncien.Text),
                new SqlParameter("@nouveau_mdp", txtNouveau.Text),
                Db.P("@poste", Session.Poste));
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            bandeauErreur.Erreur(ErreurSql.Message(ex));
            if (ex is SqlException { Number: 50007 }) { txtAncien.Erreur = true; txtAncien.Focus(); }
            AjusterHauteur(panCorps, enTete, pied);
        }
    }
}
