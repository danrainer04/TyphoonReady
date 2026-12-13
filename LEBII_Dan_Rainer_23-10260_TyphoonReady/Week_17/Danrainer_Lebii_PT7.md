# Final Game Refinement and Release Candidate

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
| Build | Danrainer_Lebii_PT7.apk, 41,289,245 bytes, debug-signed, built 27 September 2026 |

---

## Release Identification

| Item | Value |
|---|---|
| Game title | Typhoon Ready |
| Theme | Disaster preparedness: pack a typhoon survival kit before landfall |
| Student | Dan Rainer P. Lebii, BSIT 4A |
| Engine | Unity 6000.6.2f1, C#, URP 17.6.0, Input System 1.20.0 |
| Platform | Android (primary), portrait, minSdk 26, arm64 |
| Repository | https://github.com/danrainer04/TyphoonReady |
| Branch and commit | main, 89b06c7, tagged v1.0 |
| Commit description | "Add level ladder, scoreboard, art pass and the Week 13-18 submission bundle", 13 December 2026 |
| Tags | v1.0, annotated, on 89b06c7 |
| Version and build | 1.0, Android version code 1 |
| Android package | Not set. The project defines a bundle identifier for Standalone only (com.DefaultCompany.2D-URP), so the build takes Unity's default name derived from the product name: `com.DefaultCompany.TyphoonReady`. |
| Build file | Danrainer_Lebii_PT7.apk, 41,289,245 bytes, debug-signed, arm64, built 27 September 2026 |
| Build SHA-256 | c305f50df9962851050ab3724cd7f8f8d4dc01b895af75f074583fd306fef562 |

The build in this folder is the same file that has shipped with Weeks 13, 14, 15, 16 and 18. It is
dated 27 September 2026. Section 5 and the known limitations in the technical documentation
explain what that means for this release.

## Package Contents

- `Danrainer_Lebii_PT7.apk`: the installable build.
- `Danrainer_Lebii_PT7.pdf`: this report.
- `Danrainer_Lebii_PT7_Technical_Documentation.pdf`: architecture, scripts, data flow, security, controls, testing and performance.
- `Danrainer_Lebii_PT7_User_Guide.pdf`: what the player needs and how to play.
- `Danrainer_Lebii_PT7_Evidence_Index.pdf`: where each claim is shown, with paths.
- `Danrainer_Lebii_Week17_Reflection.pdf`: self-assessment and reflection.

Each document is also supplied as Markdown beside the PDF.

## Theme Review

The mechanics still carry the theme, and they carry it with a lesson attached rather than a
label. The board is the survival kit: six of the eight cards are water, food, a flashlight, a
first aid kit, a power bank and a radio. Each one, when turned over, states in one line why it
belongs in the kit - water keeps for three days per person, the flashlight matters because the
power fails fast, the radio because warnings keep coming in. The two decoys, a toy and a TV,
explain why they are useless in an evacuation. The clock is the storm arriving: the player is
choosing what to grab, not what to read. Since this report was written the clock has become a
ladder of three arrivals - STORM WATCH at 55 seconds for four supplies, EVACUATION at 50 for five,
LANDFALL at 45 for six - so the theme now escalates with the player instead of being stated once.

The parts that are weaker are the same ones named in earlier weeks. There is no cultural or
local visual pass - the backgrounds are generic typhoon imagery - and the teaching lines are
text only, with no voice or sound cue behind them. The audio that exists is a flip, a collect,
a wrong buzz, a win sting, a lose sting, a click on every button and a tick once a second in the
last ten seconds.

## Feature-Freeze Checklist

| Item | Status |
|---|---|
| Core loop, menus, instructions, feedback | Complete |
| Progression, win and loss, restart | Complete |
| Pause and resume | Complete. There is no settings screen; volumes and accessibility options are not exposed. |
| Player data | Integrated. Scores and unlocked levels are kept in PlayerPrefs: a top-five scoreboard and a best score per level. There are no accounts and no online play. |
| Usability, testing and optimization work | Integrated. The nine-area test suite, the time-up fix and the HUD allocation cache are in the committed source, 89b06c7. |
| New features after freeze | None planned. Corrective changes only. |

## Release Findings

The readiness review this week found three things that a release candidate is supposed to be
free of. Two of them - the stale build and the untagged repository - were closed afterwards, on
13 and 14 December; the third is recorded as open.

