# Player Profile and Local Record Component

> **Revised 13 December 2026.** The record component has been rewritten since this report was first
> drafted. The single best score is now `LevelProgress`: a best per level, the unlock state and a
> top-five scoreboard, with a RESET on the main menu. This version of the report describes that code,
> and the screenshots in `Evidence/` were re-captured from it on the same date.

| | |
|---|---|
| Game | Typhoon Ready |
| Theme | Disaster preparedness - a typhoon survival kit |
| Student | Dan Rainer P. Lebii, BSIT 4A |
| Course | MOBILE DEV 002 Advanced Mobile Application Development |
| Instructor | Jayson S. Nacorda, MIT |
| University | University of La Salette, Inc. |
| Task | PT5 |
| Date | December 5, 2026; revised 13 December 2026 |
| Build | `Danrainer_Lebii_PT5.apk`, 41,289,245 bytes, built 27 September 2026 |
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
| Build | Danrainer_Lebii_PT5.apk, 41,289,245 bytes, debug-signed, minSdk 26, ARM64, version 1.0, version code 1 |
| SHA-256 | c305f50df9962851050ab3724cd7f8f8d4dc01b895af75f074583fd306fef562 |

The APK in this folder was built on 27 September 2026 at 21:45, before the Week 15 end-screen fix,
the Week 16 HUD change and the level ladder, so it is not the current source. A build of the current
source was made on 14 December 2026 from commit 89b06c7 and is attached to the v1.0 release on
GitHub: `TyphoonReady_v1.0.apk`, 63,207,274 bytes, SHA-256
`82D9FE8933F84E7FB74827607ED6FBDDF4ECC5F28410DFD90DCC7BAFD045150B`. The six APKs in the week
folders are all the September file.

## Project Origin

Typhoon Ready is an individual project built for this module and for no competition. The project is
versioned on main. The APK was built from commit 9a3b2fc, dated 23 September 2026. The source as it
stands - the Week 15 end-screen fix, the Week 16 HUD change, the three-rung ladder, the level select
screen and the scoreboard - is committed as 89b06c7 and tagged v1.0, so the repository pins the source
as well as the build.

The game is a memory card game about packing a typhoon survival kit: eight cards, six supplies, two
decoys, a clock that shortens across three storm waves, and a one-line reason on every card, shown
the moment it turns over.

## Component Description

There is no player profile in this game and no online leaderboard - the module's wording names both.
Nothing identifies the player: no name, no account, no login, no token. What the game keeps is
progress: a best score per level, the deepest level unlocked, and a top-five board of finished runs.
That is the component this report documents, in `Assets/Scripts/LevelProgress.cs`.

**The record.** `LevelProgress` is a static class over `PlayerPrefs`, and it owns every key the game
writes:

| Key | Type | Holds |
|---|---|---|
| `TR_LevelBest_n`, n = 1 to 3 | int | the best score on level n |
| `TR_UnlockedLevel` | int | the deepest level the player may open |
| `TR_SelectedLevel` | int | the level the Gameplay scene will load |
| `TR_Scoreboard` | string | the top five runs, as `score,level|score,level|...` |
| `TR_BestScore` | int | the best score across every level |

**When it is written.** `CompleteLevel(level, score)` runs on a win: it raises the per-level best, it
unlocks the next level when the cleared level was the deepest unlocked one, and it submits the run to
the board. `RecordFailedRun(level, score)` runs on a wrong pick and on time up, and submits the score
only when it is above zero, so losing never unlocks anything. Both go through one private
`SubmitScore`, which sorts the board, trims it to five entries and calls `PlayerPrefs.Save()`.

**Where it is read.** Three places. The end-screen banner prints `LevelProgress.BestScore` beside the
level and the score, so the number a player sees after a run is the best across the ladder. The level
select scene prints `BestForLevel(n)` on each card and paints `LOCKED` over anything above
`UnlockedLevel`. The main menu's scoreboard overlay fills five `ScoreRow`s from `GetScoreboard()` and
shows a placeholder line while the board is empty.

