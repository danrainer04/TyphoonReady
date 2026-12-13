# Technical Documentation

| | |
|---|---|
| Game | Typhoon Ready |
| Theme | Disaster preparedness - a typhoon survival kit |
| Student | Dan Rainer P. Lebii, BSIT 4A |
| Course | MOBILE DEV 002 Advanced Mobile Application Development |
| Instructor | Jayson S. Nacorda, MIT |
| University | University of La Salette, Inc. |
| Date | December 13, 2026 |
| Version | 1.0, Android version code 1 |
| Commit | 89b06c7 on main, tagged v1.0; the APK was built from 9a3b2fc |

---

## Project Identification

| Item | Value |
|---|---|
| Game title | Typhoon Ready |
| Theme | Disaster preparedness: pack a typhoon survival kit before landfall |
| Student | Dan Rainer P. Lebii, BSIT 4A |
| Engine | Unity 6000.6.2f1, C#, URP 17.6.0, Input System 1.20.0 |
| Platform | Android (primary), portrait, minSdk 26, arm64 |
| Repository | https://github.com/danrainer04/TyphoonReady |
| Branch and commit | main, 89b06c7, tagged v1.0 |
| Version and build | 1.0, Android version code 1 |

## Project Origin

Typhoon Ready was written for MOBILE DEV 002 as an individual project, in Unity, which is
the engine the module's resources name. It is not a team entry and it has no earlier life in
another engine, so there is no shared contribution to disentangle.

The project is versioned on main. The commit the 27 September APK was built from is 9a3b2fc
"Initial check-in", dated 23 September 2026. The source this document describes - the eleven
scripts, the five scenes, the project settings and the six weekly submission folders - is committed
as 89b06c7 and tagged v1.0, so the code a marker checks out matches the code described here. A build
of that source - `TyphoonReady_v1.0.apk`, 14 December 2026 - is attached to the v1.0 release. The
copy in the week folders remains the older 27 September file and does not carry the later work; the
per-week documents in Weeks 14 to 18 are the record of what changed.

## Concept and Theme

The player packs a typhoon survival kit from memory. Eight cards are dealt face down and
shown for two seconds. Six are real supplies - water, canned food, a flashlight, a first aid
kit, a power bank and a radio - and two are decoys, a toy and a TV. One wrong card ends the
run, and the clock reaching zero ends it too, with whatever was packed.

The round is one rung of a three-level ladder. `LevelProgress.Levels` holds it and
`GameManager.ApplyLevelRules()` applies it at Start:

| Level | Name | Time limit | Supplies to pack |
|---|---|---|---|
| 1 | STORM WATCH | 55 s | 4 |
| 2 | EVACUATION | 50 s | 5 |
| 3 | LANDFALL | 45 s | 6 |

Clearing a rung unlocks the one above it. Level 3 is the balance this release candidate was
written around, so the ladder adds a ramp rather than replacing the tuning.

The teaching is in the feedback, not in a separate screen. Every card carries a display name
and a one-line reason, and the reason is what the player reads when the card turns: water
because three days per person, food because it needs no cooking, the flashlight because the
power fails fast, first aid because cuts and fever happen, the power bank because the phone
has to stay alive, the radio because the warnings keep coming. The decoys carry the opposite
lesson: the toy has no use in an evacuation and the TV is pointless because the power is
already out.

Scoring is 10 points per supply, plus 2 points for every whole second left when the level
target is complete. A navy request bar above the board names one supply at a time and pays a
combo bonus when that supply is the one turned over: `min(combo - 1, 5) * 5`, so +5 for the
second consecutive hit up to +25. The clock turns red under 10 seconds.

Results are kept on the device as a top-five scoreboard plus a best score per level. The
scoreboard has a RESET that clears the list and the per-level bests without relocking any
level.

## Architecture

The game is five scenes, four of them live, and eleven scripts, with no global managers, no
service layer and no network. All run state lives in one component on the board, and a scene
reload is the only reset the game needs. `LevelProgress` is a static class, not a scene object:
it is the one place that knows the ladder, the unlock state and the scoreboard.

```
MainMenu.unity
  MainMenu.cs          PLAY  --------> LevelSelect.unity
                       HOW TO PLAY --> Instructions.unity
                       SCOREBOARD ---> opens and closes the scoreboard panel in-place

LevelSelect.unity
  LevelSelectMenu.cs   builds three rows from LevelProgress; a level --> Gameplay.unity
                       BACK --> MainMenu.unity

Instructions.unity
  InstructionsMenu.cs  PLAY  --------> LevelSelect.unity
                       BACK  --------> MainMenu.unity

Gameplay.unity
  GameManager.cs        clock, score, supplies, level rules, request combo, end states,
                        pause, restart, next level
  LevelProgress.cs      static: ladder, unlocks, per-level bests, top-five board
  ItemShuffler.cs       deals the eight cards from a centre stack
  CardPreview.cs        waits for the deal, reveals everything, hides everything
  CardFlip.cs (x8)      one per card: flip, tint, teaching line
  AspectFitBoard.cs     fits the 1080x1920 board to whatever screen it gets
  ButtonClickSfx.cs     one click sound for every button on the canvas

ScoreRow.cs             one scoreboard line, instantiated by MainMenu.cs
```

