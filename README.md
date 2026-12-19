# Unity + Blender Showcase

A small 3D collectible-crystal arena demonstrating Unity, C# gameplay scripting and a procedural low-poly asset workflow in Blender.

> **Project status:** starter portfolio project. It has not yet been validated in the Unity Editor or Blender. Complete the validation checklist before presenting it as a finished game.

## Features

- Character movement and jumping using Unity's legacy Input Manager.
- Smooth third-person follow camera.
- Rotating and floating crystal collectibles.
- Event-based score updates and a Unity UI display.
- Unity Editor utility that generates a sample arena.
- Blender Python script that creates a low-poly crystal pedestal in a dedicated collection.

## Requirements

- Unity **2022.3.20f1** (version recorded in ProjectSettings).
- **Built-in Render Pipeline**. The scene builder uses the Built-in Standard shader.
- Blender 3.6 or later (optional, to generate the pedestal model).

## Getting started

1. Clone or download this repository.
2. Open the repository folder from Unity Hub.
3. Wait for Unity to import the assets.
4. In Unity, select **Tools > Crystal Arena > Build Demo Scene**.
5. Open the generated scene at Assets/Scenes/CrystalArena.unity.
6. Press **Play**.

### Controls

| Input | Action |
| --- | --- |
| W / A / S / D or arrow keys | Move |
| Space | Jump |

The player controller uses the legacy Input Manager mappings Horizontal, Vertical and Jump. If the project is configured for the new Input System only, enable the old input manager or adapt the controller.

## Blender asset workflow

1. Open Blender and switch to the **Scripting** workspace.
2. Open Blender/create_crystal_pedestal.py.
3. Run the script.
4. The script creates a collection named **Crystal Pedestal Generated**. It only replaces objects inside this collection and leaves unrelated scene objects untouched.
5. Select the generated pedestal objects and export them as FBX into Assets/Models/.

The Unity arena builder currently uses primitive spheres as crystal placeholders. The exported Blender model is an optional portfolio asset and is not automatically instantiated in the generated scene.

## Project structure

    Assets/
    ├── Editor/
    │   └── CrystalArenaBuilder.cs
    ├── Materials/                 # Created by the scene builder
    ├── Models/
    ├── Scenes/                    # Created by the scene builder
    ├── Scripts/
    │   ├── CrystalCollectible.cs
    │   ├── CrystalGameManager.cs
    │   ├── CrystalPlayerController.cs
    │   ├── ScoreDisplay.cs
    │   └── SimpleFollowCamera.cs
    └── Tests/
        └── EditMode/
Blender/
└── create_crystal_pedestal.py

## Architecture notes

- CrystalPlayerController owns player movement and vertical motion.
- SimpleFollowCamera follows a target Transform.
- CrystalCollectible owns its animation and raises a collection event.
- CrystalGameManager subscribes to collection events and owns the session score.
- ScoreDisplay subscribes to score changes and updates the UI.
- CrystalArenaBuilder is editor-only and creates the sample scene and material assets.

## Validation checklist

Before considering this project ready for a portfolio review:

- [ ] Open the project in Unity 2022.3.20f1.
- [ ] Run **Tools > Crystal Arena > Build Demo Scene**.
- [ ] Confirm the scene and material assets are generated without Console errors.
- [ ] Test movement, jumping, camera tracking and all collectible triggers.
- [ ] Confirm the score increments once per collected crystal.
- [ ] Run the Blender script in a test scene containing an unrelated object and confirm that object remains.
- [ ] Export the Blender asset to FBX and import it into Unity.
- [ ] Add screenshots or a short gameplay recording to the repository.

## Known limitations

- The controller uses the legacy Input Manager rather than the newer Input System.
- The scene builder targets the Built-in Render Pipeline.
- The generated arena uses primitive spheres as crystal placeholders; the Blender asset is not yet integrated into gameplay.
- Automated Unity Edit Mode or Play Mode tests have not yet been executed.
- This repository has not been built or run in Unity or Blender as part of this code review.

## License

Add a license file before redistributing or reusing this project publicly.
