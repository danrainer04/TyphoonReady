# Week 15 evidence

Seven screen captures of the current build, the crash buffer, the raw input log, and the test logs from
both the baseline run and the final run.

The captures were re-taken on **13 December 2026** in editor play mode, so they show the current UI
rather than the September one. They are 1920x1080 game-view screenshots: the board is designed for
1080x1920 portrait, so it sits centred in the frame with dark bars to either side. The test logs are the
original Week 15 output and were not touched.

| File | Shows |
|---|---|
| `E1_editor_main_menu.png` | Main menu: title, tagline, PLAY, HOW TO PLAY and SCOREBOARD |
| `E2_editor_how_to_play.png` | The rules screen, with the six supplies and the warning that Toy and TV are wrong cards |
| `E3_editor_board_start.png` | The board at the start of a run: SCORE 0, SUPPLIES 0/5, TIME 42, LEVEL 2, request bar `PACK THE FLASHLIGHT` |
| `E4_editor_correct_pick.png` | A correct pick: SCORE 10, the banner `WATER - 3 days per person (ASKED FOR FLASHLIGHT)`, the `+10` chip |
| `E5_editor_pause_overlay.png` | The pause overlay with the board dimmed behind it and the RESUME button |
| `E6_editor_win_screen.png` | The win screen: SCORE 114, SUPPLIES 5/5, TIME 33, `LEVEL 2 CLEARED! +64 BONUS`, NEXT LEVEL / RESTART / MENU |
| `E7_editor_time_up.png` | The time-up screen: TIME 0 in red, `TIME'S UP!`, MENU and RETRY unobstructed |
| `editor_crash_buffer.txt` | The Error / Exception / Assert count for the whole session |
| `editor_rapid_input_monkey.log` | The raw timestamped log of every check the suite made |
| `test_logs_baseline_9a3b2fc/` | The suite's first run, before the time-up fix |
| `test_logs_final/` | The suite's run after the fix |

## Two images were removed

`E8_editor_after_rapid_input.png` and `E9_editor_win_after_stress.png` were the only two captures that
needed the Week 15 in-game harness - the one that fired 160 pick calls into a single frame and then
played a scripted run to the win screen. That harness was temporary and is no longer in the project, so
the two frames could not be re-shot against the current build, and the originals were lost when this
folder's screenshots were refreshed on 13 December 2026. They have been deleted rather than replaced
with stand-ins of a different state.

The evidence for the stress run is unaffected: `editor_rapid_input_monkey.log` and the
`test_logs_*` folders are the measurement, and they are complete.

## The test logs

Each run folder holds one log per area and a `summary.tsv` with three columns:
test name, failures, checks. The last line is `DONE`.

| Test | Baseline | Final |
|---|---|---|
| test_board_start | 1 failure / 10 checks | 0 / 11 |
| test_correct_pick | 0 / 9 | 0 / 9 |
| test_pause | 0 / 8 | 0 / 8 |
| test_rapid_input | 0 / 4 | 0 / 4 |
| test_win | 0 / 6 | 0 / 6 |
| test_best_score | 0 / 3 | 0 / 3 |
| test_restart | 1 / 7 | 0 / 7 |
| test_wrong_pick | 0 / 8 | 0 / 8 |
| test_time_up | 1 / 6 | 0 / 6 |

The three baseline failures:

- `test_time_up` - "the clock reads zero" got `TIME: 1`. A real defect: the HUD was
  not refreshed on the frame the clock hit zero. Fixed in `GameManager.TimeUp()`.
- `test_board_start` - "the clock starts at forty five" got `TIME: 40`. The test read
  the HUD five seconds after the deal, so the assertion was wrong, not the game.
- `test_restart` - the same assertion after a restart got `TIME: 41`.

The final run has all 62 checks passing. Those 62 checks were run against the Week 15 build, which had
one 45-second round. The current build has a three-level ladder, so the clock no longer always starts
at 45; the logs stand as the record of what was measured, not as a claim about the present numbers.

## How the captures were made

Every capture in this folder is a real play-mode session of the current build. Nothing was staged by
hand: the board start is a run frozen with `Time.timeScale = 0`, the correct pick is captured 0.85 s
after the tap so the banner and the popup chip are both on screen, and the win and time-up screens are
endings the game actually reached.

## Not covered here

There is no Android crash buffer or device capture in this folder, because the APK
has not been installed on a physical phone yet. Everything above ran in the Unity
editor.