Figure 1. Scene flow and the one place each script sits. Arrows are `SceneManager.LoadScene`
calls by scene name.

Two deliberately shared pieces of state sit in `CardFlip` as static flags rather than in a
manager. `cardsLocked` is set when the run ends, so no card can be picked afterwards.
`playerChoosingCard` is set the moment a card is picked and cleared when the pick resolves,
so a second tap during the flip animation is ignored instead of starting a second flip. Both
are reset in `Awake`, which is why reloading the scene is a complete reset.

## Important Scripts

| File | Responsibility |
|---|---|
| `Assets/Scripts/GameManager.cs` | Run state: clock, score, supplies, HUD, the level rules, the three end states, the feedback banner, the supply request and combo, pause and resume, restart, and writing the result to the scoreboard |
| `Assets/Scripts/CardFlip.cs` | One card: reveal and hide coroutines, the flip animation, the right and wrong tints, the teaching line, and the two static locks |
| `Assets/Scripts/ItemShuffler.cs` | Deals the eight cards out of a centre stack into shuffled slots, with a different destination order every run |
| `Assets/Scripts/CardPreview.cs` | Waits for the deal to actually finish, reveals every card, holds for two seconds, then hides every card |
| `Assets/Scripts/LevelProgress.cs` | Static. The three-rung ladder, the unlock state, per-level bests and the top-five scoreboard, all in `PlayerPrefs` |
| `Assets/Scripts/MainMenu.cs` | Scene loads to LevelSelect and Instructions, plus opening, closing and resetting the scoreboard panel |
| `Assets/Scripts/LevelSelectMenu.cs` | Builds the three level cards from `LevelProgress`: `LEVEL n`, the wave name, `4 SUPPLIES - 55s`, `BEST n` once a score exists, a LOCKED badge and a non-interactable button for a rung that is not open, and the footer line |
| `Assets/Scripts/ScoreRow.cs` | One line of the scoreboard: the rank, the score and `LEVEL n`, in dark colours because the panel is cream |
| `Assets/Scripts/InstructionsMenu.cs` | Two scene loads: LevelSelect and MainMenu |
| `Assets/Scripts/AspectFitBoard.cs` | Keeps the board at its 1080x1920 design size and scales it uniformly to fit the screen, in the editor and in play mode |
| `Assets/Scripts/ButtonClickSfx.cs` | Adds one click sound to every Button under its canvas, so no button has to be wired by hand |

Rules and constants are public fields on `GameManager` and are overridden at runtime by the
ladder in `LevelProgress`: 55 / 50 / 45 seconds, targets of 4 / 5 / 6 supplies, 10 points a
correct pick, 2 points a second, and the low-time threshold at 10 seconds. The combo step and
its cap are constants on `GameManager`.

## Data and Service Flow

There is no service. Nothing is uploaded, nothing is downloaded, and no account exists. The
only values that survive the process are integers in `PlayerPrefs`: the top-five board under
`TR_Scoreboard`, the unlocked rung under `TR_UnlockedLevel`, the rung chosen on the level
select under `TR_SelectedLevel`, a best score per level under `TR_LevelBest_{n}`, and the
all-time best under `TR_BestScore`.

A pick runs through the game like this:

1. The card's Button calls `CardFlip.FlipCard()`. It returns immediately if the cards are
   locked, if another card is mid-pick, or if this card has already been used.
2. `playerChoosingCard` is set, a wrong card locks the board, and the flip sound plays.
3. `RevealCard()` closes the card to a sliver, swaps the back off, and opens it. About half a
   second, at a quarter of a second each way.
4. `GameManager.AnnouncePick()` puts the teaching line in the feedback banner: the item name
   and the reason.
5. A wrong card tints red, holds for 1.8 seconds so the player can read the reason, then calls
   `CollectWrongItem()`, which ends the run and offers RETRY and MENU.
6. A correct card flashes green and calls `CollectCorrectItem()`, which adds 10 points, adds a
   supply, plays the collect sound, and punches the score text once.
