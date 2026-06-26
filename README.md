# clippy-wars

A local two-player 2D brawler starring Clippy — good Clippy vs evil Clippy — built
in Unity. (It started life as a prototype called "Prototype III".)

The twist: each side controls not one fighter but a small crowd of identical
Clippies. Only **one** of them is really yours; the rest are AI decoys that mirror
your inputs on a delay, so your opponent has to work out which Clippy to hit. It's
a king-of-the-hill scramble — grab **the box** and keep your team holding it for 15
seconds to win, while melee attacks knock the box loose from whoever's carrying it.

## How to play

- **Two players, local.** Xbox-style gamepads are supported (via XInputDotNet),
  with a keyboard fallback (per-player `Horizontal`/`Jump`/`Attack` axes).
- **Move / Jump** around the 2D stage; **Attack** an enemy in range to make them
  drop the box.
- Hold the box for **15 seconds** (`TIME_TO_WIN`) to win the round.

## How it works

Core scripts (in `Assets/` and `Assets/Scripts/`):

- **PlayerManager** — singleton match controller: tracks both teams, picks which
  clone is the real player vs decoys, shows/hides the box, runs the win timer and
  game-over screen.
- **PlayerControl** — per-character movement, jump, melee attack, box drop, taunts,
  and the decoy input-delay logic; reads gamepad (XInput) or keyboard.
- **GoX** — teleport/wrap trigger that relocates a player or box and spawns a splash.
- **HealthPickup**, **Destroyer**, **Remover**, **DisplayTime**,
  **LoadSceneOnKeyPress** — gameplay/UI helpers.

Two scenes: **MainMenu** and **Game**.

## Project layout

```
Assets/
  Scenes/MainMenu.unity, Game.unity
  PlayerManager.cs, GoX.cs        top-level core scripts
  Scripts/                        gameplay/UI helpers
  Resources/                      sprites (clippy, clippy_evil), animations, audio
  Fonts/                          bundled fonts
  XInputDotNet/                   XInput gamepad plugin (bundled, native DLLs)
Packages/                         Unity Package Manager manifest
ProjectSettings/                  Unity project configuration
```

`XInputDotNet` is a third-party gamepad plugin kept as imported, under its own license.

## Running it

Open the folder as a project in the Unity Hub. It was created with **Unity
2017.2.0f1**; a current editor will offer to upgrade it on first open. Open
`Assets/Scenes/MainMenu.unity` and press Play. Two gamepads are recommended.

> This repo uses **Git LFS** for binary assets (sprites, fonts, native DLLs, audio).
> Install [git-lfs](https://git-lfs.com) before cloning so those come down as real
> files rather than pointer stubs.

## License

Copyright © 2017–2026 Rares-Sebastian Popa.

Licensed under the **PolyForm Strict License 1.0.0** — see [LICENSE.md](LICENSE.md).
This permits noncommercial use only, with no distribution of the software or of
changes or new works based on it.
