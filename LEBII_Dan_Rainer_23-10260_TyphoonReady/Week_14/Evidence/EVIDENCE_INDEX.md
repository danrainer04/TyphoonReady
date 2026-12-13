# Week 14 evidence

All seven images are captures of the current build, re-taken on **13 December 2026**. Every file is
1080x1920 portrait - the design resolution of the board - so nothing is letterboxed: the storm backdrop
and the HUD fill the whole frame. They were rendered through an off-screen camera into a 1080x1920
render target rather than grabbed from the 1920x1080 Game view, which is what lets the portrait layout
appear at its real size.

| File | Shows |
|---|---|
| `E1_main_menu.png` | Main menu: TYPHOON READY over the storm backdrop, the tagline `Be Prepared. Stay Safe.`, and the PLAY / HOW TO PLAY / SCOREBOARD plates. The old row of item icons is gone |
| `E2_how_to_play.png` | The rules panel: a `HOW TO PLAY` heading, the `PREPARE BEFORE THE STORM!` subtitle, three paragraphs on the three storm waves, the request plate and its combo, and the Toy / TV warning, then the six supply icons in a row and the BACK / PLAY plates |
| `E3_board_start.png` | The board at the start of a run: SCORE: 0, SUPPLIES: 0/6, LEVEL 3, TIME: 30, the request plate `PACK THE FIRST AID`, eight face-down cards |
| `E4_correct_pick.png` | A correct pick: SCORE: 25, SUPPLIES: 2/6, LEVEL 3, TIME: 33, the feedback plate `FOOD - canned, no cooking needed  COMBO x2`, the request plate `PACK THE POWER BANK  COMBO x2`, and a `+15` chip floating above the face-up FOOD card |
| `E5_pause_overlay.png` | The pause overlay over the dimmed board: PAUSED, `CONTINUE PLAYING?`, CONTINUE and MAIN MENU, with the HUD behind it still reading SCORE: 25, SUPPLIES: 3/6, TIME: 31 |
| `E6_win_screen.png` | The win screen: SCORE: 108, SUPPLIES: 6/6, LEVEL 3, TIME: 22, `YOU WIN!`, the banner `ALL 3 LEVELS CLEARED!  FINAL BEST: 148`, MENU and RETRY, and every card face revealed behind the banner |
| `E7_time_up.png` | The time-up screen: TIME: 0 in red, `TIME'S UP!`, the banner `TIME UP - 0/6 SUPPLIES PACKED  LEVEL 3  BEST: 148`, MENU and RETRY, and the request plate gone |

## How they were made

Every scene was loaded in Unity 6000.6.2f1, the game was set to Play, and an editor script drove it
through the game's own public methods. Each frame was then rendered off-screen: the overlay canvases
are switched to `ScreenSpaceCamera` for the capture, a camera draws the scene into a 1080x1920 render
target, and the pixels are read back and encoded to PNG. Nothing is staged by hand - every state is one
the build produces - and no frame is a crop, a resize or a composite.

- The board start is a real run caught after the deal and the opening preview have finished, so all
  eight cards are face down and the clock is live: `TIME: 30` on a 45-second wave. An earlier attempt
  at 4.6 s caught a card still turning over, which is why the capture now waits 9.5 s.
- The correct pick is taken about a second after the tap, which is when the feedback plate and the
  `+15` chip are both on screen. The flip takes 0.50 s, so an earlier frame catches the animation and
  not the result.
- The win and time-up frames are real endings. The win was played out on LANDFALL to 6/6; the time-up
  was reached by letting a real clock run to zero on a fresh run.
- The pause frame is a real pause rather than a dimmed copy of the board: the clock is held at 31 and
  the HUD behind the overlay carries the state the run had reached.
- `E7_time_up.png` also shows that the request plate is hidden once a round ends, so it does not sit
  as a see-through navy box across the MENU / RETRY row.

The behaviour behind these screens - scoring, the timer, pause, the card lock, the win bonus, the combo
and the level rules - was checked separately in play mode in the editor.

## What changed since Week 14 was written

PT6 documents the single 45-second round. The current build adds a three-level ladder, a level select
scene, a local top-five scoreboard with a RESET, a NEXT LEVEL button and the supply-request combo, and
the card faces are now cut-out sprites rather than opaque white-background drawings. Every frame above
was taken at LANDFALL, the third wave, which is why the top bar reads `LEVEL 3` and `SUPPLIES: n/6`.
These images show the current build; PT6 remains the record of what Week 14 built.
