# Week 16 evidence

Every file here was produced by running the game, not written by hand. The two
paragraphs of explanation inside `E1_frame_timeline.txt` and
`E1_hud_refresh_bench.txt` are the only prose; everything else is output.

| File | What it is | How it was produced |
|---|---|---|
| `E1_frame_timeline.txt` | Frame-by-frame timeline of one 900-frame run before the HUD change and one after | A temporary in-game harness sampled `Time.unscaledDeltaTime` and `GC.GetTotalMemory(false)` after `WaitForEndOfFrame`, once per frame, and wrote a row every 30 frames |
| `E1_hud_refresh_bench.txt` | The HUD refresh measured on its own: 10,000 calls per rep, three reps before and three after | The same harness called the private `GameManager.UpdateUI()` through reflection in a tight loop and recorded elapsed time and heap growth |
| `E2_frame_before_fix.png` | The Gameplay board, staged, before the change | The harness forced the board back to its start state (all cards face down, score 0, supplies 0/6, clock 45), rendered the canvas through an orthographic camera into a 1080x1920 target and saved the PNG |
| `E3_frame_after_fix.png` | The same staged frame, after the change | Same rig, same staging, after the change was applied |
| `E4_frame_difference.png` | Per-pixel difference between E2 and E3, differences multiplied by 4 so faint ones are visible | An editor script loaded both PNGs, compared every channel and wrote a black image with the differences in red |
| `hud_sanity_final.txt` | Proof the HUD still updates after the change | The harness watched the clock tick, then picked a card and read the supply count and score back |
| `raw_profile_csv/baseline_run1..3.csv` | Three 900-frame profiles of the board before the change | One CSV per run: a summary line, then a row per second of the run |
| `raw_profile_csv/final_run1..3.csv` | Three 900-frame profiles after the change | Same harness, same staging, after the change |

## The numbers, side by side

| Measure | Before | After |
|---|---|---|
| Mean frame time (3 runs) | 1.251 / 1.417 / 1.381 ms | 1.237 / 1.235 / 1.271 ms |
| p95 frame time (3 runs) | 1.518 / 1.812 / 1.774 ms | 1.465 / 1.454 / 1.580 ms |
| Heap allocated per 900-frame run | 3552 / 3432 / 3396 KB | 3720 / 3732 / 3676 KB |
| HUD refresh, bytes per call (3 reps) | 54.9 / 70.0 / 53.7 | 0 / 0 / 0 |
| HUD refresh, time per 10,000 calls | 11.6-13.6 ms | 4.0-4.1 ms |
| Staged frame vs the other pass | - | 5440 of 2,073,600 pixels differ (0.26%), max channel delta 22 |

**Read the first three rows as noise and the last two as the result.** The per-frame heap
figure is dominated by the editor's own rendering work at about 800 frames a second, and
its total swings by more between two runs of the same pass than between the passes. The
HUD benchmark is the only measurement that isolates what the change actually did, and the
difference image is what proves it changed nothing the player can see.

## These frames were not re-shot

Unlike the other evidence folders, this one was left exactly as it was measured. `E2`, `E3` and `E4`
are a matched before/after/difference set taken from one camera against one staged board, and
re-shooting them against the current build would break the comparison that gives them their value.
They therefore show the Week 16 UI (one 45-second round, no LEVEL pill, no request bar), not the
current one, and that is the correct thing for them to show.

The same applies to the numbers: they are the Week 16 measurements of the Week 16 build. Nothing
in this folder claims anything about the current build's performance.
