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

> **Build note, 13 December 2026.** This guide and its screenshots now describe the
> current source. Three levels, a level select screen, a local scoreboard and the
> supply-request combo all landed after the 27 September APK in this folder, so the app
> installed from it shows the single 45-second round instead. A build of the current
> source, `TyphoonReady_v1.0.apk`, is attached to the v1.0 release on GitHub.
> **The screenshots are editor play-mode captures of the current source.**

## What You Need

- An Android phone with a 64-bit ARM processor, Android 8.0 or newer, held in portrait. The
  game is portrait only and letterboxes rather than rotating.
- Or a Windows PC with Unity 6000.6.2f1, to run it from source.
- No internet connection, no account and no sign-in. The game makes no network request.

## Install

Android: copy `Danrainer_Lebii_PT7.apk` to the phone and open the file. Allow
installing from this source when the phone asks. Uninstall any older copy of the game first,
because the APK is debug-signed and a changed signature cannot overwrite an installed app.

From source: open the project folder in Unity 6000.6.2f1, open `Assets/Scenes/MainMenu.unity`
and press Play.

One warning worth reading before you install. The APK in this folder was built on 27 September
2026 and is older than the code it ships with: it predates the three-level ladder, the level
select, the scoreboard and the Week 15 time-up fix, so the app installed from this folder behaves
as it did in September. A build of the current source is attached to the v1.0 release on GitHub
(`TyphoonReady_v1.0.apk`, 14 December 2026), and running the project from source shows the current
behaviour too.

## Your Goal

Pack the typhoon survival kit before landfall. Eight cards are dealt face down and shown to you
for two seconds. Six of them are real supplies: water, canned food, a flashlight, a first aid
kit, a power bank and a radio. Two of them are not: a toy and a TV.

The game runs as a ladder of three levels. Each rung asks for more supplies in less time, and
level 3 is the original balance:

| Level | Name | Time | Supplies to pack |
|---|---|---|---|
| 1 | STORM WATCH | 55 seconds | 4 |
| 2 | EVACUATION | 50 seconds | 5 |
| 3 | LANDFALL | 45 seconds | 6 |

Every correct card is worth 10 points and tells you why the item matters. A wrong card ends the
run on the spot, and so does the clock running out. If you finish the level's target you get 2
extra points for every whole second left.

![Figure 1. The main menu. PLAY opens the level select, HOW TO PLAY explains the rules, SCOREBOARD shows the local top five. Captured in editor play mode.](../Week_14/Evidence/E1_main_menu.png)

## Start Playing

From the main menu, choose PLAY to open the level select, HOW TO PLAY to read the rules first, or
SCOREBOARD for the local top five. The rules screen ends with PLAY, which opens the level select,
and BACK, which returns to the menu.

Level 1 is open from the start. Clearing a level unlocks the one above it. The level select marks
a rung you have not reached with a LOCKED badge and shows BEST with your score on the ones you
have played. Progress is saved on the phone.

A run opens with the cards thrown out of a centre stack into shuffled positions, so the layout
is different every time. Then every card turns face up for two seconds. That is your only look
at the board. Then they all turn back down and the clock starts.

![Figure 2. The board at the start of a run on LANDFALL: SCORE: 0, SUPPLIES: 0/6, LEVEL 3, TIME: 30, the request plate, PAUSE, and eight face-down cards. Captured in editor play mode.](../Week_14/Evidence/E3_board_start.png)

## Controls

| Action | Touch | Keyboard |
|---|---|---|
| Choose a card | Tap the card | Not bound |
| Pause and resume | PAUSE on the board | Esc |
| Resume from the pause overlay | CONTINUE | Esc |
| Repeat the level after a run | RETRY | Not bound |
| Go to the next level after a win | NEXT | Not bound |
| Leave for the main menu | MENU | Not bound |
| Open the scoreboard | SCOREBOARD on the title screen | Not bound |
| Clear the scoreboard | RESET on the scoreboard | Not bound |

Every button also plays a short click, so a press that does nothing is still heard.

## How a Round Goes

