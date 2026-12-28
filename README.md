# Start menu on the lower screen

A mod for [Triforge](https://github.com/Lejiww/Triforge). The menu the game opens with Start, always there on the lower
screen of a console with two, or under the game on a phone held upright: touch an item to put it on Y, without stopping the game.

![The game on the upper screen, the Start menu on the lower one](Package/screenshots/1-two-screens.png)

## Install it

In the Triforge launcher, open **Browse** and install **Start menu on the lower screen**. In the game, touch the third tab of
the lower screen, then choose **Start menu**. The choice is kept.

It is in English and in Russian, following the language of Triforge's menus.

## A screen made for touch, as an example

The mod is one screen, registered with `ModContext.AddMenu`: Triforge then offers it in the panel's third tab by itself.

| File | What is in it |
|---|---|
| `StartMenuBelowMod.cs` | The mod: its name, and the one line that adds the menu. |
| `StartScreen.cs` | The screen: what it draws, and what a touch does. |
| `Words.cs` | Its words, in English and in Russian. |

What may be useful for yours, all in `StartScreen.cs`:

- **`MadeForTouch => true`**: the panel gives the screen all its place, and reads the finger for it.
- **A list of places to touch, made again by each `Draw`** (`_touch`): each cell adds its rectangle and what it does, and
  `Update` looks for the one under `input.Mouse` when `input.Click` is true. What is seen and what is touched never differ.
- **Its own unit** (`U`): the design is 620 x 400 units, as big as the place it gets, so the same code fits a wide lower
  screen and the tall panel of a phone.
- **Whole pixels** (`Whole`): each picture is as many whole pixels a game's pixel as fit, in the height and in the width.
- **When it may act**: an item changes only while `Game.World.IsPlaying` and Y is not held.
- **Pictures kept** (`Kept`): the icons are the game's own, asked while the HUD's graphics are loaded. When others are (the
  map), the last ones seen are drawn.

## Build it

With the .NET 9 SDK, and the folder of Triforge that holds `Triforge.Api.dll` (1.0.7 or later):

    dotnet build -c Release -p:TriforgeDir=FOLDER

The `.tfmod` is then made by Triforge itself:

    Triforge --pack bin/Release/net9.0 --pack-assets Package --pack-out . --pack-license MIT

## License

[MIT](LICENSE). A fan's work, not affiliated with Nintendo. Nothing of the game is in the code or in the mod: the pictures of
the items are asked from the game while it runs, on the player's own copy. Only the screenshots show it being played.
