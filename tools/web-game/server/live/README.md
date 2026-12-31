# The web game that keeps itself up to date

This machine asks the registry each two minutes whether the tag `live` has moved. If so it fetches the two images and
starts them **beside the running game**, on ports of their own and with an empty folder for what players say, and asks for a minute whether they are healthy. Only then do they
take the old ones' place; a sick version is never seen by a player. Should it be sick in that place after all, the last good one runs again by itself. Nobody reaches in from outside: no port is
opened, no key is given to anybody. It was proved in containers (`../../pipeline/proof.mjs`), and has run on a real server since 31 December 2026.
The images need no login, and `update.sh` fetches them with none (an empty Docker folder of its own, `state/no-login`): an old one saved on the machine made the registry answer 403.

Needed: Docker with compose, `curl`, `flock`, a systemd, and a user who may use Docker (who may is as good as root on that machine; a rootless Docker is
not, and should do as well, but was not tried). The front (`../nginx-front.conf.example`) stays as it is.

**Memory:** one version may take 200 MB (the room 160, the pages 40), and for the seconds of a trial there are two, so 400 MB at the very most. With less than
250 MB free there is no trial: the new version takes the old one's place at once, as before, and the log says so.

## In, five lines

```
mkdir -p ~/web-game ~/.config/systemd/user && cd ~/web-game && touch .env
curl -fsSL --remote-name-all "https://raw.githubusercontent.com/anweather/boatgame/develop/tools/web-game/server/live/{compose.yaml,update.sh,web-game-update.service,web-game-update.timer}"
chmod +x update.sh && ./update.sh
mv web-game-update.* ~/.config/systemd/user/ && systemctl --user daemon-reload && systemctl --user enable --now web-game-update.timer
loginctl enable-linger
```

The third line says `... is up after 5 s`; the last lets it run while nobody is logged in. **It may want `sudo`:** if it is
refused, `sudo loginctl enable-linger $USER`; without it the updates stop when you log out. `loginctl show-user $USER -p Linger` says `yes` when it holds.
`.env` may hold what the next part says, `WEB_GAME_PORT`, `WEB_GAME_ROOM_PORT` and `WEB_GAME_HEARS`, as in [`PUT-IT-UP.md`](../PUT-IT-UP.md).

## People with minds: the key

With no key everybody goes by rules, and nothing leaves this machine. Only a version from `bugfix/web-game-before-the-key` or later may be given one (`curl -s http://127.0.0.1:8091/version`).

1. At the company: a workspace for this game alone, **a spending limit of its own on it** (50 dollars a month), automatic top-up off, and a key of that workspace.
2. Bring this folder's four files as under *The updater's own files* below; an older `compose.yaml` hands no key on, an older `update.sh` hands it to trials too.
3. `cd ~/web-game && read -rsp 'Key: ' K && (umask 077; echo "ANTHROPIC_API_KEY=$K" >> .env); unset K; chmod 600 .env`
4. `echo "WEB_GAME_MINDS_OWNER=$(openssl rand -hex 24)" >> .env`, and for less than 50 a month and 4 a day `echo "WEB_GAME_MINDS_MONTH=10" >> .env` (`..._DAY` too; a point, no comma: what is no number counts as nothing).
5. `./update.sh again`, then `docker compose logs room | grep '"minds":true'` shows a line.
6. `curl -s -H "Authorization: Bearer $(sed -n 's/^WEB_GAME_MINDS_OWNER=//p' .env)" http://127.0.0.1:8092/minds` says what was spent today and this month, and why a thought failed (`why door 401`: the key is refused).

**Where a playbook sets the server up,** these values belong in its template of `.env`, the key in its vault: what is written into `.env` by hand is lost at its next run, and a new setting in `compose.yaml` wants a line there too.

**Away again:** `cd ~/web-game && sed -i '/^ANTHROPIC_API_KEY=/d' .env && ./update.sh again`, and delete the key at the company. Whoever is playing sees simpler people and no error.

What was spent stands in the volume beside what players said. `docker volume rm` takes that too, and the month then begins at nothing: the company's own limit is what holds against that.

## From the install by hand to this

The same five lines, with the old `.env` in place of an empty one: after the first line `cp <old folder>/.env .`. **Leave the old version running, and never
say `down -v`:** both are the same compose project (`boatgame-web`), so the first `./update.sh` takes the old containers' place and finds the same volume with what
players said. The new version is tried beside the old one here too. Whoever is playing loses sight of their friends for a second or two and has them back.

Keep the old folder until the new version has run for a day. The first time there is no good version to go back to, so if it is not healthy: in the old folder
`docker compose up -d --build`, and the old one runs again.

## Away, one line

```
systemctl --user disable --now web-game-update.timer; cd ~/web-game && docker compose down && docker image ls -q --filter label=web-game.print | sort -u | xargs -r docker image rm -f; rm -r ~/web-game ~/.config/systemd/user/web-game-update.*
```

What players said **and their worlds** stay (the volume `boatgame-web_heard`); `docker volume rm boatgame-web_heard` takes both for good.

## Players' worlds

From 690 on they lie in the same volume, `/heard/worlds`, a small file each. Nothing is to be set up, and none of the four files has to be brought anew. A new version is tried with an empty folder of its own and never sees them; one that is gone back from loses none.
A copy, while the game runs: `cd ~/web-game && docker compose cp room:/heard/worlds ./worlds-$(date +%F)`. Back again, of one world or all (tried in containers):

```
docker compose stop room && docker run --rm --user root -v boatgame-web_heard:/heard -v "$PWD/worlds-<day>":/from:ro "$(docker compose images -q room | head -1)" sh -c 'cp /from/* /heard/worlds/ && chown -R node:node /heard/worlds'; ./update.sh again
```

How many there are: `docker compose exec room sh -c 'ls /heard/worlds/*.json | wc -l'`.

**The world everybody comes to** is one of these files too; which one stands in `/heard/worlds/common.json`. It is never cleared away. To begin it afresh, with your secret (step 4) and with nobody disturbed:

```
curl -X POST -H "Authorization: Bearer $(sed -n 's/^WEB_GAME_MINDS_OWNER=//p' .env)" -d '{"common":"fresh"}' http://127.0.0.1:8092/minds
```

or without one: `docker compose exec room rm /heard/worlds/common.json && docker compose restart room`. Whoever comes next is in a new world; the old one is thrown away by neither, and stands in the list of those who were in it.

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
that are still open in somebody's browser.

## The updater's own files

They do not renew themselves. Each version carries a print of the four files it was made with, and when one here is another, `update.log` names it, once. The game goes on being
renewed all the same. Look at what changed, then this brings all four:

```
cd ~/web-game && curl -fsSL --remote-name-all "https://raw.githubusercontent.com/anweather/boatgame/develop/tools/web-game/server/live/{compose.yaml,update.sh,web-game-update.service,web-game-update.timer}" && mv web-game-update.* ~/.config/systemd/user/ && systemctl --user daemon-reload
```

Why not by themselves: this script may use Docker, so it is as good as root here. As it is, whoever could put a bad image into the registry gets no further than a container without rights; if the
script came with the image, they would have the machine. And a new script that is broken could not mend itself, while a new game that is broken is put back.
