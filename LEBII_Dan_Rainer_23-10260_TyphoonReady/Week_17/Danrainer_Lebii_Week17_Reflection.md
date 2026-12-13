# Week 17 Reflection

> **Revised 13 December 2026.** The release findings in this reflection are unchanged and still
> true: the APK on disk is the September build. What changed afterwards is that the game gained a
> three-level ladder, a level select, a scoreboard and a request combo and was not rebuilt again,
> so the gap between the file and the code has widened rather than closed. Every screenshot in the
> package was re-captured from the current source on that date.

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
tagged v1.0, so a marker can check out the code these documents describe. The 27 September APK
still predates it. The package name is a separate matter and is still missing.

Those two findings are worth more to me than a feature would have been, because neither would
have surfaced while I was still calling the game a prototype.

## Which Issue Was Hardest to Resolve Before Feature Freeze?

The hardest one was not resolved. The APK is dated 27 September 2026. It predates the Week 15
time-up fix and the Week 16 HUD change, so the file a marker would install is not the game the
documents describe.

When I went to rebuild it I found the real reason it had never been rebuilt: Android build
support is not installed for this editor version on this machine. Only Windows standalone is
there. That is a five-minute install that should have happened in Week 14, and I did not notice
because the APK from September always opened and always worked.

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

The stale build, first, in plain words: the APK is older than the code, and here is why.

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

Incomplete or weak: the release itself. No tag, no package name, no rebuilt APK, no device run,
no recorded demonstration, and no credits screen, which means I cannot currently say where the
font and the art came from. Five of those are listed in the technical documentation as known
limitations rather than fixed.

## Next Action

Install Android build support for Unity 6000.6.2f1, set the package name and company name, rebuild
the APK, and install it on a phone. Then run one timed demonstration against that same build and
record it. Nothing else on the list matters until the file a marker installs is the file this
documentation describes.

## Disclosure and Declaration

An AI assistant (Aura, running inside the Unity editor) drafted this reflection at my request,
from the project files and from the evidence in Weeks 14 to 17. It reports only what those
records show. The test suite, the profiling harness, the fixes described here and the documents
for Weeks 14 to 17 were all produced with the same assistant, and the student ran them.

I confirm that this reflection describes my own development experience, and that all assistance,
including AI assistance, has been disclosed.
