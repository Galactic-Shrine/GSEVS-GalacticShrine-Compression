# Changelog

Toutes les modifications notables du dépôt `GSEVS-GalacticShrine-Compression` doivent être documentées dans ce fichier.

Format inspiré de [Keep a Changelog](https://keepachangelog.com/fr/1.1.0/).
Ce projet utilise une logique de versionnement alignée sur les versions d'assembly du projet `.csproj`.

---

## [1.2.0.132] - 2026-07-04

### Résumé

Cette version extrait la compression dans une DLL dédiée. Elle fournit les contrats, énumérations et providers de compression utilisés par les autres bibliothèques.

### Dépôt

- Projet `GalacticShrine.Compression` : dépôt `GSEVS-GalacticShrine-Compression`.
- Modèle cible : une DLL = un dépôt GitHub dédié.

### Dépendances projet

- `GalacticShrine`

### Ajouté

- Ajout du contrat `ICompression`.
- Ajout du registre `CompressionRegistre`.
- Ajout des providers `Aucun`, `GZip`, `Deflate` et `Brotli`.
- Ajout des énumérations d’algorithme, de mode d’exécution et de mode de signature globale.

### Notes

- Première entrée de changelog créée à partir de l’état réel de l’archive récente.
- Les changements antérieurs éventuels ne sont pas détaillés dans ce dépôt.
