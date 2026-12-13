# PT6 - Typhoon Ready

> **Revised 13 December 2026.** PT6 documents the build as it was in Week 14: one 45-second
> round, six supplies, one saved best score. Since then the game has gained a three-level
> ladder (STORM WATCH 55 s / 4 supplies, EVACUATION 50 s / 5, LANDFALL 45 s / 6), a level
> select scene, a top-five scoreboard with per-level bests and a RESET, a NEXT button,
> the supply-request combo bonus, and cut-out card faces. The rules table in section 2 is the
> record of what PT6 built and tested; the table after it lists what the current source adds.
> The screenshots in `Evidence/` were re-captured from the current source on that date, so
> they show the current UI rather than the Week 14 one.
>
> The submitted APK has not changed. `Danrainer_Lebii_PT6.apk` is 41,289,245 bytes, built
> 27 September 2026, and is the same debug build submitted in Weeks 13, 15, 16 and 17. None
> of the features in the second table below are in it: the level ladder, the level select,
> the scoreboard and the combo exist in the source, not in the shipped file. A build of the
> current source, `TyphoonReady_v1.0.apk`, was made on 14 December 2026 and is attached to
> the v1.0 release on GitHub.

| | |
|---|---|
| Student | Dan Rainer P. Lebii, BSIT 4A |
| Course | MOBILE DEV 002 Advanced Mobile Application Development |
| Task | PT6 |
| Build | `Danrainer_Lebii_PT6.apk`, 41,289,245 bytes, built 27 September 2026, debug-signed |
| Engine | Unity 6000.6.2f1, URP 17.6.0, C# |
| Target | Android 8.0+ (minSdk 26), ARM64, portrait |
| Repository | https://github.com/danrainer04/TyphoonReady |
| Commit | `89b06c7` on main, tagged `v1.0`; the APK was built from `9a3b2fc` |
| Date | December 5, 2026; revised 13 December 2026 |

---

## 1. What the build is

Typhoon Ready is a memory card game that teaches typhoon preparedness. Eight
supply cards are dealt from a centre stack into a grid, shown once face up, then
turned face down. The player has 45 seconds to find the six items that belong in
a survival kit - water, flashlight, first aid kit, radio, food and a power bank -
and to avoid the toy and the TV, which are not supplies.

The teaching happens at the moment of the choice: every card carries a name and a
one-line reason, shown the instant the card turns over.

That is the Week 14 build, and it is also what the submitted APK contains. The source
has since moved to three waves played in one sitting; the next section keeps the record
of what PT6 built and then says what has been added on top of it.

## 2. What is in this build

| Feature | Detail |
|---|---|
| Deal and preview | Cards are thrown from a stack, shuffled, revealed for two seconds, then hidden |
| Timer | 45 seconds, turns red under 10 seconds |
| Scoring | 10 points per supply, 2 points per whole second left as a win bonus |
| Teaching banner | Every pick shows `NAME - reason`, green for a supply, red for a wrong item |
| Wrong pick | Card turns red, holds 1.8 s, then ends the run with the reason and the best score |
| Best score | Saved on the device with `PlayerPrefs` (`TR_BestScore`) |
| Pause | PAUSE button, Esc on keyboard, and automatic pause when the app is backgrounded |
| Audio | Six effects - card flip, collect, wrong, win, lose and a UI click on every button |
| Layout | Board authored at 1080x1920 and scaled uniformly to any phone aspect ratio |
| Screens | Main menu, how to play, game board, pause overlay, win screen, time-up screen |

### What the current source adds

None of this is in the APK above. It is what the scene files and the eleven scripts in the
repository hold today.

| Feature | Detail |
|---|---|
| Three waves | `LevelProgress.Levels` - 1 STORM WATCH 55 s / 4 supplies, 2 EVACUATION 50 s / 5, 3 LANDFALL 45 s / 6 |
| Level select | A fourth scene with one plate per wave; waves above the highest one cleared show `LOCKED` |
| Supply request | A plate names the item to pack next; packing it keeps a combo, +5 per link, capped at +25 |
| Scoreboard | The top five runs and one best score per wave, with a RESET that clears the scores and keeps the unlocks |
| Next level | The win screen grows a NEXT button whenever a further wave is unlocked |
| Last ten seconds | The clock turns red and a tick plays once a second under `lowTimeThreshold` |
| Card faces | Opaque drawings replaced with transparent cut-out sprites |

`LevelProgress.cs` is a static class over `PlayerPrefs`: `TR_UnlockedLevel`,
`TR_SelectedLevel`, `TR_Scoreboard` (five `score,level` pairs sorted high to low),
`TR_LevelBest_1` to `TR_LevelBest_3`, and `TR_BestScore`.

## 3. Main code

