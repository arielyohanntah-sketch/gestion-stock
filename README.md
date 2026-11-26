# GestStock — Gestion de stock des pièces de rechange

Projet L2 Base de données · **SQL Server 2022** (compatible 2017+) · application **C# WinForms (.NET 10)**.

> 📘 **Documentation (PDF)** dans le dossier `docs/` :
> `1_Presentation_du_projet.pdf` (architecture, base, rôle de chaque fichier) ·
> `2_Deploiement_securise.pdf` (mise en production pas à pas).

## 1. Installer la base

**Option A — en une commande** (PowerShell, dans le dossier `database`) :

```powershell
.\installer_base.ps1
```

Options : `-Serveur ".\SQLEXPRESS"` (autre instance), `-SansJeuEssai` (base vide + compte admin).
⚠ La base `gestion_stock` existante est **supprimée puis recréée**.

**Option B — dans SSMS** : ouvrir puis exécuter (F5) les scripts dans l'ordre :

| Script | Contenu |
|---|---|
| `01_base_et_tables.sql` | Base, 11 tables, clés, contraintes CHECK, index |
| `02_fonctions_et_vues.sql` | Stock disponible, hachage, 13 vues (stock, taux, journaux, tableau de bord…) |
| `03_triggers.sql` | 4 triggers : stock jamais négatif, dernier administrateur protégé |
| `04_procedures_metier.sql` | CRUD casier / fournisseur / dépôt / véhicule / article / entrée / sortie, historique |
| `05_procedures_securite.sql` | Rôles, connexion, verrouillage, comptes, journal, compte admin initial |
| `06_jeu_essai.sql` | Données de démonstration (10 articles, 6 mois de mouvements, comptes de test) — **jamais en production** |
| `07_securite_production.sql` | Production uniquement : rôle applicatif aux droits minimaux (voir le guide de déploiement) |

## 2. Lancer l'application

Ouvrir `sln_prj_gest_stock/sln_prj_gest_stock.slnx` dans Visual Studio puis F5, ou :

```powershell
dotnet run --project sln_prj_gest_stock
```

Par défaut l'appli se connecte à `(localdb)\MSSQLLocalDB`, base `gestion_stock`.
Pour une autre instance : lien **« Paramètres de connexion »** sur l'écran de connexion
(enregistré dans `%APPDATA%\GestionStock\parametres.json`, jamais le mot de passe SQL).

## 3. Comptes de démonstration

Aucun mot de passe n'est écrit dans le projet : ils sont **générés aléatoirement à l'installation**
et affichés **une seule fois** — à la fin de `installer_base.ps1`, ou dans l'onglet *Messages* de SSMS
après les scripts 05 et 06. Notez-les à ce moment-là.

| Identifiant | Rôle | Remarque |
|---|---|---|
| `admin` | Administrateur | mot de passe provisoire : changement exigé à la 1re connexion |
| `magasinier` | Magasinier | saisie articles / entrées / sorties / référentiels |
| `consultant` | Consultant | lecture seule : tableau de bord, stock, historique |
| `stagiaire` | Consultant | compte **désactivé** (pour montrer le refus de connexion) |

Mot de passe perdu : un administrateur en attribue un nouveau (écran *Utilisateurs* → « Mot de passe… »),
ou réinstallez la base.

## 4. Ce qui a été ajouté par rapport à la première version

**Base de données**
- **Sécurité** : tables `role`, `utilisateur`, `journal_connexion` ; mots de passe hachés
  `SHA2_512(sel + mot de passe)` avec sel aléatoire (`CRYPT_GEN_RANDOM`) ; politique de mot de passe ;
  verrouillage 15 min après 5 échecs ; mot de passe provisoire à changer ; journal de toutes les tentatives.
- **Triggers manquants** : on ne pouvait protéger le stock que sur les sorties. Désormais une entrée
  supprimée/diminuée ou un stock initial baissé ne peut plus rendre un stock négatif, même en SQL direct.
- **Traçabilité** : `saisi_par` et `date_saisie` sur les entrées et sorties.
- **Compléments** : téléphone/e-mail fournisseur, localisation dépôt, description véhicule,
  statut `RUPTURE` / `A COMMANDER` / `OK`, vues `v_mouvements`, `v_mouvements_mensuels`,
  `v_tableau_bord`, `v_top_articles_sortis`, fonction `fn_stock_disponible`.
- Scripts **relançables** (`CREATE OR ALTER`), encodés en UTF-8 (accents corrects).

**Application**
- Écran de connexion expliquant le fonctionnement de la connexion sécurisée, état du serveur en direct.
- Menu selon le rôle, tableau de bord (indicateurs, graphique 6 mois, alertes, derniers mouvements).
- Écrans manquants : **référentiels** (casiers, fournisseurs, dépôts, véhicules), **utilisateurs**,
  **journal des connexions**, **historique** filtrable ; modification / suppression des entrées et sorties.
- Contrôles en direct (stock disponible, taux de livraison), export Excel (CSV), messages d'erreur clairs.
- Correction : les champs vides sont enregistrés en `NULL` (et non en chaîne vide).

L'ancienne version est conservée dans `_ancien/`.

## 5. Ouvrir les écrans dans le Concepteur (Designer) de Visual Studio

Chaque fenêtre et chaque page a un fichier `.Designer.cs` (méthode `InitializeComponent()`) :
`FrmConnexion`, `FrmPrincipal`, `FrmParametresConnexion`, `FrmMotDePasse`, `DialogueMotDePasseProvisoire`,
`Boite`, et les pages `Page*` + les vues `Vue*` des référentiels.