7. When the level's target is collected, `Win()` adds the time bonus, locks the board, plays
   the win sound and records the run: `LevelProgress.CompleteLevel()` unlocks the next rung,
   writes the result into the top-five board and updates that level's best. If the clock
   reaches zero first, `TimeUp()` does the same with the clock and no bonus.

| Data | Where it lives | Survives |
|---|---|---|
| Score, supplies, time left, paused, combo | Fields on `GameManager` | Nothing. A scene reload resets it. |
| Which card was chosen, and which was requested | Fields on each `CardFlip`, and one reference on `GameManager` | Nothing. |
| Top-five scoreboard | `PlayerPrefs`, key `TR_Scoreboard` | App restarts and updates, until RESET |
| Unlocked level, selected level | `PlayerPrefs`, keys `TR_UnlockedLevel`, `TR_SelectedLevel` | App restarts and updates |
| Best score per level, all-time best | `PlayerPrefs`, keys `TR_LevelBest_{n}`, `TR_BestScore` | App restarts and updates, until RESET |

## Security

- No accounts, no login, no tokens, no service credentials, and no secrets in the project.
- The manifest declares `android.permission.INTERNET`, which Unity adds by default. No script in
  the project makes a network request, so the permission is unused, but it is declared all the same
  and the game therefore asks for it on install.
- No personal data is collected, stored or transmitted. There is no analytics and no ad SDK.
- The persisted values are unvalidated integers: the top-five board, the per-level bests and
  the unlocked rung. A player with a rooted device can edit any of them. They are a personal
  record with no value to anyone else, so this is accepted rather than defended against.
- The accepted limits of a local-only game are the same ones named in the Week 13 and Week 15
  documents: nothing here is protected, and nothing here needs to be.

## Controls and Setup

| Action | Touch | Keyboard |
|---|---|---|
| Choose a card | Tap the card | Not bound |
| Pause and resume | PAUSE on the board | Esc |
| Resume from the pause overlay | CONTINUE | Esc |
| Repeat the level after a run | RETRY | Not bound |
| Go to the next level after a win | NEXT | Not bound |
| Leave for the main menu | MENU | Not bound |
| Open the scoreboard | SCOREBOARD on the title screen | Not bound |
| Clear the scoreboard | RESET on the scoreboard | Not bound |

To run from source: open the project folder in Unity 6000.6.2f1, open
`Assets/Scenes/MainMenu.unity`, and press Play. The build settings list MainMenu, LevelSelect,
Gameplay and Instructions as enabled, and SampleScene as disabled.

To build for Android, the Android Build Support module is needed for this editor version. It is
installed on the machine this project was developed on, together with the bundled SDK, NDK and
OpenJDK, so the project exports normally: IL2CPP, arm64-v8a, minSdk 26, targetSdk 36, debug
keystore, package `com.DefaultCompany.TyphoonReady`. The build of the current source was made on 14
December 2026 and attached to the v1.0 release (`TyphoonReady_v1.0.apk`, 63,207,274 bytes). The APK
carried in the week folders is older - it predates the Week 15 and Week 16 fixes and the whole
levels-and-scoreboard pass - because those folders were delivered before the project was exported
again. The project uses the Input System package with the new input handling only, and the back
action is bound to Esc in the editor.

## Testing

The suite that ran in Week 15 drives the running game in editor play mode through nine areas:
board start, correct pick, pause, rapid input, win, best score, restart, wrong pick and time
up. It made 62 checks and wrote one log per area. It was a temporary harness added to the
project for the run and removed afterwards, so the logs are the record rather than the code.

It ran twice against the same suite: `test_logs_baseline_9a3b2fc/` before the time-up fix,
with three failures, and `test_logs_final/` after it, with none. Two of the three failures
were the suite's own fault - it read the clock five seconds after the deal and still expected
45. The third was a real defect and it is the one worth reporting: the clock reached zero on a
frame where `Update()` had already returned, so the end screen on a finished run said
**TIME: 1**. `GameManager.TimeUp()` now refreshes the HUD itself before it shows the end
screen.

The rapid-input area is the one that guards the double-tap case. 160 pick calls issued in a
single frame flip exactly one card, because the cards share the `playerChoosingCard` flag. The
pause area checks the toggle, including that 40 presses leave the game in the state the last
press set.

Two things the suite does not cover: nothing runs on a device, and no test drives the game
through a real sequence of picks from the deal to the win screen. Both are named in the
limitations below.

The suite also predates the ladder. Its board-start check expected a clock of 45 on every run;
the current build starts level 1 at 55 and level 3 at 45, so the expected value would now have
to come from `LevelProgress.Levels[level].timeLimit`. The logs record the Week 15 build and are
not presented as a test of the current one.

## Performance

The board was profiled in Week 16, in editor play mode, with a temporary harness that sampled
900 frames per run, three runs per pass, before and after one change.

