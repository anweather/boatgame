#!/bin/sh
cd "$(dirname "$0")"
run() { for a in "$@"; do python3 gathering.py "$a" > "out/log-$(echo "$a" | tr -c 'a-z0-9\n' '-').txt" 2>&1 || echo "failed: $a"; done; }
run home: rest:0 looks:0 village:0 places:0 households:2 &
run own: rest:1 looks:1 village:1 places:1 places:4 &
run deck:nor deck:low rest:2 looks:2 households:0 places:2 &
run by_the_hut: looks:3 households:1 places:3 &
wait
python3 sheets.py crowd rest households village looks deck places
