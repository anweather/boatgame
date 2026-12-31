#!/usr/bin/env bash
# Brings the web game on this machine to the version that is tagged `live` in the registry. A new version is first tried beside the running one, in containers, a network and an empty volume of its own on ports nobody knows, and without the key for the people's minds; only when it is healthy there does it take the other's place, and if it is not healthy in that place either, the last good one is put back. Meant to be run each two minutes (web-game-update.timer); it asks the registry, nobody asks this machine. It writes one line to update.log when something has changed or gone wrong, or when its own files are not those the version was made with, and nothing else. What it remembers is in state/ (`good` and `sick`: the version kept, the one that failed; sick.log: what the failed one said; old: which files were last said to be old; trying: a trial has not been cleared away yet; no-login: an empty Docker folder, so that no old login saved on this machine is sent along when the images are fetched, which need none), the files of the version before in before/, for pages still open in a player's browser. It never touches .env or what players said (the volume `heard`). Usage: ./update.sh, or ./update.sh again (starts the good version again, after a change in .env)
set -u
cd "$(dirname "$(readlink -f "$0")")" || exit 1
umask 022
unset WEB_GAME_ROOM_IMAGE WEB_GAME_PAGES_IMAGE
mkdir -p state/no-login before
exec 9> state/lock
flock -n 9 || exit 0

Kept=web-game-kept
Within=${WEB_GAME_WITHIN:-60}
Trial=boatgame-web-trial
TrialNeeds=250
Free=${WEB_GAME_FREE:-$(awk '/^MemAvailable:/ { print int($2 / 1024) }' /proc/meminfo)}

says() {
  printf '%s %s\n' "$(date -u +%FT%TZ)" "$1" | tee -a update.log
  if [ "$(wc -l < update.log)" -gt 1000 ]; then
    tail -n 500 update.log > state/log && cat state/log > update.log && rm state/log
  fi
}

says_once() {
  [ "$(cat state/said 2> /dev/null)" = "$1" ] && return
  says "$1"
  printf '%s\n' "$1" > state/said
}

remembered() { cat "state/$1" 2> /dev/null; }

remembers() { printf '%s\n' "$2" > "state/$1.new" && mv "state/$1.new" "state/$1"; }

id_of() { docker image inspect -f '{{.Id}}' "$1" 2> /dev/null; }

commit_of() { docker image inspect -f '{{index .Config.Labels "org.opencontainers.image.revision"}}' "$1" 2> /dev/null; }

fetches() {
  local host
  host=${DOCKER_HOST:-$(docker context inspect -f '{{.Endpoints.docker.Host}}' 2> /dev/null)}
  DOCKER_HOST=$host DOCKER_CONFIG=$PWD/state/no-login timeout -k 10 900 docker pull -q "$1" > /dev/null 2> state/refused 9>&-
}

runs() {
  local s c
  for s in room pages; do
    c=$(docker compose ps -q "$s" 2> /dev/null)
    [ -n "$c" ] || return 1
    [ "$(docker inspect -f '{{.State.Running}} {{.Image}}' "$c")" = "true $(id_of "$Kept-$s:$1")" ] || return 1
  done
}

starts() {
  WEB_GAME_ROOM_IMAGE=$Kept-room:$1 WEB_GAME_PAGES_IMAGE=$Kept-pages:$1 timeout -k 10 120 docker compose up -d --pull never > state/started 2>&1 9>&-
}

answers() {
  local at
  at=$(docker compose port "$1" "$2" 2> /dev/null) && [ -n "$at" ] || return 1
  curl --noproxy '*' -fsS --max-time 3 "http://$at$3" 2> /dev/null | grep -q -- "$4"
}

healthy() {
  local until=$((SECONDS + Within)) well=0 commit
  commit=$(commit_of "$Kept-room:$1")
  while [ "$SECONDS" -lt "$until" ]; do
    if answers room 8090 /healthz '"ok":true' && answers room 8090 /version "$commit" && answers pages 8080 /version "$commit" && answers pages 8080 / '<html'; then
      well=$((well + 1))
      [ "$well" -ge 3 ] && return 0
    else
      well=0
    fi
    sleep 1
  done
  return 1
}

in_the_trial() {
  ANTHROPIC_API_KEY='' WEB_GAME_MINDS=0 WEB_GAME_MINDS_OWNER='' COMPOSE_PROJECT_NAME=$Trial WEB_GAME_PORT=0 WEB_GAME_ROOM_PORT=0 "$@"
}

ends_trial() {
  [ -e state/trying ] || return 0
  in_the_trial timeout -k 10 60 docker compose down --volumes --timeout 2 > /dev/null 2>&1 9>&- && rm -f state/trying
}

