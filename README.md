# Board Defense Game

A tower defense game built in Unity with C#. Enemies advance across the board in waves, and you place defensive units to stop them before they reach the end zone.

## Gameplay

- 3 levels, plus start and game over screens
- 3 types of defensive units you can place on the board
- 3 enemy types that spawn in waves and move toward the end zone
- Defenders fire projectiles at enemies in range
- If enemies break through to the end, you lose

## Built with

- Unity
- C#
- TextMesh Pro for UI text

## How the code is organized

Gameplay scripts live in `Assets/Scripts`:

- `Spawner.cs` spawns enemy waves
- `defense.cs` controls the defensive units
- `enemy.cs` controls enemy behavior
- `Bullet.cs` handles projectiles
- `endZone.cs` and `LoseCollider.cs` detect enemies breaking through
- `SceneLoader.cs` handles moving between scenes

Scenes are in `Assets/Scenes` (Start, Level 1, Level 2, Level 3, Game Over). Defense and enemy prefabs are in `Assets/Defense Objects` and `Assets/Enemy Objects`.

## Running it

Clone the repo, open it in Unity, and open `Assets/Scenes/Start.unity` to play from the beginning.
