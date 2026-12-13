# Theme, Player, and Advanced Game-Integration Analysis

> **Revised 13 December 2026.** The game has grown since this analysis was written: three storm waves
> of 55, 50 and 45 seconds with four, five and six supplies to pack, a level select scene, a top-five
> scoreboard and the supply-request combo. The sections below have been brought up to that build, and
> both screenshots in `Evidence/` were re-captured from it on the same date.

| | |
|---|---|
| Game | Typhoon Ready |
| Theme | Disaster preparedness - a typhoon survival kit |
| Student | Dan Rainer P. Lebii, BSIT 4A |
| Course | MOBILE DEV 002 Advanced Mobile Application Development |
| Instructor | Jayson S. Nacorda, MIT |
| University | University of La Salette, Inc. |
| Task | SA5 |
| Date | December 5, 2026; revised 13 December 2026 |
| Build | `Danrainer_Lebii_PT5.apk`, built 27 September 2026 |
| Commit | `89b06c7` on main, tagged `v1.0`; the APK was built from `9a3b2fc` |

---

## Project Identification

| | |
|---|---|
| Game title | Typhoon Ready |
| Theme | Disaster preparedness - a typhoon survival kit |
| Engine | Unity 6000.6.2f1, URP 17.6.0, C# |
| Platforms | Android (primary), portrait; editor on Windows |
| Repository | https://github.com/danrainer04/TyphoonReady |
| Branch and tag | main, tagged v1.0 (89b06c7) |
| Commit ID | 89b06c7, the commit tagged v1.0; the APK was built from 9a3b2fc6d15e6d4b6cbf651ecf5e0b5b836521d1 |
| Build | Danrainer_Lebii_PT5.apk, 41,289,245 bytes, built 27 September 2026, debug-signed, minSdk 26, ARM64 |

## Project Origin

Typhoon Ready is an individual project built for this module. The APK was built from commit 9a3b2fc,
dated 23 September 2026. The source as it stands, including the Week 15 fix, the Week 16
optimisation and the level ladder, is committed as 89b06c7 and tagged v1.0. The APK itself is from
27 September and predates the Week 15 and Week 16 changes. A build of the current source exists:
`TyphoonReady_v1.0.apk`, built on 14 December 2026 from 89b06c7, attached to the v1.0 release on
GitHub.

The game takes a theme that the module's other options do not: disaster preparedness in the
Philippines, where a typhoon season is a routine fact rather than a hypothetical. The design decision
that follows from it is that the game teaches through the choice, not through a lecture.

## Theme-to-Mechanics Justification

Typhoon preparedness is a theme of preparation under a deadline: what belongs in a kit, what does
not, and how long you have. The game turns that into three rules.

First, the kit is a set. Eight cards, six of them supplies - water, flashlight, first aid kit, radio,
food and a power bank - and two that are not: a toy and a TV. The wave decides how much of the kit has
to be packed before the clock runs out: four supplies on the first, five on the second, all six on the
last.

Second, every card carries a reason. Water is three days per person; the flashlight matters because
the power fails; the radio matters because the signal is the only news; the toy and the TV are named
as wrong with the reason they are wrong, rather than simply being removed.

Third, the clock is short, and it gets shorter. The three waves give 55, 50 and 45 seconds for the
same eight cards, which is enough to remember and not enough to browse.

The mechanics are the lesson. A player who taps the TV is told that the power is already out, which
is a fact about typhoons and not a fact about the card.

## Target Player

Students and families in typhoon-prone provinces, roughly ten years old and up, playing on one
Android phone, offline, in sessions of under a minute. The intended player already knows what a
typhoon is and does not know what belongs in a kit.

This describes the intended player. There are no per-tester records: no classmate, relative or
participant has been observed playing this build, and this analysis does not report their results.

## Intended Experience

The experience is meant to be a small, repeatable drill with a moment of explanation attached. The
player should finish a run knowing one more reason than they started with, and should want one more
run because the best score is visible and close.

The tension comes from the clock, not from an enemy. Losing to a decoy is meant to feel like being
told off, not like being punished: the card holds its reason on screen for 1.8 seconds before the run
ends, which is the length of time it takes to read one line.

## Core Gameplay Loop

![Figure 1. The core gameplay loop, from the menu to the end screen and back through RESTART. Every box is a rule of the game rather than a theme skin.](Figures/fig1_gameplay_loop.png)

