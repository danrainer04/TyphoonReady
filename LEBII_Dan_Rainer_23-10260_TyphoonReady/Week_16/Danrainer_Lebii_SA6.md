# SA6 - Profiling and one measured fix, Typhoon Ready

> **Update, 13 December 2026.** Every number in this report was measured in Week 16 against
> the Week 16 build, with a temporary harness that no longer exists, so nothing here has been
> re-measured and nothing here is presented as a measurement of the current build. What is
> unchanged is the finding: `GameManager.UpdateUI()` still compares what it is about to show
> against what is already shown, and still allocates nothing per refresh.

| | |
|---|---|
| Student | Dan Rainer P. Lebii, BSIT 4A |
| Course | MOBILE DEV 002 Advanced Mobile Application Development |
| Task | SA6 performance analysis |
| Build | `Danrainer_Lebii_AS3.apk` |
| Engine | Unity 6000.6.2f1, URP 17.6.0, C# |
| Target | Android 8.0+ (minSdk 26), ARM64, portrait |
| Repository | https://github.com/danrainer04/TyphoonReady |
| Date | December 5, 2026 |

---

## 1. What was measured

The board screen - the only screen where the player spends any time and the only one
with per-frame game code running - was measured twice with the same harness: once
against the build as it stood, and once after one change. Nothing else was altered
between the two passes.

Two things are reported, because they answer different questions:

- **Whole-frame cost.** Nine hundred consecutive frames per run, three runs per pass,
  recording frame time and heap growth. This says what the player's device would feel.
- **The cost of the one code path that was changed.** Ten thousand calls of the HUD
  refresh in a single frame, recording time and bytes allocated. This says what the
  change actually did, separately from everything else the editor does per frame.

The second measurement exists because the first one could not answer the question. See
section 5.

## 2. Method

A temporary script (`AuraWeek16Profile.cs`) is bootstrapped into the Gameplay scene on
load, waits five seconds for the deal and the opening preview to finish, then runs the
measurements and writes the evidence files itself. It is not part of the game and was
removed from the project afterwards.

- Frame timing comes from `Time.unscaledDeltaTime` sampled after `WaitForEndOfFrame`,
  so paused time is not involved and each sample is one complete frame.
- Heap growth comes from `GC.GetTotalMemory(false)` sampled once per frame; the delta
  between consecutive frames is that frame's allocation.
- The HUD benchmark calls the private `GameManager.UpdateUI()` through reflection while
  score, supplies and clock stay unchanged, which is the normal state 59 frames out of
  60.
- The editor's game view is not vsynced, so frames arrive at roughly 800 per second
  rather than at a phone's 60. Percentiles are therefore **per frame**, not per second,
  and they are comparable between the two passes but not to a phone.

## 3. Before

Three runs of 900 frames, `Evidence/raw_profile_csv/baseline_run*.csv`:

| Run | Mean frame | p95 | Worst frame | Heap allocated |
|---|---|---|---|---|
| baseline_run1 | 1.251 ms | 1.518 ms | 7.053 ms | 3552 KB |
| baseline_run2 | 1.417 ms | 1.812 ms | 18.653 ms | 3432 KB |
| baseline_run3 | 1.381 ms | 1.774 ms | 9.231 ms | 3396 KB |
| **average** | **1.350 ms** | **1.701 ms** | - | 3460 KB |

The frame-by-frame timeline is `Evidence/E1_frame_timeline.txt`.

## 4. What the profile showed

The board is cheap. A mean of 1.35 ms a frame is about 1.5 milliseconds of CPU work for
a screen with eight cards, three HUD labels, a banner and a pause overlay, and the
occasional 7 to 18 ms spike is a heap collection, not a hitch in the game logic.

The heap growth of about 4.7 KB per frame is **not** the game. It is the editor: the
game view, the inspector and the profiling hooks all allocate on every frame they draw,
and at 800 frames a second that adds up fast - the timeline shows the heap filling and
being collected twice within a single run. Against that noise, anything the game's own
scripts allocate is invisible, which is exactly what happened on the first pass: the
numbers before and after the change could not be told apart.

