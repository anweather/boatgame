#!/bin/sh
# Two copies of the build on this machine, one hosting and one joining it, for some seconds: do they
# agree? (tools/build.sh first.) The joiner takes the tiller and puts it hard over, so the host's boat
# should turn. Prints how far apart the two machines have the raft at the same moment of the shared
# clock, whether each sees both players, and the host's rudder; the reports, the logs and a few
# pictures from each are left in the folder.
#
# With "online" they meet through Unity's Relay by a join code (the project must be linked to Unity
# Cloud, with Relay and Vivox on), and voices are tried: a recording is played into the host's voice
# and the joiner says how loud it hears it.
# With "pull" (after "local" or "online") the joiner goes over the side and hangs on to the raft
# instead of steering, and the host takes hold of it to pull it aboard.
# Usage: tools/net.sh <folder> [seconds, default 40] [local|online] [pull|warp]
out="${1:?folder}"; run="${2:-40}"; how="${3:-local}"
joiner="-net-test-tiller"; hoster=""
[ "$4" = pull ] && { joiner="-net-test-overboard"; hoster="-net-test-pull"; }
# With "warp" both begin wrecked on the island (as a played game does); the host jumps ahead to the
# village and then hurries time on, and the joiner should go with it and keep the same hour.
aboard="-aboard"
[ "$4" = warp ] && { joiner=""; hoster="-net-test-warp"; aboard=""; }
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
if client[-1][3]:
    heard = max(float(r[3][3]) for r in client if r[3])
    print(f"voice on the host: {host[-1][3][0]}; on the joiner: {client[-1][3][0]}, {client[-1][3][1]} other voice(s), {client[-1][3][2]} placed at a body; loudest it heard the host: {heard:.4f} (0 is silence)")
EOF
if [ "$4" = warp ]; then
  for who in host client; do
    echo "$who, before the jump:  $(grep -m1 'clients=' "$out/$who.txt" | sed 's/listening=[A-Za-z]* clients=[-0-9]* //' | cut -c1-250)"
    echo "$who, at the end:       $(tail -1 "$out/$who.txt" | sed 's/listening=[A-Za-z]* clients=[-0-9]* //' | cut -c1-250)"
  done
fi
grep -il "exception" "$out"/*.log | sed 's/^/an exception in /'
grep -h "NET VOICE\|NET STATUS could\|NET PULL\|NET WARP\|NET FASTER\|NET STORM" "$out"/*.log | sort | uniq -c | cut -c1-200
