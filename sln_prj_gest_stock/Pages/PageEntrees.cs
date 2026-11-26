// =====================================================================
//  Fichier : Pages/PageEntrees.cs
//  Rôle    : Logique des entrées de stock (réceptions fournisseurs) :
//            saisie, calcul du taux de livraison, correction, suppression.
// =====================================================================

using System.Data;
using GestionStock.Data;
using GestionStock.Securite;
using GestionStock.Ui;
using GestionStock.Ui.Controles;

namespace GestionStock.Pages;

/// <summary>Entrées de stock : réceptions des fournisseurs (création, correction, suppression).
/// (Disposition : PageEntrees.Designer.cs)</summary>
public partial class PageEntrees : PageBase
{
    private readonly SelecteurArticle _article;
    private DataTable _donnees = new();
    private int? _idEnCours;

    // Constructeur : crée les contrôles (InitializeComponent) puis branche les événements.
    public PageEntrees()
    {
        InitializeComponent();
        _article = new SelecteurArticle(lstArticle, lblInfoArticle);

        txtQteCommandee.TextChanged += (_, _) => MajTaux();
        txtQteRecue.TextChanged += (_, _) => MajTaux();
        grille.SelectionChanged += (_, _) => Charger(grille.LigneSelectionnee);
        txtRecherche.TextChanged += (_, _) => Filtrer();
        btnNouveau.Click += (_, _) => Vider();
        btnAnnuler.Click += (_, _) => Vider();
        btnEnregistrer.Click += (_, _) => Enregistrer();
        btnSupprimer.Click += (_, _) => Supprimer();
    }

    public override string Titre => "Entrées de stock";
    public override string SousTitre => "Réceptions fournisseurs · le taux de livraison = quantité reçue ÷ quantité commandée";
    public override string Icone => Icones.Entree;

    // Recharge les données depuis la base (à l'affichage de la page et par F5).
    public override void Rafraichir()
    {
        _article.Charger();
        lstFournisseur.Liste.DataSource = Db.Requete(
            "SELECT code_fournisseur, code_fournisseur + N'  —  ' + nom_fournisseur AS libelle FROM dbo.fournisseur ORDER BY nom_fournisseur");
        lstFournisseur.Liste.DisplayMember = "libelle";
        lstFournisseur.Liste.ValueMember = "code_fournisseur";

        int? id = _idEnCours;
        _donnees = Db.Procedure("dbo.usp_entree_lire");
        grille.DataSource = _donnees;
        grille.Colonnes(
            new Col("date_entree", "Date", "dd/MM/yyyy", 62),
            new Col("reference_constructeur", "Référence", Poids: 70),
            new Col("nom_fournisseur", "Fournisseur", Poids: 95),
            new Col("quantite_commandee", "Cmd.", "N0", 40, DataGridViewContentAlignment.MiddleRight),
            new Col("quantite_recue", "Reçu", "N0", 40, DataGridViewContentAlignment.MiddleRight),
            new Col("dossier", "Dossier", Poids: 75),
            new Col("saisie_brm", "BRM", Poids: 85));
        Filtrer();
        if (!grille.Selectionner("id_entree", id)) Vider();
    }

    // Applique la recherche / les filtres à la liste affichée, sans relire la base.
    private void Filtrer()
    {
        _donnees.DefaultView.RowFilter = Grille.FiltreTexte(txtRecherche.Text,
            "reference_constructeur", "designation", "nom_fournisseur", "dossier", "saisie_cfm", "saisie_brm", "saisi_par");
        lblCompteur.Text = Compteur(_donnees.DefaultView.Count, _donnees.Rows.Count, "entrée");
    }

    // Calcule en direct le taux de livraison de la réception (reçu ÷ commandé).
    private void MajTaux()
    {
        if (txtQteCommandee.EstEntierValide(out int c) && c > 0 && txtQteRecue.EstEntierValide(out int r))
        {
            double t = 100.0 * r / c;
            lblTaux.ForeColor = t >= 100 ? Theme.Succes : t >= 80 ? Theme.Alerte : Theme.Danger;
            lblTaux.Text = $"Taux de livraison de cette réception : {t:N1} %" + (r < c ? $"  ·  reliquat {c - r}" : "");
        }
        else
        {
            lblTaux.ForeColor = Theme.TexteDiscret;
            lblTaux.Text = "Le taux de livraison s'affichera ici.";
        }
    }

