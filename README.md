# Unity + Blender Showcase

A small 3D collectible-crystal arena built with Unity and C#, with a Blender Python script for creating a low-poly crystal pedestal.

## Project contents
- Player movement and jumping (keyboard controls).
- Follow camera.
- Collectible crystals and score display.
- An editor utility that creates a playable sample arena.
- A Blender script that generates a low-poly crystal pedestal.

## Requirements
- Unity 2022.3 LTS or later (3D Core project).
- Blender 3.6 or later (optional, to generate the pedestal model).

## Getting started
1. Open this folder in Unity Hub as a project.
2. In Unity, use **Tools > Crystal Arena > Build Demo Scene**.
3. Open the generated scene at `Assets/Scenes/CrystalArena.unity`.
4. Press Play. Move with WASD or arrow keys; press Space to jump; collect the crystals.

## Blender asset (optional)
1. Open Blender and switch to the Scripting workspace.
2. Open `Blender/create_crystal_pedestal.py` and run it.
3. Export the generated object as FBX into `Assets/Models/`.
4. The demo scene can also run with Unity primitives if no FBX is imported.

## Important
This is a starter portfolio project. Open and test it in the target Unity version before presenting it as a finished or production-ready game.