The loop is: pick a wave on the level select screen, deal eight cards from a centre stack into
shuffled slots, show every card face up for two seconds, turn them all face down, then let the player
tap. A navy plate names the supply to pack next; following it adds ten points plus five per combo
link (to a cap of +25), and packing a different supply still scores but breaks the chain. A decoy
tints red, holds its reason for 1.8 seconds and ends the run. The last supply wins and adds two points
for every whole second left; the clock reaching zero ends the run with whatever was packed. The end
screen offers NEXT when a wave is cleared, and RESTART or MENU always, both of which reset the board,
the clock and the score in one step.

The last ten seconds are the only part of the game that shouts: the clock turns red, punches once a
second and plays a tick, so the pressure is audible before it is fatal.

## How Mechanics Communicate the Theme

| Mechanic | Player decision | Link to the theme |
|---|---|---|
| Eight cards dealt from a stack into shuffled slots | Which card to turn over first | A kit is assembled from what is at hand, not in the order you would choose |
| Six supplies and two decoys | Whether a card belongs in the kit | Preparedness is a judgement: a toy is not a flashlight |
| A one-line reason on every card | Read the line or not | The reason is the lesson; the card is only the prompt |
| A clock that shortens per wave | Search quickly or think carefully | A typhoon warning is short, and it gets shorter as the storm nears |
| The clock turns red under ten seconds | Decide under pressure | The last minutes before landfall |
| Ten points a supply, two points a whole second | Chase speed only once the kit is complete | The bonus rewards finishing early, not tapping at random |
| A navy request plate naming the next supply, plus five per combo link | Follow the request or take the card you remember | Rationing: the kit you need now is not always the one you found first |
| One decoy ends the run | Guess or remember | In a real kit, a wrong item costs space and time |
| The best score and a top-five board are kept on the device | Play again to climb the board | Preparation is a habit; the drill is repeatable and measured |

Limits: the digital additions - the pause button, the two-second preview, the request plate and the
saved board - are not part of a real evacuation. There is no briefing screen and no voice; the theme
is carried by the rules, the reasons and the art. The rain video is still in the project but is
deactivated on the main menu, so nothing on screen moves except the UI.

## Player Analysis

Setting: one phone, held in portrait, offline, no account, no setup. The player is not asked for a
name and is not asked to connect anything.

Session length: 55, 50 and 45 seconds for the three waves, so roughly three minutes for the whole
ladder, plus two end screens per run. The whole game is short by design, which suits a classroom
demonstration and a waiting room.

Skill range: there is no difficulty setting to pick, but the three waves act as one - four supplies in
55 seconds, then five in 50, then six in 45 - and the next wave opens only when the previous one is
cleared. The variables are memory and the clock, and the two decoys are the only traps. A first-time
player is expected to lose at least once to the TV.

Input: tap only. One large card target each, a PAUSE button at the top right of the board, a BACK
button on the level select, and Esc as a pause shortcut in the editor. No swipe, no drag, no tilt.

Feedback: the banner changes colour and text, a correct card flashes green, a wrong one tints red,
the score text punches once, a request-following pick floats a "+n" chip over the card, and seven
sounds carry the rest, including a tick under the last ten seconds. There are no haptics.

Reading time is the weakest part of this design. A wrong pick shows its reason for 1.8 seconds and
then the run ends; if the player misses the line, the reason is gone and there is no way to re-read
it before the next run.

## Gameplay Requirements Against the Module Minimum

| Minimum requirement | Where it is met |
|---|---|
| Title screen and instructions | `MainMenu.unity`, `Instructions.unity` and `LevelSelect.unity`, with `MainMenu.cs`, `InstructionsMenu.cs` and `LevelSelectMenu.cs` |
| Complete core loop and goal | Figure 1; `GameManager.cs`, `ItemShuffler.cs`, `CardPreview.cs`, `CardFlip.cs` |
| Mobile input and feedback | Single-tap card buttons, banner, tints, score punch, six sounds; no haptics |
| Win, loss, scoring, progression | Win screen, time-up screen and wrong-pick end; three levels with per-level bests, unlocks and a top-five board |
| Pause or settings | PAUSE button, Esc, and an automatic pause when the app is backgrounded. No settings screen |
| Restart or retry | NEXT, RETRY and MENU on every end screen; the pause overlay also carries MAIN MENU |
| Credits and acknowledgements | Missing. There is no credits screen and no licence file, and two assets have no recorded licence |
| Player-data component | The local best score, the per-level bests, the unlock state and the top-five board, described in PT5. There is no profile and no online leaderboard |
| Error handling, installable build | All three ways a run can end are handled; the APK is the 27 September build |

Two rows are weak on purpose: the credits row is a real gap, and the player-data row is smaller than
the module's wording suggests.

