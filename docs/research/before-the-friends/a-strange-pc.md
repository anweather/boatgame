# Before the friends: a strange PC (#396)

What differs on a friend's computer from the two the game has been seen on, read in the code of `batch/pc-2026-12-24` (b72676c01) and tried in plain C#.
**No Unity was here:** what is mended is compiled as Unity compiles it, and tested in plain C# where it says so. Nothing on this page has been seen or heard in play.

**30 looked at, 12 faults, 6 mended.**

## Faults, worst first

| What one meets | How often | Now |
|---|---|---|
| **A headset pulled out or put in, a Bluetooth one that drops, a screen with speakers plugged in: sea, wind, fire and steps are silent until the game is started again.** Unity loses every sound a script made when the speakers change ([its manual](https://docs.unity.com/en-us/engine/6000.0/manual/audio/reference/class-audio-settings)), and nothing in the game made them again | anybody who does it, every time | mended (`SoundAgain`); **compiled only, please try it:** the log says `SOUND the speakers changed: N loops given again` |
| **The game goes on from an older evening.** Saves were put in order by the clock of the wall, so after the clocks go back, a flight west or a computer that forgot the date, the older one was "the newest" | rare; it loses up to all that was played since | mended (`KeptSaves.After`), test |
| **"Not saved" as one quits, and the game quits all the same,** when a virus scanner still holds the file just written | rare | mended: asked again for a fifth of a second (`HeldFile`), test. A save that stays held no longer stops the start |
| **Boat does not start at all** when another program holds `updates.txt`, which the launcher writes at every start | rare | mended, test; the launcher builds, it was not run |
| **On a French keyboard M does not mute,** and the friend is still heard: the game asked for the English place of the key | every French or Belgian keyboard, online | mended: the key that says M; compiled only |
| **With a trackpad no hand can be raised,** so nobody is greeted and no villager speaks | every laptop with no mouse | mended: hold **E**, and the Keys page says so (its words are tested, the key is compiled only). A new key, so yours to refuse; `next-release.md` still names only the middle button |
| **The game draws as many pictures as the card can,** in the menu too: no limit and no waiting for the screen (`vSyncCount` 0, no `targetFrameRate`). A laptop gets hot and loud and its battery goes | every fast card and every laptop | left: a limit changes how every PC feels. Say: "set a limit of 60 for Boat in the NVIDIA or AMD program" |
| **A graphics card that does not tell its time stays slow:** the picture is made smaller only where the card says how long it took (`PictureStepped`; its test holds this) | not known which cards | left. Say: "Settings: Detail low, Picture size 67%" |
| **Two mouse buttons held at once** (both hands) is hard or impossible on many trackpads | most laptops with no mouse | left. Say: "bring a mouse or a gamepad" |
| **"WASD" in the menu is wrong on a French keyboard:** the places are right, their letters are Z Q S D | every French keyboard | left. Say: "the same four keys, Z Q S D on yours" |
| Mended on 25 December 2026: **the light clouds stay after one slow evening,** also on a faster card later (they are for the one session now, and come after a smaller picture) | a laptop that changes cards | left. Say: "move Detail to high, or away and back" |
| **A town's own sounds stay silent after the headset** | only with `-town`, which no friend types | left |

(Since then the pictures a second, the card without a time, the French letters and the light clouds are mended: `whoever-is-there.md`.)

## Not measured, and it could matter tonight

- **8 GB of memory.** The last figures are of 2026-12-16, before this morning's pieces: 2.1 GB at home, 4.3 GB at a great city's quay. With half of 8 GB taken that is tight at a city. Say: "close the browser".
- **A card with 2 GB** (GTX 960). It gets the light clouds and the edge filter from the start, then smaller pictures after the first minute. The shadow map is 4096 a side whatever the card. Whether it all fits was not tried.
- **A laptop with two cards.** Nothing of ours picks one. The log's `CLOUDS` line names the card in use. Say: "Windows, Graphics settings, Boat, High performance".
- **Windows 10, and an online game with no microphone or a refused one.** If the voices fail, the menu says so and the game goes on, by the code. What Vivox does with no microphone was not seen.

## Looked at, no fault found

- **Numbers with a comma:** the plain code of 49 assemblies read by the compiler for numbers written the computer's way: 165 places, all words, logs or names used only inside one run. None goes in a file or to a friend.
- **The tests under German number rules:** 38 of the 41 projects ran to their end; five tests fail there, each in how the test itself reads or writes a number. `Tests.Life`, `Tests.Islandmaker` and
  `Tests.Integration.Islands` were stopped at nine minutes with no failure until then.
- **A minus sign that is not "-"** (Swedish, Arabic): under .NET home's asks then do not read back and 39 tests fail. Mono 6.8, a near relative of the Mono in the build, writes "-" in every language it knows, so it is no fault today. It would be one the day the game leaves Mono.
- **Thai and Arabic years, the Turkish i, another order of letters:** saves are dated without them, and no list that makes the world is sorted by a language.
- **Names with ü, 山 or a space:** paths are joined by the system; a start again puts quotes round them; the launcher's file is tested in such a folder.
- **An install without an administrator, a folder that cannot be written:** the kept islands and paintings are then not kept and are made again at each start: slower, no crash, by the code.
- **No compute shaders:** foam, small waves, wet sand and the sand underfoot turn themselves off. A card with Direct3D 11 has them.
- **Four threads:** three workers below the game's priority; where the main thread waits in play it is for work already done, or it does the work itself.
- **144 or 30 pictures a second:** no movement or easing found that goes by the picture; what counts pictures is drawing and turns of work.
- **Another program in front:** alone the game stops, together it goes on. **A gamepad lying on a key:** it acts, and pulling it out ends it.
- **Another screen:** the size is kept in the settings, and Alt+Enter goes between a window and the full screen.

## Found on the way

`tools/make/licences.test.mjs`, "the build is given the file, the release refuses one without it", fails on the batch without these changes too: it looks for a line `build.mjs` no longer has as it was.
