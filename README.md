# Crusade Abstract

**Crusade Abstract** is a 2D top-down shooter on a black void. You are a white square, endless white triangles close in from every edge of the screen, and you hold them back by firing small white circles at them. Grab the white rings to restore your health and survive as long as you can for a high score.

## Controls

| Action  | Key                         |
|---------|-----------------------------|
| Move    | WASD or arrow keys          |
| Aim     | Mouse                       |
| Shoot   | Left mouse button or Space  |
| Restart | R (after game over)         |

## OOP roles

- **Main character** = `PlayerController` (the white square, keyboard movement, `[SerializeField]` private fields, start values set in `Start()`)
- **Protected value** = `Health` in `PlayerController` (setter guard keeps it between 0 and `maxHealth`; calculated property `IsAlive`)
- **Decreases it** = `Enemy` (white triangles that chase the player and call `TakeDamage()` on contact)
- **Increases it** = `HealthPickup` (white rings that call `Heal()` when touched)
- **Data class** = `Weapon(name, damage, bulletSpeed, shotsPerSecond)`, a normal C# class created with `new Weapon(...)` in `PlayerController.Start()`; it also has a calculated `Cooldown` property

## Other scripts

- `Bullet` – the white circle projectile
- `EnemySpawner` – spawns triangles at the screen edges, faster over time
- `PickupSpawner` – places health rings inside the arena
- `GameManager` – score, HUD text, game over and restart
- `Editor/CrusadeAbstractBuilder` – editor-only helper that generates the shape sprites, prefabs and scene (menu: **Crusade Abstract → Build Game Scene**)

## How to run

Open the project in Unity 6 (6000.3), open `Assets/Scenes/CrusadeAbstract.unity` and press Play.