So the profile was narrowed to the one thing in this build that allocates on purpose,
every frame, in code I wrote: `GameManager.UpdateUI()`.

```csharp
void UpdateUI()
{
    if (scoreText != null)
        scoreText.text = "SCORE: " + score;

    if (suppliesText != null)
        suppliesText.text = "SUPPLIES: " + supplies + "/" + targetSupplies;

    if (timeText != null)
    {
        timeText.text = "TIME: " + Mathf.CeilToInt(timeRemaining);
        timeText.color = timeRemaining <= lowTimeThreshold ? UrgentColor : timerBaseColor;
    }
}
```

This runs from `Update()`, so sixty times a second. Each call builds three new strings -
`"SCORE: 0"`, `"SUPPLIES: 0/6"`, `"TIME: 44"` - and hands each one to a TextMeshPro
property that compares it with what is already there and throws it away. The score
changes maybe six times a run. The clock changes once a second. The other fifty-nine
frames a second build strings that are identical to the ones already on screen, and pay
for the garbage collection of all of them.

The measured cost of one refresh, before the change, three reps of ten thousand calls:

| Rep | 10,000 calls | Per call | Bytes allocated | Bytes per call |
|---|---|---|---|---|
| 1 | 13.6 ms | 1360 ns | 548,864 | 54.9 |
| 2 | 11.6 ms | 1160 ns | 700,416 | 70.0 |
| 3 | 12.9 ms | 1289 ns | 536,576 | 53.7 |

## 5. The change

`GameManager` now remembers what the HUD is showing and only touches a text component
when the value behind it has actually changed.

```csharp
// What the HUD is currently showing, so a refresh that changes nothing
// costs nothing: no string is built and no text component is touched.
private int shownScore = int.MinValue;
private int shownSupplies = int.MinValue;
private int shownSeconds = int.MinValue;
private Color shownTimeColor = new Color(0f, 0f, 0f, 0f);

void UpdateUI()
{
    if (scoreText != null && score != shownScore)
    {
        shownScore = score;
        scoreText.text = "SCORE: " + score;
    }

    if (suppliesText != null && supplies != shownSupplies)
    {
        shownSupplies = supplies;
        suppliesText.text = "SUPPLIES: " + supplies + "/" + targetSupplies;
    }

    if (timeText != null)
    {
        int seconds = Mathf.CeilToInt(timeRemaining);

        if (seconds != shownSeconds)
        {
            shownSeconds = seconds;
            timeText.text = "TIME: " + seconds;
        }

        Color wanted = timeRemaining <= lowTimeThreshold ? UrgentColor : timerBaseColor;

        if (wanted != shownTimeColor)
        {
            shownTimeColor = wanted;
            timeText.color = wanted;
        }
    }
}
```

`int.MinValue` is the starting value so the first refresh after the scene loads always
draws, and the colour starts as transparent black so the timer's colour is applied on
that same first refresh.

## 6. After

The same benchmark, same conditions, `Evidence/E1_hud_refresh_bench.txt`:

| Rep | 10,000 calls | Per call | Bytes allocated | Bytes per call |
|---|---|---|---|---|
| 1 | 4.0 ms | 405 ns | 0 | 0.0 |
| 2 | 4.0 ms | 403 ns | 0 | 0.0 |
| 3 | 4.1 ms | 411 ns | 0 | 0.0 |

Three runs of 900 frames, `Evidence/raw_profile_csv/final_run*.csv`:

| Run | Mean frame | p95 | Worst frame | Heap allocated |
|---|---|---|---|---|
| final_run1 | 1.237 ms | 1.465 ms | 7.551 ms | 3720 KB |
| final_run2 | 1.235 ms | 1.454 ms | 7.478 ms | 3732 KB |
| final_run3 | 1.271 ms | 1.580 ms | 8.349 ms | 3676 KB |
| **average** | **1.248 ms** | **1.500 ms** | - | 3709 KB |