**Reset.** `MainMenu.ResetScoreboard()` calls `LevelProgress.ClearScores()`, which deletes the board,
the overall best and every per-level best, then repaints the rows and flashes the footer label from
`CLEARED` back to `RESET` after 1.4 seconds of real time. Unlocks are deliberately kept, so clearing
the board never locks a level the player has already reached (SEC-02).

**What was not built, and why.** An online leaderboard needs a service, named players and a ranking
between them; this game is single-player, offline and anonymous, so the board is local and belongs to
the device. A profile needs something that identifies a person, and a name field would turn a game
that collects nothing into one that collects personal data. Both are recorded as absent rather than
described as present.

![Figure 1. Editor play mode, a cleared level 3. The banner prints the level, the score with its time bonus and BEST: n, and only MENU and RETRY appear because level 3 is the last one.](Figures/pt5_fig1_win.jpg)

![Figure 2. Editor play mode, the time-up end screen. A run that ends on the clock submits its score to the board, and the banner reports how many supplies were packed and the best score so far.](Figures/pt5_fig2_time_up.jpg)

## Secrets and Configuration Check

Checked on 5 December 2026 against the working tree.

- Search of `Assets/` for key-shaped strings - `api_key`, `apikey`, `secret`, `bearer`, a private-key
  block, GitHub `ghp_` and OpenAI-style `sk-` prefixes: 0 matches.
- Search for a keystore, `.jks`, `.pem`, `.key` or `.env` file under `Assets/` and `ProjectSettings/`:
  0 files.
- No custom `AndroidManifest.xml` exists, so no Android permission is requested, and no network code
  exists either: `UnityWebRequest`, `HttpClient`, `Socket`, `WebRequest` and `System.Net` appear 0
  times in `Assets/Scripts`.
- The APK is signed with the machine's debug keystore, which is held outside the repository.

There is no service credential to check for, because the game has no service.

## Test Results

Run in editor play mode on Unity 6000.6.2f1 at a 1920x1080 game view. The logs are in
`../Week_15/Evidence/test_logs_final/`. This report cites them rather than re-running them: the
harness that drove the suite was removed after the Week 15 run, and no new run was made while
preparing this document.

| ID | Check | Result |
|---|---|---|
| R1 | the saved best is at least this run | Pass |
| R2 | the banner shows the same best | Pass |
| R3 | the clock stops once the run is over | Pass |
| R4 | the score is sixty plus the time bonus | Pass |
| R5 | every card button is locked | Pass |
| R6 | the clock reads zero on the time-up screen | Pass |
| R7 | restart reloads the gameplay scene | Pass |
| R8 | the score is back to zero after a restart | Pass |
| R9 | a fresh board of eight was dealt after a restart | Pass |

R1 to R3 are the whole of `test_best_score.log`. R4 and R5 come from `test_win.log`, R6 from
`test_time_up.log`, and R7 to R9 from `test_restart.log`. They are nine of the sixty-two checks in
the nine-area suite that ran in Week 15 with zero failures; the other checks cover the board start,
the correct pick, pause, the wrong-pick end and rapid input, and are not repeated here.

The suite was written against the single-round build, so the rows above name what that build did. The
paths they exercise - a stored best read back, a banner that prints it, a board that locks at the end -
all still exist in `LevelProgress` and `GameManager`, but the ladder, the scoreboard and the in-game
reset are newer than any log in this submission and are verified only by running the build.

What this evidence does not cover: a full restart of the application on a device, and a second player
on the same device. Unity documents `PlayerPrefs` as persisting across sessions and R1 exercises the
same read-back path, but that is an argument from the code, not a measurement. Both gaps stay recorded.

## Module Test Conditions

| Condition | Evidence | Result |
|---|---|---|
| Successful access to the record | R1, R2, Figure 1 | Pass |
| First run, no stored value | Every key is read with a default - `GetInt(key, 0)` and `GetString(key, "")` - so a fresh install shows BEST: 0, an empty board and only level 1 open | Pass in code, not separately exercised |
| Invalid input | A hand-edited PlayerPrefs value is accepted; see SEC-01 | Not tested |
| Failed network access | Not applicable - the game makes no request | Not applicable |
| Sign-out or profile reset | No profile, but the scoreboard carries an in-game RESET; the unlock state survives it by design | Pass for the board; unlocks have no reset (SEC-02) |
| Recovery from interrupted communication | Not applicable - no session, no connection | Not applicable |
| Another player's record | Not applicable - one record for the device, no names (SEC-04) | Not applicable |

