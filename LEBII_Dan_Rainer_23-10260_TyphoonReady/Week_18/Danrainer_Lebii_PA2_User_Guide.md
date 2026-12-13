# User Guide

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

> **Build note.** The documents and screenshots in this folder were refreshed on 13
> December 2026 against the current source. The three-level ladder, the level select
> screen, the scoreboard and the supply-request combo were all added after the
> 27 September APK in this folder, so the app installed from it does not show them. A
> build of the current source, `TyphoonReady_v1.0.apk`, is attached to the v1.0 release
> on GitHub. **Every screenshot in this package is an editor play-mode capture of the
> current source, not a capture of either APK.**

## What You Need

- An Android phone, 64-bit ARM, running Android 8.0 or newer - or Unity 6000.6.2f1 on a
  PC to run the current source.
- No internet connection and no account.
- About 40 MB of free space. The APK is 41,289,245 bytes.

## Install

Copy `Danrainer_Lebii_PA2.apk` to the phone and open it. Allow installing from this source
when the phone asks. If an older version of Typhoon Ready is already installed, uninstall it
first. The build is debug-signed.

## Your Goal

Pack the survival kit before the storm arrives. Eight cards are dealt face down and shown to
you for two seconds. Six of them are real supplies and two are not.

The game is now a ladder of three levels rather than a single round:

| Level | Name | Time | Supplies to pack |
|---|---|---|---|
| 1 | STORM WATCH | 55 seconds | 4 |
| 2 | EVACUATION | 50 seconds | 5 |
| 3 | LANDFALL | 45 seconds | 6 |

You start with level 1 unlocked. Clearing a level unlocks the next one, and progress is saved
on the phone. Level 3 is the original balance - eight cards, six supplies, 45 seconds.

Every supply you find is worth 10 points. Finishing the kit adds 2 points for every whole
second you have left. Turn over a card that is not a supply and the run ends there.

## Start Playing

![Figure 1. The title screen: PLAY for the level select, HOW TO PLAY for the rules, SCOREBOARD for the local top five.](Figures/ug1_main_menu.png)

Press PLAY to open the level select, HOW TO PLAY to read the rules first, or SCOREBOARD to see
the local top five. Press BACK on the rules or scoreboard screen to return to the title.

![Figure 2. The level select, here with all three rungs already open and a best score on each. A rung that has not been reached shows the LOCKED badge and cannot be chosen.](Figures/ug3_level_select.png)

Choose a level. A rung you have scored on shows its best score, and the ones you have not reached
yet show LOCKED until you clear the rung below them. The footer reads CLEAR A LEVEL TO UNLOCK THE
NEXT ONE until all three are open.

## Controls

| Action | Touch | Keyboard |
|---|---|---|
| Choose a card | Tap the card | Not bound |
| Pause and continue | PAUSE on the board | Esc |
| Resume from the pause overlay | CONTINUE | Esc |
| Repeat the level after a run | RETRY | Not bound |
| Go to the next level after a win | NEXT | Not bound |
| Leave for the main menu | MENU | Not bound |
| Open the scoreboard | SCOREBOARD on the title screen | Not bound |
| Clear the scoreboard | RESET on the scoreboard; the label flashes CLEARED | Not bound |

## The Board

![Figure 3. The board after the deal, on LANDFALL: SCORE: 0, SUPPLIES: 0/6, LEVEL 3, TIME: 30, and the request plate across the top.](Figures/ug2_board.png)

The HUD is four values:

- SCORE, your points so far.
- TIME, the seconds left. It turns red under 10 seconds.
- SUPPLIES, how many of the level target you have packed, written as `0/6` on a six-supply wave.
- LEVEL, which rung of the ladder you are on.

When the board is dealt, every card is turned up for two seconds so you can see where things are.
Then they all turn face down and the clock starts.

## The Supply Request and the Combo Bonus

