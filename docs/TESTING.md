# Validation actuelle — 29 novembre 2026

## Confirmations utilisateur

- L'interface compacte à deux colonnes convient.
- Les règles fonctionnent après sélection des équipements concernés à droite.
- Les cases placées avant Cheveux / Barbe / Chapeau sont validées par un « Test ok ».
- La priorité de deux règles Mobilisé concurrentes est validée après revérification.
- Le retour au vanilla sans règle applicable et la conservation des règles et du
  rendu après redémarrage sont confirmés OK par l'utilisateur.
- La priorité entre une règle Au lit et une règle Défaut, dans les deux ordres,
  est confirmée OK par l'utilisateur.
- Plusieurs accessoires portés ensemble : masquage de chaque équipement et
  priorité commune des cheveux et de la barbe confirmés OK par l'utilisateur.
- Masque couvrant tout le visage : masquage par une règle et réapparition correcte
  des yeux et du visage confirmés OK par l'utilisateur.
- Mobilisation/démobilisation et entrée/sortie du lit, caméra proche et éloignée :
  changement immédiat du rendu sans effet résiduel de la règle précédente confirmé OK.
- Quatre directions, chapeau visible puis masqué : rendu des cheveux et de la
  barbe confirmé OK par l'utilisateur.
- Changement de coiffure et de barbe, puis pion sans barbe : mêmes règles
  fonctionnelles, confirmé OK par l'utilisateur.
- Longues listes de règles/chapeaux : défilement, recherche, Tout cocher/Tout décocher
  et conservation des sélections propres à chaque règle confirmés OK par l'utilisateur.
- Copie d'une ancienne sauvegarde : chargement avec le mod, sauvegarde/rechargement,
  puis chargement après désactivation du mod sans erreur liée à Headgear Rules,
  confirmé OK par l'utilisateur.
- Le crash a été corrigé depuis le projet concerné. Pendant le diagnostic, le même
  crash avait été reproduit sans Headgear Rules chargé. Les cinq mods sont réactivés.

Ces retours ne constituent pas une validation exhaustive de chaque combinaison,
de toutes les priorités ou des transitions de contexte.

## Vérifications automatisées

Finalisation GitHub : build Release forcé sans avertissement ni erreur, validation
du PublishedFileId/preview et packaging réussis ; 65 assertions de logique et
47 assertions d'intégration sans fichier personnel réussies. Le build désactive
l'ajout automatique du commit Git à la version d'assembly. La DLL reconstruite
a le SHA-256 `5A61428B34FC7E160FE4AF8B104F2CBA7141BA157CC786503EE7AC6ABAEDCBCB` ;
les classes C# décompilées ont été comparées à la DLL testée en jeu et sont
identiques. Les fichiers de tests/journaux/paramètres locaux restent ignorés.

Passe de préparation du paquet : build Release forcé réussi sans erreur ni
avertissement, DLL identique à celle testée en jeu. 65 assertions de logique et
50 assertions d'intégration avec copie des paramètres utilisateur réussies.
Preview inspectée en miniature : 849 698 octets. Neuf fichiers runtime vérifiés,
ZIP de 875 624 octets ; preview du ZIP et de Mods identiques à celle du dépôt par
SHA-256. Sources, tests, artwork, paramètres personnels et DLL tierces exclus du ZIP.
Le poids de la preview est désormais contrôlé par la validation. Aucun test en jeu
n'est inventé pour cette passe de présentation, aucun comportement n'a été modifié.

```powershell
./build.ps1
./tools/validate.ps1 -RequireAssembly
dotnet run --project Tests/HeadgearRules.Tests.csproj -c Release
dotnet run --project Tests/Integration/HeadgearRules.Integration.csproj -c Release
```

Un chemin de fichier personnel de paramètres peut être fourni après `--` au
programme d'intégration. Le fichier est lu seulement ; les essais écrivent sous
`.work/scribe-tests`, jamais dans le dossier personnel de configuration.

Résultats de la passe actuelle :

