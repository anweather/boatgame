#!/bin/sh
# Two copies of the build on this machine, one hosting and one joining it, for some seconds: do they
# agree? (tools/build.sh first.) The joiner takes the tiller and puts it hard over, so the host's boat
# should turn. Prints how far apart the two machines have the raft at the same moment of the shared
# clock, whether each sees both players, and the host's rudder and each one's rudder blade as drawn (B36); the reports, the logs and a few
# pictures from each are left in the folder.
#
# With "online" they meet through Unity's Relay by a join code (the project must be linked to Unity
# Cloud, with Relay and Vivox on), and voices are tried: a recording is played into the host's voice
# and the joiner says how loud it hears it.
# With "pull" (after "local" or "online") the joiner goes over the side and hangs on to the raft
# instead of steering, and the host takes hold of it to pull it aboard.
# Usage: tools/net.sh <folder> [seconds, default 40] [local|online] [pull|warp|build|edge|save|tie|breeze]
out="${1:?folder}"; run="${2:-40}"; how="${3:-local}"
joiner="-net-test-tiller"; hoster=""
[ "$4" = pull ] && { joiner="-net-test-overboard"; hoster="-net-test-pull"; }
# With "warp" both begin wrecked on the island (as a played game does); the host jumps ahead to the
# village and then hurries time on, and the joiner should go with it and keep the same hour.
aboard="-aboard"
[ "$4" = warp ] && { joiner=""; hoster="-net-test-warp"; aboard=""; }
# With "build" both begin wrecked and build the raft together by script (Net/NetBuildTest): the joiner carries
# part 0 to the frame, the host drops part 1 at the camp and then lays it, both reach for part 2 at the same
# moment (one only may have it), and the host lays the rest. Printed: whether the two agreed on every part.
[ "$4" = build ] && { joiner="-net-test-build"; hoster="-net-test-build"; aboard=""; }
# With "edge" the joiner stands at the raft's starboard edge, hands open, twelve seconds in (B27): printed is
# the host's raft's roll before and after (the host weighs its crew where they stand).
[ "$4" = edge ] && { joiner="-net-test-edge"; }
# With "save" both begin wrecked; the host saves, jumps to the open sea, and loads (B16): printed is where the
# joiner was at the save and where it is after the load, on both machines.
[ "$4" = save ] && { hoster="-net-test-save"; joiner="-net-test-still"; aboard=""; }
# With "tie" the host lays the raft at the dock's head and the joiner makes it fast by its painter (B03): printed
# is whether the host's raft was tied and how far its bow strayed from the post afterwards.
[ "$4" = tie ] && { hoster="-net-test-tie"; joiner="-net-test-tie"; }
# With "breeze" both begin wrecked; the host makes the raft with both aboard while the first breeze blows, then lays
# it 40 m off the village's dock's head, where the breeze is let go (B35): printed is how far apart the two machines
# have the wind, while it blows and after (give it 160 s: the breeze takes 90 s to give way).
[ "$4" = breeze ] && { hoster="-net-test-breeze"; joiner="-net-test-still"; aboard=""; }
mkdir -p "$out"; out="$(cd "$out" && pwd)"; rm -rf "$out"/*.txt "$out"/*.log "$out"/hostfilm "$out"/clientfilm
here="$(cd "$(dirname "$0")/.." && pwd)"
exe="$here/unity/Builds/Windows/Boat.exe"
[ -f "$exe" ] || { echo "no build: tools/build.sh first"; exit 1; }
w="$(cygpath -w "$out")"
common="$aboard -screen-width 1280 -screen-height 720 -screen-fullscreen 0"
if [ "$how" = online ]; then
  # A voice to send: a second and a half of a rising tone, over and over, at 48 kHz.
  python - "$out/voice.wav" <<'EOF'
import math, struct, sys, wave
w = wave.open(sys.argv[1], 'wb'); w.setnchannels(1); w.setsampwidth(2); w.setframerate(48000)
frames = bytearray()
for n in range(48000 * 20):
    t = n / 48000.0
    frames += struct.pack('<h', int(12000 * math.sin(2 * math.pi * (220 + 300 * (t % 1.5)) * t) * (0.6 + 0.4 * math.sin(t * 9))))
w.writeframes(bytes(frames)); w.close()
EOF
  "$exe" $common $hoster -host-online -net-voice-inject "$w\\voice.wav" -net-film "$w\\hostfilm" -net-report "$w\\host.txt" -logFile "$w\\host.log" >/dev/null 2>&1 &
  code=""; n=0
  until [ -n "$code" ] || [ $n -gt 60 ]; do sleep 1; n=$((n+1)); code="$(grep -o 'NET JOIN CODE [A-Z0-9]*' "$out/host.log" 2>/dev/null | head -1 | cut -d' ' -f4)"; done
  [ -z "$code" ] && { echo "the host got no join code:"; grep "NET " "$out/host.log" | head -5; taskkill //IM Boat.exe //F >/dev/null 2>&1; exit 1; }
  echo "join code $code"
  "$exe" $common -join-code "$code" $joiner -net-film "$w\\clientfilm" -net-report "$w\\client.txt" -logFile "$w\\client.log" >/dev/null 2>&1 &
else
  "$exe" $common $hoster -host-local -net-film "$w\\hostfilm" -net-report "$w\\host.txt" -logFile "$w\\host.log" >/dev/null 2>&1 &
  sleep 6
  "$exe" $common -join-address 127.0.0.1 $joiner -net-film "$w\\clientfilm" -net-report "$w\\client.txt" -logFile "$w\\client.log" >/dev/null 2>&1 &
fi
sleep "$run"
taskkill //IM Boat.exe //F >/dev/null 2>&1
sleep 1
python - "$out" <<'EOF'
import re, sys, os
folder = sys.argv[1]
def rows(name):
    out = []
    path = os.path.join(folder, name)
    if not os.path.exists(path): return out
    for line in open(path):
        m = re.search(r'clock=([\d.]+)', line)
        raft = re.search(r'Log raft at \(([-\d.]+),([-\d.]+),([-\d.]+)\) water=([-\d.]+) heading=(\d+) rudder=(-?\d+)', line)
        voice = re.search(r'voice (.*?) others=(\d+) placed=(\d+) heard=([\d.]+)', line)
        if m and raft: out.append((float(m.group(1)), tuple(map(float, raft.groups())), len(re.findall(r'player \d+', line)), voice.groups() if voice else None))
    return out
host, client = rows('host.txt'), rows('client.txt')
if not host or not client:
    print("no report from", "the host" if not host else "the joiner"); sys.exit(1)
def at(clock):
    for a, b in zip(host, host[1:]):
        if a[0] <= clock <= b[0] and b[0] > a[0]:
            f = (clock - a[0]) / (b[0] - a[0])
            return tuple(x + (y - x) * f for x, y in zip(a[1], b[1]))
worst = floats = 0.0
n = 0
for clock, raft, players, _ in client:
    h = at(clock)
    if h is None or players < 2: continue
    n += 1
    worst = max(worst, ((raft[0] - h[0]) ** 2 + (raft[2] - h[2]) ** 2) ** 0.5)
    floats = max(floats, abs((raft[1] - raft[3]) - (h[1] - h[3])))
print(f"{n} moments compared: the raft at most {worst:.2f} m apart, its height over its own water at most {floats:.2f} m apart")
print("host sees", host[-1][2], "players, client sees", client[-1][2])
print("the host's rudder with the joiner at the tiller:", int(host[-1][1][5]), "degrees (35 is hard over)")
def blade(name):
    path = os.path.join(folder, name)
    last = None
    if os.path.exists(path):
        for line in open(path):
            b = re.search(r'Log raft at .*? rudder=(-?\d+) roll=[-\d.]+ blade=(-?[\d.]+)', line)
            if b: last = (int(b.group(1)), float(b.group(2)))
    return last
hb, cb = blade('host.txt'), blade('client.txt')
if hb and cb:
    print(f"the raft's blade as drawn (+ trailing edge to starboard): the host's {hb[1]:.1f} deg at rudder {hb[0]}, the joiner's copy {cb[1]:.1f} deg at rudder {cb[0]} (B36)")
if client[-1][3]:
    heard = max(float(r[3][3]) for r in client if r[3])
    print(f"voice on the host: {host[-1][3][0]}; on the joiner: {client[-1][3][0]}, {client[-1][3][1]} other voice(s), {client[-1][3][2]} placed at a body; loudest it heard the host: {heard:.4f} (0 is silence)")
EOF
if [ "$4" = warp ]; then
  for who in host client; do
    echo "$who, before the jump:  $(grep -m1 'clients=' "$out/$who.txt" | sed 's/listening=[A-Za-z]* clients=[-0-9]* //' | cut -c1-250)"
    echo "$who, at the end:       $(tail -1 "$out/$who.txt" | sed 's/listening=[A-Za-z]* clients=[-0-9]* //' | cut -c1-250)"
  done
  python - "$out" <<'EOF'
import re, sys, os
folder = sys.argv[1]
for who in ('host', 'client'):
    rows = []
    for line in open(os.path.join(folder, who + '.txt')):
        m = re.search(r't=([\d.]+) .*?clock=([\d.]+) world=([\d.]+) hour=[-\d.]+ times=([\d.]+)', line)
        if m: rows.append(tuple(map(float, m.groups())))
    fast = [r for r in rows if r[3] > 1.5]
    if len(fast) < 3:
        print(f"{who}: the whole game was never hurried ({len(fast)} lines at times 2)"); continue
    a, b = fast[1], fast[-1]
    print(f"{who}: the whole game at x{b[3]:.0f} for {b[0] - a[0]:.0f} s of real time: the shared clock ran {(b[1] - a[1]) / (b[0] - a[0]):.2f} s a second, the world's {(b[2] - a[2]) / (b[0] - a[0]):.2f}")
EOF
fi
if [ "$4" = build ]; then
  python - "$out" <<'EOF'
import re, sys, os
folder = sys.argv[1]
def lines(name):
    out = []
    path = os.path.join(folder, name)
    if not os.path.exists(path): return out
    for line in open(path, errors='replace'):
        m = re.search(r'NET BUILD clock=([\d.]+) (\w+) doing=(\S+) \| logs=(\d+) mast=(\w+) done=(\w+) held=(-?\d+) \| parts(.*?) \| carried(.*?)(?: \| raft ([-\d.]+),([-\d.]+),([-\d.]+) stowed=(\w+))?$', line.strip())
        if not m: continue
        parts = [(int(a), int(b), float(x), float(y), float(z)) for a, b, x, y, z in re.findall(r'(\d+):(\d+)@([-\d.]+),([-\d.]+),([-\d.]+)', m.group(8))]
        carried = [(int(a), float(d)) for a, d in re.findall(r'(\d+):([\d.]+)', m.group(9))]
        raft = (float(m.group(10)), float(m.group(12))) if m.group(10) else None
        out.append(dict(clock=float(m.group(1)), doing=m.group(3), logs=int(m.group(4)), done=m.group(6) == 'True', held=int(m.group(7)), parts=parts, carried=carried, raft=raft, stowed=m.group(13)))
    return out
host, joiner = lines('host.log'), lines('client.log')
if not host or not joiner:
    print("build: no NET BUILD lines from", "the host" if not host else "the joiner"); sys.exit(0)
pairs = []
for j in joiner:
    h = min(host, key=lambda h: abs(h['clock'] - j['clock']))
    if abs(h['clock'] - j['clock']) < 0.6: pairs.append((h, j))
agree = run = longest = 0
worst_run_at = None
for h, j in pairs:
    same = len(h['parts']) == len(j['parts']) and all(a[1] == b[1] for a, b in zip(h['parts'], j['parts'])) and h['logs'] == j['logs']
    if same: agree += 1; run = 0
    else:
        run += 1
        if run > longest: longest, worst_run_at = run, (h['clock'], [a[1] for a in h['parts']], [b[1] for b in j['parts']], h['logs'], j['logs'])
print(f"build: the two agreed on every part's state and the logs laid at {agree} of {len(pairs)} moments; the longest disagreement {longest * 0.5:.1f} s" + (f" (at clock {worst_run_at[0]:.1f}: host {worst_run_at[1]} logs {worst_run_at[3]}, joiner {worst_run_at[2]} logs {worst_run_at[4]})" if worst_run_at else ""))
# A part lying still on the host: how far the joiner has it from there.
prev = {}
far = 0.0; n = 0
for h, j in pairs:
    for a, b in zip(h['parts'], j['parts']):
        was = prev.get(a[0])
        prev[a[0]] = a
        if a[1] == 0 and b[1] == 0 and was and was[1] == 0 and ((a[2]-was[2])**2 + (a[3]-was[3])**2 + (a[4]-was[4])**2) ** 0.5 < 0.05:
            n += 1
            far = max(far, ((a[2]-b[2])**2 + (a[3]-b[3])**2 + (a[4]-b[4])**2) ** 0.5)
print(f"build: a part lying still, the two had it at most {far:.2f} m apart ({n} looks)")
for who, ls in (('the host', host), ('the joiner', joiner)):
    d = [c[1] for l in ls for c in l['carried']]
    print(f"build: on {who}'s machine the part the other carried was at most {max(d) if d else 0:.2f} m from the other's eyes ({len(d)} looks)")
for who, ls in (('host', host), ('joiner', joiner)):
    l = ls[-1]
    print(f"build: the {who} at the end: done={l['done']} logs={l['logs']} raft at {l['raft']} stowed={l['stowed']}")
if host[-1]['raft'] and joiner[-1]['raft']:
    a, b = host[-1]['raft'], joiner[-1]['raft']
    print(f"build: the raft {((a[0]-b[0])**2 + (a[1]-b[1])**2) ** 0.5:.2f} m apart at the end")
# The race for part 2: in the seconds after both reached for it, who holds it on each machine.
for who, ls in (('host', host), ('joiner', joiner)):
    took = [l for l in ls if l['doing'].startswith('took_part_2')]
    if not took: print(f"build: the {who} never reached for part 2"); continue
    t = took[0]['clock']
    after = [l for l in ls if t + 1.8 < l['clock'] < t + 3.8]
    print(f"build: the race, on the {who}'s machine 2 to 3.5 s after: part 2's state " + ",".join(str(l['parts'][2][1]) for l in after) + "; in its own hands " + ",".join(str(l['held']) for l in after))
EOF
fi
if [ "$4" = tie ]; then
  grep -h "NET TIE\|NET MOOR" "$out"/*.log | cut -c1-120
  for who in host client; do
    t="$(grep "tied to post" "$out/$who.txt" | sed 's/.*Log raft tied to post \([0-9]*\) on \([0-9.]*\) m, \([0-9.]*\) m from it.*/\1 \2 \3/')"
    echo "tie: on the $who's machine the raft was tied in $(echo "$t" | grep -c .) reports; the line and the bow's distance from the post at most: $(echo "$t" | awk 'BEGIN{m=0} {if ($3>m) m=$3; l=$2} END{print l" m, "m" m"}')"
  done