## Data Inventory

Checked against the source. The game contains no HTTP client, no device identifier, no analytics, no
location code and no file I/O. There is no custom Android manifest, so the build requests no
permission.

| Data item | Origin | Stored | Who can access | Deleted or reset |
|---|---|---|---|---|
| Best score, per-level bests, unlock state | The end of a run | `PlayerPrefs`, keys `TR_BestScore`, `TR_LevelBest_n`, `TR_UnlockedLevel` | Anyone using the device; shown on the end screen, the level select and the scoreboard | Main menu RESET clears the scores; only wiping the app's data clears the unlocks |
| Top-five board | The end of a run | `PlayerPrefs`, key `TR_Scoreboard` | Anyone using the device; shown on the scoreboard overlay | Main menu RESET |
| Current score, supplies, combo, clock | Gameplay | Memory only | This device | RETRY or NEXT, which reload the scene |
| Card states, locks and picks | Gameplay | Memory only | This device | RESTART, or the next run |
| Card names and reasons | Scene objects | In the build | Anyone who opens the build | Not editable at runtime |

Nothing is transmitted, so there is no server-side copy and no third party with access. What survives
the process is a handful of PlayerPrefs keys: an integer per level, the unlock state, the level last
chosen, the overall best, and one string holding the board.

## Data-Flow Diagram

![Figure 2. Data flow for the local progress record - per-level bests, the unlock state and the top-five board - which is everything the game writes to the device.](Figures/fig2_data_flow.png)

## Identity Model Decision

**Chosen:** no identity at all. No account, no name, no token, no device identifier. The player is
whoever is holding the phone, and the record belongs to the phone.

**Why:** the game collects nothing that needs an account, and an account would create personal data
that would then have to be stored, protected and erased. The offline single-player design avoids the
whole question, and the record is small enough that losing it costs nothing.

**The cost:** no score can be attributed to a person. Two people sharing a phone share one board and one
set of unlocks, the entries can be edited by anyone with access to the app's data, and there is no way
to tell whose run it was. PT5 records this as SEC-01 and SEC-04, accepted rather than defended
against, because the score has no value to anyone else.

**What it would take to change:** a name field stored beside the score, and a per-name board instead of
one shared list. That is a real feature rather than a rename, and it would start collecting personal
data, which would then need a way to be erased. It is not planned for this module.

## Integration Plan

Keep: the five scenes, the one manager per scene, the PlayerPrefs record, the tap-only input and the
offline design.

Completed after the build: the Week 15 end-screen fix, which stops the screen reporting TIME: 1 on a
run whose clock reached zero; the Week 16 HUD change, which stops the HUD building three strings every
frame; and the Week 17 feature freeze, which stopped new features so the documents could match the
game. Since then the source has also gained the three-wave ladder, the level select scene, the
scoreboard with a RESET, the supply-request combo, score pop-ups, the clock tick and the cut-out card
faces. None of that is in the 27 September APK.

Not planned: a cloud leaderboard, which needs a service and a decision about player identity; an
account system, for the reason given above; and ads or analytics, which the game does not want.

## Risks

| Risk | Effect | Response |
|---|---|---|
| The APK in the week folders is older than the code | A marker who installs it sees the September game, not the fixed one | Stated in every document from Week 14 onward. A build of the current source is attached to the v1.0 release on GitHub |
| One wrong card ends the run | A single mistake costs the whole attempt, which is harsh for a first-time player | Open. The 1.8-second reason is the only mitigation |
| The theme is carried by rules more than art | A weaker theme score in a presentation | Open. The art, the voice and a briefing screen are not built |
| No device test | Touch timing, thermals and real frame time are unknown | Open. Every measurement in this submission is editor play mode |
| No credits screen and no licence file | Two assets have no recorded licence | Open. Recorded as a gap in PT5 and in the Week 17 documentation |
| The eight cards are hand-duplicated scene objects | Adding a supply means duplicating a card and filling three fields | Open. A card prefab and an item list asset would fix it |

## AI and Assistance Disclosure

Sources used: `Assets/Scripts` (eleven scripts), the five scene files, `ProjectSettings.asset` and the
Week 15 test logs named in PT5.

An AI assistant (Aura, running inside the Unity editor) drafted this analysis on 5 December 2026 from
the project as it stands. It invented no participant, observation, measurement or personal experience;
the target-player description is the intended player, and no tester results are reported because none
were collected. Work that was not done is stated as not done. The student is responsible for checking
this document and must be able to explain it without assistance.
