# Complete Thematic Mobile Game Demonstration and Defense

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

## Final Version

| Item | Value |
|---|---|
| Game title | Typhoon Ready |
| Theme | Disaster preparedness: pack a typhoon survival kit before landfall |
| Student | Dan Rainer P. Lebii, BSIT 4A |
| Engine | Unity 6000.6.2f1, C#, URP 17.6.0, Input System 1.20.0 |
| Platforms | Android (primary), portrait, minSdk 26, arm64 |
| Repository | https://github.com/danrainer04/TyphoonReady |
| Branch and tag | main, tagged v1.0 (89b06c7) |
| Commit ID | 89b06c7, the commit tagged v1.0; the APK was built from 9a3b2fc6d15e6d4b6cbf651ecf5e0b5b836521d1 |
| Version and build | 1.0, Android version code 1 |
| Build | Danrainer_Lebii_PA2.apk, 41,289,245 bytes, debug-signed, arm64, built 27 September 2026 |
| Build SHA-256 | c305f50df9962851050ab3724cd7f8f8d4dc01b895af75f074583fd306fef562 |

The build in this folder is the same file that shipped with Weeks 14 to 17. It is dated 27
September 2026 and it therefore predates the Week 15 time-up fix and the Week 16 HUD change, along
with everything else listed below.

A build of the current source does exist. `TyphoonReady_v1.0.apk` was made on 14 December 2026 from
commit 89b06c7 with Unity 6000.6.2f1 - 63,207,274 bytes, IL2CPP, arm64-v8a, minSdk 26, package
`com.DefaultCompany.TyphoonReady`, debug-signed, SHA-256
`82D9FE8933F84E7FB74827607ED6FBDDF4ECC5F28410DFD90DCC7BAFD045150B` - and is attached to the v1.0
release on GitHub rather than committed here, because the repository ignores `*.apk`. It contains
the ladder, the level select, the scoreboard and the combo. It has not been installed on a phone,
which is the check this package still cannot show.

It also predates everything the game has gained on top of the base loop: the three-level ladder
(STORM WATCH 55 s / 4 supplies, EVACUATION 50 s / 5, LANDFALL 45 s / 6), the level select scene, the
local top-five scoreboard with its RESET, the NEXT button, the supply-request combo bonus,
and the cut-out card faces. An installed copy plays one 45-second round and nothing else.

All screenshots in this submission were re-captured in editor play mode on 13 December 2026 from
the current source, so the pictures show the current UI. They are not captures of the APK, and the
documents say so where the two differ.

## Package Contents

- `Danrainer_Lebii_PA2.apk`: the build to install and demonstrate.
- `Danrainer_Lebii_PA2.pdf`: this index.
- `Danrainer_Lebii_PA2_Technical_Report.pdf`: origin, theme, architecture, scripts, data flow, security, testing and performance.
- `Danrainer_Lebii_PA2_User_Guide.pdf`: what the player needs and how to play.
- `Danrainer_Lebii_PA2_Evidence_Portfolio.pdf`: which weekly folder shows which claim.
- `Danrainer_Lebii_PA2_Presentation.pptx`: eleven slides for the demonstration.
- `Danrainer_Lebii_PA2_Originality_Declaration.pdf`: signed before submission.
- `Danrainer_Lebii_Week18_Reflection.pdf`: self-assessment and reflection.

Every document is also supplied as Markdown beside the PDF.

## Pre-Submission Checklist

| Item | Status |
|---|---|
| Repository commit recorded | Yes. The project is committed as 89b06c7 on main and tagged v1.0; the APK in this folder was built from 9a3b2fc |
| Installable build | Present. The 27 September APK in this folder predates the Week 15 and Week 16 fixes and has no levels or scoreboard; the current build, `TyphoonReady_v1.0.apk` of 14 December 2026, is attached to the v1.0 release |
| Documentation and evidence index | Done, with paths into Weeks 14 to 17 |
| Credits, licences and disclosure records | Partly. AI use is disclosed; the GomePixel font and the art have no recorded licence |
| Presentation | Done, eleven slides, no speaker script |
| Physical phone test | Not done |
| Participant playtesting | Not done. There are no per-tester records |
| Signed originality declaration | Sign before submitting |
| Week 18 reflection | Included; AI-drafted and disclosed in it |
| E3 examination and individual defense | The student handles this in person, without AI |

## Demonstration Sequence

1. Install this APK. Do not replace it with another build.
2. Show the title screen and How to Play.
3. Press PLAY. Eight cards are dealt and revealed for two seconds, then they close.
4. Turn over the supplies from memory: water, food, the flashlight, the first aid kit, the power
   bank and the radio. Read the one-line reason each card gives when it turns.
5. Press PAUSE mid-run, show PAUSED and CONTINUE PLAYING?, then press CONTINUE.
6. Show one ending by choosing the toy or the TV: the card turns red, states why it is useless in
   an evacuation, and the run ends on TRY AGAIN! with MENU and RETRY below it.
7. Restart and complete the kit to show the win screen, the two-points-a-second time bonus and the
   saved score.
8. Show MENU and RETRY at the end of a run, then open the project from source in Unity and press
   Play.

**From the APK, that is the whole game**: one 45-second round, a single best score, and a title
screen with PLAY and HOW TO PLAY only.

**From source, continue like this** and the current build is what the audience sees:

9. On the title screen, show SCOREBOARD: the five best runs, each with its score and the level it
   was set on, and RESET, whose label flashes CLEARED.
10. Press PLAY to open the level select. Level 1 is open; show that levels 2 and 3 carry the LOCKED
    badge and cannot be chosen until the rung below is cleared, and that a rung you have scored on
    shows BEST with its score.
11. Start level 1 (STORM WATCH, 55 s, 4 supplies). Point at the request bar - `PACK THE FLASHLIGHT` -
    and explain that following it pays a growing combo bonus of +5 up to +25.
12. Clear level 1 to show LEVEL 1 CLEARED! with the time bonus, then press NEXT to show the
    ladder advancing and level 2 unlocking on the level select.

## Repository

| Item | Value |
|---|---|
| Link | https://github.com/danrainer04/TyphoonReady |
| Branch | main |
| Commit | 89b06c7 on main; the APK was built from 9a3b2fc6d15e6d4b6cbf651ecf5e0b5b836521d1 |
| Final tag | v1.0, annotated, on 89b06c7 |
| Version | 1.0 |

To run the game from source: open the folder in Unity 6000.6.2f1, open
`Assets/Scenes/MainMenu.unity`, and press Play.

## AI and Assistance Disclosure

This index was drafted with AI assistance. The presentation was also drafted with AI assistance
and carries no speaker script. The work it points at is real work on this project: the documents
in Weeks 14 to 17 are the record of it.

An AI assistant (Aura, running inside the Unity editor) drafted this index on 6 December 2026 from
the project as it stands. It invented no participant, observation, measurement or personal
experience. Work that was not done is written down as not done, which is why the phone test and
the participant playtesting above are marked as not done. The student is responsible for checking
this document and must be able to explain it without assistance.
