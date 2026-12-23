#!/bin/sh
cd "$(dirname "$0")"
run() { for a in "$@"; do python3 pictures.py "$a" > "out/log-$(echo "$a" | tr -c 'a-z0-9\n' '-').txt" 2>&1 || echo "failed: $a"; done; }
python3 -c "
from wear import *
for s in ('third', 'half', 'two'): folk.points(s)
for k in GARMENT: garment_points(k)"
run strengths:third strengths:half strengths:two family:0 family:1 family:back &
run faces:0r faces:0s faces:1r faces:1s poses:oar poses:haul &
run poses:sit poses:lie poses:wave poses:coconut crew:nor4 crew:low4 nearfar: &
run crew:nor15 crew:low15 crew:nor40 crew:low40 beside: numbers:0 numbers:1 strangers:0 strangers:1 &
wait
echo all pictures done
