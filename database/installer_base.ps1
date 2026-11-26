<#
    Installe (ou réinstalle) la base gestion_stock en exécutant les scripts
    01 -> 06 dans l'ordre avec sqlcmd.

    Exemples :
      .\installer_base.ps1                                  # LocalDB, avec jeu d'essai
      .\installer_base.ps1 -Serveur ".\SQLEXPRESS"          # autre instance
      .\installer_base.ps1 -SansJeuEssai                    # base vide (+ compte admin)

    ATTENTION : la base existante portant ce nom est supprimée puis recréée.
#>
param(
    [string]$Serveur = "(localdb)\MSSQLLocalDB",
    [string]$Base = "gestion_stock",
    [switch]$SansJeuEssai,
    [switch]$Force
)

$ErrorActionPreference = "Stop"
$dossier = Split-Path -Parent $MyInvocation.MyCommand.Path

if (-not (Get-Command sqlcmd -ErrorAction SilentlyContinue)) {
    Write-Host "sqlcmd est introuvable. Installez les outils en ligne de commande SQL Server," -ForegroundColor Red
    Write-Host "ou exécutez les scripts 01 -> 06 dans l'ordre depuis SSMS." -ForegroundColor Red
    exit 1
}

if (-not $Force) {
    $rep = Read-Host "La base '$Base' sur '$Serveur' va être SUPPRIMÉE puis recréée. Continuer ? (o/n)"
    if ($rep -notin @("o", "O", "oui", "y")) { Write-Host "Annulé."; exit 0 }
}

$scripts = @(
    "01_base_et_tables.sql",
    "02_fonctions_et_vues.sql",
    "03_triggers.sql",
    "04_procedures_metier.sql",
    "05_procedures_securite.sql"
)
if (-not $SansJeuEssai) { $scripts += "06_jeu_essai.sql" }

$comptes = @()   # comptes et mots de passe générés, affichés à la fin
$temp = Join-Path ([System.IO.Path]::GetTempPath()) ("gestion_stock_" + [guid]::NewGuid().ToString("N"))
New-Item -ItemType Directory -Path $temp | Out-Null

try {
    foreach ($s in $scripts) {
        $source = Join-Path $dossier $s
        $fichier = $source
        if ($Base -ne "gestion_stock") {
            # Remplace le nom de la base dans une copie temporaire du script
            $fichier = Join-Path $temp $s
            $texte = [System.IO.File]::ReadAllText($source, [System.Text.Encoding]::UTF8)
            $texte = $texte -replace '\bgestion_stock\b', $Base
            [System.IO.File]::WriteAllText($fichier, $texte, (New-Object System.Text.UTF8Encoding $true))
        }

        Write-Host ("  -> {0,-30}" -f $s) -NoNewline
        $sortie = & sqlcmd -S $Serveur -E -C -b -f 65001 -i $fichier 2>&1
        if ($LASTEXITCODE -ne 0) {
            Write-Host "ÉCHEC" -ForegroundColor Red
            $sortie | ForEach-Object { Write-Host "     $_" -ForegroundColor DarkRed }
            exit 1
        }
        Write-Host "OK" -ForegroundColor Green
        # Les scripts affichent les mots de passe générés sur des lignes commençant par « >> »
        $comptes += @($sortie | Where-Object { "$_" -like '>>*' } | ForEach-Object { "$_".Substring(3) })
    }
}
finally {
    Remove-Item -Recurse -Force $temp -ErrorAction SilentlyContinue
}

Write-Host ""
Write-Host "Base '$Base' installée sur '$Serveur'." -ForegroundColor Green
if ($comptes.Count -gt 0) {
    Write-Host ""
    Write-Host "Comptes créés (mots de passe générés aléatoirement, affichés UNE seule fois — notez-les) :" -ForegroundColor Yellow
    $comptes | ForEach-Object { Write-Host "  $_" -ForegroundColor Yellow }
}
