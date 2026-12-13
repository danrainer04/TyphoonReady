# Typhoon Ready

| | |
|---|---|
| Student | Dan Rainer P. Lebii, BSIT 4A |
| Course | MOBILE DEV 002 Advanced Mobile Application Development |
| Theme | Disaster preparedness - typhoon survival kit |
| Platform | Android (primary) |
| Engine | Unity 6000.6.2f1, C#, URP 17.6.0, Input System 1.20.0 |
| Repository | https://github.com/danrainer04/TyphoonReady |
| Version | 1.0 |
| Current commit ID | 89b06c7 on main, tagged v1.0; the APK was built from 9a3b2fc6d15e6d4b6cbf651ecf5e0b5b836521d1 |
| Last updated | December 13, 2026 |

## The game

A memory card game about packing a typhoon survival kit. Eight supply cards are
thrown into a grid, revealed for two seconds, then flipped face down. Six of them
are real supplies - water, flashlight, first aid kit, radio, food and a power bank -
and two are decoys, a toy and a TV.

The game is a ladder of three levels, saved on the device:

| Level | Name | Time | Supplies to pack |
|---|---|---|---|
| 1 | STORM WATCH | 55 s | 4 |
| 2 | EVACUATION | 50 s | 5 |
| 3 | LANDFALL | 45 s | 6 |

Clearing a level unlocks the next one. Every correct pick is worth ten points and
shows a one-line reason the item matters. A navy bar above the board names one
supply at a time - `PACK THE FLASHLIGHT` - and turning over the named item builds a
combo bonus of +5 per consecutive hit, capped at +25.

Picking a decoy turns the card red, explains why it is useless in an evacuation, and
ends the run. Clearing the level adds two points per second left, writes the run to a
local top-five scoreboard, and offers NEXT LEVEL, RESTART and MENU.

## Contents

| Folder | Deliverable |
|---|---|
| `Week_13/` | PT5 and SA5 - the player-record report, the theme and integration analysis, the reflection and the evidence folder |
| `Week_14/` | PT6 - the build, its document, the reflection and the evidence folder |
| `Week_15/` | AS3 milestone - the build, the milestone document, the reflection and the test evidence |
| `Week_16/` | AS3 final - the build, the SA6 performance report, the final AS3 document, the reflection and the profiling evidence |
| `Week_17/` | PT7 release package - the release candidate APK, the PT7 report, the technical documentation, the user guide, the evidence index and the reflection |
| `Week_18/` | PA2 finale - the build, the package index, the technical report, the user guide, the evidence portfolio, the originality declaration, the presentation and the reflection |

Each week's documents are delivered as PDF, with the Markdown source kept beside them.

**The six APKs in the week folders are all the same build from 27 September 2026.** They
predate the Week 15 time-up fix, the Week 16 HUD change, and the levels, level select,
scoreboard and request/combo added for the Week 18 build, because those folders were
delivered before the project was exported again.

**A current build exists.** `TyphoonReady_v1.0.apk` was built on 14 December 2026 from
commit 89b06c7 (tag v1.0) with Unity 6000.6.2f1: 63,207,274 bytes, IL2CPP, arm64-v8a,
minSdk 26, package `com.DefaultCompany.TyphoonReady`, debug-signed, SHA-256
`82D9FE8933F84E7FB74827607ED6FBDDF4ECC5F28410DFD90DCC7BAFD045150B`. It contains the
ladder, the level select, the scoreboard and the combo these documents describe. It is
attached to the v1.0 release on GitHub rather than committed here, because the repository
ignores `*.apk`:

**Every screenshot in every evidence folder was re-captured on 13 December 2026** from
the current source in editor play mode, so the pictures show the current UI. They are
not captures of the APK. Week 15 and Week 16 keep their measured numbers (the 62-check
suite, the profiling figures, the frame diff) as the record of those weeks.

## Installation

**Android:** copy `Week_18/Danrainer_Lebii_PA2.apk` (or any earlier build -
`Week_13/Danrainer_Lebii_PT5.apk` through `Week_17/Danrainer_Lebii_PT7.apk`
are the same file) to the phone, allow installing from this source when asked, and open
the file. Uninstall any older version first. The build is debug-signed, needs a 64-bit
ARM device, and targets Android 8.0 (minSdk 26) or newer.

**From source:** clone the repository and open the folder in Unity 6000.6.2f1,
open `Assets/Scenes/MainMenu.unity`, and press Play. This is the only way to see the
current build, because the APKs are the September one.

## Controls

| Action | Touch | Keyboard |
|---|---|---|
| Choose a card | Tap the card | - |
| Pause / continue | PAUSE on the board | Esc |
| Resume from the pause overlay | RESUME | Esc |
| Repeat the level after a run | RESTART | - |
| Go to the next level after a win | NEXT LEVEL | - |
| Leave to the main menu | MENU | - |
| Open the scoreboard | SCOREBOARD on the title screen | - |
| Clear the scoreboard | RESET on the scoreboard | - |

## Scenes

| Scene | Purpose |
|---|---|
| `Assets/Scenes/MainMenu.unity` | Title screen: PLAY, HOW TO PLAY, SCOREBOARD |
| `Assets/Scenes/LevelSelect.unity` | The three-level ladder, with locks, CLEARED marks and per-level bests |
| `Assets/Scenes/Instructions.unity` | The rules screen |
| `Assets/Scenes/Gameplay.unity` | The board, the HUD, the pause overlay and the three end states |

## Known limitations

- One wrong card ends the run outright. There is no penalty-based recovery.
- The eight cards are duplicated by hand inside the Gameplay scene. There is no
  card prefab and no item list asset.
- No hardware back-button handling on Android. Backgrounding the app pauses the
  run.
- The rain video on the main menu plays without sound.
- Portrait only, letterboxed on unusual aspect ratios.
- Scores and unlocks live in `PlayerPrefs` on the device; no leaderboard, no online play.
- The "ALL LEVELS UNLOCKED" footer on the level select screen is gold text over a bright
  illustration and reads poorly in the brightest part of the water. Recorded, not fixed.
- The APK is debug-signed.
