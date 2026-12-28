#!/bin/sh
cd "$(dirname "$0")"
for v in first,gossip,greets child,elder,father close,angry,swims sleeps,bell,ideas; do timeout 100 node look.mjs making/out/page$1 $1 $v & done; wait
cd making/out/page$1 && python3 ../montage.py m1.jpg ${2:-2} first gossip greets child elder father && python3 ../montage.py m2.jpg ${2:-2} close angry swims sleeps bell ideas
