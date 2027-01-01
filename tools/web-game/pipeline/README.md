# The web game's pipeline

From a merge to the players: `.github/workflows/web-game.yml` calls these, and each runs as well on any machine with Node 22, .NET 8 and Docker. How to set it up, in
clicks, and what is not proved: `docs/work/reviews/web-game/pipeline/README.md`. The server's side: [`../server/live/`](../server/live/README.md).

```sh
node tools/web-game/pipeline/made.mjs              # the site from source, for the commit checked out (6 min; the seven places too, from the game's code)
node tools/web-game/pipeline/browser.mjs           # a hidden browser, where there is none
node tools/web-game/pipeline/checks.mjs            # the tests and the lint (1 min)
node tools/web-game/pipeline/images.mjs build      # web-game-room and web-game-pages, tagged by commit
node tools/web-game/pipeline/stands.mjs            # they stand behind the front of PUT-IT-UP.md, say their version, two players meet (3 s)
node tools/web-game/pipeline/played.mjs <folder>   # twenty-six scenes in hidden browsers against these images, ten of them in the world everybody lands in, on a server set as the live one (17 min on two cores; --only beach,sea)
node tools/web-game/pipeline/slow.mjs -- node tools/web-game/pipeline/played.mjs <folder>   # the same as on GitHub's two slow cores or slower: pages half as quick, and every two seconds no picture for half of one
node tools/web-game/pipeline/proof.mjs             # the server's updater put through fifteen trials (4 min; --quick; --browsers <folder>)
node tools/web-game/site/try-older.mjs <folder> <an older checkout, its site made>   # a world kept by an older version is found again by this one (40 s; --part shared: the world everybody lands in; --part open: a page left open while the server changes)
```

The site carries the commit that is checked out: after a new commit make it again (`node tools/web-game/site/make.mjs`, 12 s), or `images.mjs` refuses.
For a registry of one's own: `docker run -d -p 127.0.0.1:5000:5000 registry:2` and `WEB_GAME_TO=localhost:5000/anweather`; then `images.mjs push`, `moves next`, `moves live`.

| | |
|---|---|
| `images.mjs` | builds, pushes, moves the tags `next` and `live`; says whether a player would meet anything new (`same`: a print of the game without its commit), so that nobody is asked for a tap over nothing |
| `guarded.mjs` | whether the environment `web-game-live` has a reviewer; without one nothing goes live |
| `back.mjs` | writes on the page of a run that goes live how to go back from it, with the run to press |
| `live.test.mjs` | the updater with a pretended Docker: a new version is tried beside the running one, and nothing it does can touch what players said, the volume or `.env` |
| `lib.mjs`, `party.mjs` | the images standing on this machine; two players with no picture |
| `slow.mjs` | two cores, a busy loop beside them, slowed pages, and the drawing held up by turns: how a scene is tried before GitHub tries it |
| `pipeline.test.mjs` | the workflow's pins and rights, the front, the print |

**Networks and browsers:** a Docker network that comes or goes cuts the lines of every browser on that machine (`ERR_NETWORK_CHANGED`), so `played.mjs` puts all its containers up first.
**Two write rights:** both `next` and `live` may write packages, for each moves a tag; neither builds or tests anything, and no other job may write.

## Going back, from a phone too

1. In GitHub's app or a browser: the repository, *Actions*, *web game*, the run of the version you want back (the page of the newest live run links to it).
2. Press its job *Live, after the owner's tap*.
3. *Re-run job* (two arrows), and once more to be sure.
4. *Review deployments*, tick, *Approve and deploy*.
5. Within some three minutes the server has it. Nothing is built.

GitHub lets a run be run again for 30 days. For an older one: *Run workflow* on the workflow's page, with the commit in the field, then the same tap; GitHub shows that button
only once this workflow is on `develop`.

## Writing a scene that holds on a slow machine

- **Wait for what is asked**, never for a time: `until` (in the page), `once` (several pages together), `isTold` (a line that stood there, though it has gone again), `isKept` (the server was told). Each waits up to three minutes.
- **What must not happen** is looked at after the thing that would bring it, and then some of the game's own seconds later (`passes`: a slow page counts fewer of them).
- **A touch** is sent down and up without waiting for the page between: else a slow page makes a long press of it.
- **A scene that needed its second try** is named `shaky` at the end of the log and on the run's page. It is a fault to look for, not a yes.
