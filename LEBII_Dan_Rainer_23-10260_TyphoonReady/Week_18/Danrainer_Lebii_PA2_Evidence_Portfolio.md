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

Version 1.0, committed as 89b06c7 and tagged v1.0. Paths are relative to the submission folder, and
every file named below is committed in that commit. The APK that ships in the weekly folders was built
from 9a3b2fc on 27 September and predates this source.

Every screenshot named below was re-captured in editor play mode on 13 December 2026 from the
current source, so the pictures show the current build. They are not captures of the 27 September
APK. The Week 16 before/after frames are the exception: they are a matched set and were left alone.
The four `Week_18: Figures/ug*.png` images are 560-wide reductions of 1080x1920 portrait captures.

| Topic | Evidence | Where |
|---|---|---|
| Theme to mechanics | The six supplies, the two decoys and the one-line reason on each card | Week_14: PT6; Evidence/E3 |
| Data and identity | No accounts; a top-five board and per-level bests in PlayerPrefs; nothing transmitted | Week_17: Technical Documentation, Security |
| Player data | Scores and unlocked levels survive a restart, and the scoreboard has a deliberate RESET | Week_15: Evidence/test_logs_final/test_best_score.log; Week_18: Figures/ug4_scoreboard.png |
| Disclosure and licences | AI record and the unrecorded font and art licences | Week_17: Technical Documentation, Credits and Licences |
| Usability | Feedback banner, pause overlay, red clock under 10 seconds | Week_14: PT6; Evidence/E4, E5 |
| Reading the teaching lines | The banner text on a correct pick and on a wrong one | Week_14: Evidence/E4; Week_15: Evidence/E4_editor_correct_pick.png |
| Cross-screen layout | Board scaled from 1080x1920 on a different aspect ratio | Week_14: PT6, AspectFitBoard |
| The level ladder | Three rungs, a LOCKED badge and the per-level best | Week_18: Figures/ug3_level_select.png; Week_17: Technical Documentation, Concept and Theme |
| The scoreboard | Top five, each with its level, plus RESET | Week_18: Figures/ug4_scoreboard.png |
| Keeping the loop from going stale | The supply request bar and its combo bonus | Week_14: Evidence/E4_correct_pick.png (the banner names what was asked for) |
| Improvements | The board before and after the fixes of Weeks 15 and 16 | Week_16: Evidence/E2_frame_before_fix.png, E3_frame_after_fix.png |
| Traceability, tests | 62 checks in nine areas, 0 failures on the final run | Week_15: AS3 Milestone; Evidence/test_logs_final/summary.tsv |
| Defects | TIME: 1 on the end screen, plus two harness faults | Week_15: AS3 Milestone; Evidence/test_logs_baseline_9a3b2fc |
| Regression | The same suite run before and after the time-up fix | Week_15: Evidence/test_logs_baseline_9a3b2fc, test_logs_final |
| Rapid input | 160 pick calls in one frame flip exactly one card | Week_15: Evidence/test_logs_final/test_rapid_input.log |
| Clock reaching zero | End screen reads TIME: 0 after the fix | Week_15: Evidence/test_logs_final/test_time_up.log |
| Performance baseline | Frame timeline, 900 frames, three runs | Week_16: SA6; Evidence/E1_frame_timeline.txt |
| Optimization | HUD refresh at 0 bytes per call, down from 54-70 | Week_16: AS3; Evidence/E1_hud_refresh_bench.txt |
| Visual trade-off | 0.26 percent of pixels differ, largest channel delta 22 | Week_16: Evidence/E4_frame_difference.png |
| Architecture | Scene flow diagram and the script table | Week_17: Technical Documentation |
| Release | Feature freeze, readiness checks, release findings | Week_17: PT7 |
| Participant testing | Not done. There are no per-tester records | Nothing in this folder |
| Device testing | Not done on a physical phone | Nothing in this folder |

## What to Explain

| Commit or file | What to explain |
|---|---|
| 89b06c7 | The delivery commit, tagged v1.0: the project as it stands |
| Working tree, `GameManager.TimeUp()` | Why the end screen said TIME: 1, and why refreshing the HUD inside `TimeUp()` is the fix |
| Working tree, `GameManager.UpdateUI()` | Why formatting three strings every frame was waste, and how the shown-value cache avoids it |
| `CardFlip`, `cardsLocked` and `playerChoosingCard` | Why two static flags are enough to stop a double tap, and why `Awake` resets them |
| `LevelProgress` | Why the ladder, the unlocks and the scoreboard live in one static class instead of on a scene object |
| The end-of-run card plates | Why `Button` with ColorTint on its own plate reads alpha 0.5 once the card is disabled, and why `DisableAllCards()` sets `disabledColor` to white before disabling |
| `CardPreview` | Why the preview waits for `HasFinishedShuffling` instead of a fixed delay, and what the eight-second net is for |
| `ItemShuffler` | Fisher-Yates over slot positions, and the cubic-out throw |
| `AspectFitBoard` | `ExecuteAlways`, the 1080x1920 design size, and uniform scaling on any portrait screen |
| `ButtonClickSfx` | Why walking the child Buttons in `Awake` beats wiring each one by hand |
| The eight card objects | Why hand-duplicated cards are the weakest part of the design |
| No tag | What is missing from this release, said plainly |
