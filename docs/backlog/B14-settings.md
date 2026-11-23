# B14. Settings: sound, mouse, resolution; kept between runs

**Size:** M · **Milestone:** M1 · **Needs:** nothing

## Goal

A player can make the game quieter, the mouse slower, and the picture fit
their machine, from the menu, and it stays that way next time.

## Now

- `Play/PauseMenu.cs` has pages (`Page.Main`, `Together`, `Keys`), a list of
  items drawn with IMGUI, and a "Full screen / Window" toggle that is not
  remembered.
- Sound: `Sea/SeaSound.cs` has one `volume` (0.7). Voices are Vivox taps as
  `AudioSource`s (`Net/NetVoice.cs`). Nothing else makes sound.
- Look: `Sailor.mouseLook` and `padLook` (sensitivities), no inversion.
- Quality: one URP asset (`Assets/Settings/PC_RPAsset`). The clouds' cost is
  on the renderer feature (`CloudFeature`: scale, `quarter`).
- The user wants little text (2026-11-15: "let's minimize the text where we can").

## Build

1. **`Play/Settings.cs`** (a plain static class, not a component): the
   values, their defaults, `Load()` and `Save()` through `PlayerPrefs`, and
   `Apply()` which pushes them to where they act. Called once at start (from
   `PauseMenu.Awake`) and after every change.
   - `sound` 0..1 (default 0.7): `AudioListener.volume`.
   - `voices` 0..1 (default 1): the volume of each voice tap (`NetVoice`
     sets it where it configures a tap; keep the horn's reach as it is).
   - `mouse` 0.25..3 (default 1): multiplies `Sailor.mouseLook`.
   - `pad` 0.25..3 (default 1): multiplies `Sailor.padLook`.
   - `invertY` (default off): both.
   - `fullScreen` (default on) and `resolution` (default native): 
     `Screen.SetResolution`. Not applied when the size was given on the
     command line (`-screen-width`: the tools do; see `Castaway.Awake`, which
     has that check and should hand it to `Settings`).
   - `detail` 0 low, 1 normal (default), 2 high: `QualitySettings` render
     scale through the URP asset's `renderScale` (0.75, 1, 1) and the cloud
     feature's quality (`quarter` on for 0 and 1; off for 2). Find the
     feature on the renderer as the builder does.
   - `fov` 60..100 (default what the camera has).
2. **A Settings page in the menu**: one row a setting, the name and a slider
   or a two-way toggle, nothing else. Words: "Sound", "Voices", "Mouse",
   "Pad", "Invert", "Full screen", "Size", "Detail", "View". No sentences.
   It must work with the mouse and with up/down/left/right and the pad
   (left and right change the chosen row's value).
3. Remove "Full screen / Window" from the main page (it is on the new page).
4. **A test**: defaults; a value saved is the value loaded; out-of-range
   values in `PlayerPrefs` are clamped.

## Done when

- The tests pass.
- By script in the Editor: set `sound` to 0.2, `Apply`: `AudioListener.volume`
  is 0.2. Set `mouse` to 0.5: a scripted mouse delta turns the view half as
  far (or, if a delta cannot be scripted, `Sailor`'s effective sensitivity
  reads half).
- In a build (`tools/build.sh`; start it with no arguments, stop it after 20
  s): after `Settings.fullScreen = false` and a size of 1280x720 are saved,
  the next start opens a 1280x720 window (the player log's "Display" line,
  or `Screen.width` written by a `-net-report` run).
- `tools/bench.sh 2560 1440 "" -bench-views fair-sea,island` at detail 0, 1
  and 2: the table, in the log. Detail 0 is not slower than 1.
- A picture of the page in `docs/backlog/pictures/B14/`: no sentence on it.

## Not in this task

- Key rebinding. Graphics options beyond the three levels. Languages.

## Notes

- `Time.timeScale` is 0 while the menu is open alone: sliders must not
  depend on `Time.deltaTime` (use `unscaledDeltaTime`).
