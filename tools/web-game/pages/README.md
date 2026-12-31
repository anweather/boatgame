# The web game, made

Made files only, put here by `tools/web-game/pages/lay.mjs` on the development line; change nothing here by hand.

| | |
|---|---|
| `site/` | the site as a web server gives it: `/` and `/p/<six signs>` are `index.html`, never kept; every other file may be kept for ever; `.br` and `.gz` lie beside it |
| `server/` | the room friends meet in: `npm ci`, then `node server.mjs`; `PUT-IT-UP.md` says how with containers |
| `run.mjs` | both on one port: `node run.mjs`, then http://127.0.0.1:8170/ (Node 22). This machine alone; `--open` lets other devices on the network in; what players say is kept in `heard/` beside it (`node server/heard.mjs heard` prints it), with `--deaf` nothing is |
| `speed/` | the speed test alone: no server of its own, no room, relative paths; its `index.html` opens on one button |

**Four players on one machine:** `git archive origin/pages/web-game | tar x -C <a new folder>`, in it `node run.mjs`, then http://127.0.0.1:8170/ in a browser window. Press *Begin*, then the little figure at the top, *Bring a friend*, *Send the link*: the link is copied. Open it in three more windows and press *Join*. Keep all four windows in sight side by side, for a browser stops a window that is hidden behind another or in a tab at the back; a tab is somebody of their own, but the name and "I have played before" are kept per browser, so take a private window for somebody new. For the oar that stays where it is left, put `?oar=stays` behind the address.

Over plain http a phone cannot copy or share the link by itself, nor keep its screen awake: it shows the link to be copied by hand. Over https it can.