1. **Générer → Régénérer la solution** (obligatoire : le Concepteur a besoin des composants compilés).
2. Double-cliquer sur le fichier `.cs` (par ex. `Formulaires/FrmConnexion.cs`).
3. Les composants maison (ChampTexte, BoutonModerne, Carte, ChampFormulaire…) apparaissent
   dans la Boîte à outils, section *sln_prj_gest_stock Composants*.

Les grilles se remplissent à l'exécution : dans le Concepteur elles affichent « Grille de données — remplie à l'exécution ».

## 6. Arborescence du projet

Chaque écran est composé de `X.cs` (logique), `X.Designer.cs` (disposition, Concepteur) et `X.resx` (ressources).

```
gestion-stock/
├── README.md                              ← ce fichier
├── .gitignore                             ← fichiers exclus de Git (bin, obj, .vs…)
│
├── database/                              ← SCRIPTS SQL SERVER (à exécuter dans l'ordre)
│   ├── 01_base_et_tables.sql              ← création de la base et des 11 tables
│   ├── 02_fonctions_et_vues.sql           ← fonctions (stock, hachage) et 13 vues de calcul
│   ├── 03_triggers.sql                    ← 4 triggers : stock jamais négatif, dernier admin protégé
│   ├── 04_procedures_metier.sql           ← procédures CRUD (articles, entrées, sorties…)
│   ├── 05_procedures_securite.sql         ← connexion, verrouillage, comptes, compte admin initial
│   ├── 06_jeu_essai.sql                   ← données et comptes de démonstration (pas en production)
│   ├── 07_securite_production.sql         ← rôle SQL aux droits minimaux (production)
│   └── installer_base.ps1                 ← installe 01 → 06 en une commande
│
├── docs/                                  ← DOCUMENTATION (PDF)
│   ├── 1_Presentation_du_projet.pdf       ← architecture, base, rôle de chaque fichier
│   └── 2_Deploiement_securise.pdf         ← mise en production pas à pas
│
├── sln_prj_gest_stock/                    ← APPLICATION C# (Windows Forms, .NET 10)
│   ├── sln_prj_gest_stock.slnx            ← solution à ouvrir dans Visual Studio
│   ├── sln_prj_gest_stock.csproj          ← projet (.NET 10, Microsoft.Data.SqlClient)
│   ├── Program.cs                         ← point d'entrée : connexion → fenêtre principale
│   │
│   ├── Config/
│   │   └── ParametresConnexion.cs         ← serveur, base, authentification (parametres.json)
│   ├── Data/
│   │   ├── Db.cs                          ← accès SQL : procédures stockées et vues
│   │   ├── ErreurSql.cs                   ← erreurs SQL traduites en messages clairs
│   │   └── LocalDb.cs                     ← démarrage fiable de LocalDB (développement)
│   ├── Securite/
│   │   └── Session.cs                     ← utilisateur connecté et ses droits
│   │
│   ├── Formulaires/                       ← LES FENÊTRES
│   │   ├── FrmConnexion                   ← écran de connexion
│   │   ├── FrmPrincipal                   ← fenêtre principale (menu, en-tête, pages)
│   │   ├── FrmParametresConnexion         ← choix et test du serveur SQL
│   │   ├── FrmMotDePasse                  ← changement de mot de passe
│   │   └── DialogueMotDePasseProvisoire   ← mot de passe provisoire (administrateur)
│   │
│   ├── Pages/                             ← LES ÉCRANS DU MENU
│   │   ├── PageBase.cs                    ← base commune de toutes les pages
│   │   ├── PageTableauBord                ← tableau de bord (indicateurs, graphique)
│   │   ├── PageStock                      ← état du stock
│   │   ├── PageMouvements                 ← historique des entrées / sorties
│   │   ├── PageArticles                   ← gestion des articles
│   │   ├── PageEntrees                    ← réceptions fournisseurs
│   │   ├── PageSorties                    ← livraisons aux dépôts
│   │   ├── SelecteurArticle.cs            ← aide à la saisie d'un article
│   │   ├── PageReferentiels               ← onglets des 4 référentiels
│   │   ├── VueReferentiel.cs              ← logique commune des référentiels
│   │   ├── VueCasiers                     ← casiers
│   │   ├── VueFournisseurs                ← fournisseurs
│   │   ├── VueDepots                      ← dépôts
│   │   ├── VueVehicules                   ← véhicules
│   │   ├── PageUtilisateurs               ← comptes (administrateur)
│   │   └── PageJournal                    ← journal des connexions (administrateur)
│   │
│   └── Ui/                                ← L'APPARENCE
│       ├── Theme.cs                       ← couleurs, polices, mise à l'échelle, icônes
│       ├── FenetreSansBordure.cs          ← base des fenêtres sans barre Windows
│       ├── Boite                          ← boîtes de message
│       └── Controles/                     ← composants réutilisables
│           ├── BoutonModerne.cs           ← bouton arrondi
│           ├── ChampTexte.cs              ← zone de saisie
│           ├── ChampHote.cs               ← liste déroulante, sélecteur de date
│           ├── Cartes.cs                  ← cartes, indicateurs, bandeaux, champs de formulaire
│           ├── Navigation.cs              ← menu latéral, onglets, logo, en-tête
│           ├── Presentation.cs            ← panneau de connexion, état du serveur
│           ├── Grille.cs                  ← grille de données stylée
│           ├── GraphiqueBarres.cs         ← histogramme du tableau de bord
│           └── Toast.cs                   ← notification temporaire
│
└── _ancien/                               ← première version du projet (pour comparaison)
    ├── app/                               ← anciens formulaires WinForms
    └── sql/                               ← anciens scripts SQL
```
