# Week 18 Reflection

> **Revised 13 December 2026.** Three visual defects found in the end-of-round screens were fixed
> after this reflection was written, and the fixes are worth adding to the list of things the week
> taught: a Button with ColorTint on its own plate fades to alpha 0.5 when it is disabled, so the
> card plates went translucent at the end of a run; the opaque white card art left a white square
> behind each icon, which a flood-fill cutout removed; and the request bar at y 430 sat across the
> MENU/RETRY row at y 415 and looked like a transparent box. All three were only visible in a
> screenshot, not in the log.

| | |
|---|---|
| Student | Dan Rainer P. Lebii, BSIT 4A |
| Course | MOBILE DEV 002 Advanced Mobile Application Development |
| Instructor | Jayson S. Nacorda, MIT |
| University | University of La Salette, Inc. |
| Date | December 6, 2026; revised 13 December 2026 |
| Task | PA2 self-assessment and reflection |
| Game | Typhoon Ready, version 1.0 |
| Commit | 89b06c7 on main, tagged v1.0; the APK was built from 9a3b2fc |

---

## Project and Work Completed

Project identification: Typhoon Ready. Theme: disaster preparedness - a typhoon survival kit.
Week 18. Build version 1.0. Branch main. Commit ID: 89b06c7, tagged v1.0. The APK was built from
9a3b2fc6d15e6d4b6cbf651ecf5e0b5b836521d1 on 27 September 2026.

Work completed: the PA2 package, the technical report, the user guide, the evidence index, the
originality declaration, the presentation and this reflection. No gameplay rule changed after the
Week 17 freeze; the three visual defects named in the note above were fixed after this reflection
was written. The E3 examination and the individual defense are not part of this reflection.

## What is the strongest result in my completed game, and what evidence proves it?

The test suite and the defect it found. Sixty-two checks in nine areas ran against the game in
editor play mode, first with three failures and then with none, and one of those three failures was
a real defect: the clock reached zero on a frame where `Update()` had already returned, so the end
screen of a finished run read TIME: 1. `GameManager.TimeUp()` now refreshes the HUD itself before it
shows the end screen. The evidence is in Week_15, in `Evidence/test_logs_baseline_9a3b2fc/` and
`Evidence/test_logs_final/`, with one log per area and a summary file, and the two runs are the
same suite against the same project.

The second result is smaller but cleaner: the HUD refresh allocated 54 to 70 bytes per call and
now allocates nothing, measured over 10,000 calls, with 0.26 percent of pixels changed in the board
capture. Week_16 holds the raw files.

## Which technical decision would I change if I restarted the project?

Duplicating the eight cards by hand in the Gameplay scene. There is no card prefab and no item list
asset, so every card is its own object with its own sprite, display name and reason, and adding one
supply means duplicating an object and filling in three fields by hand. It cost me twice: when I
changed the teaching lines I edited eight objects, and I could not check the board's contents from
code, so the test suite had to read the scene rather than the data. A prefab plus a list of six
supplies and two decoys would have made the board data, and the tests would have been able to ask
the data whether the board was right.

I would also commit more than once. That is not a technical decision in the same sense, but it costs
the same kind of time: the repository held a single commit from 23 September, so nothing in the last
three months had a history I could point at. I fixed that on the last day - the project is committed
as 89b06c7 and tagged v1.0, so a marker has something to check out - but the weekly history inside
those three months was never written and cannot be recovered.

## What limitation is most important to acknowledge?

The build was older than the code, and nothing has run on a phone. The APK in this package is the
27 September build; the Week 15 time-up fix and the Week 16 HUD change are in the source and were
verified in editor play mode, and they are now in an installable file as well - `TyphoonReady_v1.0.apk`,
built on 14 December 2026 and attached to the v1.0 release - but the copy in this folder was not
rebuilt. What I had wrong for weeks was the reason: I said Android build support was not installed
on my machine. It was. I never checked, and I put that sentence in fifteen documents. Every
measurement in this package is still an editor measurement: touch latency, heat and real frame time
on a phone are unknown, and I should not pretend the editor numbers answer them.

## What did I learn about my own development process across Weeks 14 to 18?

That the documents became the record instead of the repository. Because the work stayed in the
working tree, each week's folder is where a change can be found: which test ran, what it found, what
I changed and what it cost. Git would have done that for free, and I only used it at the very end.

The second thing is about how much of the work was drafted with an assistant. The test suite, the
profiling harness, two of the fixes and most of the prose came that way. That is disclosed
everywhere in this package, and it moves the weight of the assessment onto the defense: I can
explain the `playerChoosingCard` flag, why the preview waits for the shuffler, and why the HUD
cache exists, because I ran them and read the results. Being able to explain the code is the part I
have to keep proving.

## Self-Assessment

Done well: the game is complete and playable from the menu to both endings, the nine-area suite is
written down with its logs, and every number in these documents can be traced to a file in Weeks 14
to 17.

Incomplete or weak: no phone test, no participant playtesting, the font and the art have no
recorded licence, and the cards are hand-duplicated. The single-commit problem is closed as of
the v1.0 tag, but it was closed at the deadline rather than built up week by week.

## Next Action

Install `TyphoonReady_v1.0.apk` on a phone and record one timed run of the demonstration sequence.
The repository and build half of this action is done: the project is committed as 89b06c7 and tagged
v1.0, and a build of it is attached to the v1.0 release. What is left is the phone itself - the
build has never been installed, so every performance claim in this package still rests on the editor.

## Disclosure and Declaration

An AI assistant (Aura, running inside the Unity editor) drafted this reflection at my request from
the project, the evidence folders and the submitted deliverables. It reports what those records
show. The code changes, the tests and the reports it refers to were also produced with that
assistant, as disclosed in the technical report and the originality declaration.

I confirm that this reflection describes my own development experience and that all assistance,
including AI assistance, has been disclosed.
