# The walk page's clouds know what they are made of (brief 626)

**The clouds on the page are the same as before, to the byte. Only their stamp is new.**

## What is right

- **What makes them stale.** `sources()` in `tools/walk-page/clouds.mjs` summed every shader in five whole folders. It now takes the passes the page
  draws, follows their `#include` lines, and sums those texts alone, with the page's own two files (`cloudkinds.mjs`, `cloudpasses.shader`).
  `LeafShadow.hlsl` is not among them. Nor is a pass of `CloudPass.shader` the page does not draw, so a change there no longer asks for new clouds.
- **Held against the compiler.** I asked the shader compiler which files it opens for the same 20 programs: 45, all among those followed. The
  walk follows 7 more shared files, which stand behind a switch the page has off. A change to one of them still calls the clouds stale: once too often, never once too few.
- **The test.** "only what the clouds read makes them stale" (`clouds.test.mjs`) changes one file at a time, in memory: seven that are read make them stale, six that are not do not.
- **Written anew.** `node tools/walk-page/clouds.mjs`, shaders and light. Of the 35 files only `shaders.json` differs, and in it only the stamp. So there is no picture: there is nothing to see.

## What is not right

- **One test is red here, and is not of this change:** "a shower's rim thins out against the sky" (`tools/sky-bench/no-scissor.test.mjs`), 4.4 dots
  wide where it should be over 5.7. Brief 549 met it on develop at 4.8. Nothing it reads is changed on this branch. Where the shader compiler is missing it is skipped.
- The stamp does not know the light. The marches have numbers from `light.json` written into them; if the light changes, the tool has to run twice, and only
  the test that turns the shaders again sees it, where the compiler is. It was so before; it did not matter this time, since the light is the same.

## The tests

- `clouds.test.mjs`: 15 of 15, with the compiler here, so "turned again they come out the same" ran too. A browser compiles and links every one of the page's shaders.
- All the tools' tests: 1,643 run, 1,352 green, 290 skipped (most want a made page or a build), one red: the shower's rim above.
- `flight.test.mjs` took longer than my time limit in one go (its first line says two minutes; here about 25). It passed in parts: the first four of
  its eight flights in the whole run before it was cut off, the other four and its second test by a copy with a shorter list, since removed.
- `node tools/work/lint.mjs`: no errors. Nothing in `unity/` or `core/` is touched, so neither was compiled.

## What comes next

- The Mac can take this branch into round 32.
- The shower's rim: somebody decides whether the sky or the test is wrong.
