# Week 13 evidence

| File | Shows |
|---|---|
| `E1_gameplay_loop.png` | The board at the start of a run: SCORE 0, SUPPLIES 0/5, TIME 42, LEVEL 2, the request bar reading `PACK THE FLASHLIGHT`, eight face-down cards |
| `E2_data_flow.png` | The data-flow diagram from SA5: the saved score is the only value written to the device |
| `E3_win_best_score.png` | The win screen: SCORE 114, SUPPLIES 5/5, TIME 33, and the banner `LEVEL 2 CLEARED! +64 BONUS` |
| `E4_time_up_best_score.png` | The time-up screen: TIME 0 in red, `TIME'S UP!`, MENU and RETRY, both fully readable |

## How they were made

`E1_gameplay_loop.png`, `E3_win_best_score.png` and `E4_time_up_best_score.png` are editor captures of
the Gameplay scene, taken in play mode and re-captured on **13 December 2026** so that they show the
current build rather than the September one. They are 1920x1080 game-view screenshots: the board is
designed for 1080x1920 portrait, so it is centred in the frame with dark bars to either side. `E2` is a
diagram drawn from the source and from the Week 15 logs.

The images are not captures of the APK. No image in this folder comes from a phone, and no device run
was made, so touch timing, thermals and real frame time are not evidenced anywhere here.

The behaviour these images describe was checked in editor play mode in Week 15. Those logs are the
record behind PT5, and they are in `../../Week_15/Evidence/test_logs_final/`.

## What changed since Week 13 was written

The screenshots were refreshed, but the Week 13 analysis still describes the single 45-second round it
was written about. Three things in the current build postdate it:

- The score is no longer one number. A local top-five scoreboard keeps the five best runs with their
  level and date, and `PlayerPrefs` now holds per-level bests as well as `TR_BestScore`.
- The board is one rung of a three-level ladder (STORM WATCH 55 s / 4 supplies, EVACUATION 50 s / 5,
  LANDFALL 45 s / 6), not a single 45-second round.
- A supply request bar names one item at a time and pays a combo bonus for following it.
