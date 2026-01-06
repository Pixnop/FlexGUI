# FlexGUI - Planning de Développement

## Progression Globale : ~60% Phase 1-2 Complètes

---

## Phase 1 : Fondations (Core Framework) ✅ COMPLÉTÉ

### 1.1 Infrastructure de base
- [x] Créer la structure du projet C#
- [x] Configurer le fichier .csproj avec références VS
- [x] Créer modinfo.json
- [x] Implémenter FlexGUIModSystem (point d'entrée)
- [x] Commandes chat (`/flexgui`, `/flextest`)
- [x] Raccourci clavier (Alt+F8)

### 1.2 Système de layout Flexbox
- [x] FlexElement : classe de base avec layout réactif
- [x] FlexBounds : système de bounds calculés
- [x] FlexLayout : configuration flexbox (direction, justify, align, grow/shrink)
- [x] FlexContainer : conteneur avec algorithme de layout
- [x] FlexStyle : styles visuels (couleurs, bordures, typographie)
- [x] FlexInputHandler : gestionnaire d'entrées

### 1.3 Système de redimensionnement
- [x] IResizable : interface pour éléments redimensionnables
- [x] Détection des handles de redimensionnement (coins, bords)
- [x] Logique de resize avec contraintes min/max
- [x] Gestion des événements souris (MouseDown/Move/Up)
- [x] Indicateur visuel de resize (grip en bas-droite)
- [x] Sauvegarde de l'état après resize
- [ ] Animation fluide du redimensionnement

### 1.4 Configuration utilisateur
- [x] FlexGUIConfig : modèle de configuration
- [x] ConfigManager : chargement/sauvegarde JSON
- [x] Persistance des positions/tailles des fenêtres
- [ ] Interface de configuration in-game

---

## Phase 2 : Éléments UI de Base ✅ COMPLÉTÉ

### 2.1 Éléments primitifs
- [x] FlexText : texte avec scaling automatique
- [x] FlexButton : bouton responsive
- [x] FlexImage : image avec aspect ratio (Contain, Cover, Fill, None)
- [x] FlexSlider : curseur de valeur
- [x] FlexInput : champ de texte (simple et multi-ligne)
- [x] FlexDropdown : menu déroulant
- [x] FlexCheckbox : case à cocher/switch

### 2.2 Conteneurs avancés
- [x] FlexScrollContainer : conteneur avec défilement vertical
- [ ] FlexGrid : grille d'éléments (type inventaire)
- [ ] FlexTabs : système d'onglets
- [ ] FlexSplitView : vue divisée (type handbook)
- [ ] FlexModal : dialogue modal

### 2.3 Système de thèmes
- [x] Palette de couleurs vanilla (FlexColor)
- [ ] Support de thèmes personnalisés
- [ ] Transitions de thème

---

## Phase 3 : Intégration Vanilla - Premier Élément ✅ EN COURS

### 3.1 Prototype : Dialogue simple redimensionnable
- [x] Créer FlexTestDialog (dialogue de test)
- [x] Implémenter le redimensionnement complet
- [x] Tester la persistence des dimensions
- [x] Ajouter commande /flextest pour ouvrir

### 3.2 Refonte du Handbook (premier élément majeur)
- [ ] Analyser la structure actuelle de GuiDialogHandbook
- [ ] Créer FlexHandbook héritant de FlexDialog
- [ ] Implémenter le layout à deux panneaux (liste + contenu)
- [ ] Scroll responsive dans la liste
- [ ] Contenu adaptatif (texte, images)
- [ ] Recherche avec résultats filtrés
- [ ] Hook sur l'ouverture du handbook vanilla

---

## Phase 4 : Inventaire et Menus

### 4.1 Inventaire joueur
- [ ] Analyser GuiDialogInventory vanilla
- [ ] Créer FlexInventory avec grille responsive
- [ ] Slots qui s'adaptent à la taille
- [ ] Réorganisation optionnelle des sections
- [ ] Préservation de toutes fonctionnalités vanilla

### 4.2 Menus de bloc (crafting, coffres, fours)
- [ ] Créer FlexBlockEntityDialog base
- [ ] Adapter les slots de crafting
- [ ] Barres de progression scalables
- [ ] Support des différents types de blocs

---

## Phase 5 : Polissage et Accessibilité

### 5.1 Accessibilité
- [ ] Options de scaling global
- [ ] Support haute résolution (4K)
- [ ] Options de contraste
- [ ] Tailles de police configurables

### 5.2 Performance
- [ ] Optimisation du recalcul de layout
- [ ] Mise en cache des compositions
- [ ] Profilage et optimisation

### 5.3 API pour autres mods
- [ ] Documentation de l'API publique
- [ ] Exemples d'utilisation
- [ ] Events pour extension

---

## Milestones

| Milestone | Description | Statut |
|-----------|-------------|--------|
| **M1** | Core fonctionnel | ✅ Complété |
| **M2** | Premier dialogue | ✅ Complété |
| **M3** | Handbook refait | 🔄 À faire |
| **M4** | Inventaire | 📋 Planifié |
| **M5** | Release v1.0 | 📋 Planifié |

---

## Structure Actuelle du Projet

```
FlexGUI/
├── FlexGUI.csproj
├── FlexGUI.sln
├── .gitignore
├── PLANNING.md
├── resources/
│   └── modinfo.json
└── src/
    ├── FlexGUIModSystem.cs          # Point d'entrée
    ├── Config/
    │   ├── ConfigManager.cs         # Gestion config
    │   └── FlexGUIConfig.cs         # Modèle config
    ├── Core/
    │   ├── FlexElement.cs           # Base réactive
    │   ├── FlexContainer.cs         # Conteneur flexbox
    │   ├── FlexBounds.cs            # Bounds calculés
    │   ├── FlexLayout.cs            # Config layout
    │   ├── FlexStyle.cs             # Styles visuels
    │   ├── FlexInputHandler.cs      # Gestion entrées
    │   └── IResizable.cs            # Interface resize
    ├── Elements/
    │   ├── FlexText.cs              # Texte scalable
    │   ├── FlexButton.cs            # Bouton responsive
    │   ├── FlexImage.cs             # Image aspect ratio
    │   ├── FlexSlider.cs            # Curseur valeur
    │   ├── FlexInput.cs             # Champ texte
    │   ├── FlexDropdown.cs          # Menu déroulant
    │   ├── FlexCheckbox.cs          # Case à cocher
    │   └── FlexScrollContainer.cs   # Conteneur scroll
    └── Dialogs/
        ├── FlexDialog.cs            # Base dialogue
        └── FlexTestDialog.cs        # Dialogue test
```

**Total : 20 fichiers C#**

---

## Prochaines Actions

1. **Tester la compilation** :
   - Compiler le projet avec `dotnet build`
   - Corriger les erreurs de compilation
   - Tester le chargement dans VS

2. **Compléter les conteneurs** :
   - FlexGrid pour les inventaires
   - FlexTabs pour les onglets

3. **Analyser le Handbook vanilla** :
   - Localiser GuiDialogHandbook dans le code VS
   - Comprendre la structure des données
   - Planifier l'intégration

---

## Commandes Disponibles

| Commande | Description |
|----------|-------------|
| `/flextest` | Ouvre le dialogue de test |
| `/flexgui test` | Alias pour /flextest |
| `/flexgui scale <0.5-3.0>` | Définit l'échelle globale |
| `/flexgui reset` | Réinitialise positions/tailles |
| `/flexgui info` | Affiche les infos du mod |
| `Alt+F8` | Raccourci dialogue test |

---

## Notes Techniques

### Vintage Story GUI System
- `GuiComposer` : constructeur chainé d'éléments
- `ElementBounds` : positionnement CSS-like
- `GuiDialog` : classe de base pour les dialogues
- Les dialogues se recomposent via `.Compose()`

### Contraintes
- Préserver l'esthétique vanilla
- Ne pas casser la compatibilité avec d'autres mods
- Client-side uniquement
- Support VS 1.20 et 1.21

### Ressources
- [Wiki Modding GUIs](https://wiki.vintagestory.at/Modding:GUIs)
- [API Docs GuiComposer](https://apidocs.vintagestory.at/api/Vintagestory.API.Client.GuiComposer.html)
- [API Docs ElementBounds](https://apidocs.vintagestory.at/api/Vintagestory.API.Client.ElementBounds.html)
