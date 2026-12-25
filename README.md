# Crusade Abstract

**Crusade Abstract** is a 2D top-down shooter on a black void. You are a white square, endless white triangles close in from every edge of the screen, and you hold them back by firing small white circles at them. Green circles restore your health, red mines hurt you, and psychedelic rainbow orbs give bonus score. Survive as long as you can for a high score.

## Controls

| Action  | Key                         |
|---------|-----------------------------|
| Move    | WASD or arrow keys          |
| Aim     | Mouse                       |
| Shoot   | Left mouse button or Space  |
| Restart | R (after game over)         |

## OOP map

| # | Checklist item | Where (file / class) | Concept from class |
|---|----------------|----------------------|--------------------|
| 1 | All fields private, `protected` or `[SerializeField] private` | Every script in `Assets/Scripts` | Encapsulation |
| 1 | Properties with a guard in the setter | `PlayerController.cs` / `PlayerController`: `Health` (0 to `maxHealth`)<br>`Enemy.cs` / `Enemy`: `HitPoints`<br>`GameManager.cs` / `GameManager`: `Score`<br>`EnemySpawner.cs` / `EnemySpawner`: `CurrentInterval`<br>`Weapon.cs` / `Weapon`: `Name`, `Damage`, `BulletSpeed`, `ShotsPerSecond` | Encapsulation, properties |
| 2 | Normal C# class with a constructor with parameters | `Weapon.cs` / `Weapon`, created with `new Weapon(...)` in `PlayerController.Start()` | Classes and objects, constructor |
| 3 | 1 base class and 3 child classes | Base: `Pickup.cs` / `Pickup`<br>Children: `HealthPack.cs` / `HealthPack`, `Mine.cs` / `Mine`, `ScoreOrb.cs` / `ScoreOrb` | Inheritance |
| 4 | Virtual / override method called through a list of the base type | `Pickup.cs`: `virtual Animate()`<br>`ScoreOrb.cs`: `override Animate()`, which also calls `base.Animate()`<br>`PickupSpawner.cs` / `PickupSpawner`: `List<Pickup> activePickups`, called in `AnimatePickups()` | Polymorphism |
| 5 | Abstract base class with an abstract method | `Pickup.cs` / `abstract class Pickup`, `abstract void Apply(PlayerController player)`, overridden by all 3 children | Abstraction |
| 5 | Interface used in at least 2 classes | `IDamageable.cs` / `IDamageable`, implemented by `PlayerController` and `Enemy`, used by `Bullet` to damage whatever it hits | Interfaces |
| 6 | At least 6 own classes, each with one job | 11 classes, listed below | Single responsibility |

## Classes

| Class | Its job |
|-------|---------|
| `PlayerController` | The white square: movement, aiming, shooting, health |
| `Weapon` | Data class with the stats of the weapon |
| `Bullet` | The white circle projectile |
| `Enemy` | The white triangle that chases the player |
| `EnemySpawner` | Spawns triangles at the screen edges, faster over time |
| `Pickup` | Abstract base class: touch code, lifetime, pulse animation |
| `HealthPack` | Green circle: heals the player |
| `Mine` | Red circle: damages the player |
| `ScoreOrb` | Rainbow spiral: bonus score, spins and cycles its color |
| `PickupSpawner` | Places random pickups and animates them all through one list |
| `GameManager` | Score, on-screen text, game over and restart |

`IDamageable` is the interface. `Assets/Editor/CrusadeAbstractBuilder.cs` is an editor-only helper that generates the sprites, prefabs and scene. It is not part of the running game.

## How to run

Open the project in Unity 6 (6000.3), open `Assets/Scenes/CrusadeAbstract.unity` and press Play.
