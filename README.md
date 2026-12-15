# VirtualMaster

Application Windows en français pour organiser un espace de travail et accéder aux bureaux virtuels natifs de Windows.

## Version initiale
- Interface graphique Windows Forms.
- Raccourcis pour lancer des applications courantes.
- Aide pour créer et parcourir les bureaux virtuels Windows.
- Compilation automatique d'un exécutable autonome avec GitHub Actions.

## Compilation et téléchargement
Le workflow **Build VirtualMaster for Windows** se lance à chaque mise à jour de la branche `main`, ou manuellement depuis l'onglet **Actions**.

Après une exécution réussie :
1. Ouvrir l'exécution du workflow.
2. Descendre à **Artifacts**.
3. Télécharger `VirtualMaster-windows-x64`.
4. Extraire l'archive et lancer `VirtualMaster.exe`.

## Limites de confidentialité
VirtualMaster utilise les fonctions standard de Windows. Un bureau virtuel Windows n'est pas une frontière de sécurité et ne garantit pas qu'un logiciel de capture ou de supervision ne puisse pas voir son contenu. Cette application ne cherche pas à dissimuler son activité ni à contourner Veyon ou les règles d'un établissement.

## Développement
Projet .NET 8 Windows Forms. Le build est réalisé sur un runner Windows GitHub Actions : aucun Visual Studio n'est nécessaire sur le Mac.
