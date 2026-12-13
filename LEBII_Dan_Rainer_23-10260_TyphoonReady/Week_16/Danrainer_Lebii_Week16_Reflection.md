# Week 16 Reflection - measuring before changing

> **Update, 13 December 2026.** The measurements in this reflection were taken in Week 16 with a
> harness that is no longer in the project, so they are not re-taken. The method it argues for -
> measure the thing you are about to change, then check the change did not break what you can see -
> was used again for the Week 18 card-art and end-screen fixes.

| | |
|---|---|
| Student | Dan Rainer P. Lebii, BSIT 4A |
| Course | MOBILE DEV 002 Advanced Mobile Application Development |
| Task | AS3 final submission and SA6 |
| Build | `Danrainer_Lebii_AS3.apk` |
| Engine | Unity 6000.6.2f1, URP 17.6.0, C# |
| Target | Android 8.0+ (minSdk 26), ARM64, portrait |
| Repository | https://github.com/danrainer04/TyphoonReady |
| Commit | `89b06c7` on main, tagged `v1.0`; the APK was built from `9a3b2fc` |
| Date | December 5, 2026 |

---

I went into this week expecting to find something big. Typhoon Ready had never been
profiled, it draws a full-screen portrait UI with a lot of text, and every student
project I have seen that does that has a canvas rebuild problem somewhere. I set up a
harness that records frame time and heap growth for nine hundred frames, ran it three
times, and got... 1.35 milliseconds a frame. The game was already fast. The profile kept
saying so, in three separate runs, with no argument to make.

That was the first lesson of the week, and it was not the one I expected: profiling is
mostly a way of being told you are wrong. I had a list of things I was ready to optimise
and the measurements said none of them mattered.

The second thing I learned is why the measurements said that. The heap was filling at
about 4.7 KB a frame, which is enormous for a screen with eight cards - and it was not my
code at all. It was the editor: the game view, the inspector and the profiler hooks all
allocate while they render, and at eight hundred frames a second that piles up in under a
second. Anything my scripts did was a rounding error inside that noise, which meant the
whole-frame numbers could not answer the question I was asking. I had to measure the
thing I changed, on its own, ten thousand times in a row, to see it at all.

Once I did, there was exactly one waste to find, and it was in plain sight. The HUD
rebuilt three strings on every single frame to display a score that changes six times a
run and a clock that changes once a second. TextMeshPro then compared each new string
with the old one, found them equal, and threw the new one away. Fifty-five bytes of
garbage per frame, nine thousand nine hundred and forty times out of ten thousand, for
nothing. The fix is a handful of "is this different from what is on screen" checks, and
it takes the allocation to zero.

What I want to be careful about in writing this up is not to sell it as more than it is.
The frame averages did move, from 1.35 ms to 1.25 ms, and the p95 from 1.70 to 1.50, and
it would look good on a slide. But I measured a refresh at about 0.9 microseconds, and
0.9 microseconds cannot make a tenth of a millisecond disappear. That difference is the
machine being in a better mood, and if I claim it I am lying with real numbers, which is
worse than making them up. So the report says plainly: the allocation is the result, the
frame time is not.

The other habit I picked up this week is proving that a change did not break anything.
The Week 15 suite taught me that a fix can look right and be wrong - that is what the
TIME: 1 bug was. So after touching the HUD I checked that the clock still ticks, that a
pick still moves the supplies, and that the score still moves. Then I rendered the same
staged board before and after and subtracted one image from the other. Five thousand
four hundred pixels out of two million differ, none by more than 22 out of 255, and they
are the antialiasing edges of four card-back question marks. That image is the most
useful thing in the folder: it says the screen is identical and only the cost changed.

What I did not do is the part that matters most. Every number here comes from the editor
on a desktop. A phone at sixty frames a second, on a real GPU, with a real garbage
collector and a battery getting warm, is a different machine, and I have not measured it.
The APK builds and installs. The next thing I do is put it on the phone and profile it
there, because "it runs fine in the editor" is the sentence that precedes every
performance surprise I have ever had.