| Script | Role |
|---|---|
| `GameManager.cs` | Rules, HUD, timer, scoring, pause, feedback banner, audio, best score |
| `CardFlip.cs` | Flip animation, per-card name and reason, tint feedback, pick coroutine |
| `CardPreview.cs` | Waits for the deal to finish, reveals every card, hides them again |
| `ItemShuffler.cs` | Shuffles the destination slots and throws each card from the centre |
| `AspectFitBoard.cs` | Scales the 1080x1920 board to fit the screen |
| `ButtonClickSfx.cs` | Gives every button on a canvas the click sound automatically |
| `MainMenu.cs`, `InstructionsMenu.cs`, `LevelSelectMenu.cs`, `ScoreRow.cs` | Scene navigation, the level plates and the scoreboard rows |
| `LevelProgress.cs` | Level ladder, unlock state, per-wave bests and the top-five board (added after Week 14) |

## 4. Screens

| # | Screen | Evidence |
|---|---|---|
| 1 | Main menu | `Evidence/E1_main_menu.png` |
| 2 | How to play | `Evidence/E2_how_to_play.png` |
| 3 | Board at the start of a run | `Evidence/E3_board_start.png` |
| 4 | Correct pick, teaching banner | `Evidence/E4_correct_pick.png` |
| 5 | Pause overlay | `Evidence/E5_pause_overlay.png` |
| 6 | Win screen | `Evidence/E6_win_screen.png` |
| 7 | Time-up screen | `Evidence/E7_time_up.png` |

All seven are 1080x1920, the design resolution of the board, captured on 13 December 2026
from the current source through an off-screen render target rather than from the Game
view. They therefore show the three-wave UI rather than the Week 14 one: the top bar reads
`LEVEL 3` and `SUPPLIES: n/6`, the request plate names the supply to pack, and the end
screens carry a MENU / RETRY row. `Evidence/EVIDENCE_INDEX.md` describes each frame.

## 5. Testing

Checked in the Unity editor in play mode.

| Test | Expected | Result |
|---|---|---|
| Opening preview | All eight cards turn up, hold, turn down | All eight revealed for about 2 s, then hidden |
| Correct pick | Score and supplies increase, reason shown | WATER: supplies 0->1, score 0->10, banner "WATER - 3 days per person" |
| Pause | Timer stops | 32.993 -> 32.993 over 0.9 s |
| Resume | Timer continues | 32.978 -> 32.304 after resume |
| Win | Win screen and time bonus | 6/6, score 114, banner "ALL 6 SUPPLIES PACKED! +54 TIME BONUS BEST: 126" |
| Wrong pick | Run ends, board locked | TOY: "TOY - no use in an evacuation", all eight card buttons non-interactable |
| Time out | Run ends, cards dead | Loss banner, cards locked |
| Console | No errors | No errors, exceptions or null references |

Those results are the Week 14 record and were not re-run for this revision. The frames now
in `Evidence/` were, and they show the current wording and scoring:

| Check | What the re-captured frame shows |
|---|---|
| Correct pick | `SCORE: 25`, `SUPPLIES: 2/6`, `TIME: 33`, the plate `FOOD - canned, no cooking needed  COMBO x2`, a `+15` chip over the face-up card |
| Win | `SCORE: 108`, `6/6`, `TIME: 22`, `YOU WIN!`, the banner `ALL 3 LEVELS CLEARED!  FINAL BEST: 148`, MENU and RETRY, and no NEXT button because this is the last wave |
| Time out | `TIME: 0` in red, `TIME'S UP!`, the banner `TIME UP - 0/6 SUPPLIES PACKED  LEVEL 3  BEST: 148`, MENU and RETRY |
| Pause | `PAUSED` with `CONTINUE PLAYING?`, CONTINUE and MAIN MENU, the board dimmed, the clock held at 31 |

The score per supply is still 10 and the win bonus is still `round(timeRemaining) * 2`;
what the current build adds on top is the combo step.

## 6. Fixes made while preparing this build

| Problem | Fix |
|---|---|
| The win/lose headline overlapped the result banner | Headline font reduced to 72 and the banner moved down, so the two no longer collide |
| Pause overlay used the default sans font, unlike the rest of the game | Pause text switched to the game's pixel font, and the hint read "TAP RESUME TO KEEP PACKING" to match its button. Both have since been reworded again: the overlay now reads `CONTINUE PLAYING?` above a CONTINUE button |
| Cards stayed clickable after time ran out | `GameManager` now locks every card button and calls `CardFlip.LockAllCards` |
| Pausing during the opening preview gave unlimited memory time | The preview waits for the real end of the deal, and pause stops the timer |

## 7. Known limitations

- One wrong card ends the run outright; there is no penalty-based recovery.
- The eight cards are hand-duplicated scene objects - no card prefab and no item
  list asset yet.
- No Android hardware back-button handling.
- The menu's rain video is silent.
- Portrait only; odd aspect ratios letterbox instead of reflowing.
- The APK is debug-signed, and it is the 27 September 2026 build: one 45-second round,
  with none of the level, scoreboard or combo work described in section 2.
