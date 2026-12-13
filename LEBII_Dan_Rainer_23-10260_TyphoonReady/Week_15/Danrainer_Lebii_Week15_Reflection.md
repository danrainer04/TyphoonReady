# Week 15 Reflection

| | |
|---|---|
| Student | Dan Rainer P. Lebii, BSIT 4A |
| Course | MOBILE DEV 002 Advanced Mobile Application Development |
| Task | AS3 milestone |
| Build | `Danrainer_Lebii_AS3_Milestone.apk` |
| Engine | Unity 6000.6.2f1, URP 17.6.0, C# |
| Target | Android 8.0+ (minSdk 26), ARM64, portrait |
| Repository | https://github.com/danrainer04/TyphoonReady |
| Commit | `89b06c7` on main, tagged `v1.0`; the APK was built from `9a3b2fc` |
| Date | December 5, 2026 |

---

This week I stopped guessing whether the game worked and made it tell me.

I wrote a test harness that lives inside the game while it plays. It works through
nine areas in one sitting - the deal, a correct pick, pause, a burst of input, the
win, the best score, a restart, a wrong pick and the clock running out - and every
check writes a line into a log file of its own. Sixty-two checks in total, plus a
one-line summary per area.

The first run was not clean. Three checks failed, and only one of those was the
game's fault.

The real one was this: when the clock reached zero, the screen said **TIME: 1**.
It turns out `Update()` counts the clock down, notices it has hit zero, calls
`TimeUp()` and then returns - so it never reaches the `UpdateUI()` at the bottom of
the method, and the last number the player ever sees on a run is 1. On the time-up
screen it is impossible to notice; the headline says the time is up, so of course
the clock is empty. A screenshot showed it, and then a test proved it. One added
line in `TimeUp()` and the clock reads zero. That is a small bug, but it existed
because nothing ever checked it, and I would not have found it by playing.

The other two failures were mine, and they taught me something less comfortable:
an assertion can be wrong, and a wrong assertion looks exactly like a bug. I had
written "the clock starts at forty five" but the test read the clock five seconds
after the deal, by which time it correctly said forty. So the suite blamed the game
for something the suite had done. I changed the checks to test the rule
(`startingTime == 45`) and to accept a range on the HUD instead of an exact
reading. A test that fails because of how it was written is worse than no test,
because it sends you hunting for a problem that is not there.

I kept both runs: `test_logs_baseline_9a3b2fc` is the run before the fix and
`test_logs_final` is the run after it. Being able to put those two folders side by
side and see one red line become a green one is more convincing than any sentence
I could write about the game being finished.

The result I still find surprising is the rapid-input test. I fire the card pick
160 times in a single frame and exactly one card turns over - one supply, ten
points, nothing else moves, no errors. That is the shared "a card is being chosen"
flag doing its job, keeping the board consistent even when the input is nonsense.

The honest gap is still the device. All of this ran in the Unity editor at a
1920x1080 game view. The APK builds, but I have not put it on a phone for this
milestone, so I cannot say anything about touch latency or how it feels in the
hand. The next thing I do is install it and repeat these checks by hand.

If I had another week I would keep the suite in the project permanently and run it
on every build - a bug found by a log line is a bug I never have to hunt for on a
phone at eleven at night.
