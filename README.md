# Moteur 3D — Personal 3D Engine (C# / OpenGL)

[English](#english) · [Français](#français)

---

## English

### About the project
This is a personal **side project** I am building as a **computer science student**.  
The goal is to build a small 3D engine from scratch in **C#** using **OpenGL** (via **OpenTK**), advancing at my own pace — not to ship a commercial product, but to genuinely understand how real-time 3D rendering works under the hood while discovering **C#**.

### How it is built (Hand-coded + AI-assisted)
I deliberately write the code **by hand** to keep practicing and improving as a developer, and to make sure I genuinely understand every concept I implement (GPU pipeline, shaders, 3D math, engine architecture).  
I use AI assistants (**Claude, Gemini, GPT**) as mentors and pair-programming guides — to explain concepts, discuss architecture, and help debug — **not** to auto-generate the engine for me.

### Tech Stack
- **Language:** C# (`.NET 10 LTS`)
- **Graphics API:** OpenGL 4.1 Core Profile
- **Bindings / Windowing:** [OpenTK](https://opentk.net/) `4.9.4`
- **Environment:** macOS (Apple Silicon) & VS Code (`C# Dev Kit`)

### Roadmap
- [x] **Step 0 — Setup:** `.NET 10`, OpenTK, Git repository
- [x] **Step 1 — First Window:** OpenGL 4.1 context, render loop, keyboard input & Retina viewport
- [ ] **Step 2 — First 3D Render:** Triangle (VAO/VBO/GLSL) → EBO → rotating 3D cube with Z-buffer & MVP matrices *(in progress)*
- [ ] **Step 3 — Camera:** Free-look FPS camera + Blender-style Orbit / Zoom / Pan camera
- [ ] **Step 4 — Scene & Architecture:** `Mesh`, `Transform`, `SceneObject`, `Scene`, GPU resource management
- [ ] **Step 5 — Interactions:** Mouse raycasting, object picking (`AABB`), live manipulation
- [ ] **Step 6 — Advanced Rendering *(long term)*:** Textures, materials, Blinn-Phong lighting, `.obj` model loader
- [ ] **Step 7 — Mini Editor *(long term)*:** `ImGui.NET` interface & JSON scene serialization

### Getting Started
Requires the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).

```bash
git clone https://github.com/Straixes/moteur3d.git
cd moteur3d
dotnet run
```

---

## Français

### À propos du projet
Ce projet est un **side project** personnel que je développe en tant qu'**étudiant en informatique**.  
L'objectif est de construire progressivement mon propre petit moteur 3D à partir de zéro en **C#** avec **OpenGL** (via **OpenTK**), en avançant à mon rythme — pas pour créer un produit commercial, mais pour comprendre concrètement le fonctionnement du rendu 3D temps réel tout en découvrant le langage **C#**.

### Démarche (Développé à la main, assisté par l'IA)
Je choisis volontairement de **coder à la main** pour continuer de pratiquer et de progresser en développement, tout en comprenant réellement chaque notion abordée (pipeline GPU, shaders, mathématiques 3D, architecture logicielle).  
Je m'appuie sur des assistants IA (**Claude, Gemini, GPT**) comme mentors et outils d'aide au développement — pour expliquer les concepts, structurer les étapes et déboguer — **sans** leur faire générer le moteur à ma place.

### Technologies
- **Langage :** C# (`.NET 10 LTS`)
- **Rendu graphique :** OpenGL 4.1 Core Profile
- **Interface C# / OpenGL :** [OpenTK](https://opentk.net/) `4.9.4`
- **Environnement :** macOS (Apple Silicon) & VS Code (`C# Dev Kit`)

### Feuille de route
- [x] **Étape 0 — Environnement :** `.NET 10`, OpenTK, dépôt Git
- [x] **Étape 1 — Première fenêtre :** contexte OpenGL 4.1, boucle de rendu, clavier & viewport Retina
- [ ] **Étape 2 — Premier rendu 3D :** triangle (VAO/VBO/GLSL) → EBO → cube 3D qui tourne avec Z-buffer et matrices MVP *(en cours)*
- [ ] **Étape 3 — Caméra :** vue libre FPS + caméra Orbite / Zoom / Pan style Blender
- [ ] **Étape 4 — Scène & Architecture :** `Mesh`, `Transform`, `SceneObject`, `Scene`, gestion mémoire GPU
- [ ] **Étape 5 — Interactions :** raycasting souris, sélection d'objets (`AABB`), manipulation en direct
- [ ] **Étape 6 — Rendu avancé *(long terme)* :** textures, matériaux, éclairage Blinn-Phong, import de modèles `.obj`
- [ ] **Étape 7 — Mini-Éditeur *(long terme)* :** interface `ImGui.NET` et sauvegarde/chargement de scènes en JSON

### Lancer le projet
Nécessite le [SDK .NET 10](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).

```bash
git clone https://github.com/Straixes/moteur3d.git
cd moteur3d
dotnet run
```
