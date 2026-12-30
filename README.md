# The web game, made

Made files only, put here by `tools/web-game/pages/lay.mjs` on the development line; change nothing here by hand.

| | |
|---|---|
| `site/` | the site as a web server gives it: `/` and `/p/<six signs>` are `index.html`, never kept; every other file may be kept for ever; `.br` and `.gz` lie beside it |
| `server/` | the room friends meet in: `npm ci`, then `node server.mjs`; `PUT-IT-UP.md` says how with containers |
| `run.mjs` | both on one port: `node run.mjs`, then http://127.0.0.1:8170/ (Node 22). This machine alone; `--open` lets other devices on the network in |
| `speed/` | the speed test alone: no server of its own, no room, relative paths; its `index.html` opens on one button |

Over plain http a phone cannot copy or share the link by itself, nor keep its screen awake: it shows the link to be copied by hand. Over https it can.
