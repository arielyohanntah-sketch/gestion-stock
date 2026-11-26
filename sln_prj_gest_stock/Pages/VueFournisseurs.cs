// =====================================================================
//  Fichier : Pages/VueFournisseurs.cs
//  Rôle    : Référentiel des fournisseurs : définition (procédures, colonnes, champs).
// =====================================================================

using GestionStock.Data;
using GestionStock.Ui.Controles;

namespace GestionStock.Pages;

/// <summary>Référentiel des fournisseurs. (Disposition : VueFournisseurs.Designer.cs)</summary>
public partial class VueFournisseurs : VueReferentiel
{
    // Constructeur : crée les contrôles (InitializeComponent) puis branche les événements.
    public VueFournisseurs()
    {
        InitializeComponent();
        Configurer(new DefinitionReferentiel
        {
            Unite = "fournisseur", Nouveau = "Nouveau fournisseur", Cle = "code_fournisseur", Lire = "dbo.usp_fournisseur_lire",
            Colonnes = new[]
            {
                new Col("code_fournisseur", "Code", Poids: 50), new Col("nom_fournisseur", "Nom", Poids: 120),
                new Col("telephone", "Téléphone", Poids: 90), new Col("email", "E-mail", Poids: 120),
                new Col("nb_receptions", "Récep.", "N0", 45, DataGridViewContentAlignment.MiddleRight),
                new Col("taux_livraison_pct", "Taux livr.", "0.0' %'", 60, DataGridViewContentAlignment.MiddleRight)
            },
            Champs = new[]
            {
                new ChampDef("code_fournisseur", Obligatoire: true, CleFixe: true), new ChampDef("nom_fournisseur", Obligatoire: true),
                new ChampDef("telephone"), new ChampDef("email")
            },
            Creer = v => Db.Action("dbo.usp_fournisseur_creer", Db.P("@code_fournisseur", v["code_fournisseur"]),
                Db.P("@nom_fournisseur", v["nom_fournisseur"]), Db.P("@telephone", v["telephone"]), Db.P("@email", v["email"])),
            Modifier = (v, _) => Db.Action("dbo.usp_fournisseur_modifier", Db.P("@code_fournisseur", v["code_fournisseur"]),
                Db.P("@nom_fournisseur", v["nom_fournisseur"]), Db.P("@telephone", v["telephone"]), Db.P("@email", v["email"])),
            Supprimer = cle => Db.Action("dbo.usp_fournisseur_supprimer", Db.P("@code_fournisseur", cle))
        },
        new() { ["code_fournisseur"] = txtCode, ["nom_fournisseur"] = txtNom, ["telephone"] = txtTelephone, ["email"] = txtEmail },
        grille, txtRecherche, lblCompteur, lblTitreFiche, lblSousTitreFiche, bandeau,
        btnNouveau, btnEnregistrer, btnSupprimer, btnAnnuler);
    }
}
