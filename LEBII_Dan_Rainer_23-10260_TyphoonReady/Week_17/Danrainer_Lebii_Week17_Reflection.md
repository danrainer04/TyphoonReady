# Week 17 Reflection

> **Revised 13 December 2026, and again on 14 December.** The release finding about the build was
> wrong, and it was wrong because I never checked it: Android build support is installed for this
> editor version. The week folders still carry the September build, but a build of the current
> source - with the three-level ladder, the level select, the scoreboard and the request combo -
> exists as `TyphoonReady_v1.0.apk`, attached to the v1.0 release on GitHub. What remains true is
> that it has never been installed on a phone.

| | |
|---|---|
| Game | Typhoon Ready |
| Theme | Disaster preparedness - a typhoon survival kit |
| Student | Dan Rainer P. Lebii, BSIT 4A |
| Course | MOBILE DEV 002 Advanced Mobile Application Development |
| Week | 17, final refinement and release candidate |
| Version | 1.0, commit 89b06c7, tagged v1.0; the APK was built from 9a3b2fc |
| Date | December 6, 2026; revised 13 December 2026 |

---

## What I Did This Week

I prepared the PT7 release package: the report, the technical documentation, the user guide and
the evidence index, and I reviewed the project as a release candidate rather than as a
work in progress. I made no gameplay change this week. The freeze was the point: after Week 16
the game is what it is, and the work is saying clearly what that is.

## What Changed When I Treated the Game as a Release Candidate Rather Than a Prototype?

Treating it as a release made me ask questions I had not asked while building it, and most of
them were about identity rather than features.

The project has a version number, 1.0, and an Android version code, 1. But it has no Android
package name of its own: the bundle identifier is defined for Standalone only, and the company
name is still the Unity default. I had never looked. A release is supposed to have a name the
device can see, and this one does not.

The repository had one commit, from 23 September, and no tag. Everything from Week 14 onward - the
scripts, the scenes, the project settings, all six submission folders - was sitting in the working
tree uncommitted, so the commit id I had been quoting all semester described a project that no
longer existed. That one I did fix: the whole project is now committed as 89b06c7 on main and
tagged v1.0, so a marker can check out the code these documents describe. A build of that source,
`TyphoonReady_v1.0.apk` of 14 December 2026, is attached to the v1.0 release. The package name is a
separate matter and is still missing.

Those two findings are worth more to me than a feature would have been, because neither would
have surfaced while I was still calling the game a prototype.

## Which Issue Was Hardest to Resolve Before Feature Freeze?

The hardest one is resolved, and what it exposed is worse than the problem itself. The APK is dated
27 September 2026 and predates the Week 15 time-up fix and the Week 16 HUD change, so the file a
marker would install is not the game these documents describe.

For weeks I explained that gap by saying Android build support was not installed for this editor
version. It is installed. One query against Unity's build API on 14 December returned true, and the
module, the SDK, the NDK and the OpenJDK were all there. The build took seven and a half minutes and
produced an installable file. So the reason the APK was stale was never the machine: I never asked
it to build, and then repeated an assumption across fifteen documents instead of checking it once.
That is the mistake worth carrying forward, not the module I thought was missing.

I could have written this week as if the build were current. The honest version is shorter and
worse: the source is correct, the build is old, and the machine cannot fix it today.

## What Evidence Shows That the Build Is Ready for Demonstration?

The evidence is real but it is all editor evidence, and I am not going to dress it up as more.

- The nine-area suite ran twice and made 62 checks. The baseline run had three failures and the
  final run had none.
- The rapid-input check issues 160 pick calls in a single frame and exactly one card flips,
  which is the double-tap case.
- The time-up check confirms the end screen now reads TIME: 0 rather than TIME: 1.
- The Week 16 profile shows the HUD refresh allocating 54 to 70 bytes a call before the change
  and 0 after, and the before and after board captures differ in 0.26 percent of pixels.

That is enough to demonstrate the game from source in front of a class. It is not enough to
claim the installed build behaves the same way, because it does not.

## Which Known Limitation Will I Disclose During the Defence?

The build, first, in plain words: the APK in the week folders is older than the code, a build of
the current source now exists and has never been installed on a phone, and for weeks I said the
machine could not build when it could.

Then the two that follow from it. There has never been a device test, so touch latency, heat and
real frame time on a phone are unknown; every number in my documents is from a desktop editor.
And there is no timed mock demonstration recorded, so the only evidence that the game holds up
in front of an audience is my own say-so.

I would rather say those three things at the start than be asked about them at the end.

## Self-Assessment

Done well: the paper trail. Every claim in the Week 17 documents points at a file, the evidence
folders are organised by week, and the places where I did not measure something are written down
as not measured. The optimisation work in Week 16 was honest about itself - the allocation result
is real and the frame-time difference is not claimed as an improvement.

Incomplete or weak: the release itself. No package name, no device run, no recorded demonstration,
and no credits screen, which means I cannot currently say where the font and the art came from. Two
items that were on this list when the week was written - the missing tag and the missing APK - were
closed on 13 and 14 December; the rest are still listed as known limitations rather than fixed.

## Next Action

Install `TyphoonReady_v1.0.apk` on a phone and run one timed demonstration against that build,
then record it. Setting the package name and the company name, and rebuilding, come before that
phone run so the file that gets installed is the one with a release identity on it. Nothing else on
the list matters until the file a marker installs is the file this documentation describes.

## Disclosure and Declaration

An AI assistant (Aura, running inside the Unity editor) drafted this reflection at my request,
from the project files and from the evidence in Weeks 14 to 17. It reports only what those
records show. The test suite, the profiling harness, the fixes described here and the documents
for Weeks 14 to 17 were all produced with the same assistant, and the student ran them.

I confirm that this reflection describes my own development experience, and that all assistance,
including AI assistance, has been disclosed.
