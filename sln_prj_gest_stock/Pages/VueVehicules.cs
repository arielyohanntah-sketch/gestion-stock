// =====================================================================
//  Fichier : Pages/VueVehicules.cs
//  Rôle    : Référentiel des véhicules : définition (procédures, colonnes, champs).
// =====================================================================

using GestionStock.Data;
using GestionStock.Ui.Controles;

namespace GestionStock.Pages;

/// <summary>Référentiel des véhicules. (Disposition : VueVehicules.Designer.cs)</summary>
public partial class VueVehicules : VueReferentiel
{
    // Constructeur : crée les contrôles (InitializeComponent) puis branche les événements.
    public VueVehicules()
    {
        InitializeComponent();
        Configurer(new DefinitionReferentiel
        {
            Unite = "véhicule", Nouveau = "Nouveau véhicule", Cle = "numero_vehicule", Lire = "dbo.usp_vehicule_lire",
            Colonnes = new[]
            {
                new Col("numero_vehicule", "Numéro", Poids: 70), new Col("description", "Description", Poids: 150),
                new Col("nb_sorties", "Sorties", "N0", 50, DataGridViewContentAlignment.MiddleRight)
            },
            Champs = new[] { new ChampDef("numero_vehicule", Obligatoire: true), new ChampDef("description") },
            Creer = v => Db.Action("dbo.usp_vehicule_creer", Db.P("@numero_vehicule", v["numero_vehicule"]), Db.P("@description", v["description"])),
            Modifier = (v, cle) => Db.Action("dbo.usp_vehicule_modifier", Db.P("@ancien_numero", cle),
                Db.P("@nouveau_numero", v["numero_vehicule"]), Db.P("@description", v["description"])),
            Supprimer = cle => Db.Action("dbo.usp_vehicule_supprimer", Db.P("@numero_vehicule", cle))
        },
        new() { ["numero_vehicule"] = txtNumero, ["description"] = txtDescription },
        grille, txtRecherche, lblCompteur, lblTitreFiche, lblSousTitreFiche, bandeau,
        btnNouveau, btnEnregistrer, btnSupprimer, btnAnnuler);
    }
}