fi
if [ "$4" = save ]; then
  python - "$out" <<'EOF'
import re, sys, os
folder = sys.argv[1]
clocks = {}
for line in open(os.path.join(folder, 'host.log'), errors='replace'):
    m = re.search(r'NET SAVE (saved|jumped to the open sea|loaded) at clock ([\d.]+)', line)
    if m: clocks[m.group(1)] = float(m.group(2))
if 'loaded' not in clocks: print("save: the host never loaded", clocks); sys.exit(0)
def joiner(name):
    rows = []
    for line in open(os.path.join(folder, name)):
        c = re.search(r'clock=([\d.]+)', line)
        p = re.search(r'player 1( \(me\))? at \(([-\d.]+),([-\d.]+),([-\d.]+)\) on (\S+)', line)
        if c and p: rows.append((float(c.group(1)), float(p.group(2)), float(p.group(4)), p.group(5)))
    return rows
for who, name in (('host', 'host.txt'), ('joiner', 'client.txt')):
    rows = joiner(name)
    at_save = min(rows, key=lambda r: abs(r[0] - clocks['saved']))
    jumped = [r for r in rows if clocks['jumped to the open sea'] + 2 < r[0] < clocks['loaded']]
    end = rows[-1]
    gap = ((end[1] - at_save[1]) ** 2 + (end[2] - at_save[2]) ** 2) ** 0.5
    print(f"save: on the {who}'s machine the joiner was at ({at_save[1]:.1f}, {at_save[2]:.1f}) {at_save[3]} at the save, "
          f"{jumped[-1][3] if jumped else '?'} after the jump, and at the end at ({end[1]:.1f}, {end[2]:.1f}) {end[3]}: {gap:.1f} m from where it was")
