#!/bin/sh
# Two copies of the build on this machine, one hosting and one joining it, for some seconds: do they
# agree? (tools/build.sh first.) The joiner takes the tiller and puts it hard over, so the host's boat
# should turn. Prints how far apart the two machines have the raft at the same moment of the shared
# clock, whether each sees both players, and the host's rudder; the reports, the logs and a few
# pictures from each are left in the folder.
# Usage: tools/net.sh <folder> [seconds, default 40]
out="${1:?folder}"; run="${2:-40}"
mkdir -p "$out"; out="$(cd "$out" && pwd)"; rm -rf "$out"/*.txt "$out"/*.log "$out"/hostfilm "$out"/clientfilm
here="$(cd "$(dirname "$0")/.." && pwd)"
exe="$here/unity/Builds/Windows/Boat.exe"
[ -f "$exe" ] || { echo "no build: tools/build.sh first"; exit 1; }
w="$(cygpath -w "$out")"
"$exe" -screen-width 1280 -screen-height 720 -screen-fullscreen 0 -host-local -net-film "$w\\hostfilm" -net-report "$w\\host.txt" -logFile "$w\\host.log" >/dev/null 2>&1 &
sleep 6
"$exe" -screen-width 1280 -screen-height 720 -screen-fullscreen 0 -join-address 127.0.0.1 -net-test-tiller -net-film "$w\\clientfilm" -net-report "$w\\client.txt" -logFile "$w\\client.log" >/dev/null 2>&1 &
sleep "$run"
taskkill //IM Boat.exe //F >/dev/null 2>&1
sleep 1
python - "$out" <<'EOF'
import re, sys, os
folder = sys.argv[1]
def rows(name):
    out = []
    for line in open(os.path.join(folder, name)):
        m = re.search(r'clock=([\d.]+)', line)
        raft = re.search(r'Log raft at \(([-\d.]+),([-\d.]+),([-\d.]+)\) water=([-\d.]+) heading=(\d+) rudder=(-?\d+)', line)
        if m and raft: out.append((float(m.group(1)), tuple(map(float, raft.groups())), len(re.findall(r'player \d+', line))))
    return out
host, client = rows('host.txt'), rows('client.txt')
def at(clock):
    for a, b in zip(host, host[1:]):
        if a[0] <= clock <= b[0] and b[0] > a[0]:
            f = (clock - a[0]) / (b[0] - a[0])
            return tuple(x + (y - x) * f for x, y in zip(a[1], b[1]))
worst = floats = 0.0
n = 0
for clock, raft, players in client:
    h = at(clock)
    if h is None or players < 2: continue
    n += 1
    worst = max(worst, ((raft[0] - h[0]) ** 2 + (raft[2] - h[2]) ** 2) ** 0.5)
    floats = max(floats, abs((raft[1] - raft[3]) - (h[1] - h[3])))
print(f"{n} moments compared: the raft at most {worst:.2f} m apart, its height over its own water at most {floats:.2f} m apart")
print("host sees", host[-1][2], "players, client sees", client[-1][2] if client else 0)
print("the host's rudder with the joiner at the tiller:", int(host[-1][1][5]), "degrees (35 is hard over)")
EOF
grep -il "exception" "$out"/*.log | sed 's/^/an exception in /'
