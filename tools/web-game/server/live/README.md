# The web game that keeps itself up to date

This machine asks the registry each two minutes whether the tag `live` has moved. If so it fetches the two images, starts them, and asks
for a minute whether they are healthy; if they are not, the last good version runs again by itself. Nobody reaches in from outside: no port is
opened, no key is given to anybody. It was proved in containers (`../../pipeline/proof.mjs`), and has run on no real server yet.

Needed: Docker with compose, `curl`, `flock`, a systemd, and a user who may use Docker (who may is as good as root on that machine; a rootless Docker is
not, and should do as well, but was not tried). The front (`../nginx-front.conf.example`) stays as it is.

## In, five lines

```
mkdir -p ~/web-game ~/.config/systemd/user && cd ~/web-game && touch .env
curl -fsSL --remote-name-all "https://raw.githubusercontent.com/anweather/boatgame/develop/tools/web-game/server/live/{compose.yaml,update.sh,web-game-update.service,web-game-update.timer}"
chmod +x update.sh && ./update.sh
mv web-game-update.* ~/.config/systemd/user/ && systemctl --user daemon-reload && systemctl --user enable --now web-game-update.timer
loginctl enable-linger
```

The third line says `... is up after 5 s`; the last lets it run while nobody is logged in (put `sudo` before it and your name after it if it is refused).
`.env` may hold `WEB_GAME_PORT`, `WEB_GAME_ROOM_PORT` and `WEB_GAME_HEARS`, as in [`PUT-IT-UP.md`](../PUT-IT-UP.md).

## From the install by hand to this

The same five lines, with the old `.env` in place of an empty one: after the first line `cp <old folder>/.env .`. **Leave the old version running, and never
say `down -v`:** both are the same compose project (`boatgame-web`), so the first `./update.sh` takes the old containers' place and finds the same volume with what
players said. Whoever is playing loses sight of their friends for a second or two and has them back.

Keep the old folder until the new version has run for a day. The first time there is no good version to go back to, so if it is not healthy: in the old folder
`docker compose up -d --build`, and the old one runs again.

## Away, one line

```
systemctl --user disable --now web-game-update.timer; cd ~/web-game && docker compose down && docker image ls -q --filter label=web-game.print | sort -u | xargs -r docker image rm -f; rm -r ~/web-game ~/.config/systemd/user/web-game-update.*
```

What players said stays (the volume `boatgame-web_heard`); `docker volume rm boatgame-web_heard` takes that too.

## Looking at it

| | |
|---|---|
| `cat ~/web-game/update.log` | a line for each change and each trouble; a trouble that lasts is said once |
| `curl -s http://127.0.0.1:8091/version` | the commit and its date; `https://<host>/version` says the same to anybody |
| `~/web-game/state/good`, `sick` | the version that is kept, the one that failed; `state/sick.log`: what the failed one said. A sick version is not tried again until `live` moves on, or `sick` is deleted |
| `./update.sh again` | after a change in `.env`: starts the good version again with it |
| `systemctl --user stop web-game-update.timer` | stays at this version until `start` |
| `docker compose exec room node heard.mjs /heard` | what players said, now with the version they said it of |

`docker compose up -d` by hand starts what was fetched last, which may be a sick version: use `./update.sh again`. `before/` holds the files of the version before, for pages
that are still open in somebody's browser. These four files do not renew themselves: when they change, the second line above brings them again.
