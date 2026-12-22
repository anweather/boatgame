# D58. The game's sounds start from free recordings, held to a ground truth of real ones (2026-12-17)

**Status:** Accepted (the user, 2026-12-17, in their own words below). Written by the builder of T181. Builds on B05
(the sounds made from numbers), T179 (the first look beside real recordings), E1335, E1338 and E1348 (three rounds of
recipes, the first heard as wrong for its bubbles), D2 (almost no chance) and D22 (modules).

- **The problem:** every sound was made from numbers, tuned by eye against a few recordings, and judged by an ear that
  could only say a round was wrong after it was built. There was no measure of good and bad: the bubbly water of
  E1335 looked right in its numbers and sounded wrong. The user, 2026-12-17: "start from free recordings and use those
  as our component parts instead of trying to generate these from nothing ... we don't really have any sort of ground
  truth of what's good or what's bad ... figure out what the properties of that good thing are through some math or
  signal analysis ... then we can use that to iterate on good or bad."
- **Decision:**
  - **A ground truth first.** Each sound has a **real set**: five or more recordings of the real thing, public domain
    or CC0. A **fingerprint** (a few measures of a recording) is kept only as far as it is proved: each real
    recording left out lands with its own set, and the known bad (a loop, the same spectrum with no life, bubbles
    laid on, a round the user heard as wrong) land outside. A sound is judged by its distance from its set, scored
    with the recordings it was made from left out. The sets, the proof and the scores are made by
    `node tools/sound/sound.mjs ground`, `scoreall` (`docs/research/sound/T181.md`).
  - **Recordings are the parts.** A sound is made from pieces of real recordings, cut and screened by a tool, laid in
    one **bank** a sound, mixed into the loop the game plays by a plain mixer in the core (`PartsMixer`), seeded so
    it is the same every time (D2), each layer its own pieces, no piece soon again. Unity only loads the bank and
    hands it over. The made-from-numbers recipes stay as the fallback and for what no recording fits.
  - **Only public domain or CC0** goes into the game; every recording used is named in one file,
    `unity/Assets/Resources/SoundParts/CREDITS.md`. The banks stay within **20 MB** in the build.
  - **Behind a switch until the ear says yes:** `-sound-3`, off by default, beside `-sound-2`.
- **Why:** a real recording already has what the recipes kept missing (the bursts, the unevenness, the middle of
  water); the fingerprint turns "sounds wrong" into numbers a builder can iterate on without asking the user each
  round, and the proof says where the numbers can be trusted and where only the ear can judge.
- **Reopen if:** the user's blind listen (`unity/Builds/sound/T181/listen.html`) finds ours easy to tell from the real
  ones; the banks outgrow 20 MB; a sound needs to follow the game (the surf's waves, a gust) more closely than a
  recording can; or the fingerprint passes a sound the ear rejects (it cannot yet tell bubbles on water that already
  babbles).
