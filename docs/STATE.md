# État du projet — 6 décembre 2026

## Version actuelle

- **Headgear Rules 0.1.2**, RimWorld **1.7**, .NET 10, auteur Diablood.
- Package ID durable : `diablood.headgearrules`.
- Dépôt : https://github.com/Diablood/Headgear-Rules, branche principale `main`.
- Item Workshop **3848126655**, maintenu **privé** à la demande de l'utilisateur.
  `About/PublishedFileId.txt` est versionné pour conserver cette identité.
- Correctif 0.1.2 : commit, push et nouveau tag `v0.1.2` autorisés par l'utilisateur.
  Le workflow du tag crée automatiquement la GitHub Release et son ZIP.
  Aucun changement de visibilité Workshop autorisé ou effectué.

## Fonctionnement

Interface compacte à deux colonnes : règles ordonnées à gauche, chapeaux ciblés
à droite. Trois masquages indépendants, cases avant les noms : cheveux, barbe,
chapeau. Au lit et Mobilisé sont spécifiques ; Défaut est général. L'ordre de la
liste gagne, y compris pour Défaut. Sans cible ou règle applicable, le vanilla
est conservé. Les règles restent globales et n'ajoutent aucun champ aux saves.

Chaque équipement porté utilise sa première règle pour son masquage. La règle
la plus haute parmi les équipements portés décide des cheveux et de la barbe,
communs au pion. Les caches de carte et de portraits sont invalidés lors des
changements de contexte ou de réglages. Aucun équipement ni Def n'est modifié.

Les règles sont suspendues pour chaque rendu qui désactive `Clothes` ou
`Headgear` : bain Dubs Bad Hygiene, nage et boutons de masquage de l'add-on
Preview. Les trois patches de visibilité respectent ces indicateurs ; les règles
Au lit restent applicables quand les indicateurs sont présents. Aucun patch ni
dépendance spécifique à ces mods n'est ajouté. Le moteur invalide déjà son cache
lorsque les indicateurs changent.

Correctif du 4 décembre, livré en 0.1.2 : la suspension consulte désormais le prédicat
`HeadgearVisible` du jeu, y compris ses patches tiers, en neutralisant uniquement
le masquage vanilla du lit. Romance On The Rim masque les casques pendant le
baiser via ce prédicat sans modifier les indicateurs de vêtements. Les règles
cheveux/barbe sont donc suspendues pendant ce masquage puis reprises à sa fin.
Pas de dépendance ajoutée à Romance On The Rim.
Build et validation réussis, 65 assertions de logique et 77 d'intégration
réussies, dont une sonde contre le vrai patch installé de Romance On The Rim.
Correctif déployé dans `Mods/HeadgearRules`, neuf fichiers vérifiés par SHA-256.
Préparation de la publication GitHub 0.1.2 autorisée le 6 décembre ; mise à jour
Workshop laissée à l'utilisateur.
Le 6 décembre, l'utilisateur confirme le test du baiser OK en jeu.
La 0.1.2 reconstruite est installée dans Mods, DLL vérifiée par SHA-256 et
PublishedFileId ajouté manuellement conservé à l'identique. La précédente
installation est sauvegardée hors de Mods. Les tests de déploiement sont
également exécutés par la CI GitHub.

## Validation

L'utilisateur a confirmé : règles après sélection des cibles, disposition,
priorités Mobilisé et Au lit/Défaut, retour vanilla, redémarrage, accessoires
multiples, masque intégral, transitions, quatre directions, coiffures/barbes,
longues listes/recherche/sélection groupée, ancienne sauvegarde et retrait du mod.
Voir TESTING.md pour la portée précise des tests automatiques et manuels.

Correctif bain/nage et aperçu : build sans avertissement ni erreur, validation,
65 assertions de logique et 65 d'intégration réussis. Les nouveaux tests vérifient
le retour vanilla, la conservation des restrictions de l'appelant et la reprise
des règles sur la carte et en portrait. L'utilisateur confirme le bain Dubs Bad
Hygiene, l'add-on Preview et la nage OK en jeu.
Au lit avec deux équipements de tête, le masquage des autres équipements et
l'affichage des lunettes sont confirmés OK après ajout d'une règle explicite
pour les lunettes. Sans règle, leur masquage au lit est le comportement vanilla.
Version corrigée déployée dans `RimWorld/Mods/HeadgearRules` avec le script
`deploy.ps1 -NoBuild -KeepBackup` ; neuf fichiers runtime vérifiés par SHA-256.
Rampant, cadavres et statues restent non testés et reportés après publication.
L'add-on Preview, retiré lors d'essais précédents, a depuis été testé avec le
correctif et confirmé OK par l'utilisateur. Nice Inventory Tab n'est pas une dépendance.

## Livrables et maintenance

- DLL versionnée dans `1.7/Assemblies`, contrôlée contre le jeu installé 1.7.5021 rev1365.
- Preview 768 × 768 : **849 698 octets**, titre et ModIcon, sans pseudo sur l'image.
  Sources/prompts sous `artwork`, hors runtime. Le validateur refuse une preview
  absente, invalide ou d'au moins 1 000 000 octets.
- Descriptions Steam FR/EN sous `release`. Scripts de build, validation, paquet et
  déploiement ; neuf fichiers runtime (dix avec l'identifiant Workshop installé).
- L'archive exclut le PublishedFileId pour la distribution ; chaque déploiement
  local, même de test, conserve le fichier installé ou utilise celui du dépôt
  s'il manque. Son contenu est vérifié par SHA-256. L'utilisateur a ajouté le
  fichier manuellement dans Mods après le dernier test ; ne pas le remplacer.
  Cette identité permet à sa copie locale de prendre priorité sur sa copie Workshop.
  Aucun assembly du jeu/Harmony redistribué.
- Tests d'intégration : Scribe réel, migration, persistance, visibilité et calcul
  de rendu après réordonnancement. Pas de moteur graphique lancé par la sonde.
- Dossiers `artifacts` et `.work` ignorés : sauvegardes, journaux et paramètres
  personnels ne font pas partie du dépôt ou du paquet.
- Ancien crash reproduit sans Headgear Rules ; l'utilisateur indique l'avoir corrigé
  dans le projet concerné. Aucun correctif appliqué ici à Nice Inventory Tab Add-on.

Ne pas augmenter la version, créer un tag ou publier une release sans demande.
