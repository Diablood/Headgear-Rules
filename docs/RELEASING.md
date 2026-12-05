# Publication et maintenance

Version courante : **0.1.2**, RimWorld **1.7**.
Dépôt GitHub : https://github.com/Diablood/Headgear-Rules.
Item Workshop : [3848126655](https://steamcommunity.com/sharedfiles/filedetails/?id=3848126655),
**privé** à la demande de l'utilisateur. Conserver cet item pour les mises à jour.
Le correctif 0.1.2 comprend commit, push et tag `v0.1.2`, autorisés par
l'utilisateur. Le tag déclenche la GitHub Release ; la visibilité Steam reste privée.

## Livrables

- `About/Preview.png` : 768 × 768, 849 698 octets ; ModIcon à la place du pseudo.
- `artwork/Preview-source.png` et `artwork/preview-prompt.txt` : source et prompts
  utilisés avec ImageGen intégré, exclus du runtime.
- `release/Workshop-fr.txt` et `release/Workshop-en.txt` : descriptions BBCode.
- `About/PublishedFileId.txt` : identité Workshop versionnée.
- `docs/TESTING.md` : validations et cas explicitement reportés par l'utilisateur.

## Contrôles locaux

```powershell
./build.ps1
./tools/validate.ps1 -RequireAssembly
dotnet run --project Tests/HeadgearRules.Tests.csproj -c Release
dotnet run --project Tests/Integration/HeadgearRules.Integration.csproj -c Release
./Tests/Deployment.ps1
./tools/package.ps1 -NoBuild -KeepStaging
```

La CI GitHub valide XML, métadonnées, traductions, preview, DLL incluse, tests de
logique indépendants du jeu et packaging. Elle ne redistribue ni ne télécharge
les assemblies propriétaires du jeu. Les tests d'intégration restent locaux.
Le build conserve une version d'assembly déterministe indépendante du commit Git.

Le validateur impose une preview PNG de moins de 1 000 000 octets (budget prudent).
Export Windows reproductible : `./tools/export-preview.ps1`.
[Documentation Steamworks](https://partner.steamgames.com/doc/api/ISteamUGC#SetItemPreview).

## Paquet et déploiement

ZIP : `artifacts/HeadgearRules-v0.1.2.zip`.
Dossier décompressé : `artifacts/staging/HeadgearRules`.
Les sources, tests, artwork, paramètres personnels et DLL du jeu/Harmony sont exclus.
L'archive exclut aussi PublishedFileId pour les nouvelles installations.

Jeu fermé, `./deploy.ps1 -NoBuild -KeepBackup` installe le paquet, conserve la
version précédente hors de Mods, préserve le PublishedFileId installé ou copie
celui du dépôt si absent, et vérifie les fichiers par SHA-256, identifiant inclus.
Cette règle vaut aussi pour les tests locaux : l'identité Workshop permet à la
copie locale de prendre priorité sur la copie souscrite, sans conflit de doublon.
Un déploiement n'est pas une publication Steam.

## Futures publications — sur demande explicite

Pour GitHub, mettre à jour versions et changelog lorsque demandé, exécuter les
contrôles, commiter la DLL validée et pousser les changements. Le tag `vX.Y.Z`
déclenche `release.yml`, qui vérifie modVersion et publie le ZIP sur GitHub.
Ne pas pousser de tag pour une simple sauvegarde du dépôt.

Pour Steam, utiliser l'outil du jeu et l'item existant 3848126655. Sa visibilité
reste privée tant que l'utilisateur ne demande pas son changement. Après un
upload autorisé, vérifier la page, l'image, la dépendance Harmony et les fichiers
téléchargés. Les essais rampant/cadavres/statues sont reportés après sortie
par décision utilisateur et ne sont pas présentés comme validés. Le bain, la nage
et le masquage du casque dans l'add-on Preview sont confirmés OK en jeu.