EOF
  grep -h "NET PUT BACK\|SAVE loaded\|SAVE written" "$out"/*.log | cut -c1-160
fi
if [ "$4" = breeze ]; then
  python - "$out" <<'EOF2'
import re, sys, os
folder = sys.argv[1]
def rows(name):
    out = []
    for line in open(os.path.join(folder, name), errors='replace'):
        w = re.search(r'world=([\d.]+)', line)
        m = re.search(r'wind toward ([\d.]+) at ([\d.]+) breeze (blowing|none|until [\d.]+)', line)
        c = re.search(r'clients=(-?\d+)', line)
        if w and m: out.append((float(w.group(1)), float(m.group(1)), float(m.group(2)), m.group(3)))
    return out
host, joiner = rows('host.txt'), rows('client.txt')
if not host or not joiner: print("breeze: no wind in the reports of", "the host" if not host else "the joiner"); sys.exit(0)
def at(clock):
    for a, b in zip(host, host[1:]):
        if a[0] <= clock <= b[0] and b[0] > a[0]:
            f = (clock - a[0]) / (b[0] - a[0])
            d = (b[1] - a[1] + 180) % 360 - 180
            return (a[1] + d * f) % 360, a[2] + (b[2] - a[2]) * f, a[3], b[3]
for state in ('blowing', 'until'):
    worst_a = worst_s = 0.0; n = 0
    for clock, toward, strength, breeze in joiner:
        h = at(clock)
        if h is None or not breeze.startswith(state) or not h[2].startswith(state) or not h[3].startswith(state): continue
        n += 1
        worst_a = max(worst_a, abs((toward - h[0] + 180) % 360 - 180))
        worst_s = max(worst_s, abs(strength - h[1]))
    print(f"breeze: {'while it blows' if state == 'blowing' else 'after it is let go'}: {n} moments compared, the joiner's wind at most {worst_a:.2f} deg and {worst_s:.3f} of strength from the host's")
for who, rs in (('host', host), ('joiner', joiner)):
    print(f"breeze: the {who}'s wind: first {rs[0][1]:.1f} deg at {rs[0][2]:.2f} ({rs[0][3]}), last {rs[-1][1]:.1f} deg at {rs[-1][2]:.2f} ({rs[-1][3]}) at world {rs[-1][0]:.0f} s")
EOF2
  grep -h "NET BREEZE\|BREEZE let go\|BREEZE +" "$out"/host.log | cut -c1-220
fi
if [ "$4" = edge ]; then
  python - "$out" <<'EOF'
import re, sys, os
folder = sys.argv[1]
edge = None
for line in open(os.path.join(folder, 'client.log'), errors='replace'):
    if 'NET EDGE' in line: edge = True
rows = []
for line in open(os.path.join(folder, 'host.txt')):
    m = re.search(r'clients=(\d+).*?Log raft at .*? roll=([-\d.]+)', line)
    if m: rows.append((int(m.group(1)), float(m.group(2))))
both = [r for c, r in rows if c > 1]
if not both or edge is None: print("edge: the joiner never stood at the edge" if edge is None else "edge: no report with both players"); sys.exit(0)
# The joiner joins and stands at the edge twelve seconds into its own run: the first reports with both
# aboard are before, the last ten after.
before, after = both[:6], both[-10:]
print(f"edge: the host's raft's roll with the joiner in the middle {sum(before)/len(before):+.1f} deg ({len(before)} looks), at the starboard edge {sum(after)/len(after):+.1f} deg ({len(after)} looks)")
EOF
fi
grep -il "exception" "$out"/*.log | sed 's/^/an exception in /'
grep -h "NET VOICE\|NET STATUS could\|NET PULL\|NET WARP\|NET FASTER\|NET STORM" "$out"/*.log | sort | uniq -c | cut -c1-200
