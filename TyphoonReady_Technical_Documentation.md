# Typhoon Ready - Technical Documentation

| | |
|---|---|
| Project | Typhoon Ready |
| Student | Dan Rainer P. Lebii, BSIT 4A |
| Course | MOBILE DEV 002 Advanced Mobile Application Development |
| Document type | Technical documentation |
| Engine | Unity 6000.6.2f1 (revision `770e33f6875c`) |
| Language | C# |
| Repository | https://github.com/danrainer04/TyphoonReady |
| Commit documented | `89b06c7`, tagged `v1.0`; the APK was built from `9a3b2fc6d15e6d4b6cbf651ecf5e0b5b836521d1` |
| Version | 1.0 |
| Date | December 5, 2026; revised 13 December 2026 |

---

## 1. Overview

Typhoon Ready is a single-player memory game for Android that teaches typhoon
preparedness. Eight supply cards are thrown into a grid, revealed once, then
flipped face down. The player has 45 seconds to find the six items that belong in
a survival kit and to avoid the two that do not.

The learning content is delivered at the moment of the choice, not before it.
Every card carries a name and a one-line reason, and the reason is shown the
instant the card turns over - so a correct pick teaches why the item matters and
a wrong pick teaches why it does not, at the point where the player is paying
attention.

The build is portrait, touch-first, and self-contained: no network, no accounts,
no analytics.

---

## 2. Technology stack

| Layer | Choice | Evidence |
|---|---|---|
| Engine | Unity 6000.6.2f1 | `ProjectSettings/ProjectVersion.txt` |
| Render pipeline | URP 17.6.0 (2D) | `Packages/manifest.json` |
| UI | uGUI 2.6.0 + TextMeshPro | `Packages/manifest.json`, TMP components in scenes |
| Input | Input System 1.20.0, legacy handler disabled | `activeInputHandler: 1` |
| Scripting backend | IL2CPP, ARM64 only | `scriptingBackend: {Android: 1}`, `AndroidTargetArchitectures: 2` |
| API compatibility | .NET Standard 2.1 | `apiCompatibilityLevel: 6` |
| Minimum Android | API 26 (Android 8.0) | `AndroidMinSdkVersion: 26` |
| Orientation | Portrait, locked | `defaultScreenOrientation: 0`, only `allowedAutorotateToPortrait: 1` |
| Persistence | `PlayerPrefs` | `GameManager.BestScoreKey` |

Because the legacy input handler is switched off, any `Input.GetKeyDown` call
would throw at runtime. All keyboard input goes through `Keyboard.current` from
`UnityEngine.InputSystem`, guarded by `#if ENABLE_INPUT_SYSTEM`.

---

## 3. Requirements

### 3.1 Functional

| ID | Requirement |
|---|---|
| F1 | The main menu must open the game or the instructions screen. |
| F2 | Eight cards must be dealt from a centre stack into shuffled on-screen positions. |
| F3 | Every card must be shown face up once, then turned face down, before play begins. |
| F4 | Tapping a card must flip it and score it. |
| F5 | A correct card must award points and add one supply to the pack count. |
| F6 | Every pick must display the item's name and its reason. |
| F7 | A wrong card must end the run and explain why the item is wrong. |
| F8 | Collecting all six supplies must end the run in a win and pay a time bonus. |
| F9 | The timer must end the run at zero. |
| F10 | The run must be pausable, and pausing must stop the timer. |
| F11 | The best score must survive an app restart. |
| F12 | The result screen must offer restart and return to menu. |

### 3.2 Non-functional

| ID | Requirement | How it is met |
|---|---|---|
| N1 | Legible on any phone aspect ratio | `AspectFitBoard` scales a fixed 1080x1920 design board |
| N2 | Portable orientation | Portrait locked in Player Settings |
| N3 | No runtime errors or null references | All serialized references null-checked at use |
| N4 | Immediate feedback, no dead taps | Board locked while a card is animating |
| N5 | Runs off a single scene per screen | Three scenes, no additive loading |

---

## 4. Architecture

### 4.1 Scenes

| Scene | Role | Entry point |
|---|---|---|
| `MainMenu` | Title, rain video, PLAY and HOW TO PLAY | Index 0 in Build Settings |
| `Instructions` | Full rules text, BACK and PLAY | Loaded from MainMenu |
| `Gameplay` | The board, HUD, pause overlay, result screen | Loaded from either |

`SampleScene` is still listed in Build Settings but disabled.

### 4.2 Components

| Script | Responsibility |
|---|---|
| `GameManager` | Owns the run: rules, HUD text, timer, pause, scoring, feedback banner, audio, best score, scene navigation. |
| `CardFlip` | Owns one card: flip animation, card identity (`displayName`, `reason`, `isWrongItem`), tint feedback, and the pick coroutine. |
| `CardPreview` | Runs the opening reveal - waits for the deal to finish, shows every card, hides them again. |
| `ItemShuffler` | Deals the cards: shuffles destination slots, throws each card from the centre with spin and scale, reports when the last card lands. |
| `AspectFitBoard` | `[ExecuteAlways]`; scales the 1080x1920 board uniformly to fit its parent. |
| `ButtonClickSfx` | One per canvas; plays the click sound for every child `Button` without per-button wiring. |
| `MainMenu`, `InstructionsMenu` | Scene navigation only. |