1. The cards are dealt and shuffled, then shown to you for two seconds.
2. The clock starts at the level's limit and counts down. It turns red under 10 seconds.
3. A navy bar names one supply - `PACK THE FLASHLIGHT`. That is the request.
4. Tap a card. It turns over and the banner tells you what it is, why it matters, and whether it
   was the item asked for.
5. A correct card stays collected: SUPPLIES goes up by one and SCORE by ten. If it was the
   requested item, a combo bonus is added on top - +5 for the second in a row, up to +25.
6. A wrong card turns red, holds for a moment so you can read why it is useless, and ends the
   run.
7. Collect the level's target and you win, with the time bonus. Run out of time and the run ends
   with whatever you had packed.
8. The win screen offers NEXT, RETRY and MENU - NEXT is hidden on the last rung. Either loss
   offers RETRY and MENU.

![Figure 3. The win screen: the level cleared line, the time bonus, and the score. Captured in editor play mode.](../Week_14/Evidence/E6_win_screen.png)

## Reading the Screen

The HUD is the whole state of the run. SCORE is your points. SUPPLIES is how many of the level
target you have packed. TIME is the seconds left, and it is the number to watch. LEVEL is which
rung you are on.

The banner in the middle of the board is the teaching. It shows the item you just turned over
and one line about it: water keeps for three days per person, food needs no cooking, the
flashlight matters because the power fails fast, first aid because cuts and fever happen, the
power bank because the phone has to stay alive, the radio because the warnings keep coming.
The decoys get the opposite treatment: the toy has no use in an evacuation, and the TV is
pointless because the power is already out.

## The Supply Request and the Combo Bonus

The request bar exists so the card you memorised is not automatically the best card to take. It
names one supply at a time. Turning over that supply pays a growing bonus on top of the flat ten
points; the streak resets as soon as you pack something that was not asked for. The request is a
bonus, never a requirement - ignoring it costs you nothing but the extra points.

## Pause, Restart and Leaving

PAUSE stops the clock and covers the board. The overlay says PAUSED and CONTINUE PLAYING?, and
offers CONTINUE and MAIN MENU. Esc does the same thing from a keyboard. Backgrounding the app on
Android pauses the run for you, so a phone call does not cost you the clock.

RETRY appears on the end screens and deals a fresh board on the spot, on the same rung, with the
score back to zero. MENU returns to the title screen. Your scores and your unlocked levels are
kept on the device, so they survive restarts, closing the app and updating it.

## The Scoreboard

The five best runs on the phone are kept, ranked high to low, each with its score and the level it
was played on. RESET clears the list and the per-level bests; it does not relock a level you
already cleared, and the label flashes CLEARED for a moment so the wipe is visible.

## Playing Well

- Use the two-second preview. The deal is random, so the preview is the only information you
  get: pick two or three cards to memorise rather than trying to hold all eight.
- Learn the six real supplies and work by elimination. There are only two decoys, so a card you
  are sure about is worth more than a card you are guessing.
- Watch the request bar. It pays up to +25 on a single pick and it costs nothing to follow.
- Take the cheap points. Ten points a card is fixed, but two points a second left is not, so
  speed is worth more than caution once you know where the supplies are.

## Troubleshooting

| Problem | Try this |
|---|---|
| The phone refuses to install the APK | Uninstall the older copy of the game first. The build is debug-signed, so an installed app with a different signature blocks the update. |
| The game does not fill the screen | It is portrait only. Rotate the phone upright; on a tablet or a very wide screen the board is letterboxed by design. |
| A tap on a card does nothing | A card is already turning over, or the run has ended. Picks are locked for the length of the flip and after the last card. |
| The clock seems to stop | The game pauses itself when the app goes to the background. Tap CONTINUE. |
| A level will not open | Levels unlock in order. Clear the one below it. |
| The scoreboard looks wrong | It is stored on the device and kept across restarts and updates. RESET clears it deliberately; reinstalling the app clears it too. |
| Nothing in the installed app matches the documents | The APK is the 27 September build. Run the project from source to see the current code. |