## Security Findings

| ID | Finding | Severity | Status |
|---|---|---|---|
| SEC-01 | The board, the per-level bests and the unlock state sit in PlayerPrefs with no validation. Anyone with access to the app's data, or a rooted device, can edit them. | Low | Accepted: a personal record with no value to anyone else |
| SEC-02 | The scoreboard has an in-game RESET, but it deliberately keeps the unlock state, so the levels a player has already reached can only be cleared by wiping the app's data. | Low | Partly closed: scores and bests reset, unlocks do not |
| SEC-03 | The Android identifier is not set. `companyName` is still `DefaultCompany` and `applicationIdentifier` is defined for Standalone only, so the package name is the default one. The APK is debug-signed. | Medium | Open. Unchanged in the 14 December build, which installs as `com.DefaultCompany.TyphoonReady` |
| SEC-04 | One board and one set of unlocks per device, not per player. Two people sharing a phone share the record, and no entry can be attributed. | Low | Accepted for a single-player game |

The accepted limits of a local-only game are the ones this report names: nothing here is protected,
and nothing here needs to be.

## Responsible-Development Record

### AI Tools

The nine-area test suite behind the logs cited above was written with an AI assistant and run by the
student in play mode. The Week 15 end-screen fix and the Week 16 HUD change were written with the
assistant in the editor, and the documents in Weeks 13 to 18 were drafted the same way.

### External Assets and Licences

| Asset | Source | Terms |
|---|---|---|
| Unity 6000.6.2f1, URP 17.6.0, Input System 1.20.0, TextMesh Pro | Unity Technologies | Unity and package terms |
| TextMesh Pro examples and extras | Unity Technologies | Shipped with the package |
| GomePixel font (`Assets/Fonts`) | Not recorded in the repository | Not recorded. This is a gap: the licence has to be confirmed before release |
| Item sprites, background art, rain video | Supplied with the project | Not recorded in the repository. A gap for the same reason |
| Card flip, collect, wrong, win and lose sounds, and the button click | Generated for this project with an AI audio tool | No third-party asset is included |

The project carries no credits screen and no licence file. Both are listed as gaps rather than
quietly omitted.

### Original Audio

The six effects - card flip, collect, wrong, win, lose and one click shared by every button - were
generated for this project with an AI audio tool. No sample library and no third-party audio asset is
shipped. The generation prompts are not recorded, so the sounds cannot be regenerated from a recipe.

### Record Corrections

Two corrections are on file and both belong to their own weeks: the Week 15 fix for an end screen
that read TIME: 1 on a run whose clock had reached zero, and the Week 16 replacement of the per-frame
HUD string work. No correction to an earlier record was needed for this report.

### Repository

Link: https://github.com/danrainer04/TyphoonReady

Commit ID: 89b06c7, tagged v1.0. The APK that ships with this submission was built from
9a3b2fc6d15e6d4b6cbf651ecf5e0b5b836521d1 on 23 September 2026.

The fixes described above are committed as 89b06c7 and pinned by the v1.0 tag, so a reader who clones
the repository and checks out v1.0 gets the source these documents describe. That source is newer than
the 27 September APK, which still carries the September state of the project.

## AI and Assistance Disclosure

The checks in this report were run by the earlier harnesses named in the table, and their logs are
included in the Week 15 evidence folder so they can be checked. The secrets scan and the source
searches were run while this document was prepared, on 5 December 2026.

An AI assistant (Aura, running inside the Unity editor) drafted this report from the project as it
stands, from the Week 15 logs and from the tracked scene files. It invented no participant,
observation, measurement or personal experience. Work that was not done is stated as not done. The
student is responsible for checking this document and must be able to explain it without assistance.
