// =====================================================================
//  Fichier : Pages/VueDepots.cs
//  Rôle    : Référentiel des dépôts : définition (procédures, colonnes, champs).
// =====================================================================

using System.Data;
using GestionStock.Data;
using GestionStock.Ui.Controles;

namespace GestionStock.Pages;

/// <summary>Référentiel des dépôts demandeurs (clients). (Disposition : VueDepots.Designer.cs)</summary>
public partial class VueDepots : VueReferentiel
{
    // Constructeur : crée les contrôles (InitializeComponent) puis branche les événements.
    public VueDepots()
    {
        InitializeComponent();
        Configurer(new DefinitionReferentiel
        {
            Unite = "dépôt", Nouveau = "Nouveau dépôt", Cle = "id_depot", Lire = "dbo.usp_depot_lire",
            Colonnes = new[]
            {
                new Col("nom_depot", "Dépôt", Poids: 110), new Col("localisation", "Localisation", Poids: 140),
                new Col("nb_demandes", "Demandes", "N0", 55, DataGridViewContentAlignment.MiddleRight),
                new Col("taux_livraison_pct", "Taux service", "0.0' %'", 65, DataGridViewContentAlignment.MiddleRight)
            },
            Champs = new[] { new ChampDef("nom_depot", Obligatoire: true), new ChampDef("localisation") },
            Creer = v => Db.Action("dbo.usp_depot_creer", Db.P("@nom_depot", v["nom_depot"]), Db.P("@localisation", v["localisation"]),
                Db.Sortie("@id_depot", SqlDbType.Int)),
            Modifier = (v, cle) => Db.Action("dbo.usp_depot_modifier", Db.P("@id_depot", cle),
                Db.P("@nom_depot", v["nom_depot"]), Db.P("@localisation", v["localisation"])),
            Supprimer = cle => Db.Action("dbo.usp_depot_supprimer", Db.P("@id_depot", cle))
        },
        new() { ["nom_depot"] = txtNom, ["localisation"] = txtLocalisation },
        grille, txtRecherche, lblCompteur, lblTitreFiche, lblSousTitreFiche, bandeau,
        btnNouveau, btnEnregistrer, btnSupprimer, btnAnnuler);
    }
}
