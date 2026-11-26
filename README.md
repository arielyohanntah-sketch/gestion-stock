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

| Identifiant | Mot de passe | Rôle | Remarque |
|---|---|---|---|
| `admin` | `Admin2026` | Administrateur | mot de passe provisoire : changement exigé à la 1re connexion |
| `magasinier` | `Magasin2026` | Magasinier | saisie articles / entrées / sorties / référentiels |
| `consultant` | `Consult2026` | Consultant | lecture seule : tableau de bord, stock, historique |
| `stagiaire` | `Stage2026x` | Consultant | compte **désactivé** (pour montrer le refus) |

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

## 6. Structure

```
database/            scripts SQL 01 → 06 + installer_base.ps1
sln_prj_gest_stock/
  Config/            paramètres de connexion
  Data/              accès SQL (procédures stockées) + traduction des erreurs
  Securite/          session de l'utilisateur connecté
  Ui/                thème, composants (boutons, champs, cartes, grilles, graphique…)
  Formulaires/       connexion, fenêtre principale, mot de passe, paramètres
  Pages/             tableau de bord, stock, historique, articles, entrées, sorties, référentiels, admin
_ancien/             première version (scripts et formulaires)
```
