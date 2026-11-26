// =====================================================================
//  Fichier : Pages/VueCasiers.cs
//  Rôle    : Référentiel des casiers : définition (procédures, colonnes, champs).
// =====================================================================

using GestionStock.Data;
using GestionStock.Ui.Controles;

namespace GestionStock.Pages;

/// <summary>Référentiel des casiers de rangement. (Disposition : VueCasiers.Designer.cs)</summary>
public partial class VueCasiers : VueReferentiel
{
    // Constructeur : crée les contrôles (InitializeComponent) puis branche les événements.
    public VueCasiers()
    {
        InitializeComponent();
        Configurer(new DefinitionReferentiel
        {
            Unite = "casier", Nouveau = "Nouveau casier", Cle = "code_casier", Lire = "dbo.usp_casier_lire",
            Colonnes = new[]
            {
                new Col("code_casier", "Code", Poids: 60), new Col("description", "Emplacement", Poids: 160),
                new Col("nb_articles", "Articles", "N0", 50, DataGridViewContentAlignment.MiddleRight)
            },
            Champs = new[] { new ChampDef("code_casier", Obligatoire: true, CleFixe: true), new ChampDef("description") },
            Creer = v => Db.Action("dbo.usp_casier_creer", Db.P("@code_casier", v["code_casier"]), Db.P("@description", v["description"])),
            Modifier = (v, _) => Db.Action("dbo.usp_casier_modifier", Db.P("@code_casier", v["code_casier"]), Db.P("@description", v["description"])),
            Supprimer = cle => Db.Action("dbo.usp_casier_supprimer", Db.P("@code_casier", cle))
        },
        new() { ["code_casier"] = txtCode, ["description"] = txtDescription },
        grille, txtRecherche, lblCompteur, lblTitreFiche, lblSousTitreFiche, bandeau,
        btnNouveau, btnEnregistrer, btnSupprimer, btnAnnuler);
    }
}
