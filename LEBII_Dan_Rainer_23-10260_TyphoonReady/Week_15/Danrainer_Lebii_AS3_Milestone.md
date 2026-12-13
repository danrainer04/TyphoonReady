# AS3 Milestone - Typhoon Ready

> **Update, 13 December 2026.** The milestone below was measured against the Week 15 build:
> one 45-second round, eight cards, 62 checks. The seven screenshots in `Evidence/` were
> re-captured from the current source on that date, so the pictures show today's UI; the test
> logs were not touched and remain the Week 15 measurement. The two stress captures that used
> to be E8 and E9 needed the temporary harness and have been removed from the folder.

| | |
|---|---|
| Student | Dan Rainer P. Lebii, BSIT 4A |
| Course | MOBILE DEV 002 Advanced Mobile Application Development |
| Task | AS3 milestone |
| Build | `Danrainer_Lebii_AS3_Milestone.apk` |
| Engine | Unity 6000.6.2f1, URP 17.6.0, C# |
| Target | Android 8.0+ (minSdk 26), ARM64, portrait |
| Repository | https://github.com/danrainer04/TyphoonReady |
| Baseline commit | `9a3b2fc6d15e6d4b6cbf651ecf5e0b5b836521d1` |
| Date | December 5, 2026 |

---

## 1. State of the milestone

Typhoon Ready is playable end to end and covered by an automated test suite.
A run has a beginning, a middle and three different endings, and the suite below
exercises every one of them against the running game:

- **Start** - eight cards are dealt from a centre stack into shuffled slots, shown
  face up once, then turned face down.
- **Middle** - the player taps cards for 45 seconds; each pick flips the card,
  shows the item's name and its reason, and either banks a supply or ends the run.
- **End** - all six supplies packed (win, with a time bonus), a wrong card
  (immediate loss with the reason), or the clock running out (loss with the
  supplies packed so far).

## 2. What this milestone adds

| Area | Change |
|---|---|
| Automated testing | A nine-file test suite drives the running game and writes one log per area |
| Time-up screen | The clock now reads TIME: 0 when the run ends, not TIME: 1 |
| Evidence | Nine screen captures plus the crash buffer, the raw input log and the baseline/final test logs |

## 3. The test suite

The suite is a harness that runs inside the game while it plays. It works through
nine areas in one session, and each area writes its own log file with one line per
check, plus a row in `summary.tsv`.

| Test file | What it checks | Checks |
|---|---|---|
| `test_board_start.log` | eight cards dealt, all face down, score zero, supplies 0/6, clock set and running, no end screen, pause hidden | 11 |
| `test_correct_pick.log` | supply count, score, card face up, banner names the item, banner is green, no other card turns, board stays live | 9 |
| `test_pause.log` | time stops, overlay appears, button reads CONTINUE, clock frozen, resume restores all three | 8 |
| `test_rapid_input.log` | 160 pick calls in one frame resolve exactly one card, with no errors | 4 |
| `test_win.log` | six supplies end the run, win screen only, score equals 60 plus the time bonus, all cards locked | 6 |
| `test_best_score.log` | the saved best is at least this run, the banner agrees, the clock stops | 3 |
| `test_restart.log` | scene reloads, fresh board of eight, score and supplies reset, clock reset, board live | 7 |
| `test_wrong_pick.log` | TRY AGAIN appears, buttons appear, board locks, banner red and carries the best, clock stops | 8 |
| `test_time_up.log` | the time-up screen appears, the banner reports what was packed, board locks, clock reads zero | 6 |

**62 checks in total.**

### Baseline run

`Evidence/test_logs_baseline_9a3b2fc/` is the first run of the suite, against the
build as it stood at the baseline commit. Three checks failed:

| Log | Failing check | What it was |
|---|---|---|
| `test_time_up.log` | the clock reads zero - got `TIME: 1` | **A real defect.** The HUD was not refreshed on the frame the clock hit zero. |
| `test_board_start.log` | the clock starts at forty five - got `TIME: 40` | The test's own fault: it read the clock five seconds after the deal had finished. |
| `test_restart.log` | the clock is back to forty five - got `TIME: 41` | Same fault, on the run after a restart. |

### The fix

`GameManager.Update()` counts the clock down and, once it reaches zero, calls
`TimeUp()` and returns - which skips the `UpdateUI()` at the bottom of the method.
The player therefore saw **TIME: 1** on a screen that said the time was up.

`TimeUp()` now refreshes the HUD itself:

```csharp
void TimeUp()
{
    gameOver = true;

    // The clock reached zero on this frame and Update() has already returned,
    // so refresh the HUD here or the screen keeps showing TIME: 1.
    UpdateUI();
```

The two bad assertions were rewritten to check the rule (`startingTime == 45`)
and the displayed value as a range instead of an exact reading.

### Final run

`Evidence/test_logs_final/` is the run after both changes:

| Test | Failures | Checks |
|---|---|---|
| test_board_start | 0 | 11 |
| test_correct_pick | 0 | 9 |
| test_pause | 0 | 8 |
| test_rapid_input | 0 | 4 |
| test_win | 0 | 6 |
| test_best_score | 0 | 3 |
| test_restart | 0 | 7 |
| test_wrong_pick | 0 | 8 |
| test_time_up | 0 | 6 |

All 62 checks pass, with zero errors or exceptions captured.

The rapid-input result is the one worth calling out: throwing 160 picks at the
board in a single frame does not flip 160 cards. The shared "a card is being
chosen" flag in `CardFlip` lets exactly one through and drops the rest, which is
what the game needs when a player taps twice in the same instant.

## 4. Evidence

| File | Shows |
|---|---|
| `E1_editor_main_menu.png` | Main menu |
| `E2_editor_how_to_play.png` | Rules screen |
| `E3_editor_board_start.png` | Board at the start of a run |
| `E4_editor_correct_pick.png` | A pick with the teaching banner |
| `E5_editor_pause_overlay.png` | Pause overlay |
| `E6_editor_win_screen.png` | Win screen |
| `E7_editor_time_up.png` | Time-up screen at TIME: 0 |
| `editor_crash_buffer.txt` | The crash buffer check for the whole session |
| `editor_rapid_input_monkey.log` | The raw timestamped log of every check |
| `test_logs_baseline_9a3b2fc/` | The suite before the fix |
| `test_logs_final/` | The suite after the fix |

E1-E7 were re-captured in editor play mode on 13 December 2026, so the pictures show the current UI
(LEVEL pill, request bar, NEXT LEVEL button) rather than the Week 15 one. The two stress captures that
used to sit here, E8 and E9, needed the temporary in-game harness, which is no longer in the project;
they have been removed and the stress evidence is the raw log and the test-log folders above.

## 5. Known limitations

- **No device test yet.** Everything above ran in the Unity editor at a
  1920x1080 game view. The APK builds, but it has not been installed on a
  physical phone for this milestone, so touch latency and phone performance are
  unmeasured.
- One wrong card ends the run outright; there is no penalty-based recovery.
- The eight cards are hand-duplicated scene objects - no card prefab and no item
  list asset.
- No Android hardware back-button handling.
- The menu's rain video is silent.
- Portrait only; unusual aspect ratios letterbox.
- The APK is debug-signed.

## 6. Next

- Install the APK on a phone and re-run the suite's checks by hand.
- Move the item list into a data asset so a new supply does not mean duplicating a
  card in the scene.
- Keep the suite in the project and run it on every build.