    // Remplit la fiche de droite avec la ligne choisie dans la grille : mode « modification ».
    private void Charger(DataRow? r)
    {
        if (r == null) return;
        _idEnCours = (int)r["id_entree"];
        _article.Choisir((string)r["reference_constructeur"]);
        lstFournisseur.Liste.SelectedValue = r["code_fournisseur"];
        dateEntree.Valeur = (DateTime)r["date_entree"];
        txtQteCommandee.Text = r["quantite_commandee"].ToString();
        txtQteRecue.Text = r["quantite_recue"].ToString();
        txtDossier.Text = r["dossier"] as string ?? "";
        txtCfm.Text = r["saisie_cfm"] as string ?? "";
        txtBrm.Text = r["saisie_brm"] as string ?? "";
        btnSupprimer.Visible = true;
        bandeau.Visible = false;
        lblTitreFiche.Text = $"Entrée n° {_idEnCours}";
        lblSousTitreFiche.Text = $"Saisie le {(DateTime)r["date_saisie"]:dd/MM/yyyy à HH:mm}" + (r["saisi_par"] is string s ? $" par {s}" : "");
    }

    // Remet la fiche à zéro : mode « création ».
    private void Vider()
    {
        _idEnCours = null;
        grille.ClearSelection();
        _article.Choisir(null);
        if (lstFournisseur.Liste.Items.Count > 0) lstFournisseur.Liste.SelectedIndex = 0;
        dateEntree.Valeur = DateTime.Today;
        foreach (var c in new[] { txtQteCommandee, txtQteRecue, txtDossier, txtCfm, txtBrm }) { c.Text = ""; c.Erreur = false; }
        btnSupprimer.Visible = false;
        bandeau.Visible = false;
        MajTaux();
        lblTitreFiche.Text = "Nouvelle entrée";
        lblSousTitreFiche.Text = "Enregistrer une réception fournisseur";
    }

    // Contrôle la saisie, puis appelle la procédure de création ou de modification.
    private void Enregistrer()
    {
        var erreurs = new List<string>();
        if (_article.Reference == null) { lstArticle.Erreur = true; erreurs.Add("choisissez un article"); }
        if (lstFournisseur.Liste.SelectedValue == null) erreurs.Add("choisissez un fournisseur");
        if (!txtQteCommandee.EstEntierValide(out int cmd) || cmd <= 0) { txtQteCommandee.Erreur = true; erreurs.Add("la quantité commandée doit être supérieure à 0"); }
        if (!txtQteRecue.EstEntierValide(out int recu) || recu < 0) { txtQteRecue.Erreur = true; erreurs.Add("indiquez la quantité reçue"); }
        if (dateEntree.Valeur.Date > DateTime.Today) erreurs.Add("la date ne peut pas être dans le futur");
        if (erreurs.Count > 0) { bandeau.Alerte("Vérifiez la saisie : " + string.Join(", ", erreurs) + "."); return; }
        lstArticle.Erreur = false;

        bool creation = _idEnCours == null;
        bool ok = Essayer(() =>
        {
            if (creation)
            {
                var id = Db.Sortie("@id_entree", SqlDbType.Int);
                Db.Action("dbo.usp_entree_creer",
                    Db.P("@reference_constructeur", _article.Reference), Db.P("@code_fournisseur", lstFournisseur.Liste.SelectedValue),
                    Db.P("@quantite_commandee", cmd), Db.P("@quantite_recue", recu), Db.P("@date_entree", dateEntree.Valeur.Date),
                    Db.P("@dossier", txtDossier.Text), Db.P("@saisie_cfm", txtCfm.Text), Db.P("@saisie_brm", txtBrm.Text),
                    Db.P("@saisi_par", Session.Login), id);
                _idEnCours = (int)id.Value;
            }
            else
            {
                Db.Action("dbo.usp_entree_modifier",
                    Db.P("@id_entree", _idEnCours), Db.P("@date_entree", dateEntree.Valeur.Date),
                    Db.P("@reference_constructeur", _article.Reference), Db.P("@code_fournisseur", lstFournisseur.Liste.SelectedValue),
                    Db.P("@quantite_commandee", cmd), Db.P("@quantite_recue", recu),
                    Db.P("@dossier", txtDossier.Text), Db.P("@saisie_cfm", txtCfm.Text), Db.P("@saisie_brm", txtBrm.Text));
            }
        }, "Enregistrement refusé");
        if (!ok) return;

        Notifier(creation ? $"Entrée enregistrée : +{recu} × {_article.Reference}" : $"Entrée n° {_idEnCours} modifiée.");
        Rafraichir();
    }

    // Demande confirmation, puis appelle la procédure de suppression (la base refuse si l'élément est utilisé).
    private void Supprimer()
    {
        if (_idEnCours is not int id) return;
        if (!Confirmer("Supprimer l'entrée", $"L'entrée n° {id} sera supprimée et le stock diminuera d'autant. " +
                       "La base refusera si des sorties utilisent déjà ces pièces.")) return;
        if (!Essayer(() => Db.Action("dbo.usp_entree_supprimer", Db.P("@id_entree", id)), "Suppression refusée")) return;
        _idEnCours = null;
        Notifier($"Entrée n° {id} supprimée.");
        Rafraichir();
    }
}