1. The build was older than the code. The APK in the week folders is the 27 September build: it
   predates the Week 15 time-up fix, the Week 16 HUD cache, and the whole three-level ladder with
   its level select and scoreboard. That one is closed. Android build support turned out to be
   installed for this editor version, and a build of the current source was made on 14 December
   2026 - `TyphoonReady_v1.0.apk`, 63,207,274 bytes, IL2CPP, arm64-v8a, minSdk 26, debug-signed,
   SHA-256 `82D9FE8933F84E7FB74827607ED6FBDDF4ECC5F28410DFD90DCC7BAFD045150B` - attached to the
   v1.0 release on GitHub. What has not happened is the install: it has never been run on a phone.
2. There is no release identity on the device side. The project has no Android package name and
   `companyName` is still `DefaultCompany`, so the build shows Unity's default name
   (`com.DefaultCompany.TyphoonReady`) on the device. A
   release candidate should carry a name the device can see.
3. The repository did not identify this build. That one is now closed: the eleven scripts, the five
   scenes, the project settings and the six submission folders are committed as 89b06c7 on main, and
   that commit is tagged v1.0, so a grader can check out the exact source these documents describe.
   The 27 September APK predates that commit and was built from 9a3b2fc.

What was done this week is therefore documentation and review, not code: the technical
documentation, the user guide, the evidence index and this report. No gameplay change was made
after the freeze.

## Readiness Results

| Check | Result | Evidence |
|---|---|---|
| Installs from a clean state | Not verified on a device. A build of the current source exists (`TyphoonReady_v1.0.apk`, 14 December), but no install was recorded. | Nothing in this folder |
| Launches and shows the menu and instructions | Pass in editor play mode | Week_14: Evidence/E1_main_menu.png, E2_how_to_play.png |
| Completes the core loop | Pass in editor play mode | Week_15: Evidence/E3_editor_board_start.png, E4_editor_correct_pick.png, E6_editor_win_screen.png |
| Keeps the saved best score | Pass | Week_15: Evidence/test_logs_final/test_best_score.log |
| Stable under rapid input | Pass. 160 pick calls in one frame flip exactly one card. | Week_15: Evidence/test_logs_final/test_rapid_input.log |
| Automated tests | 62 checks in 9 areas, 0 failures on the final run | Week_15: Evidence/test_logs_final/summary.tsv |
| Clock reaches zero cleanly | Pass after the fix; the end screen reads TIME: 0 | Week_15: Evidence/test_logs_final/test_time_up.log |
| Frame cost in the editor | 1.25 ms mean, 1.50 ms p95 over 900 frames | Week_16: Evidence/E1_frame_timeline.txt |
| HUD refresh allocation | 0 bytes per refresh, down from 54-70 | Week_16: Evidence/E1_hud_refresh_bench.txt |
| Visuals unchanged by the optimization | 0.26 percent of pixels differ, largest channel delta 22 | Week_16: Evidence/E4_frame_difference.png |
| Installs and runs on a physical phone | Not done | Nothing in this folder |
| Timed mock demonstration | Not recorded | Nothing in this folder |

Conclusion: the game is ready to demonstrate in the editor from source, and the evidence for that
is in Weeks 14 to 16. A build of the current source now exists - `TyphoonReady_v1.0.apk`, 14
December 2026, attached to the v1.0 release - so the code can be installed as well as run. What is
still missing is the phone test: it has never been installed on a device, and no timed
demonstration has been recorded.

## Repository

| Item | Value |
|---|---|
| Link | https://github.com/danrainer04/TyphoonReady |
| Branch | main |
| Commit | 89b06c7 on main; the APK was built from 9a3b2fc6d15e6d4b6cbf651ecf5e0b5b836521d1 |
| Release tag | v1.0, annotated, on 89b06c7 |
| Version | 1.0 |

To run the game from source: open the folder in Unity 6000.6.2f1, open
`Assets/Scenes/MainMenu.unity`, and press Play.

## AI and Assistance Disclosure

This report was drafted with AI assistance. The work described in it was done, and the numbers
and file paths in it were read from the project and from the evidence folders it names; no
participant, observation or measurement was invented. Anything that was not done is written down
as not done, which is why the two readiness checks above are marked as not run.

An AI assistant (Aura, running inside the Unity editor) wrote the profiling harness, the nine-area
test suite and the documents for Weeks 14 to 17, and the student reviewed and ran them. The
student is responsible for checking this document and must be able to explain it without
assistance.
