// =====================================================================
//  Fichier : Formulaires/FrmPrincipal.cs
//  Rôle    : Logique de la fenêtre principale : menu latéral filtré selon le rôle,
//            navigation entre les pages, actualisation (F5), déconnexion.
// =====================================================================

using GestionStock.Config;
using GestionStock.Data;
using GestionStock.Pages;
using GestionStock.Securite;
using GestionStock.Ui;
using GestionStock.Ui.Controles;

namespace GestionStock.Formulaires;

/// <summary>Fenêtre principale : menu latéral selon le rôle, en-tête de page et zone de contenu.
/// (Disposition : FrmPrincipal.Designer.cs)</summary>
public partial class FrmPrincipal : Form
{
    // Un élément du menu : comment créer sa page et si le rôle connecté y a droit.
    private record EntreeMenu(Func<PageBase> Fabrique, bool Autorise);

    private readonly Dictionary<BoutonNav, EntreeMenu> _menu;
    private readonly Dictionary<BoutonNav, PageBase> _pages = new();
    private PageBase? _pageCourante;
    private BoutonNav? _boutonActif;
    private bool _deconnecte;

    /// <summary>Vrai si l'utilisateur a cliqué « Déconnexion » (retour à l'écran de connexion).</summary>
    public bool DeconnexionDemandee { get; private set; }

    // Constructeur : crée les contrôles (InitializeComponent) puis branche les événements.
    public FrmPrincipal()
    {
        InitializeComponent();
        Icon = Theme.IconeApplication();
        DoubleBuffered = true;
        btnMotDePasse.Font = btnDeconnexion.Font = Theme.Icone(11f);

        // Chaque élément du menu : page à créer + droit d'accès selon le rôle
        _menu = new()
        {
            [navTableauBord] = new(() => new PageTableauBord { Naviguer = Naviguer }, true),
            [navStock] = new(() => new PageStock(), true),
            [navHistorique] = new(() => new PageMouvements(), true),
            [navArticles] = new(() => new PageArticles(), Session.PeutSaisir),
            [navEntrees] = new(() => new PageEntrees(), Session.PeutSaisir),
            [navSorties] = new(() => new PageSorties(), Session.PeutSaisir),
            [navReferentiels] = new(() => new PageReferentiels(), Session.PeutSaisir),
            [navUtilisateurs] = new(() => new PageUtilisateurs(), Session.EstAdmin),
            [navJournal] = new(() => new PageJournal(), Session.EstAdmin),
        };
        foreach (var (bouton, entree) in _menu)
        {
            bouton.Visible = entree.Autorise;
            bouton.Click += (_, _) => Naviguer(bouton);
        }
        lblSectionGestion.Visible = Session.PeutSaisir;
        lblSectionAdministration.Visible = Session.EstAdmin;

        // Le menu suit la largeur utile : jamais de défilement horizontal
        flpMenu.HorizontalScroll.Enabled = false;
        flpMenu.ClientSizeChanged += (_, _) =>
        {
            foreach (Control c in flpMenu.Controls) c.Width = flpMenu.ClientSize.Width;
        };

        carteUtilisateur.NomComplet = Session.NomComplet;
        carteUtilisateur.Detail = $"{Session.LibelleRole} · {Session.Login}";
        carteUtilisateur.Initiales = Session.Initiales;
        enTete.Serveur = ParametresConnexion.Courant.Description;

        btnActualiser.Click += (_, _) => Actualiser();
        btnMotDePasse.Click += (_, _) =>
        {
            using var f = new FrmMotDePasse(obligatoire: false);
            if (f.ShowDialog(this) == DialogResult.OK)
                Toast.Afficher(this, "Votre mot de passe a été modifié.", TypeToast.Succes);
        };
        btnDeconnexion.Click += (_, _) =>
        {
            if (!Boite.Confirmer(this, "Se déconnecter", "Voulez-vous fermer votre session et revenir à l'écran de connexion ?", "Se déconnecter")) return;
            DeconnexionDemandee = true;
            Close();
        };

        Shown += (_, _) =>
        {
            LocalDb.MaintenirActif();   // empêche LocalDB de s'arrêter pendant la session
            Naviguer(navTableauBord);
            Toast.Afficher(this, Session.DerniereConnexionPrecedente is DateTime d
                ? $"Bienvenue {Session.Prenom} · dernière connexion le {d:dd/MM/yyyy à HH:mm}"
                : $"Bienvenue {Session.Prenom} !", TypeToast.Info);
        };
        FormClosing += (_, _) => Deconnecter();
    }

    /// <summary>Affiche une page à partir du libellé de son élément de menu.</summary>
    public void Naviguer(string libelle)
    {
        var bouton = _menu.Keys.FirstOrDefault(b => b.Text == libelle && b.Visible);
        if (bouton != null) Naviguer(bouton);
    }

    /// <summary>Affiche la page demandée (créée une seule fois, puis rechargée).</summary>
    private void Naviguer(BoutonNav bouton)
    {
        if (!_pages.TryGetValue(bouton, out var page))
        {
            page = _menu[bouton].Fabrique();
            page.Dock = DockStyle.Fill;
            _pages[bouton] = page;
        }

        if (_boutonActif != null) _boutonActif.Actif = false;
        bouton.Actif = true;
        _boutonActif = bouton;

        panContenu.SuspendLayout();
        panContenu.Controls.Clear();
        panContenu.Controls.Add(page);
        panContenu.ResumeLayout();
        _pageCourante = page;
        enTete.Text = page.Titre;
        enTete.SousTitre = page.SousTitre;
        enTete.Icone = page.Icone;
        Actualiser();
    }

    // Recharge les données de la page affichée.
    private void Actualiser()
    {
        if (_pageCourante == null) return;
        Cursor = Cursors.WaitCursor;
        try { _pageCourante.Rafraichir(); }
        catch (Exception ex) { Boite.Erreur(this, "Chargement impossible", ErreurSql.Message(ex)); }
        finally { Cursor = Cursors.Default; }
    }

    // Raccourci clavier : F5 recharge la page.
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F5) { Actualiser(); return true; }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    // Inscrit la déconnexion dans le journal (une seule fois) et vide la session.
    private void Deconnecter()
    {
        if (_deconnecte) return;
        _deconnecte = true;
        LocalDb.ArreterMaintien();
        try { Db.Action("dbo.usp_deconnexion", Db.P("@id_utilisateur", Session.IdUtilisateur), Db.P("@poste", Session.Poste)); }
        catch { /* la fermeture ne doit jamais être bloquée */ }
        Session.Fermer();
    }
}
