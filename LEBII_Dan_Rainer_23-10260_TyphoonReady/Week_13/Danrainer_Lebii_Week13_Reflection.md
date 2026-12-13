# Week 13 Reflection

> **Revised 13 December 2026.** The recommendation this reflection ends on - that the saved score
> should be visible from the main menu - has been built: the menu carries a SCOREBOARD button, and the
> single integer is now a top-five board with a best per level and a RESET. The body has been brought
> in line with that build, and the screenshots cited in PT5 and SA5 were re-captured on the same date.

| | |
|---|---|
| Student | Dan Rainer P. Lebii, BSIT 4A |
| Course | MOBILE DEV 002 Advanced Mobile Application Development |
| Game | Typhoon Ready |
| Theme | Disaster preparedness - a typhoon survival kit |
| Week | 13 |
| Deliverables | SA5 and PT5 |
| Build | `Danrainer_Lebii_PT5.apk`, 41,289,245 bytes, built 27 September 2026 |
| Commit | `89b06c7` on main, tagged `v1.0`; the APK was built from `9a3b2fc` |
| Date | December 5, 2026; revised 13 December 2026 |

---

## Project and Work Completed

Project identification: Typhoon Ready. Theme: disaster preparedness - a typhoon survival kit. Week 13.
Repository: https://github.com/danrainer04/TyphoonReady, branch main, commit 89b06c7 tagged v1.0;
the APK was built from 9a3b2fc.

Work completed: SA5, the theme, player and integration analysis, and PT5, the player profile and local
record report.

One thing has to be said before the questions. These documents are dated 5 December 2026 and describe
the project as it is now, not as it was during the Week 13 session. Later changes are named only where
they affect what the documents say.

## What did I personally implement or analyze this week?

I used Typhoon Ready for this module. SA5 records its theme-to-mechanics argument, its data inventory,
its data-flow diagram and its identity decision. PT5 documents the progress record: the best score per
level, the unlock state and the top-five board.

The analysis found something I had not written down before: the game has no player profile and no
online leaderboard, so the component the module asks about is local progress and nothing more. I
traced it rather than assuming it, first to `SaveBest(int value)` in `GameManager.cs` and, after the
later rewrite, to `LevelProgress`, a static class over five PlayerPrefs keys. `CompleteLevel` raises a
per-level best, unlocks the next level and submits the run; `RecordFailedRun` submits a failed run
without unlocking anything; `GetScoreboard` returns the top five; `ClearScores` wipes the scores and
keeps the unlocks. Three call sites, one per end state. That is the whole component.

No game code was written this week. The work was reading the source, running the source searches, and
choosing what not to claim.

## Which security, data, or service decision was most difficult, and why?

The identity model, because the honest answer is that there is no model. The game asks for nothing: no
name, no account, no token, no device identifier. Choosing no identity means there is no personal data
to protect and nothing to erase, which is why the secrets check found nothing and why the Android
build requests no permission. The cost is that progress belongs to the phone, not to a person: two
people sharing a device share one board and one set of unlocks, and anyone with access to the app's
data can edit them.

I decided not to add a name field, because a name would turn a game that collects nothing into a game
that collects something, and then that something would need a way to be deleted. So PT5 records the gap
as a gap: the module's component is present in the honest offline form - a local board and a local
best - and the report says so instead of describing an online leaderboard that does not exist.

## What evidence changed or confirmed my integration decision?

Reading `GameManager.cs` confirmed it. The three call sites of `SaveBest` are the three end states, so
the record is written once per run and never during play, and the data inventory could stay at one
row. The Week 15 logs confirmed the part that matters for a record: the time-up test reports that the
clock reads zero on the end screen, which means a run that ends on the clock still writes a score
rather than a nonsense one, and the restart test reports that the score returns to zero while the
stored best survives.

One piece of evidence changed a sentence rather than a decision. The end screen shows the best score
and the main menu does not, so the record is visible only at the moment a run finishes. That is now
written down as a limitation, because a player cannot check their best before starting.

## What must I improve before usability testing?

Four things, and none of them needs new gameplay. The reason line on a wrong pick is on screen for 1.8
seconds and then the run ends, so a player who misses it cannot re-read it; that is the first thing to
fix, because the reason is the point of the game. The best score should be visible from the main menu.
The credits screen and the licence file are missing, and two assets have no recorded licence. And the
build a tester would install is from 27 September, so a usability test on this APK would test an older
game than the repository holds.

## Self-Assessment

**Done well:** the component was traced to its three call sites and one key instead of being guessed
at; the searches behind the secrets check returned nothing and the report says what was searched; the
data inventory is short because the game really does store one value, and the parts that do not apply
to an offline game are marked not applicable rather than filled in.

**Incomplete or weak:** there is no profile and no leaderboard, so the module's component exists only
as a single number. There is no in-game way to clear the record, the Android identifier is still the
default one, and the APK is debug-signed. Nothing was tested on a physical phone. There are no
per-tester records, so the target-player section describes an intended player and not an observed one.

## Next Action

Run the game on a phone once, and record one other person's result. The audit is not player evidence,
and the reason line's 1.8 seconds is the first thing that test should check.

## Disclosure and Declaration

An AI assistant (Aura, running inside the Unity editor) drafted this reflection at my request on 5
December 2026, from the project, from the Week 15 test logs and from the two documents submitted with
it. It reports what those records show. The code changes, the test suite and the documents it refers to
were also produced with the assistant, and the earlier weeks of this project disclose the same.

I confirm that this reflection describes my own development experience and that all assistance,
including AI assistance, has been disclosed.
