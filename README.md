# Typhoon Ready

| | |
|---|---|
| Student | Dan Rainer P. Lebii, BSIT 4A |
| Course | MOBILE DEV 002 Advanced Mobile Application Development |
| Theme | Disaster preparedness - typhoon survival kit |
| Platform | Android (primary) |
| Engine | Unity 6000.6.2f1, C#, URP 17.6.0, Input System 1.20.0 |
| Repository | https://github.com/danrainer04/TyphoonReady |
| Version | 1.0 (`bundleVersion` 1.0, `AndroidBundleVersionCode` 1) |
| Release | v1.0 tag on commit 89b06c7; `TyphoonReady_v1.0.apk` sits at the top of this repository and on the v1.0 release, built 14 December 2026 (63,207,274 bytes, SHA-256 `82D9FE89…50B`) |
| Last updated | December 13, 2026 |

## The game

A memory card game about packing a typhoon survival kit. Eight supply cards are
thrown into a grid, revealed for two seconds, then flipped face down. The player
must remember where the six real supplies are - water, flashlight, first aid kit,
radio, food and a power bank - and collect all six within 45 seconds. Every
correct pick is worth ten points and shows a one-line reason the item matters,
so the game teaches while it tests.

Toy and TV are wrong cards. Picking either turns the card red, explains why it is
useless in an evacuation, and ends the run. Clearing all six supplies adds a time
bonus of two points per second left, and the best score is kept on the device.

The flow is `MainMenu` -> `Instructions` or `Gameplay`, and the result screen offers
`RESTART` and `MENU`.

## Installation

**Android:** download `TyphoonReady_v1.0.apk` from the top of this repository (it is also attached
to the [v1.0 release](https://github.com/danrainer04/TyphoonReady/releases/tag/v1.0)), copy it to
the phone, allow installing from this source when asked, and open the file. Uninstall any older
version first. The build is debug-signed, needs a 64-bit ARM device, and targets
Android 8.0 (minSdk 26) or newer.

**From source:** clone the repository and open the folder in Unity 6000.6.2f1,
open `Assets/Scenes/MainMenu.unity`, and press Play. Build Settings already lists
MainMenu, LevelSelect, Instructions and Gameplay in that order, with `SampleScene` disabled.

## Controls

| Action | Touch | Keyboard |
|---|---|---|
| Choose a card | Tap the card | - |
| Pause / continue | PAUSE, top right of the board | Esc |
| Resume from the pause overlay | RESUME | Esc |
| Play again after a run | RESTART | - |
| Leave to the main menu | MENU | - |

The pause overlay is a full-screen panel, so it also blocks card taps while the
run is paused. Sending the app to the background pauses the run automatically.

## Scoring

| Event | Effect |
|---|---|
| Correct card | +10 points, +1 supply |
| All six supplies collected | +2 points per whole second remaining |
| Wrong card | Run ends immediately with the reason shown |
| Time runs out | Run ends, supplies packed shown as `n/6` |
| Best score | Stored on the device under `TR_BestScore` |

## Project structure

| Path | Contents |
|---|---|
| `Assets/Scripts/GameManager.cs` | Rules, HUD, timer, pause, scoring, feedback banner, audio |
| `Assets/Scripts/CardFlip.cs` | Flip animation, per-card name and reason, tint feedback |
| `Assets/Scripts/CardPreview.cs` | Reveals every card once, then hides them |
| `Assets/Scripts/ItemShuffler.cs` | Throws the cards from a centre stack into shuffled slots |
| `Assets/Scripts/AspectFitBoard.cs` | Scales the 1080x1920 board to fit any screen |
| `Assets/Scripts/ButtonClickSfx.cs` | Click sound for every button on a canvas |
| `Assets/Scripts/MainMenu.cs`, `InstructionsMenu.cs` | Scene navigation |
| `Assets/Scenes/` | `MainMenu`, `LevelSelect`, `Instructions`, `Gameplay` |
| `Assets/Audio/Generated/` | Six generated one-shot effects (flip, collect, wrong, win, lose, click) |
| `Assets/Sprites/Items/` | Eight item card images |
| `Assets/Sprites/Backgrounds/` | Menu and game backgrounds |
| `Assets/Fonts/` | GomePixel pixel font used by all text |

All three canvases use `ScaleWithScreenSize` at a 1080x1920 reference, and the
board sits under an `AspectFitBoard` root that uniformly scales it to whatever
aspect the device reports.

## Known limitations

- One wrong card ends the run outright. There is no penalty-based recovery.
- The eight cards are duplicated by hand inside the Gameplay scene. There is no
  card prefab and no item list asset, so a new item means editing the scene.
- No hardware back-button handling on Android. Escape pauses in the editor and on
  desktop, and backgrounding the app pauses the run.
- The rain video on the main menu plays without sound - its `VideoPlayer` has no
  target audio source assigned.
- Portrait only. The board is authored at 1080x1920 and scaled to fit, so an
  unusual aspect ratio letterboxes rather than reflows.
- Best score lives in `PlayerPrefs` on the device. There is no leaderboard and no
  online play.
- The APK is debug-signed.
- Some sprite and video files still carry double extensions
  (`first_aid.png.png`, `rain.mp4.mp4`).
- `SampleScene` is still in the project and in Build Settings, disabled.
