# T10. Split the Sea folder by area, each with its own CLAUDE.md

**Size:** S · **Group:** process · **Needs:** W01 (nobody mid-task in the weather code when files move)

## Goal

The user, 2026-11-17: put each folder's guidance in a `CLAUDE.md` beside
its code, loaded when a builder works there, with more detail in
subfolders' own files. Every code folder has one now but
`Scripts/Sea/`, which holds five areas (29 files): the waves, the clock,
the weather, the sky and the islands. Its detail waits in `unity/docs/`.

## Build

1. Move the files of `Scripts/Sea/` into subfolders by area, with their
   `.meta` files (so nothing in the scene or the project loses its link):
   `Sea/` (waves, surface, surf, foam, wake, spray), `Clock/`,
   `Weather/` (cells, storms, the pace, the weather ahead, lightning),
   `Sky/` (sky, atmosphere, clouds), `Islands/`. Do it with the Editor
   closed. No code changes beyond what the move needs.
2. Each subfolder gets its `CLAUDE.md` (and `.meta`) from
   `unity/docs/sea-and-waves.md`, `game-clock.md`, `weather-and-storms.md`,
   `sky-and-light.md` and `islands-and-land.md`; those leave `unity/docs/`.
   Update every link and the map in `unity/CLAUDE.md`.
3. Update what names the old paths: `core/` (T08's .NET build links these
   files by path), `tools/`, the tests' and the lint's paths.

## Done when

- `node tools/make/compile.mjs build`, the EditMode tests and `dotnet test core`
  pass; the quick scripted run's lines unchanged.
- `git grep "Scripts/Sea/"` finds only the new subfolders' paths (and the
  log's history); `unity/docs/` holds only `editor-driving.md`.
- The check layers the change touches.
