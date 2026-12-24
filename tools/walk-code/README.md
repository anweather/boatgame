# The game's own C# on the walking page

What it is for, how to write a rule that runs in both, and which do: `docs/work/one-set-of-rules.md`.

```sh
node tools/walk-code/serve.mjs [place] [--port 8150] [--quiet] [--two]   # the walking page here, on the C# files, with the drawer of numbers; --two: two tabs are two friends
node tools/walk-code/serve.mjs yard                              # a made yard to try one's own body in: stairs, a table, a quay, a beach, a raft
node tools/walk-code/make.mjs                                    # the rules the page carries, made again (walk-page/page/rules.js)
node --test tools/walk-code/*.test.mjs
```

It needs .NET 8 or later; the towns come from `tools/walk-page/out`, or from the branch `pages/walk`, which `serve.mjs` fetches.

| What | |
|---|---|
| `Turner/` | C# to JavaScript with Roslyn: reads the game's files, writes only the members asked for (`Asked` in `make.mjs`) with what they call, refuses by file and line what it does not know; `Still.cs` turns many files at once and says which of a list no longer can be; `Numbers.cs` lists the numbers one may turn; `--small` gives short names, for the page online |
| `serve.mjs`, `drawer/` | the page on this machine with the drawer; `serve.test.mjs` holds that only a listed number is ever written |
| `Same/`, `same.mjs` | C#'s corners (`Corners.cs`, `Learnt.cs`, `Taught.cs`), a thousand steps and the page's rules (`Rules.cs`) in .NET, and the page's numbers held against them bit by bit (`turner.test.mjs`, which builds what it needs) |
| `sea.mjs`, `page/sea.*` | the game's sea shader in WebGL2 (#1684), from a kept run of `tools/sea-bench` (add `save small0 small0.out`, and 1 and 2, to its `manifest.txt` and run the sky bench's host on it again) |