`GameManager` is the single authority on rules. `CardFlip` never edits the score
directly - it calls `CollectCorrectItem(this)` or `CollectWrongItem(this)`, which
keeps the rules in one file.

### 4.3 Sequence of a run

1. `Gameplay` loads. `GameManager.Start` resets score, supplies, timer and hides
   every end-screen object.
2. `ItemShuffler.Start` throws the eight cards from the stack and sets
   `HasFinishedShuffling` when the last one lands.
3. `CardPreview.Start` polls `HasFinishedShuffling` (with an 8-second safety
   limit), waits `previewDelay` (0.35 s), reveals all eight cards for
   `previewTime` (2 s), then hides them.
4. Play begins. A tap calls `CardFlip.FlipCard`, which sets a shared
   `playerChoosingCard` flag so no second card can be taken mid-animation.
5. `RevealCard` animates the card closed and open again using `flipSpeed`
   (0.25 s each half), then `GameManager.AnnouncePick` shows the banner.
6. Correct: the card flashes green, `CollectCorrectItem` adds 10 points and one
   supply, and control returns to the player.
   Wrong: the card tints red permanently, holds `wrongRevealHold` (1.8 s), then
   `CollectWrongItem` ends the run.
7. Win or loss locks all cards (`CardFlip.LockAllCards`) and shows the result
   banner with RESTART and MENU.

### 4.4 State

`GameManager` holds `score`, `supplies`, `timeRemaining`, `gameOver` and
`isPaused`. The timer only advances while none of the blocking flags are set, and
pause is implemented with `Time.timeScale = 0`, so `Update` stops subtracting
before the flag check even runs.

`CardFlip` keeps two `static` flags shared by all instances: `cardsLocked` (the
board is closed for the run) and `playerChoosingCard` (one card is mid-flip).
`GameManager` also keeps a `Button[] cardButtons` so it can disable every card at
the end of a run; `Awake` rebuilds that array from `FindObjectsByType<CardFlip>`
if it is ever empty, so a missing Inspector reference can no longer leave cards
clickable after the run ends.

### 4.5 Coupling between the deal and the reveal

`CardPreview` does not guess how long the deal takes. `ItemShuffler` publishes
`HasFinishedShuffling` only after the last card's throw has finished, and
`CardPreview` polls that property. The `maxShuffleWait` limit exists only so a
missing shuffler cannot hang the game forever.

---

## 5. Rules and scoring

| Constant | Value | Field |
|---|---|---|
| Starting time | 45 s | `startingTime` |
| Supplies needed | 6 | `targetSupplies` |
| Points per correct card | 10 | `pointsPerCorrect` |
| Time bonus | 2 per whole second remaining | `timeBonusPerSecond` |
| Low-time warning | below 10 s | `lowTimeThreshold` |

| Event | Result |
|---|---|
| Correct card | `score += 10`, `supplies += 1` |
| Six supplies collected | `score += ceil-ish remaining seconds x 2`, win |
| Wrong card | Run ends, no further scoring |
| Timer reaches zero | Run ends, shows `n/6` packed |
| Best score | `PlayerPrefs` key `TR_BestScore`, written only when beaten |

The wrong cards are Toy and TV. Their reasons are "no use in an evacuation" and
"the power is already out"; the six correct cards each explain a real
preparedness point (three days of water per person, canned food needing no
cooking, first aid for cuts and fever, light when the power fails, a charged
phone, and continued warnings by radio).

---

## 6. Presentation and responsive layout

The board is authored once, at 1080x1920, in a fixed design space. `BoardRoot`
carries `AspectFitBoard`, which sets

```
localScale = min(parentWidth / 1080, parentHeight / 1920)
```

so the whole board shrinks or grows as one piece instead of reflowing. Every
board element - HUD, the eight cards, the feedback banner, the end-screen text
and buttons - is a child of `BoardRoot`.

The pause overlay is deliberately **outside** the board, as a full-canvas sibling
that covers everything including the pause button, and carries its own RESUME
button. It is the last sibling in the canvas so it draws above every other
element.

All three canvases use `ScaleWithScreenSize`, reference 1080x1920,
`MatchWidthOrHeight` at 0.5.

Card layout, in design-space coordinates (centre anchor):

| Card | Position | Correct? |
|---|---|---|
| Water | (-250, 250) | yes |
| Flashlight | (250, 250) | yes |
| First Aid | (-250, -100) | yes |
| Radio | (250, -100) | yes |
| Food | (-250, -450) | yes |
| Power Bank | (250, -450) | yes |
| Toy | (-250, -800) | no |
| TV | (250, -800) | no |

Cards are 300x220 in design space.

---

## 7. Audio

