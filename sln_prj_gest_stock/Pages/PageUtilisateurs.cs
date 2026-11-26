// =====================================================================
//  Fichier : Pages/PageUtilisateurs.cs
//  Rôle    : Logique de la gestion des comptes (administrateur) : création, rôle,
//            activation, mot de passe provisoire, déverrouillage, suppression.
// =====================================================================

using System.Data;
using GestionStock.Data;
using GestionStock.Formulaires;
using GestionStock.Securite;
using GestionStock.Ui;
using GestionStock.Ui.Controles;
using Microsoft.Data.SqlClient;

namespace GestionStock.Pages;

/// <summary>Administration des comptes : création, rôle, activation, mot de passe provisoire, déverrouillage.
/// (Disposition : PageUtilisateurs.Designer.cs)</summary>
public partial class PageUtilisateurs : PageBase
{
    private DataTable _donnees = new();
    private int? _idEnCours;

    // Constructeur : crée les contrôles (InitializeComponent) puis branche les événements.
    public PageUtilisateurs()
    {
        InitializeComponent();
        grille.Badge("role", Pastilles.Role);
        grille.Badge("etat", Pastilles.EtatCompte);
        grille.SelectionChanged += (_, _) => Charger(grille.LigneSelectionnee);
        txtRecherche.TextChanged += (_, _) => Filtrer();
        lstRole.Liste.SelectedIndexChanged += (_, _) =>
        {
            if (lstRole.Liste.SelectedItem is DataRowView r) lblDescriptionRole.Text = r["description"] as string ?? "";
        };
        btnNouveau.Click += (_, _) => Vider();
        btnAnnuler.Click += (_, _) => Vider();
        btnEnregistrer.Click += (_, _) => Enregistrer();
        btnSupprimer.Click += (_, _) => Supprimer();
        btnReinitialiser.Click += (_, _) => Reinitialiser();
        btnDeverrouiller.Click += (_, _) => Deverrouiller();
    }

    public override string Titre => "Utilisateurs";
    public override string SousTitre => "Comptes de connexion, rôles et sécurité";
    public override string Icone => Icones.Utilisateurs;

    // Recharge les données depuis la base (à l'affichage de la page et par F5).
    public override void Rafraichir()
    {
        lstRole.Liste.DataSource = Db.Procedure("dbo.usp_role_lire");
        lstRole.Liste.DisplayMember = "libelle";
        lstRole.Liste.ValueMember = "code_role";

        int? id = _idEnCours;
        _donnees = Db.Procedure("dbo.usp_utilisateur_lire");
        _donnees.Columns.Add("etat", typeof(string));
        foreach (DataRow r in _donnees.Rows)
            r["etat"] = !(bool)r["actif"] ? "Désactivé" : (bool)r["verrouille"] ? "Verrouillé" : "Actif";

        grille.DataSource = _donnees;
        grille.Colonnes(
            new Col("login", "Identifiant", Poids: 80),
            new Col("nom_complet", "Nom", Poids: 120),
            new Col("role", "Rôle", Poids: 90),
            new Col("etat", "État", Poids: 70),
            new Col("derniere_connexion", "Dernière connexion", "dd/MM/yyyy HH:mm", 95));
        Filtrer();
        if (!grille.Selectionner("id_utilisateur", id)) Vider();
    }

    // Applique la recherche / les filtres à la liste affichée, sans relire la base.
    private void Filtrer()
    {
        _donnees.DefaultView.RowFilter = Grille.FiltreTexte(txtRecherche.Text, "login", "nom_complet", "role", "etat");
        lblCompteur.Text = Compteur(_donnees.DefaultView.Count, _donnees.Rows.Count, "compte");
    }

    // Remplit la fiche de droite avec la ligne choisie dans la grille : mode « modification ».
    private void Charger(DataRow? r)
    {
        if (r == null) return;
        _idEnCours = (int)r["id_utilisateur"];
        txtLogin.Text = (string)r["login"];
        txtLogin.LectureSeule = true;
        txtNom.Text = (string)r["nom_complet"];
        lstRole.Liste.SelectedValue = r["code_role"];
        chkActif.Checked = (bool)r["actif"];
        chMotDePasse.Visible = false;
        btnSupprimer.Visible = btnReinitialiser.Visible = true;
        btnDeverrouiller.Visible = (bool)r["verrouille"];
        bandeau.Visible = false;

        string sous = $"Créé le {(DateTime)r["date_creation"]:dd/MM/yyyy}";
        if ((bool)r["verrouille"]) sous += $" · verrouillé jusqu'à {(DateTime)r["verrouille_jusqua"]:HH:mm}";
        else if ((bool)r["doit_changer_mdp"]) sous += " · mot de passe provisoire";
        lblTitreFiche.Text = (string)r["login"] == Session.Login ? "Mon compte" : "Modifier le compte";
        lblSousTitreFiche.Text = sous;
    }

