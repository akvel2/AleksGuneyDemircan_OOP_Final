# Crusade Abstract

**Crusade Abstract** is a 2D top-down shooter on a black void. You are a white square, endless white triangles close in from every edge of the screen, and you hold them back by firing small white circles at them. Green circles restore your health, red mines hurt you, and psychedelic rainbow orbs give bonus score. Survive as long as you can for a high score.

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
- **Decreases it** = `Enemy` (white triangles that chase the player and call `TakeDamage()` on contact) and `Mine` (red circle)
- **Increases it** = `HealthPack` (green circle that calls `Heal()` when touched)
- **Data class** = `Weapon(name, damage, bulletSpeed, shotsPerSecond)`, a normal C# class created with `new Weapon(...)` in `PlayerController.Start()`; it also has a calculated `Cooldown` property

## Step 2: inheritance

- **Base class** = `Pickup : MonoBehaviour`. The touch code (`OnTriggerEnter2D`, `GetComponent`, `Destroy`) is written once, here. It has two virtual methods:
  - `protected virtual void Apply(PlayerController player)`: what happens to the player. The default part makes the player flash in the pickup's color.
  - `public virtual void Animate()`: the pickup pulses.
- **Protected fields** the children use: `amount`, `color`, `gameManager`
- **Child classes** (each overrides `Apply` and calls `base.Apply()`):
  - `HealthPack` (green circle): `Heal(amount)`
  - `Mine` (red circle): `TakeDamage(amount)`
  - `ScoreOrb` (rainbow spiral): `AddScore(amount)`; it also overrides `Animate()` to spin and cycle its color
- **Polymorphism** = `PickupSpawner` keeps every live pickup in one `List<Pickup>` and calls `Animate()` on each, and picks new ones from a `Pickup[]` array

## Other scripts

- `Bullet` – the white circle projectile
- `EnemySpawner` – spawns triangles at the screen edges, faster over time
- `PickupSpawner` – places a random pickup inside the arena and animates them all through a `List<Pickup>`
- `GameManager` – score, HUD text, game over and restart
- `Editor/CrusadeAbstractBuilder` – editor-only helper that generates the shape sprites, the rainbow spiral, prefabs and scene (menu: **Crusade Abstract → Build Game Scene**)

## How to run

Open the project in Unity 6 (6000.3), open `Assets/Scenes/CrusadeAbstract.unity` and press Play.
