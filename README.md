# Headgear Rules

[![Validate mod](https://github.com/Diablood/Headgear-Rules/actions/workflows/validate.yml/badge.svg)](https://github.com/Diablood/Headgear-Rules/actions/workflows/validate.yml)

<img src="About/Preview.png" alt="Headgear Rules" width="420">

Control hair, beard and headgear visibility with ordered rules for sleeping,
drafted pawns and a general Default. Requires **RimWorld 1.7 + Harmony**.
English and French interface. Equipment stays worn and keeps its stats.

**Workshop :** [item 3848126655](https://steamcommunity.com/sharedfiles/filedetails/?id=3848126655),
actuellement privé à la demande de son auteur. Le dépôt GitHub contient une
version chargeable ; aucune GitHub Release n'est créée à ce stade.

Mod RimWorld **1.7** par **Diablood**, basé sur RimWorld Mod Starter 1.7.
Package ID : `diablood.headgearrules`. Version : `0.1.2`.

## Installation depuis GitHub

Cloner ce dépôt ou télécharger son ZIP, puis placer le dossier contenant `About`
et `1.7` dans le répertoire `Mods` de RimWorld. La DLL compilée est incluse :
aucune compilation n'est nécessaire pour jouer. Activer Harmony avant Headgear Rules.

## Réglages

Dans Options → Paramètres des mods → Headgear Rules, la vue possède deux colonnes :

- **Règles**, à gauche : ajouter une règle, choisir **Au lit**, **Mobilisé** ou
  **Défaut (toutes les situations)** en tête, puis cocher **Cheveux / Barbe / Chapeau**
  sur une ligne : coché signifie masqué. Les flèches ↑/↓
  changent la priorité ; × supprime la règle.
- **Chapeaux**, à droite : cocher les équipements auxquels s'applique la règle
  sélectionnée. Recherche et sélection/désélection des résultats disponibles.

La première règle applicable en partant du haut gagne pour chaque équipement.
Une règle sans chapeau coché ne fait rien. Sans règle applicable, le comportement
du jeu est conservé. Les règles sont globales et enregistrées immédiatement.

**Exemple au lit :** ajouter une règle Au lit, laisser cheveux et barbe décochés,
cocher Masquer le chapeau, puis sélectionner les casques concernés à droite.
Pour d'autres chapeaux qui doivent rester visibles au lit, créer une autre règle
Au lit et laisser Masquer le chapeau décoché. Une règle explicite peut garder un
chapeau visible malgré le masquage habituel du jeu au lit. Les préférences globales
de portraits et les contraintes du moteur (vêtements désactivés, etc.) restent respectées.

Si plusieurs accessoires sont portés, chacun utilise sa première règle applicable
pour son propre masquage. Les cheveux et la barbe étant communs au pion, la règle
la plus haute parmi celles de ses équipements décide de leur visibilité. Un
masquage demandé par une règle inférieure ne remplace pas une règle supérieure.
Au lit, seules les règles Au lit et Défaut sont applicables, même si le pion est
mobilisé. Hors du lit, les règles Mobilisé sont applicables lorsque le pion est
mobilisé. Une règle Défaut s'applique dans toutes les situations et prend le pas
sur le vanilla. L'ordre de la liste reste prioritaire : placer les règles
spécifiques au-dessus de Défaut pour qu'elles gagnent. Sans règle applicable
ciblant un équipement porté, le résultat vanilla est conservé intégralement.

Les choix s'appliquent à toutes les coiffures et barbes. Masquer reste visuel :
l'équipement est toujours porté et ses statistiques ne changent pas. Les statues
conservent leur rendu habituel. Les anciens choix sont migrés automatiquement,
avec regroupement des équipements ayant les mêmes réglages par situation.

Si le rendu masque temporairement les vêtements ou le casque (bain, nage ou
bouton d'aperçu), les règles laissent le comportement vanilla s'appliquer pour
ce rendu. Elles reprennent dès que l'équipement est de nouveau affiché.
Les demandes de masquage transmises par le prédicat de visibilité du jeu sont
également respectées, notamment pendant les baisers de Romance On The Rim.

Dépendance : **Harmony**, à charger avant le mod. Aucun DLC, Nice Inventory Tab ou
add-on n'est requis. Les mods qui remplacent le rendu des pions ou la visibilité
des équipements peuvent entrer en conflit. Les essais rampant, cadavres et
statues sont reportés après la première publication ; ils ne sont pas déclarés validés.

## Développement

SDK .NET 10 et installation locale de RimWorld 1.7 nécessaires.

```powershell
./build.ps1
./tools/validate.ps1 -RequireAssembly
dotnet run --project Tests/HeadgearRules.Tests.csproj -c Release
# Tests contre le vrai Scribe et les API locales du jeu, sans lancer RimWorld
dotnet run --project Tests/Integration/HeadgearRules.Integration.csproj -c Release
./tools/package.ps1 -NoBuild
# Jeu fermé, conserve la version précédente hors de Mods
./deploy.ps1 -NoBuild -KeepBackup
```

Le build accepte `-RimWorldManagedDir` et `RIMWORLD_MANAGED_DIR`. Pour les tests
d'intégration, définir aussi `RIMWORLD_MANAGED_DIR` et passer `-p:RimWorldDir=...`
si l'installation diffère du chemin par défaut. La référence Harmony peut être
changée via `dotnet build Source/HeadgearRules/HeadgearRules.csproj -p:HarmonyPath=...`.
La DLL se trouve dans `1.7/Assemblies`. Le ZIP contient les fichiers du mod et sa
documentation publique ; les assemblies du jeu et de Harmony ne sont pas redistribuées.

Le [suivi du projet](docs/STATE.md), les [tests](docs/TESTING.md) et la
[procédure de publication](docs/RELEASING.md) détaillent l'état actuel.
La CI vérifie les métadonnées, les traductions, la preview, la logique et le ZIP.
La compilation et les tests contre les assemblies propriétaires du jeu restent locaux.
