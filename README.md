# Orc Invaders

![Orc Invaders gameplay: the menu, then waves against orcs, Saruman and Sauron](docs/gameplay.gif)

A 2D arcade shooter set in Middle-earth, written in C# with OpenTK. You play as Gandalf the Grey and fight through three waves: a line of orcs, then Saruman, then Sauron himself.

## Waves

| Wave | Enemy | Hits to defeat | Behaviour |
| --- | --- | --- | --- |
| 1 | Five orcs | 1 each | Patrol the top of the screen and throw spinning swords downwards |
| 2 | Saruman | 5 | Patrols the arena and fires rotating volleys in all directions; the camera zooms out for the fight |
| 3 | Sauron | 10 | Chases you and shoots in the direction he is facing |

You have three health leaves, shown in the bottom right. Each hit costs one leaf and makes you invincible for a second. Getting hit with no leaves left ends the game. Health carries over between waves.

## Controls

| Action | Default |
| --- | --- |
| Move | `W` `A` `S` `D` |
| Shoot in the direction you are facing | `Space` |
| Pause / resume | Click the gear icon |
| Quit the game | `Esc` |

The movement and shoot keys and the language (English, German or Elvish) can be changed in the settings menu. Settings are not kept after you close the game.

## Getting started

You need **Windows** and the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```bash
git clone https://github.com/m-khallouf/orc_invaders.git
cd orc_invaders
dotnet run --project Orc_Invaders
```

You can also open `Orc_Invaders.slnx` in Visual Studio or Rider and run it from there.

The game does not run on macOS, because it needs an OpenGL compatibility profile that macOS does not provide. Music playback relies on Windows audio APIs.

## Project structure

![Animated diagram: Program.cs runs GameManager, which runs one scene at a time. GameScene runs the player, the current wave and the in-game UI, and each wave spawns its enemies.](docs/architecture.svg)

Colours show which folder the code lives in. Sprites, sprite coordinates and music are in `Orc_Invaders/Assets/`.

## Built with

- [OpenTK](https://opentk.net/) via [Zenseless.OpenTK](https://www.nuget.org/packages/Zenseless.OpenTK) for windowing, input and OpenGL rendering
- [Magick.NET](https://github.com/dlemstra/Magick.NET) for image handling
- [NAudio](https://github.com/naudio/NAudio) for music

## Asset credits

| Asset | Source |
| --- | --- |
| Gandalf | [Lotr Pack 1](https://sorthen.itch.io/lord-of-the-rings-is-better-than-harry-potter-lol) by Sorthen |
| Orcs, Saruman, Sauron and the King of the Dead | [Lotr Pack 2](https://sorthen.itch.io/lord-of-the-rings-pack-2) by Sorthen |
| Stone buttons | [Rock-Style Pixel Button Pack](https://yachix.itch.io/rock-style-pixel-button-pack) by Yachix |

Both Lotr packs credit the [Universal LPC Spritesheet Character Generator](https://github.com/LiberatedPixelCup/Universal-LPC-Spritesheet-Character-Generator), whose contributing artists and licences are listed in its [CREDITS.csv](https://github.com/LiberatedPixelCup/Universal-LPC-Spritesheet-Character-Generator/blob/master/CREDITS.csv).