    // Remet la fiche à zéro : mode « création ».
    private void Vider()
    {
        _idEnCours = null;
        grille.ClearSelection();
        txtLogin.Text = txtNom.Text = txtMotDePasse.Text = "";
        txtLogin.LectureSeule = false;
        txtLogin.Erreur = txtNom.Erreur = txtMotDePasse.Erreur = false;
        chkActif.Checked = true;
        if (lstRole.Liste.Items.Count > 0) lstRole.Liste.SelectedValue = "MAGASINIER";
        chMotDePasse.Visible = true;
        btnSupprimer.Visible = btnReinitialiser.Visible = btnDeverrouiller.Visible = false;
        bandeau.Visible = false;
        lblTitreFiche.Text = "Nouveau compte";
        lblSousTitreFiche.Text = "Le mot de passe est haché par SQL Server (SHA-512 + sel)";
    }

    // Contrôle la saisie, puis appelle la procédure de création ou de modification.
    private void Enregistrer()
    {
        bool ok = true;
        if (string.IsNullOrWhiteSpace(txtLogin.Text)) { txtLogin.Erreur = true; ok = false; }
        if (string.IsNullOrWhiteSpace(txtNom.Text)) { txtNom.Erreur = true; ok = false; }
        if (_idEnCours == null && txtMotDePasse.Text.Length == 0) { txtMotDePasse.Erreur = true; ok = false; }
        if (!ok) { bandeau.Alerte("Complétez les champs obligatoires (en rouge)."); return; }

        bool creation = _idEnCours == null;
        bool reussi = Essayer(() =>
        {
            if (creation)
            {
                var id = Db.Sortie("@id_utilisateur", SqlDbType.Int);
                Db.Action("dbo.usp_utilisateur_creer",
                    Db.P("@login", txtLogin.Text), Db.P("@nom_complet", txtNom.Text), Db.P("@code_role", lstRole.Liste.SelectedValue),
                    new SqlParameter("@mot_de_passe", txtMotDePasse.Text), Db.P("@doit_changer_mdp", true), id);
                _idEnCours = (int)id.Value;
                if (!chkActif.Checked)
                    Db.Action("dbo.usp_utilisateur_modifier", Db.P("@id_utilisateur", _idEnCours), Db.P("@nom_complet", txtNom.Text),
                        Db.P("@code_role", lstRole.Liste.SelectedValue), Db.P("@actif", false));
            }
            else
            {
                Db.Action("dbo.usp_utilisateur_modifier", Db.P("@id_utilisateur", _idEnCours), Db.P("@nom_complet", txtNom.Text),
                    Db.P("@code_role", lstRole.Liste.SelectedValue), Db.P("@actif", chkActif.Checked));
            }
        }, "Enregistrement refusé");
        if (!reussi) return;

        Notifier(creation ? $"Compte « {txtLogin.Text.Trim()} » créé." : "Compte modifié.");
        if (!creation && _idEnCours == Session.IdUtilisateur && (string?)lstRole.Liste.SelectedValue != Session.CodeRole)
            Boite.Info(FindForm(), "Rôle modifié", "Votre propre rôle a changé : il sera pris en compte à votre prochaine connexion.");
        Rafraichir();
    }

    // Attribue un mot de passe provisoire (dialogue dédié) : l'utilisateur devra le changer.
    private void Reinitialiser()
    {
        if (_idEnCours is not int id) return;
        using var d = new DialogueMotDePasseProvisoire(txtLogin.Text);
        if (d.ShowDialog(FindForm()) != DialogResult.OK) return;
        if (!Essayer(() => Db.Action("dbo.usp_utilisateur_reinitialiser_mdp", Db.P("@id_utilisateur", id),
                new SqlParameter("@nouveau_mdp", d.MotDePasse)))) return;
        Notifier("Mot de passe provisoire attribué, compte déverrouillé.");
        Rafraichir();
    }

    // Débloque un compte verrouillé après 5 échecs de connexion.
    private void Deverrouiller()
    {
        if (_idEnCours is not int id) return;
        if (!Essayer(() => Db.Action("dbo.usp_utilisateur_deverrouiller", Db.P("@id_utilisateur", id)))) return;
        Notifier("Compte déverrouillé.");
        Rafraichir();
    }

    // Demande confirmation, puis appelle la procédure de suppression (la base refuse si l'élément est utilisé).
    private void Supprimer()
    {
        if (_idEnCours is not int id) return;
        if (id == Session.IdUtilisateur)
        {
            Boite.Alerte(FindForm(), "Action impossible", "Vous ne pouvez pas supprimer le compte avec lequel vous êtes connecté.");
            return;
        }
        if (!Confirmer("Supprimer le compte", $"Le compte « {txtLogin.Text} » sera supprimé. Son historique de connexion est conservé. " +
                       "Pour simplement bloquer l'accès, décochez plutôt « Compte actif »."))
            return;
        if (!Essayer(() => Db.Action("dbo.usp_utilisateur_supprimer", Db.P("@id_utilisateur", id)))) return;
        _idEnCours = null;
        Notifier("Compte supprimé.");
        Rafraichir();
    }
}
