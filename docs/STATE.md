# État du projet — 29 novembre 2026

## Version actuelle

- **Headgear Rules 0.1.0**, RimWorld **1.7**, .NET 10, auteur Diablood.
- Package ID durable : `diablood.headgearrules`.
- Dépôt : https://github.com/Diablood/Headgear-Rules, branche principale `main`.
- Item Workshop **3848126655**, maintenu **privé** à la demande de l'utilisateur.
  `About/PublishedFileId.txt` est versionné pour conserver cette identité.
- Finalisation GitHub autorisée : premier commit et push, sans tag ni GitHub Release.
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

## Validation

L'utilisateur a confirmé : règles après sélection des cibles, disposition,
priorités Mobilisé et Au lit/Défaut, retour vanilla, redémarrage, accessoires
multiples, masque intégral, transitions, quatre directions, coiffures/barbes,
longues listes/recherche/sélection groupée, ancienne sauvegarde et retrait du mod.
Voir TESTING.md pour la portée précise des tests automatiques et manuels.

Nage, rampant, cadavres et statues sont reportés après publication par décision
explicite de l'utilisateur et ne bloquent pas la sortie. Ils restent non testés.
L'add-on Preview a été retiré volontairement pendant les derniers essais : ne pas
le réactiver automatiquement. Nice Inventory Tab n'est pas une dépendance.

## Livrables et maintenance

- DLL versionnée dans `1.7/Assemblies`, contrôlée contre le jeu installé 1.7.5021 rev1365.
- Preview 768 × 768 : **849 698 octets**, titre et ModIcon, sans pseudo sur l'image.
  Sources/prompts sous `artwork`, hors runtime. Le validateur refuse une preview
  absente, invalide ou d'au moins 1 000 000 octets.
- Descriptions Steam FR/EN sous `release`. Scripts de build, validation, paquet et
  déploiement ; neuf fichiers runtime (dix avec l'identifiant Workshop installé).
- L'archive exclut le PublishedFileId pour les installations neuves ; le déploiement
  conserve celui d'une installation existante. Aucun assembly du jeu/Harmony redistribué.
- Tests d'intégration : Scribe réel, migration, persistance, visibilité et calcul
  de rendu après réordonnancement. Pas de moteur graphique lancé par la sonde.
- Dossiers `artifacts` et `.work` ignorés : sauvegardes, journaux et paramètres
  personnels ne font pas partie du dépôt ou du paquet.
- Ancien crash reproduit sans Headgear Rules ; l'utilisateur indique l'avoir corrigé
  dans le projet concerné. Aucun correctif appliqué ici à Nice Inventory Tab Add-on.

Ne pas augmenter la version, créer un tag ou publier une release sans demande.
