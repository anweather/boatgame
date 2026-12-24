# What one hears

Voices for the new things that were silent. Listen: open `listen.html` in this folder. **Nobody has listened yet;** the user's ears are the judge.
`scenes.txt` is what each scene holds, second by second, in words.

- Made again: `dotnet run --project core/SoundRender -c Release -- heard docs/design/studies/what-one-hears`; how far each is heard: the same with
  `levels` after the folder (and `-sound-2` for the second sea and wind).
- `hooks/`: the few lines that play the sounds of three parts that were not yet on this branch's base. Each fits the tip of its own branch
  (`half-way.patch` second-evenings-in-play, `the-storm-over-home.patch` 1630, `coins-in-a-palm.patch` 1563). Once that branch and this one are
  joined: `git apply docs/design/studies/what-one-hears/hooks/<name>.patch`, then delete the patch.
