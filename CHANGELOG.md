# Changelog

## 0.1.2 — 6 décembre 2026

- Respect du masquage temporaire des casques via le prédicat de visibilité du
  jeu, notamment pendant les baisers de Romance On The Rim : retour au rendu
  sans casque pour cheveux/barbe, puis reprise des règles après le baiser.
- Baiser confirmé en jeu ; tests du veto tiers et du vrai patch Romance On The Rim.
- Conservation de PublishedFileId.txt lors des déploiements locaux, même de test :
  priorité au fichier installé, repli sur celui du dépôt et vérification SHA-256.

## 0.1.1 — 29 novembre 2026

- Retour au vanilla quand le rendu désactive vêtements ou casque : bains Dubs
  Bad Hygiene, nage et masquage temporaire dans l'add-on Preview. Les règles
  reprennent à la réapparition de l'équipement ; les règles Au lit sont conservées.
- Bain, nage et aperçu confirmés en jeu ; 18 assertions de régression ajoutées.

## 0.1.0 — développement initial

- Base RimWorld Mod Starter 1.7, identité Headgear Rules et dépendance Harmony.
- Interface compacte à deux colonnes : règles ordonnées à gauche, chapeaux associés à droite.
- Situations Au lit, Mobilisé et Défaut ; Défaut est une règle générale.
- Masquages indépendants des cheveux, de la barbe et du chapeau, avec cases avant les noms.
- Priorité du haut vers le bas, réordonnancement, ajout et suppression de règles.
- Retour au comportement vanilla sans règle applicable ; indication des règles sans cible.
- Recherche et sélection groupée des équipements, traductions française et anglaise.
- Migration des anciens choix et sauvegarde des règles, de leur ordre et de leurs cibles.
- Rafraîchissement de la carte et des portraits lors des changements de contexte ou de réglages.
- Fonctionnement des règles après sélection des cibles et disposition validés par l'utilisateur.
- Tests automatisés de logique, de migration et des 24 combinaisons situation/masquage.
- Priorités, retour vanilla, transitions et redémarrage validés par l'utilisateur.
- Tests nage, rampant, cadavres et statues reportés après publication par décision utilisateur.
