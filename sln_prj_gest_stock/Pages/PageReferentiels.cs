// =====================================================================
//  Fichier : Pages/PageReferentiels.cs
//  Rôle    : Logique de la page « Référentiels » : bascule entre les 4 vues
//            (casiers, fournisseurs, dépôts, véhicules) selon l'onglet choisi.
// =====================================================================

using GestionStock.Ui;

namespace GestionStock.Pages;

/// <summary>Tables de référence : casiers, fournisseurs, dépôts et véhicules (un onglet chacun).
/// (Disposition : PageReferentiels.Designer.cs)</summary>
public partial class PageReferentiels : PageBase
{
    private readonly VueReferentiel[] _vues;

    // Constructeur : crée les contrôles (InitializeComponent) puis branche les événements.
    public PageReferentiels()
    {
        InitializeComponent();
        _vues = new VueReferentiel[] { vueCasiers, vueFournisseurs, vueDepots, vueVehicules };
        onglets.SelectionChangee += (_, _) => Afficher();
    }

    public override string Titre => "Référentiels";
    public override string SousTitre => "Casiers de rangement, fournisseurs, dépôts clients et véhicules";
    public override string Icone => Icones.Referentiel;

    // Affiche la vue correspondant à l'onglet choisi et recharge ses données.
    private void Afficher()
    {
        for (int i = 0; i < _vues.Length; i++) _vues[i].Visible = i == onglets.Selection;
        Essayer(_vues[onglets.Selection].Rafraichir, "Chargement impossible");
    }

    // Recharge les données depuis la base (à l'affichage de la page et par F5).
    public override void Rafraichir() => _vues[onglets.Selection].Rafraichir();
}