keeps_what_it_said() {
  docker compose logs --no-color --tail 50 > state/sick.log 2>&1
  cat state/started >> state/sick.log
}

stands_the_trial() {
  : > state/trying
  in_the_trial starts "$1" && in_the_trial healthy "$1"
  local is=$?
  [ "$is" = 0 ] || in_the_trial keeps_what_it_said
  ends_trial
  return "$is"
}

says_which_files_are_old() {
  local all file its at old=
  all=$(docker image inspect -f '{{index .Config.Labels "web-game.updater"}}' "$Kept-room:$1" 2> /dev/null)
  for file in $all; do
    its=${file#*=} file=${file%%=*}
    for at in "$file" "$HOME/.config/systemd/user/$file"; do
      [ ! -f "$at" ] || [ "$(sha256sum < "$at" | cut -c 1-12)" = "$its" ] || old="$old $file"
    done
  done
  [ "$old" = "$(remembered old)" ] && return
  [ -z "$old" ] || says "not the files that $1 was made with:$old; README.md says how to bring them"
  remembers old "$old"
}

keeps_files_of_before() {
  rm -rf state/before
  docker compose cp pages:/site state/before > /dev/null 2>&1 || return 0
  chmod -R u+w,a+rX state/before
  rm -rf before && mv state/before before
}

forgets_all_but() {
  docker image ls --format '{{.Repository}}:{{.Tag}}' | grep "^$Kept-\(room\|pages\):" | grep -v ":\($1\|${2:-$1}\)\$" | xargs -r docker image rm > /dev/null 2>&1
  docker image prune -f --filter label=web-game.print > /dev/null 2>&1
}

goes_back() {
  if [ -z "$1" ]; then
    says "$2; there is no good one to go back to yet"
  elif starts "$1" && healthy "$1"; then
    says "$2; back to $1"
  else
    says "$2; and $1 did not come back healthy either: look at it by hand"
  fi
}

good=$(remembered good)
ends_trial

if [ "${1:-}" = again ]; then
  [ -n "$good" ] || { says 'there is no good version yet'; exit 1; }
  if starts "$good" && healthy "$good"; then says "$good started again"; exit 0; fi
  says "$good was started again and is not healthy"
  exit 1
fi

names=$(docker compose config --images 2> state/refused) || { says_once 'docker or the compose file refuses: see state/refused'; exit 1; }
room=$(grep -m 1 'web-game-room' <<< "$names")
pages=$(grep -m 1 'web-game-pages' <<< "$names")

for image in "$room" "$pages"; do
  fetches "$image" && continue
  says_once 'the registry did not give the images; what runs stays'
  [ -z "$good" ] || runs "$good" || starts "$good"
  exit 1
done

commit=$(commit_of "$room")
if [ -z "$commit" ] || [ "$commit" != "$(commit_of "$pages")" ]; then
  says_once 'the two live images are not of one version; waiting for the other one'
  [ -z "$good" ] || runs "$good" || starts "$good"
  exit 0
fi
live=${commit:0:12}-$(printf '%s %s' "$(id_of "$room")" "$(id_of "$pages")" | sha256sum | cut -c 1-8)
[ "$(remembered sick)" = "$live" ] || rm -f state/sick
[ "$live" != "$good" ] || says_which_files_are_old "$good"

if [ "$live" = "$good" ] || [ -e state/sick ]; then
  if [ -z "$good" ] || runs "$good"; then rm -f state/said; exit 0; fi
  if starts "$good" && healthy "$good"; then says "$good was not running, and is again"; exit 0; fi
  says_once "$good was not running, and does not come up healthy"
  exit 1
fi

docker tag "$room" "$Kept-room:$live" && docker tag "$pages" "$Kept-pages:$live" || exit 1
from=$SECONDS
tried=
if [ -n "$(docker compose ps -q --status running room 2> /dev/null)" ]; then
  if [ "$Free" -lt "$TrialNeeds" ]; then
    tried=", not tried beside it first: $Free MB of memory were free, $TrialNeeds are needed"
  elif stands_the_trial "$live"; then
    tried=", tried beside it for $((SECONDS - from)) s"
  else
    remembers sick "$live"
    says "$live was not healthy within $Within s beside ${good:-what ran here}, which runs on; no player met it"
    exit 1
  fi
fi
if [ -z "$good" ] || runs "$good"; then keeps_files_of_before; fi
from=$SECONDS
if starts "$live" && healthy "$live"; then
  remembers good "$live"
  rm -f state/said
  says "$live is up after $((SECONDS - from)) s${good:+, before it $good}$tried"
  says_which_files_are_old "$live"
  forgets_all_but "$live" "$good"
  exit 0
fi
keeps_what_it_said
remembers sick "$live"
goes_back "$good" "$live was not healthy within $Within s"
exit 1
