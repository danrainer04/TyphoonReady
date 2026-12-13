# Defense Evidence Index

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

## How to Use This Index

Every claim in the PT7 report and the technical documentation has a file behind it. Paths are
relative to this submission folder, so `Week_15/Evidence/test_logs_final/summary.tsv` is the
file at `LEBII_Dan_Rainer_23-10260_TyphoonReady/Week_15/Evidence/test_logs_final/summary.tsv`.

Version 1.0, tagged v1.0 at commit 89b06c7. The source these documents describe is committed and
tagged, so this folder backs the commit up with the raw files a marker can open. The APK that ships in
the weekly folders was built from 9a3b2fc on 27 September and predates that source.

Every screenshot named below was re-captured in editor play mode on 13 December 2026 from the
current source, so the pictures show the current build. They are not captures of the 27 September
APK. The Week 16 before/after frames are the exception: they are a matched set and were left alone.

## Evidence by Topic

| Topic | Evidence | Where |
|---|---|---|
| Theme to mechanics | Rules screen; the one-line reason on every card | Week_14: PT6; Evidence/E2_how_to_play.png |
| The core loop | Board at the start, a correct pick, the win screen | Week_14: Evidence/E3_board_start.png, E4_correct_pick.png, E6_win_screen.png |
| The end states | Pause overlay, wrong card, clock running out | Week_14: Evidence/E5_pause_overlay.png, E7_time_up.png |
| The level ladder | Three rungs, a LOCKED badge and the per-level best | Week_18: Figures/ug3_level_select.png |
| The scoreboard | Top five, each with its level, plus RESET | Week_18: Figures/ug4_scoreboard.png |
| The supply request and combo | The request plate naming an item, and the combo line in the feedback plate | Week_14: Evidence/E3_board_start.png, E4_correct_pick.png |
| Architecture | Scene and script map, script responsibilities | Week_17: Technical Documentation, Figure 1 and Important Scripts |
| Player data | Scores and unlocked levels kept between runs | Week_15: Evidence/test_logs_final/test_best_score.log; Week_18: Figures/ug4_scoreboard.png |
| Defects found and fixed | The TIME: 1 end screen, before and after | Week_15: AS3 Milestone; Evidence/test_logs_final/test_time_up.log |
| Regression | Both runs of the nine-area suite | Week_15: Evidence/test_logs_baseline_9a3b2fc/summary.tsv, test_logs_final/summary.tsv |
| Rapid input | 160 pick calls in one frame flip one card | Week_15: Evidence/test_logs_final/test_rapid_input.log |
| Performance before the fix | Nine hundred frames a run, three runs | Week_16: SA6; Evidence/E1_frame_timeline.txt |
| What the fix actually changed | Ten thousand HUD refreshes, timed and measured for allocation | Week_16: Evidence/E1_hud_refresh_bench.txt |
| The fix did not change what you see | Before, after, and the pixel difference | Week_16: Evidence/E2_frame_before_fix.png, E3_frame_after_fix.png, E4_frame_difference.png |
| Raw profile data | Six runs: three before the change, three after | Week_16: Evidence/raw_profile_csv/ |
| The HUD still works after the fix | Clock, supplies and score all update | Week_16: Evidence/hud_sanity_final.txt |
| Release readiness | The checklist, the findings and the readiness table | Week_17: PT7 |
| The installable build | The APK, its date, size and SHA-256 | Week_17: PT7, Release Identification |
| What the player has to do | Install, controls, how a round runs, troubleshooting | Week_17: PT7 User Guide |
| What AI did | Test suite, profiling, fixes, documents | Week_17: Technical Documentation, AI Assistance |

## Key Changes

There are no per-change commit hashes to show, because the work is a single delivery commit, 89b06c7.
The changes are identified by file instead, and each one is a question a marker can ask.

| Change | File | What to explain |
|---|---|---|
| The clock read TIME: 1 on a finished run | `Assets/Scripts/GameManager.cs`, `TimeUp()` | Why the HUD had to be refreshed by the end state itself: `Update()` returns on the frame the clock hits zero, so the last refresh happened at 1 second |
| Three strings built every frame to show numbers that change once a second | `Assets/Scripts/GameManager.cs`, `UpdateUI()` | The four cached fields, why they start at `int.MinValue`, and why the colour cache starts transparent |
| The board had to fit every screen | `Assets/Scripts/AspectFitBoard.cs` | The 1080x1920 design size, uniform scale, and why the layout is authored tall rather than stretched |
| A double tap could flip two cards | `Assets/Scripts/CardFlip.cs`, the two static flags | Why the lock is static rather than per card, and why `Awake` resets it |
| The preview could start before the deal ended | `Assets/Scripts/ItemShuffler.cs`, `Assets/Scripts/CardPreview.cs` | `HasFinishedShuffling`, and the 8-second safety net that stops the preview hanging |
| Every button needed a click | `Assets/Scripts/ButtonClickSfx.cs` | Why it walks the child buttons at `Awake` instead of being wired by hand |
| Where the test evidence came from | A temporary harness, removed after the Week 15 run | The suite drove the running game in play mode and wrote one log per area. The logs are the record; the code is no longer in the project. |
| Where the performance evidence came from | A temporary harness, removed after the Week 16 run | Frame timing, heap sampling, the HUD benchmark and the staged captures. Same arrangement. |
| The ladder and the scoreboard | `Assets/Scripts/LevelProgress.cs`, `LevelSelectMenu.cs`, `ScoreRow.cs` | Why the ladder and the scoreboard are one static class, and why `ClearScores()` deliberately does not relock a level |
| The translucent card plates at the end of a run | `Assets/Scripts/GameManager.cs`, `DisableAllCards()` | Why `disabledColor` is set to white before `interactable = false`, and why the symptom is a CanvasRenderer alpha of 0.5 while `Graphic.color.a` still reads 1 |
| The white square behind each card icon | `Assets/Sprites/Items/Cutouts/` | The flood fill from the border, the alpha ramp that keeps the drop shadow, and the RGB dilation that prevents a white fringe |

## What Is Not Evidenced

Saying what is missing is part of an honest index.

- No device evidence. Nothing in any week was run on a phone. Every screenshot, log and
  measurement came from Unity editor play mode.
- No install test. A build of the current source exists (`TyphoonReady_v1.0.apk`, 14 December
  2026, attached to the v1.0 release), but no install from a clean state was recorded for it.
- No timed mock demonstration. Nothing was recorded against a clock.
- No third-party playtest records. Nobody outside the student has tested the game in a
  recorded session.
- No per-function profile. The frame was measured as a whole, not broken down by function.
