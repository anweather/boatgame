# The game's own C# on a page (experiment #1684)

A small page of its own, beside the walking page: the quay of the town in the caps, its people and one walker, moved by the
very files Unity compiles. The answer and its numbers: `docs/research/experiments/1684-the-games-code-on-the-page/README.md`.

```sh
node tools/walk-code/serve.mjs [--tree <a clone with the C#>]   # http://127.0.0.1:8150/ ; save a .cs file and the page has it
node tools/walk-code/make.mjs [--tree <clone>] [--net <bin>]   # the page's files alone, into out/
```

`--tree` is needed until `feature/village-in-all-weathers` is merged: `SolidFolk.cs` and `WordsLaid.cs` are only there. It needs
.NET 8 and `git fetch origin pages/walk` (the town's shapes come from there). `/?among` begins beside somebody, `&walks` walks by
itself, `?by=net` moves by .NET's WebAssembly, `?by=hand` by the walking page's own JavaScript.

| What | |
|---|---|
| `Turner/` | C# to JavaScript with Roslyn: reads the game's files, writes only the members the asked types reach (`Types` in `make.mjs`), refuses by file and line what it does not know |
| `Wasm/` | the same files run by .NET's own WebAssembly: `dotnet workload install wasm-tools`, `dotnet publish tools/walk-code/Wasm -c Release [-p:Tree=<clone>] -o <bin>`; `-p:Ahead=true` compiles ahead |
| `Same/`, `same.mjs` | the thousand steps and C#'s corners in .NET, and the page's numbers held against them bit by bit |
| `measure.mjs` | what each way costs (serve first; `out/same.js` is the turner's with `Thousand`; `out/ahead` and `out/ahead.js` the ahead-compiled build behind a copy of `net.js`) |
| `sea.mjs`, `page/sea.*` | the game's sea shader in WebGL2, from a kept run of `tools/sea-bench` (add `save small0 small0.out`, and 1 and 2, to its `manifest.txt` and run the sky bench's host on it again) |

The test: `CODE_TREE=<clone> node --test tools/walk-code/turner.test.mjs`, after building `Turner` into `build/turner` and
in this folder `dotnet build Same -c Release -p:Tree=<clone> -o build/same && dotnet build/same/same.dll build/net.bin`.