- Validation des trois XML, traductions, métadonnées, icône et présence de la DLL : OK.
- 65 assertions de logique : situations, priorité, repli Défaut/vanilla, règles
  vides, suppression et migration des anciens modes.
- 46 assertions d'intégration avec une copie des paramètres utilisateur : vrai
  Scribe, migration, visibilité au lit/hors du lit, contraintes du moteur, sauvegarde
  des 24 combinaisons (8 masquages × 3 situations), conservation de l'ordre, des
  cibles et de tous les choix personnels, installation des cinq patches Harmony.
- DLL du dépôt identique par SHA-256 à la DLL installée dans Mods.
- Aucun changement du code de jeu lors de cette passe ; pas de nouveau déploiement.

La précédente compilation Release était sans erreur ni avertissement. Le dernier
journal examiné ne montre pas d'exception Headgear Rules. Il contient encore des
messages du moteur, notamment un manifeste Vulkan GOG absent et des avertissements
sur les traductions françaises ; ils ne sont pas présentés comme corrigés.

## Parcours court en jeu — confirmé par l'utilisateur

Signalement utilisateur : après inversion de deux règles Mobilisé opposées,
la carte et le portrait restent inchangés. Le fichier de paramètres confirme que
les deux règles ciblent bien les mêmes équipements et que leur ordre a été inversé.
L'add-on Preview a été retiré par l'utilisateur pour ce diagnostic ; ne pas le réactiver.

Ajout d'un test avec un pion synthétique, un chapeau et le vrai PawnRenderTree.AdjustParms
patché par Harmony : masquer les cheveux, inverser vers masquer barbe/chapeau,
puis revenir change correctement les indicateurs. Un pion non mobilisé garde les
cheveux masqués par le chapeau vanilla quel que soit l'ordre des règles Mobilisé.
47 assertions d'intégration sans fichier utilisateur réussies. Cette sonde ne
valide pas les textures ni les caches graphiques en jeu. L'utilisateur confirme
ensuite que le pion n'était pas mobilisé : le rendu vanilla est donc attendu.
Refaire le test mobilisé ou avec deux règles Défaut. Aucun correctif graphique
ni déploiement effectué pour ce signalement.
Après revérification, l'utilisateur confirme le test OK : priorité des deux règles
Mobilisé validée en jeu dans ce scénario.

Configuration des derniers essais : Harmony, Core, Headgear Rules et Nice Inventory Tab. L'add-on Preview a été retiré volontairement ; ne pas le réactiver automatiquement.

1. **Priorité et Défaut :** cibler le même chapeau avec une règle Au lit et une règle
   Défaut aux effets opposés. Vérifier que celle du haut gagne au lit, puis inverser
   leur ordre. Hors du lit, vérifier Défaut ; faire de même avec Mobilisé.
2. **Retour au vanilla :** retirer le chapeau des règles applicables, puis le
   réassocier. Vérifier le retour au jeu et la réapplication de la règle sur la
   carte et dans le portrait de l'add-on, sans effet résiduel du cache.
3. **Redémarrage :** noter l'ordre, les trois cases et les chapeaux associés,
   fermer puis relancer le jeu et recharger la partie. Vérifier leur conservation
   et le même rendu qu'avant fermeture.

Résultat utilisateur : priorité Mobilisé, priorité Au lit face à Défaut dans les
deux ordres, retour vanilla et redémarrage OK. Les compléments ci-dessous restent
à vérifier séparément.

## Compléments avant publication

- Au lit, cheveux et barbe visibles avec certains chapeaux masqués et d'autres visibles.
- Préférence du jeu « chapeaux uniquement sur la carte » et rendu de l'add-on.

Version 0.1.0 conservée. Item Workshop 3848126655 créé par l'utilisateur, maintenu privé. Finalisation GitHub autorisée sans tag ni GitHub Release.

## Cas reportés après publication à la demande de l'utilisateur

Nage, pion rampant, cadavres et statues seront testés en conditions réelles après
publication. L'utilisateur les considère comme secondaires et accepte de les
reporter : ils ne bloquent pas la publication. Leur statut reste **non testé**,
sans déclaration de compatibilité ou de validation pour ces cas.
