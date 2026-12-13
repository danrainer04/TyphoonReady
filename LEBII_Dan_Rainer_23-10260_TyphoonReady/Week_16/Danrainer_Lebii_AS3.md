# AS3 - Typhoon Ready, final build

> **Update, 13 December 2026.** "Final" here means final for Week 16. The game went on to pick
> up a three-level ladder, a level select scene, a top-five scoreboard and a supply-request
> combo before Week 18, so the descriptions below are the Week 16 build. The profiled numbers
> in the profiling section come from that build and were not re-measured.

| | |
|---|---|
| Student | Dan Rainer P. Lebii, BSIT 4A |
| Course | MOBILE DEV 002 Advanced Mobile Application Development |
| Task | AS3 final submission |
| Build | `Danrainer_Lebii_AS3.apk` |
| Engine | Unity 6000.6.2f1, URP 17.6.0, C# |
| Target | Android 8.0+ (minSdk 26), ARM64, portrait |
| Repository | https://github.com/danrainer04/TyphoonReady |
| Date | December 5, 2026 |

---

## 1. The game

Typhoon Ready is a portrait memory game about packing a typhoon survival kit before
landfall. Eight cards are dealt face down. Six of them are real supplies - water, canned
food, a flashlight, a first aid kit, a power bank and a radio. The other two are a TV and
a toy, both useless in an evacuation. The player has 45 seconds to find all six supplies.

One wrong card ends the run immediately. The clock running out ends it too, with
whatever was packed. Finding all six wins, with a bonus for every second left.

Every pick teaches something. The card names the item and says why it belongs in the
kit or why it does not - water keeps for three days per person, the flashlight matters
because the power fails fast, the radio because warnings keep coming in, while the TV
is pointless because the power is already out and the toy has no use in an evacuation.
The best score is kept between sessions.

## 2. Systems

| System | Where | What it does |
|---|---|---|
| `GameManager` | `Assets/Scripts/GameManager.cs` | Run state, clock, score, supplies, end screens, pause, restart, saved best |
| `CardFlip` | `Assets/Scripts/CardFlip.cs` | One card: reveal, hide, flip animation, wrong/right tint, the shared lock that stops double picks |
| `ItemShuffler` | `Assets/Scripts/ItemShuffler.cs` | Deals the eight cards from a centre stack into shuffled slots |
| `CardPreview` | `Assets/Scripts/CardPreview.cs` | Reveals every card once before play starts |
| `ButtonClickSfx` | `Assets/Scripts/ButtonClickSfx.cs` | One click sound for every button in the scene |
| `AspectFitBoard` | `Assets/Scripts/AspectFitBoard.cs` | Keeps the portrait board at its design size and scales it to fit any screen |
| `LookLock` | `Assets/Scripts/LookLock.cs` | Locks pointer look input, so the camera never drifts |
| Menu / How to play / Gameplay | `Assets/Scenes/` | Three scenes, portrait UI, URP |

Rules and constants are one place in `GameManager`: 45 seconds, 6 supplies, 10 points a
correct pick, 2 bonus points per second left, and the clock turns red under 10.

## 3. How the three weeks fit together

| Week | Deliverable | What changed in the build |
|---|---|---|
| 14 | PT6 | The playable game: menu, rules screen, board, three endings, pause, restart, best score |
| 15 | AS3 milestone | A nine-area automated test suite; the time-up screen fixed to read `TIME: 0` |
| 16 | AS3 final | The board profiled and one measured fix; the SA6 report |

## 4. Testing

The Week 15 suite drove the running game through nine areas - board start, correct pick,
pause, rapid input, win, best score, restart, wrong pick, time-up - with 62 checks and
one log per area. It runs twice: `test_logs_baseline_9a3b2fc/` before the fix, with three
failures, and `test_logs_final/` after it, with none.

Two of the three failures were the suite's own fault: it read the clock five seconds
after the deal and expected to see 45. The third was real, and worth the whole exercise:
the clock reached zero on a frame where `Update()` returned early, so the end screen said
**TIME: 1** on a game that had run out of time. `TimeUp()` now refreshes the HUD itself.

The rapid-input test is the one worth keeping: 160 pick calls in a single frame flip
exactly one card, because the cards share a "someone is choosing" flag. That is the
double-tap case, and it is handled.

## 5. Performance

Full detail and raw data in `../Week_16/Danrainer_Lebii_SA6.pdf`.

The board costs about 1.25 ms of CPU a frame and about 4.7 KB of heap - and nearly all of
that heap is the editor, not the game. The one thing in the game's own code that
allocated every frame was the HUD refresh: three new strings, sixty times a second, to
display numbers that change at most once a second.

`GameManager.UpdateUI()` now compares what it is about to show against what is already
shown and does nothing when they match:

| HUD refresh, 10,000 calls | Before | After |
|---|---|---|
| Time | 11.6-13.6 ms | 4.0-4.1 ms |
| Bytes allocated | 536,576-700,416 | 0 |
| Bytes per call | 54-70 | 0 |

Measured the same way, the whole-frame numbers moved from 1.350 ms mean / 1.701 ms p95 to
1.248 ms / 1.500 ms - but a refresh costs about 0.9 microseconds, so that difference
cannot be the fix and is not claimed as one. The allocation is the real result, and the
before/after frames are pixel-identical apart from antialiasing on four card backs.

## 6. Evidence

| File | Shows |
|---|---|
| `Danrainer_Lebii_AS3.apk` | The build |
| `Evidence/raw_profile_csv/` | Six profiles, three before and three after the change |
| `Evidence/E1_frame_timeline.txt` | Frame-by-frame timeline before and after |
| `Evidence/E1_hud_refresh_bench.txt` | The isolated HUD benchmark |
| `Evidence/E2_frame_before_fix.png` | Staged board frame before the change |
| `Evidence/E3_frame_after_fix.png` | The same frame after the change |
| `Evidence/E4_frame_difference.png` | The pixel difference between them |
| `Evidence/hud_sanity_final.txt` | The HUD still updates after the change |

The Week 15 evidence - the nine screen captures and both runs of the test suite - is
unchanged and still in `../Week_15/Evidence/`.

## 7. Known limitations

- **The APK in this folder is older than the code it documents.** `Danrainer_Lebii_AS3.apk` was
  built on 27 September 2026. It predates both the Week 15 time-up fix and the Week 16 HUD change.
  Both fixes are in the source and both were verified in editor play mode. A build of the current
  source - the ladder, the level select, the scoreboard and both fixes - was made on 14 December
  2026 from commit 89b06c7 and is attached to the v1.0 release on GitHub.
- **No device test.** Every measurement and every test ran in the Unity editor at a
  1920x1080 game view. The APK builds and is debug-signed, but it has not been profiled
  or played on a physical phone, so touch latency, thermals and real-device frame times
  are unknown.
- The eight cards are hand-duplicated scene objects. There is no card prefab and no item
  list asset, so adding a supply means duplicating a card by hand and filling in three
  fields.
- One wrong card ends the run outright; there is no penalty-based recovery.
- No Android hardware back-button handling - the on-screen back button is the only way
  back to the menu.
- The menu's rain video is silent.
- Portrait only; unusual aspect ratios letterbox.
- `SampleScene` is still in the build settings although nothing loads it.

## 8. Next

- Install on a phone and profile there: the editor cannot answer the only question that
  matters, which is how this runs on the hardware it is for.
- Move the item list into a data asset and turn the card into a prefab.
- Keep the test suite in the project and run it on every build.
- Give a wrong pick a time penalty so one mistake is survivable and the game rewards
  learning the kit instead of memorising two cards.
