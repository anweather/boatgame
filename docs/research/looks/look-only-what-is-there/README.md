# The sky and the sea carry only what is there (#1647)

A shader pays for what it could draw. Here what cannot show is left out of the compiled shader, for three things: the sea's new looks while they are off;
the lightning and a low sun's rays while they cannot show; and the skybox's own march through the clouds, in the player's own view. Nothing here was timed:
there is no Mac and no graphics card where it was made.

## What is left out, and when it is back

| what | in the shader | shows |
|---|---|---|
| a low sun's rays (`SKY_RAYS`, `SKY_KEPT_RAYS`) | sun from 8 degrees under the line to 22 over | 6 under to 20 over |
| lightning in the clouds and the rain (`SKY_FLASH`) | from the first storm that can flash within 60 km, or a lightning charm's gather | during a flash |
| the skybox's own march | a camera with no cloud pass: the reflection, the Editor's Scene view | there alone |
| the sea's blue, torn foam, glow and silver moonlight | by the switches, once as the game starts | with the switch |

## What the compiled shaders hold, before to now

Instructions and texture reads are counted in the compiled shader. Registers, spills and cycles are from Mesa's compiler for one AMD card (`tools/sky-bench/cost.mjs`): a real
card's compiler, but not Apple's, so more or less, not a Mac's numbers. A register is one of the few numbers a card keeps at hand a pixel; the fewer a shader takes, the more pixels are
worked at once. A spill is a number put away in slow memory for want of one. Cycles are that compiler's guess at one pass through the code, a loop or a branch at a guess too: where a
variant only loses branches, they can go up (the reflection's skybox).

| looks | when | what draws | instructions | texture reads | registers (of 256; fewer, more pixels at once) | spilled | cycles |
|---|---|---|---|---|---|---|---|
| today, no look | noon | the clouds' trace | 14639 to 7775 | 352 to 193 | 128 to 96 | 33 to 19 | 93072 to 64968 |
| today, no look | noon | the player's skybox | 11491 to 2915 | 279 to 72 | 128 to 48 | 20 to 0 | 63453 to 8753 |
| today, no look | noon | the reflection's skybox | 11491 to 9316 | 279 to 225 | 128 to 128 | 20 to 18 | 63453 to 70012 |
| today, no look | noon | the sea | 14195 to 6983 | 123 to 94 | 168 to 128 | 0 to 0 | 19835 to 13607 |
| today, no look | low sun | the clouds' trace | 14639 to 12876 | 352 to 312 | 128 to 96 | 33 to 33 | 93072 to 83465 |
| today, no look | low sun | the player's skybox | 11491 to 3282 | 279 to 85 | 128 to 48 | 20 to 0 | 63453 to 10262 |
| today, no look | low sun | the reflection's skybox | 11491 to 9316 | 279 to 225 | 128 to 128 | 20 to 18 | 63453 to 70012 |
| today, no look | low sun | the sea | 14195 to 6983 | 123 to 94 | 168 to 128 | 0 to 0 | 19835 to 13607 |
| today, no look | storm | the clouds' trace | 14639 to 9538 | 352 to 233 | 128 to 128 | 33 to 18 | 93072 to 74990 |
| today, no look | storm | the player's skybox | 11491 to 2915 | 279 to 72 | 128 to 48 | 20 to 0 | 63453 to 8753 |
| today, no look | storm | the reflection's skybox | 11491 to 9316 | 279 to 225 | 128 to 128 | 20 to 18 | 63453 to 70012 |
| today, no look | storm | the sea | 14195 to 6983 | 123 to 94 | 168 to 128 | 0 to 0 | 19835 to 13607 |
| every look | noon | the clouds' trace | 29354 to 15462 | 619 to 336 | 256 to 168 | 99 to 73 | 122676 to 87675 |
| every look | noon | the player's skybox | 22700 to 5206 | 487 to 101 | 256 to 96 | 98 to 0 | 86495 to 12922 |
| every look | noon | the reflection's skybox | 22700 to 18780 | 487 to 394 | 256 to 256 | 98 to 73 | 86495 to 98919 |
| every look | noon | the sea | 14195 to 14195 | 123 to 123 | 168 to 168 | 0 to 0 | 19835 to 19835 |
| every look | low sun | the clouds' trace | 29354 to 25935 | 619 to 540 | 256 to 256 | 99 to 75 | 122676 to 112617 |
| every look | low sun | the player's skybox | 22700 to 5573 | 487 to 114 | 256 to 96 | 98 to 0 | 86495 to 14432 |
| every look | low sun | the reflection's skybox | 22700 to 18780 | 487 to 394 | 256 to 256 | 98 to 73 | 86495 to 98919 |
| every look | low sun | the sea | 14195 to 14195 | 123 to 123 | 168 to 168 | 0 to 0 | 19835 to 19835 |
| every look | storm | the clouds' trace | 29354 to 18881 | 619 to 415 | 256 to 256 | 99 to 97 | 122676 to 97731 |
| every look | storm | the player's skybox | 22700 to 5206 | 487 to 101 | 256 to 96 | 98 to 0 | 86495 to 12922 |
| every look | storm | the reflection's skybox | 22700 to 18780 | 487 to 394 | 256 to 256 | 98 to 73 | 86495 to 98919 |
| every look | storm | the sea | 14195 to 14195 | 123 to 123 | 168 to 168 | 0 to 0 | 19835 to 19835 |

The resolve and the haze line are left out of the table for being small or drawn over 1,024 pixels only. The sea with every look on is as it was: all its looks are in it, at noon the two
that show only at night too.

## The pictures

The variant the game would pick, beside the shaders before this work, on the sky and sea benches: 64 of 64 pictures the same to the byte.
The table is of the shaders with the first minute's mends (#1518) merged in; after that merge 30 of the pictures were drawn again beside that branch's own, the same to the byte. And 29 were drawn with
parts in that the moment did not need (rays and lightning in every sky, every look in the sea with one or none on): the same to the byte too, so a change of variant is not seen.

- Ten skies at 1280x720 (`light.mjs`: noon, sunset, dusk, overcast, from above, night, storm, with no look or every look).
- The sun at ten heights, 24, 21, 19, 15, 6 and 1 degrees up and 3, 5.5, 7 and 9 under, looking at it, with no look and with every look.
- A storm with a flash held at its brightest at noon, under a low sun and by night; a storm under a low sun with no flash. Each with no look and with every look.
- The reflection's own sky, its clouds marched by the skybox, at noon, at a low sun, by night and in a storm. Each with no look and with every look.
- Five seas (noon, a low sun, overcast, a gale, moonlight) with no look and with every look, and each of the four looks alone by day and by night.

## How no frame hitches

A Mac makes a shader ready the first time it draws with it, and that is the hitch. So in the first frame played, the clouds' trace, resolve and haze line are drawn by all their mixes into one
corner pixel that the real draw then covers. The player's skybox draws one of its two variants in the first frame and the other in the second: loaded at a sunset, the first frame lacks a fine
point of the rays. The same happens again if the looks change. The choice after that is made each frame from the sun's height and `Lightning`, so a flash is never drawn by a shader without it.

Not proved here: that Unity's Metal player makes the shader ready for a draw cut to one pixel. The longest frame at a storm's first flash and as the sun sinks past 22 degrees says so.

## The variants a build holds

Since changed (2026-12-23, `../look-clouds-compile-fast/README.md`): a player's build leaves out the single looks, and the rays are a pass of their own.

Counted from the shaders' keyword lines (`cost.mjs variants`), a graphics interface, before to now:

| pass | before | now |
|---|---|---|
| the skybox | 9 | 27 |
| the clouds' trace | 9 | 36 |
| the resolve | 1 | 2 |
| the haze line | 9 | 18 |
| the sea | 64 | 384 as written |

Every mix of ours can occur: the looks are switches, a storm can stand under a low sun, and what cannot (the skybox both marching and laying in the kept clouds; two of the sea's looks by two
keywords) was made impossible by putting them in one keyword line, so there is nothing of ours to strip. Of the sea's 384, Unity's own four lines make 32 to each of ours (with the hull it is kept out of, 64); those
its settings rule out it strips itself (`m_StripUnusedVariants` is on): the screen-space shadows, which no renderer here uses, are a quarter. How many are left only the build's log says.

## Half-width numbers, a try, left off

On a Mac every number is 32 bits, also where a shader says `half`. **What the setting would change** (`shaderPrecisionModel` in ProjectSettings, now 0, the platform's default; Player Settings, Shader Precision Model,
Unified, by [Unity's page](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/ShaderPrecisionModel.html)): `half` becomes `min16float` on every platform, so on the Mac and on the PC at once; a plain
sampler reads at full width unless it says otherwise, as desktops do now; buffers keep their layout. That is 971 uses in 70 of our shader files, and Unity's own; every shader compiles again, and the golden views are
to be looked at on both machines. The clouds' march holds no `half`, so the setting alone does nothing for it.

`halves.mjs` writes a copy of the sky's shaders with half-width numbers in the march and the bench draws it with true 16-bit ones (`SKY_BENCH_HALF=1`); the game's shaders are untouched.
Ten skies (noon, a low sun, dusk, night, a storm, each with no look and every look) at 640x360, against 32 bits:

| what is 16 bits | the picture moves by at most, of 255 | pixels moved by more than 2 |
|---|---|---|
| the setting alone, the sky | 0 | none |
| the setting alone, seven seas | 5 (looking at a low sun; else 1) | 3 of 230,400 |
| and the clouds' colours and light | 1 | none |
| and the clouds' thickness and shares | 29 | 0.3% at the worst view |

The sheet: `half-numbers.jpg`, the difference twenty times over.

- **Can be half without the eye telling:** the clouds' colours and light, but for the sunlight on a cloud and what is made of it (`sunlit`, `rimHere`, `l`, `GoldHeld`). Toward a low sun with `-cloud-rim` that light
  passes 65,504, the most a half can hold, and the first try drew the whole picture white.
- **Moves single points at clouds' edges:** thickness. I do not see it in a still; in motion it was not looked at.
- **Must stay wide:** places, distances, the pull of the wind on a place, and how much light a ray has left.
- **What it gives:** on AMD's compiler nothing: the same registers, some 5% more instructions with the thickness halved, for most sums still meet a wide number, and each meeting is a change of width. Apple's cards change
  width for free and count registers by halves, so only the Mac can say. The light alone is too little of the march to expect much (33 of some 4,400 sums).
