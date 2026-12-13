# Week 14 Reflection

> **Revised 13 December 2026.** The verdict below - the rules were right and the game said nothing
> when you picked a card - is what Week 14 fixed. The follow-up problem, that a game with correct
> feedback can still be boring once you have memorised the board, was answered later with the
> three-level ladder, the level select, the scoreboard and the supply-request combo. The body of
> the reflection stands as it was written; an afterword at the end records what happened to the
> two things it says it wanted next.

| | |
|---|---|
| Student | Dan Rainer P. Lebii, BSIT 4A |
| Course | MOBILE DEV 002 Advanced Mobile Application Development |
| Task | PT6 |
| Build | `Danrainer_Lebii_PT6.apk`, 41,289,245 bytes, built 27 September 2026, debug-signed |
| Engine | Unity 6000.6.2f1, URP 17.6.0, C# |
| Target | Android 8.0+ (minSdk 26), ARM64, portrait |
| Repository | https://github.com/danrainer04/TyphoonReady |
| Commit | `89b06c7` on main, tagged `v1.0`; the APK was built from `9a3b2fc` |
| Date | December 5, 2026; revised 13 December 2026 |

---

This week I finished turning Typhoon Ready from a working card game into something
that actually teaches. The rules were already in place - eight cards, six real
supplies, 45 seconds - but the game said nothing when you picked a card. You
either got a point or you lost, and you never learned why.

The change I am happiest with is the teaching banner. Every card now carries a
name and one short reason, and the reason appears the moment the card turns over:
"WATER - 3 days per person", "TV - the power is already out". It costs almost
nothing to run and it turns a memory test into a short lesson. If a player only
ever plays once, they still leave knowing why a power bank belongs in a go bag.

The hardest part was not the scoring, it was the timing. Two bugs taught me the
most. The first was the card lock: when the timer ran out, the result screen
appeared but the cards underneath were still clickable, because the list of card
buttons on the game manager had been left empty in the Inspector. Nothing crashed,
so it was easy to miss - the game just quietly ignored its own rule. I now rebuild
that list at runtime if it is empty, and I lock the cards a second time through
the cards themselves, so a single missing reference cannot break the end of a run.

The second was pause. I had set the pause to stop the clock with
`Time.timeScale = 0`, which also freezes every `WaitForSeconds` coroutine in the
scene. That meant pausing during the opening preview paused the preview too, and
the player could look at the cards for as long as they liked before starting. The
fix was to stop guessing how long the deal takes: the shuffler now reports when
the last card has landed and the preview waits for that signal instead of a
hard-coded delay.

The other lesson was about the screen. I had built the board at a fixed
1080x1920, which looked right on my phone and fell apart anywhere else - at a
landscape window half the cards were off-screen and the banner was clipped. I
added a small component that scales the whole board as one piece to fit whatever
the device reports, and locked the app to portrait. It is not a responsive layout
in the proper sense, but for a game that is meant to be read as one page, scaling
the page is the honest solution.

Taking the screenshots for the evidence turned out to be a useful test of its own.
Rendering each screen at exactly 1080x1920 showed me that the win headline was
sitting on top of the result banner - the rectangles were 16 px apart, but the
text is drawn much taller than its box, so the letters collided. I would not have
noticed that by playing on a phone at a glance.

Next week I want to move the item list out of the scene and into a data asset, so
adding a new supply does not mean duplicating a card by hand, and I want to try
replacing the instant loss on a wrong card with a time penalty so the game is less
punishing to learn.

## Afterword (13 December 2026)

Neither of those two things happened as written, and it is worth being plain about it.

The item list is still in the scene. The eight cards are still hand-made objects on the
board, there is still no card prefab, and each card still carries its own name and reason
string. What I built instead was `LevelProgress`, a static class that holds the level
ladder, the unlock state and the scores, so the *rules* came out of a scene object. The
supply data did not come with them: adding a seventh supply would still mean duplicating a
card by hand.

The instant loss is also still instant. `GameManager.CollectWrongItem` sets `gameOver` and
ends the round; there is no time penalty to absorb the mistake. What made a wrong card
survivable in practice was structure rather than a rule change: three short waves, so a
lost run costs about a minute instead of the whole session, and a combo that rewards
following the requested supply instead of clicking every card on the board.

The other thing that changed is the evidence. The screenshots in `Week_14/Evidence` were
re-captured on 13 December 2026 from the current source, so they show the three waves
rather than the single round this reflection describes. `Danrainer_Lebii_PT6.md` keeps the
record of what that build was and lists what has been added since.