| Metric | Before | After |
|---|---|---|
| HUD refresh, 10,000 calls | 11.6 to 13.6 ms | 4.0 to 4.1 ms |
| Bytes allocated per HUD refresh | 54 to 70 | 0 |
| Mean frame, 900 frames | 1.35 ms | 1.25 ms |
| 95th percentile frame | 1.70 ms | 1.50 ms |
| Pixels changed in the board capture | - | 5,440 of 2,073,600 (0.26 percent) |

The change was in `GameManager.UpdateUI()`, which used to build three formatted strings and
assign them to three text components every frame, to display numbers that change at most once
a second. It now compares what it is about to show against what is already shown and does
nothing when they match.

The frame-time rows are not claimed as an improvement. A HUD refresh costs about 0.9
microseconds, which cannot account for 0.1 milliseconds a frame, and the heap total for the
run moved up rather than down, so both rows are run-to-run noise on a desktop editor. The
allocation row is the result: the per-frame string garbage is gone. The last row is there to
show the change did not alter what the player sees; the differences are the antialiased edges
of four card-back question marks.

None of this was measured on a phone. The editor's game view is not vsynced and a desktop CPU
is not a phone, so the numbers compare the two passes with each other and nothing else.

## Known Limitations

1. The APK in the week folders is older than the code. It was built on 27 September 2026, before
   the Week 15 time-up fix, the Week 16 HUD change, and the three-level ladder with its level
   select and scoreboard. A build of the current source exists - `TyphoonReady_v1.0.apk`, 14
   December 2026, attached to the v1.0 release - but it has not been installed or measured on a
   phone.
2. No device test. Every test, measurement and capture came from editor play mode. Touch
   latency, thermals and real-device frame time are unknown.
3. No Android package name. The identifier is defined for Standalone only, and `companyName`
   is still `DefaultCompany`.
4. The eight cards are hand-duplicated scene objects. There is no card prefab and no item list
   asset, so adding a supply means duplicating a card and filling in three fields.
5. One wrong card ends the run outright. There is no penalty-based recovery, so a single
   misremembered decoy costs the whole attempt.
6. No Android hardware back-button handling. The on-screen button is the only way back.
7. The rain video on the main menu has no audio.
8. Portrait only. Unusual aspect ratios are letterboxed rather than reflowed.
9. `SampleScene` is still listed in the build settings, disabled and unused.
10. No Android package name: the bundle identifier is defined for Standalone only and `companyName`
    is still `DefaultCompany`, so the build installs under Unity's default name,
    `com.DefaultCompany.TyphoonReady`.
11. The "ALL LEVELS UNLOCKED" footer on the level select is gold text over a bright
    illustration and reads poorly over the brightest part of the water. Recorded, not fixed.

## Credits and Licences

| Asset | Source | Terms |
|---|---|---|
| Unity 6000.6.2f1, URP 17.6.0, Input System 1.20.0, TextMeshPro | Unity Technologies | Unity and package terms |
| TextMesh Pro examples and extras | Unity Technologies | Shipped with the package |
| GomePixel font (`Assets/Fonts`) | Not recorded in the repository | Not recorded. This is a gap: the licence has to be confirmed before release. |
| Item sprites, background art, rain video | Supplied with the project | Not recorded in the repository. This is a gap for the same reason. |
| Card flip, collect, wrong, win and lose sounds, the click on every button, and the low-time tick | Generated for this project with an AI audio tool | No third-party asset is included |

The project carries no credits screen and no licence file. Both are listed here as gaps rather
than quietly omitted: a release candidate should be able to say where every asset came from,
and this one cannot yet.

## AI Assistance

AI assistance was used throughout, and it is disclosed here rather than in a footnote.

- The nine-area test suite in Week 15 was written with an AI assistant, run by the student,
  and removed from the project afterwards.
- The profiling harness in Week 16, the frame and allocation measurements, the capture and the
  pixel comparison were produced the same way.
- The time-up fix, the HUD allocation cache and `AspectFitBoard` were written with the assistant
  in the editor.
- The documents in Weeks 14 to 17 were drafted with the assistant from the project and from the
  evidence files it wrote.

The measurements in this document are real measurements of this project. Where something was
not measured, the document says so.

## AI and Assistance Disclosure

This documentation was drafted with AI assistance from the repository, the scene files and the
evidence folders.

An AI assistant (Aura, running inside the Unity editor) wrote this document on 6 December 2026
from the project as it stands and from the evidence in Weeks 14 to 16, and revised it on 13
December 2026 against the current source. It invented no
participant, observation, measurement or personal experience. Work that was not done is stated
as not done. The student is responsible for checking this document and must be able to explain
it without assistance.
