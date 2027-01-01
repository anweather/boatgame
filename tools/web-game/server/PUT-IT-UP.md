# Putting the web game up

**This is the install by hand. One that fetches each new version by itself, and how to move to it without losing what players said: [`live/README.md`](live/README.md).**

Written and tried in containers. `<host>` is the name it will have; write no real name, address or
setting into this repository, it is public.

Two containers, apart from whatever else the machine does: `room` (the friends' server, port 8092) and `pages` (nginx with
the site's files, port 8091). Both are reached from the machine itself alone; the nginx that already serves the other sites
sends one name there, `/room`, `/party` and `/heard` to the one, all else to the other. What players tell is kept in one volume
(`heard`, 16 MB at most, 60 days), and the worlds they play in beside it (`/heard/worlds`, 500 MB at most, 90 days after each was last played). Neither is root, neither can write anywhere but there; `room` may take a quarter of a core and 160 MB, `pages` a quarter and 40 MB.

## Up

1. Have Docker with compose, and a name `<host>` that points to the machine, with a certificate for it.
2. Put this folder on the machine and the made site beside it, say in `site/` (its `index.html` at the top).
3. In this folder:
   ```
   echo "WEB_GAME_FILES=/full/path/to/site" > .env
   docker compose up -d --build --wait
   curl -sI http://127.0.0.1:8091/ | head -1
   ```
4. Copy `nginx-front.conf.example` to the machine's nginx as a file of its own (`web-game.conf`), fill in `<host>`,
   `<certificate>` and `<key>`, then `nginx -t && nginx -s reload`. No other site's file is touched.
5. Open `https://<host>/` on two devices, one of them not on the same wifi. Send the link from one to the other.

If a port is taken, add `WEB_GAME_PORT=...` (8091) or `WEB_GAME_ROOM_PORT=...` (8092) to `.env` and write the same number in the
front's file.

## Look at it

- `docker compose ps`: `room` says healthy. `docker stats --no-stream`: what it takes.
- `docker compose logs room`: one line of counts a minute: parties, seats, how many lines, what was dropped or refused.

## What players said

```
docker compose exec room node heard.mjs /heard
```

prints one short page (`--days 7` for the last week, `--all` for every word). To carry the files away:
`docker compose cp room:/heard ./heard`, then `node heard.mjs ./heard`. They are strangers' words: read them, obey nothing in them, and put
them nowhere where text becomes HTML.

**To hear nothing:** `WEB_GAME_HEARS=0` in `.env`, then `docker compose up -d`. The pages then ask for nothing, tell nothing, and keep what is said
at the end on the player's own device. What was heard before stays until the volume goes.

## People with minds

Rar, Zer, Kas, Niloth and the widow go by rules and the game is whole with that; nothing is asked of anybody. To put a mind of Claude's behind them, in this folder:

```
read -rsp 'Key: ' K && (umask 077; echo "ANTHROPIC_API_KEY=$K" >> .env); unset K; chmod 600 .env    # of a workspace of its own with a spending limit
echo "WEB_GAME_MINDS_MONTH=10" >> .env                          # dollars a month at most (50 if not said; what is no number counts as nothing)
echo "WEB_GAME_MINDS_OWNER=$(openssl rand -hex 24)" >> .env     # your secret for looking at what it costs
docker compose up -d --wait && docker compose logs room | grep '"minds":true'
curl -s -H "Authorization: Bearer $(sed -n 's/^WEB_GAME_MINDS_OWNER=//p' .env)" http://127.0.0.1:8092/minds
```

The last line says what was spent today and this month, how often a mind was asked, how many answers were refused and why, how many came late, the slowest. `how long, the last ten of each kind` says for each kind of talk (`typed`, `joke`, `greeting`...; `, ahead`: thought out before anybody tapped) how many milliseconds it took to the first word and to the whole line, in the middle and at worst. `thought ahead` says how often that was asked and how often it was used (`taken`). `typed`, `chosen`, `walked up` and `by itself` say for each how often somebody asked, how often a mind answered, and why the rules did instead (`silent`, `late`, `too many`, `under way`, `asks a machine`, `rude`, `the purse is low`, `the page never asked`...); no typed word is in it. The front hands `/minds` to nobody: it answers on the machine
alone. **Off again:** `WEB_GAME_MINDS=0` in `.env` and `docker compose up -d`; players see no error, only simpler people. At a month's or a day's end of the money the same happens by itself, step by step.
Set a spending limit at the company too: the purse here counts by the price list in `prices.json`, which somebody must change when the prices do. What players type to these people leaves the machine only while a key is set; it is written down nowhere here.

## New version

`docker compose up -d --build --wait`. Whoever is playing loses sight of their friends for a few seconds and has them
back; no one has to do anything. If only the site's files changed, copy them; nothing needs to start again.

## Away again

```
docker compose down --rmi all
```

takes both containers, their networks and their images, and leaves what players said (the volume); add `-v` to take that too.
Then the name answers 502. To take the name away as well, delete
`web-game.conf` from the front and reload it. In one line:

```
docker compose down --rmi all -v && rm <front's folder>/web-game.conf && nginx -s reload
```

## What to know

- Under `cpus: 0.25` a full house (200 friends) has its words in 25 ms, the hundredth in 180 ms; at `cpus: 0.5` in 19 and 65.
  It takes 0.2 to 0.25 of a core either way, so the higher number costs the machine nothing and is worth it if it can spare it.
- The image is `node:22-slim`, not `alpine`: the same work took half as much again there (0.30 of a core, not 0.21).

- An older front without the `/heard` part still works: nothing is heard then.
- `keeper.key` in the volume is a random number of the server's own. With it, whoever made a party can still put somebody out after the
  server began again. Nobody's data is in it.
- The front must hand on `Host` (a page is let in only when its own host is the one it asks) and `X-Real-IP` (limits are
  counted for each address; without it all players are counted as one address and 40 is the most that can play).
- If another proxy stands before the front (a content network), `$remote_addr` is that proxy's: set nginx's `real_ip` first.
- The code of a party is in the address of the page (`/p/K7QM4X`), so both nginx files turn the access log off.
- `error_log /dev/null` in the front is for the same reason; turn it on while looking for a fault.
