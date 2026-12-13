# Protec The Earth

A 2D pixel-art twin-stick space shooter made with **Unity** and **C#**. You pilot a small ship around a slowly rotating Earth while an endless stream of meteors and enemy ships closes in. You have to keep **yourself and the planet** alive for as long as you can.

<p align="center">
  <img src="docs/gameplay.gif" alt="Gameplay: Level 6 begins, meteors swarm the Earth and a kill streak builds up to GODLIKE" width="640">
</p>

---

## Screenshots

| Main menu | Level 6: a meteor shower and a triple kill |
|:---:|:---:|
| <img src="docs/01_main_menu.png" width="420"> | <img src="docs/02_level_6.png" width="420"> |
| **Kill streak: GODLIKE** | **Game over** |
| <img src="docs/03_godlike_streak.png" width="420"> | <img src="docs/04_game_over.png" width="420"> |

<p align="center">
  <img src="docs/05_sprites.png" alt="Sprite sheet: player ship, four enemy ships, meteors, projectiles, five Earth damage stages and the Earth-heal power-up" width="460">
</p>

---

## How to play

- **Left joystick:** move your ship.
- **Right joystick:** aim. You fire automatically, 10 shots a second, in the direction you're pushing.
- On Android you use the joysticks by touch. On PC you drag them with the mouse.

**Survive.** You have **5 hearts**, and every meteor or enemy that rams you costs one. The **Earth** has its own health bar, and meteors that reach it chip away at it. As it takes damage, the planet sprite goes through **five visual stages**, from healthy to cracked. If you lose all your hearts or the Earth is destroyed, the game ends.

**Heal the planet.** While the Earth is damaged, an **Earth-heal capsule** drifts in every 20–25 seconds. Fly into it to restore some of the Earth's health.

**Chain your kills.** Kills less than 3 seconds apart build a streak, and an on-screen callout climbs through *double kill → triple kill → ultra kill → rampage → unstoppable → insanity → **godlike***.

---

## Features

- **15 hand-tuned levels, then Endless mode.** Each level adds to the enemy mix, spawn weights and pace. After Level 15 the game switches to Endless, where enemies keep escalating and enemy ships fire faster.
- **Enemy variety:**
  - small meteors, some of which home in on you or the Earth;
  - big meteors that **split** into fragments when destroyed;
  - **4 enemy spaceship types**, one new type per level from Level 6, that keep their distance and fire missiles.
- **Game feel:** camera shake, debris and explosion particles, trails, button and menu animations, a minimap, and a pause menu.
- **Audio:** a theme track, explosion and heal sound effects, and an effects-volume setting.
- **High score** saved locally, plus a **Google Play Games leaderboard** on Android.
- **Unity Ads** interstitials on Android.
- **Cohesive art:** everything uses one limited color palette (`Assets/ColorPalatte`) and pixel fonts.

---

## Under the hood

| Area | Scripts |
|---|---|
| Game loop and scoring | `GameManager` (score, game over, high score, scene changes) |
| Level progression | `Level` runs coroutines that spawn enemies by weighted random choice. Difficulty is set per level in Inspector arrays (`EnemyStat`: spawn weight, enemy count, spawn delay; `SpaceshipStat`). It also handles kill-streak detection, the switch to Endless, and heal power-up spawning. |
| Spawning | `Spawn` places enemies at random points on a circle around the Earth |
| Player | `Player` (movement, staying inside the boundary, being knocked back), `Shoot`, `PlayerLife` |
| Enemies | `Enemy` (health, damage, points, crashing into things), `Spaceship` (approach, then hold distance), `EnemyShoot` (fire rate rises in Endless), plus `BigStone` and the movement behaviours in `Enemy/Stone/*` |
| The Earth | `Precious` (health, damage sprites, heal) and `PreciousBar` |
| Platform services | `GooglePlayGamesSignIn`/`Utils` (leaderboard) and `AdsManager` (Unity Ads) |

The two on-screen joysticks use the **Joystick Pack** asset from the Unity Asset Store (`Assets/Joystick Pack`).

---

## Running the project

1. Install **Unity 2020.3.25f1** through Unity Hub. Add **Android Build Support** if you want to build for Android.
2. Open this folder as a project in Unity Hub.
3. Open `Assets/Scenes/MainMenu.unity` and press **Play**. Build order is `MainMenu` and then `Game`.

**Building for PC or Mac:** the Google Play Games plugin only compiles for Android. For a desktop build, wrap the bodies of `GooglePlayGamesSignIn.cs` and `GooglePlayGamesUtils.cs` in `#if UNITY_ANDROID … #endif`. Otherwise Unity opens in Safe Mode with `PlayGamesPlatform` errors.

---

*Company name in the project settings: **The Bicep Guy** (`com.TheBicepGuy.ProtecTheEarth`). The screenshots and GIF come from a real playthrough of this project built with Unity 2020.3.25f1.*
