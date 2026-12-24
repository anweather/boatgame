# D66. Everything new is the game, for everybody (2026-12-23)

**Status:** Accepted (the user, 2026-12-23, 17:55, asked what their friends should get in the next version: "Everything new").

- **Decision:**
  - **A player's build started with nothing typed has every new part on:** the parts `-all-new` turned on until now (`AllNew.Parts`),
    from the island one wakes on to the old song, beside the looks of the sky and the sea (D65).
  - **`-not` and a name leaves one out,** several by several names (`-not beach talk`). **`-nothing-new` is the game of before:** no new
    part but those typed by name. The looks stay as D65 has them; `-not all-looks` takes them away too. Both words are for the tools,
    for finding a fault and for a machine that chokes, and are no setting in the menu.
  - **The combed high clouds are one of the looks now** (the user, the same evening, after they were drawn anew, #1491, #1518).
  - **The slow sun goes at a third of its pace near the line** (the user, the same evening): some seventy seconds for the sun to set.
- **Not with it, each still by its own switch:**

  | What | Switch | Why it stays off |
  |---|---|---|
  | a fire made on a beach; hurrying with a friend ashore | `-beach-fire`, `-hurry-ashore` | tries of #1662, never on the list the user was shown |
  | sounds of the second and third making | `-sound-2`, `-sound-3` | the user's ear has not chosen between them |
  | chances dealt in turn; a rarer glow on the mast | `-chance-bag`, `-glow-held` | tries that change how often luck strikes, not judged |
  | storms in a line; a sea that drifts | `-storm-line`, `-sea-drift` | they change the weather and the crossing for everybody, not judged |
  | a forked lightning bolt; how open the ground is to the sky; teal water below | `-bolt-forked`, `-sky-openness`, `-under-teal` | not judged; the clear water (`-under-clear`) took the last one's place |
  | the fish's tail by its push | `-fish-flick` | not judged |
  | the second village made again | `-near-village-made` | another way to lay the one that is on |
  | one body for walking, in the water and aboard, moved by one rule | `-one-body` | a new making of how one moves (#1667's branch): it must feel the same in the hand before it may take over |
  | a ship lying to her stone when her crew is overboard | `-a-ship-that-stops` | #1693, for the user to say |
  | a town, a start in it, the start by the Evening Door | `-town`, `-town-start`, `-door-start` | they say where one begins, for a look at a place |
- **Why:** the user's friends should get what was made for them, and nobody can be asked to type a switch.
- **What follows:**
  - **Where no word means the new game and where it does not:** only a player's build (`AllNew.TheNormalGame`). The Editor, its tests and
    tools, the core's tests and the benches read the same switches and have the game of before unless `-all-new` is typed: some hundreds of
    them were made on it, and what is laid into the scene must not hang on it.
  - **A tool that starts the build says which game it wants** or is refused (`playing` in `tools/lib/machine.mjs`). All that compare with
    what was, the scripted runs, the two-player runs, the golden views, the frame rates, say `-nothing-new`; the guard that starts the
    build as a player does says `-all-new`. `--game -all-new`, or `BOAT_GAME_ARGS`, makes any of them play the new game.
  - **Two friends** are compared by what their games have, not by what they typed. "Start again like your friend's" starts a game with
    `-nothing-new` and the friend's parts by name, so nothing is added to them.
  - A game that starts itself again (a new game, a stale picture library) hands on its words and stays the game it was.
- **Reopen if:** the round in Unity finds a part that spoils the first hour: it is taken out of `AllNew.Parts`, and out of the notes.