Six one-shot effects live in `Assets/Audio/Generated/` and are played through a
single `AudioSource` on the `GameManager` object.

| Clip | Used for |
|---|---|
| `sfx_card_flip.mp3` | Every card turn, at 0.8 volume |
| `sfx_collect.mp3` | Correct pick |
| `sfx_wrong.mp3` | Wrong pick |
| `sfx_win.mp3` | All supplies packed |
| `sfx_lose.mp3` | Timer expired |
| `sfx_click.mp3` | Every UI button, at 0.3 volume, via `ButtonClickSfx` |

`ButtonClickSfx` means buttons need no per-button wiring: dropping the component
on a canvas gives every button on it a click.

---

## 8. Input

| Action | Touch | Keyboard |
|---|---|---|
| Choose a card | Tap | - |
| Pause / continue | PAUSE (top right) | Esc |
| Resume | RESUME on the overlay | Esc |
| Restart | RESTART on the result screen | - |
| Menu | MENU on the result screen | - |

Backgrounding the app calls `OnApplicationPause(true)`, which pauses the run if
it is still live - so a player cannot stop the clock by leaving the app.

---

## 9. Build and deployment

1. Scenes must stay in this order in Build Settings: `MainMenu`, `Gameplay`,
   `Instructions`.
2. Player Settings: portrait only, IL2CPP, ARM64, minimum API 26.
3. Build to Android. The current artifact is `TyphoonReady.apk` at the project
   root; it is debug-signed.
4. Install: copy the APK to the phone, allow installing from this source,
   uninstall any older copy first.

The `applicationIdentifier` currently resolves to the Unity default
(`com.DefaultCompany.*`), and `companyName` is still `DefaultCompany`. Both should
be set to a real package name before any store upload.

---

## 10. Testing and verification

The build was exercised in the Unity editor at 1920x1080 with its own game view,
using the recorded results below.

### 10.1 Mechanics

| Test | Expected | Recorded result |
|---|---|---|
| Opening reveal | All eight cards turn up, hold, then turn down | All eight revealed face up for ~2.05 s, then hidden |
| Correct pick | +10 points, +1 supply, reason shown | WATER: supplies 0->1, score 0->10, banner "WATER - 3 days per person" |
| Pause | Timer stops | 32.993 -> 32.993 over 0.9 s |
| Resume | Timer continues | 32.978 -> 32.304 after resume |
| Win | Win screen, time bonus, best score | 6/6, score 114, banner "ALL 6 SUPPLIES PACKED! +54 TIME BONUS BEST: 126" |
| Wrong pick | Run ends, reason shown, board locked | TOY: "TOY - no use in an evacuation" + best line, all eight buttons `interactable = false` |
| Time out | Run ends, cards dead | Loss banner, cards locked by both `DisableAllCards` and `LockAllCards` |

### 10.2 Layout

At a 1920x1080 game view the board scaled to 0.5625, occupying 656.2-1263.8 by
0-1080 px. Every card, HUD element, banner and button rectangle sat fully inside
the screen with no overlapping pairs. The tightest gaps were the banner to
button row (34.8 px) and the buttons to the top card row (2.8 px).

### 10.3 Console

No errors, exceptions or null references were produced in any of the test runs.

---

## 11. Known limitations

1. **One wrong card ends the run.** There is no penalty-based recovery, so a
   single mis-tap on the last card costs the whole round.
2. **The item set is fixed.** Six correct and two wrong cards are defined in the
   Inspector of eight hand-duplicated scene objects. There is no card prefab and
   no item list asset, so a new item means editing the scene by hand.
3. **End-screen spacing is tight.** At 1080x1920 the buttons clear the top card
   row by about 2.8 px. It does not overlap, but it is compressed.
4. **No Android back-button handling.** Escape pauses in the editor, and
   backgrounding pauses the run, but the hardware back button is unhandled.
5. **The menu video is silent.** The `VideoPlayer` on the main menu has no target
   audio source, so the rain footage plays without sound.
6. **Portrait only.** An extreme aspect ratio letterboxes rather than reflows.
7. **Local score only.** `PlayerPrefs`, no leaderboard, no online play.
8. **Debug-signed APK.**
9. **Housekeeping.** `SampleScene` is still present (disabled in Build Settings),
   and several files carry double extensions (`first_aid.png.png`,
   `rain.mp4.mp4`).
10. **Static reset caveat.** `CardFlip.Awake` resets `cardsLocked` on every
    instance, so instantiating a new card at runtime would unlock the board.

## 12. Future work

- A card prefab plus a `ScriptableObject` item list, so items are data rather
  than scene objects.
- A time penalty instead of instant loss, for a gentler difficulty curve.
- Additional rounds with more items, or a shuffled subset, for replay value.
- Hardware back-button support and an in-game credits/about screen.

---

## 13. AI assistance disclosure

Generative tools were used during development for the sound effects and for
code review and layout diagnostics. All game rules, item content and scene
structure are the author's, and every change was verified in the editor before
being kept.
