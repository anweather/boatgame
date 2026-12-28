#!/bin/sh
cd "$(dirname "$0")"
python3 making/pack.py page/people | tail -${2:-1}
for s in ${1:-ten faces ideas}; do node sheets.mjs "$s" "making/out/$s.jpg" & done
wait