## 7. Verdict, including what is not claimed

**The allocation win is real and measured.** A refresh that changes nothing went from
54 to 70 bytes to zero. The three integers and the colour are compared for free, no
string is built, no text component is touched. On a phone at 60 frames a second this
removes about 3.3 KB of garbage a second, roughly 200 KB a minute, from a HUD whose
numbers change at most once a second.

**The frame-time win is not claimed.** The averages moved from 1.350 ms to 1.248 ms and
the p95 from 1.701 ms to 1.500 ms, and it is tempting to present that as a 7% gain, but
the benchmark says a refresh costs about 0.9 microseconds - 0.0009 ms - so the change
cannot explain a tenth of a millisecond per frame. The two sets of runs do not overlap,
which is why the tables are printed in full, but the honest reading is that the machine
was in a slightly different mood between the passes. The heap figure went *up* after
the change for the same reason: at 4.7 KB per frame of editor overhead, the HUD's
55 bytes are a rounding error, and the total swings by more between two runs of the same
pass than between the passes. What is attributable to the change is the per-refresh
number in section 6 and nothing else.

That is the useful result of the week. The game was already fast; the profile said so
in the first ten minutes and kept saying it. The one waste it did find was small, and
fixing it made the code simpler rather than the game faster.

## 8. Nothing else moved

A fix that removes work from the HUD could plausibly also stop the HUD from updating, so
the same run checked that it still does (`Evidence/hud_sanity_final.txt`):

```
PASS  the clock still ticks: TIME: 31 -> TIME: 29
PASS  a pick still moves the supply count: SUPPLIES: 1/6
PASS  and the score: SCORE: 10

ALL CHECKS PASSED
```

And the frame itself was captured before and after the change from an identical staged
board - all cards face down, score zero, supplies 0/6, clock forced to 45 - and differenced:

| | |
|---|---|
| `E2_frame_before_fix.png` | The staged frame, before the change |
| `E3_frame_after_fix.png` | The same frame, after the change |
| `E4_frame_difference.png` | Per-pixel difference, differences amplified |

5,440 of 2,073,600 pixels differ - 0.26% - no channel differs by more than 22 out of
255, and the average difference is 0.04. The image shows it plainly: the only marks are
the antialiasing edges of four card-back question marks, from text being re-rendered at
a marginally different subpixel position between two separate editor sessions. There is
no layout change, no colour change, no text change. That is the point of this kind of
work: the screen the player sees is identical, and what changed is what it cost.

## 9. What is still unmeasured

- **No device profile.** Every number here is from editor play mode. A phone at 60
  frames a second with a real GPU, real thermals and a real garbage collector behaves
  differently, and none of that has been measured. The APK builds and installs; the
  profiling has not been repeated on it.
- **No deep profile.** The Unity Profiler's hierarchy view was not captured, so there is
  no per-function breakdown of the 1.25 ms frame. Everything above is at the level of
  "the whole frame" and "this one method".
- **The busiest moments were not isolated.** The card deal, the flip animations and the
  win screen each cost more than an idle frame - animating a UI element rebuilds the
  canvas - but they last a fraction of a second and were not measured separately.

## 10. Evidence index

| File | Shows |
|---|---|
| `E1_frame_timeline.txt` | Frame-by-frame timeline of one run before and after |
| `E1_hud_refresh_bench.txt` | The HUD refresh benchmark, both passes |
| `E2_frame_before_fix.png` | Staged board frame before the change |
| `E3_frame_after_fix.png` | The same frame after the change |
| `E4_frame_difference.png` | The pixel difference between them |
| `hud_sanity_final.txt` | The HUD still updates after the change |
| `raw_profile_csv/baseline_run1..3.csv` | Three profiles before the change |
| `raw_profile_csv/final_run1..3.csv` | Three profiles after the change |