A navy bar above the board names one supply at a time - `PACK THE FLASHLIGHT`. Turning over the
item that was named pays a growing combo bonus on top of the flat 10 points: the second on-target
pick in a row pays +5, the third +10, and so on up to +25. Picking a supply that was *not* asked
for still counts as packed and still pays its 10 points, but it resets the streak to zero.

The point of the request is that the safe card you memorised is not always the best card to take.

![Figure 4. A correct pick. The banner gives the reason and the combo, and the points float up over the card as a chip.](../Week_14/Evidence/E4_correct_pick.png)

## The Six Supplies and the Two Decoys

| You want | Why it belongs in the kit |
|---|---|
| Water | Three days per person |
| Canned food | It needs no cooking |
| Flashlight | The power fails fast |
| First aid kit | Cuts and fever happen |
| Power bank | The phone has to stay alive |
| Radio | The warnings keep coming |

| Avoid | Why it is useless in an evacuation |
|---|---|
| Toy | Nothing to do with it when you are leaving |
| TV | The power is already out |

When a card turns, the line under the board gives the reason. That line is the point of the game:
it is what you would say to someone packing a bag for real.

## What Happens When You Win

Turning over the last supply the level asks for shows `LEVEL n CLEARED!` with the time bonus
already added, and offers NEXT, RETRY and MENU. Clear the third and last level and the banner
reads `ALL 3 LEVELS CLEARED!` instead, with no NEXT button.

- NEXT loads the next rung. On the last level there is no next rung, so the button is not shown.
- Your score is written to the local top five, and the level's own best score is updated.
- The next level unlocks if it was not already open.

## The Scoreboard

![Figure 5. The scoreboard: the five best runs on this phone, ranked high to low, each with the level it was played on.](Figures/ug4_scoreboard.png)

The five best runs on the device are kept, ranked high to low, each with its score and the level it
was played on. RESET clears the list and every per-level best; it does not touch which levels are
unlocked, and the button label flashes CLEARED for a moment so the wipe is visible.

## What Happens When You Lose

There are two ways to lose.

- A decoy. The card turns red, the reason appears, and after about two seconds the board ends on
  `TRY AGAIN!`. One wrong card costs the whole run; there is no second chance in a run.
- Time. When the clock reaches zero the board ends on `TIME'S UP!` with whatever you had packed and
  no time bonus.

A failed run is still recorded on the scoreboard if it scores well enough, and it never locks
progress you already earned. In both cases you can press RETRY to try the same level again, or
MENU to leave.

![Figure 6. Time up. The request bar is hidden so the MENU and RETRY buttons stay fully readable.](../Week_14/Evidence/E7_time_up.png)

## Pause

Press PAUSE on the board, or Esc on a keyboard. The overlay reads PAUSED and CONTINUE PLAYING?,
and the clock stops. Press CONTINUE to carry on, or MAIN MENU to leave - while a run is held the
board's own PAUSE button reads CONTINUE as well. Backgrounding the app also pauses the run.

## Troubleshooting

| Problem | Try this |
|---|---|
| The phone will not install the file | Allow installing from this source for the app you opened the file with, then try again |
| An older copy opens instead | Uninstall Typhoon Ready, then install this file |
| Nothing in the installed app matches these screenshots | The APK in this folder is the 27 September build and predates the levels and the scoreboard. Install `TyphoonReady_v1.0.apk` from the v1.0 release, or run the project from source |
| The screen has black bars top and bottom | The board is designed for 1080x1920 and is letterboxed on other shapes. It is not a fault |
| The rain on the title screen is silent | By design. The video has no audio track |
| Taps do nothing during a flip | The board locks while a card is resolving. Wait for the feedback line, then tap again |
| A level will not open | Levels unlock in order. Clear the one before it |
| The next level button is missing | You cleared the last level. Choose another rung from the level select |
| No way back to the menu | Use MENU on the end screen. The Android hardware back button is not handled |
