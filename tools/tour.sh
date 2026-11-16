#!/bin/sh
# The tour: the same stretches of play every time, by script, in the open Editor, and a line of
# numbers for each (Play/Probe): how far the raft got and whether the way it was meant to, how long
# it sat aground, how far it tipped, whether you stayed aboard, the slowest frame, and how much of
# the time the view was inside something solid. No pictures: compare the lines with the last run's
# (tools/tour.txt, kept in git), and look closer only where a number has moved.
# Under ten minutes (B01). Usage: tools/tour.sh [file to write, default tools/tour.txt]
here="$(cd "$(dirname "$0")/.." && pwd)"
out="${1:-$here/tools/tour.txt}"
cd "$here/unity" || exit 1
r() { unity command --no-banner eval --result-only "$1" 2>&1 | tail -1 | tr -d '"'; }
leg() { sleep "$1"; r "return Probe.Instance.Report();" | tee -a "$out.new"; }
# A hurried stretch (Probe.Hurry, or one of Probe's own: BodyTour, Overboard): wait until it is over, then its line.
hleg() { n=0; until [ "$(r 'return Probe.Instance.Finished ? 1 : 0;')" = 1 ] || [ $n -gt 100 ]; do sleep 2; n=$((n+1)); done; r "return Probe.Instance.Report();" | tee -a "$out.new"; }
# Play mode begun and the castaway on the wreck island's beach, its ground made (no longer than 60 s).
ready() {
  n=0; until [ "$(r 'return UnityEngine.Application.isPlaying && Sea.Instance != null && Sailor.Mine != null && Castaway.Instance != null ? 1 : 0;')" = 1 ] || [ $n -gt 30 ]; do sleep 2; n=$((n+1)); done
  sleep 1
  r "Castaway.Instance.Begin(); return 1;" >/dev/null
  n=0; until [ "$(r 'return Castaway.Instance.Begun && !Castaway.Instance.Waiting ? 1 : 0;')" = 1 ] || [ $n -gt 30 ]; do sleep 2; n=$((n+1)); done
  sleep 1
}
RAFT='var raft = UnityEngine.GameObject.Find("Log raft").GetComponent<Boat>(); var s = Sailor.Mine; var c = Castaway.Instance; var home = IslandPlan.Home(1); var wreck = IslandPlan.Wreck(1); var B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; typeof(Sailor).GetField("testGrip", B).SetValue(s, null); raft.row = 0f; raft.steer = 0f;'
rm -f "$out.new"
# (The Editor may still be taking in a compile: wait until it answers.)
n=0; until [ "$(r 'return 1;')" = 1 ] || [ $n -gt 60 ]; do unity status --until-ready >/dev/null 2>&1; sleep 2; n=$((n+1)); done
unity command --no-banner editor set_auto_tick --enabled true >/dev/null 2>&1
unity command --no-banner editor.playmode stop >/dev/null 2>&1; sleep 2
unity command --no-banner editor.playmode start --run-in-background true >/dev/null
ready
echo "$(git -C "$here" log --oneline -1 | cut -c1-70)" | tee -a "$out.new"

# 1. On the wreck island: walk the beach from where you wake to the raft's frame.
r "var s = Sailor.Mine; var c = Castaway.Instance; s.TestLook(() => c.Site + UnityEngine.Vector3.up); var B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; typeof(Sailor).GetField(\"testMove\", B).SetValue(s, new UnityEngine.Vector2(0f, 1f)); typeof(Sailor).GetField(\"testHold\", B).SetValue(s, 2); Probe.Instance.Begin(\"1 walk down the beach to the frame\", UnityEngine.Vector3.zero); return 1;" >/dev/null
leg 8
r "var s = Sailor.Mine; var B = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance; typeof(Sailor).GetField(\"testMove\", B).SetValue(s, UnityEngine.Vector2.zero); s.TestLook(() => null); return 1;" >/dev/null

# 10. One's own body in one's own view (B19), before the raft is built: standing looking straight down and
# up, running, carrying a log looking down, swimming level, down and up, under the water, hanging on to the
# raft's side, aboard with the tiller looking down and back over each shoulder, a dive (Probe.BodyTour, by
# itself in the game: one call). The line says how near the body came to the eyes and how often it was in
# the view; then the castaway is back on the beach and the raft where it is built.
r "Probe.Instance.BodyTour(); return 1;" >/dev/null
n=0; until [ "$(r 'return Probe.Instance.Finished ? 1 : 0;')" = 1 ] || [ $n -gt 40 ]; do sleep 3; n=$((n+1)); done
r "return Probe.Instance.Report();" | tee -a "$out.new"

# 2. Away from the wreck island: the raft built, the sail up, a hand on the tiller held straight.
r "$RAFT c.SkipToRaft(); raft.Sail.set = 1f; s.TestTake(Grip.Tiller, UnityEngine.Vector2.zero); Probe.Instance.Begin(\"2 away from the wreck island under sail\", new UnityEngine.Vector3(wreck.villageWay.x, 0f, wreck.villageWay.y)); Probe.Instance.Hurry(4f, 60f); return 1;" >/dev/null
hleg

# 3. Away from the village by oar: both oars pulled, straight out from the dock.
r "$RAFT c.SkipToVillage(); raft.row = 1f; s.TestTake(Grip.Tiller, UnityEngine.Vector2.zero); var q = UnityEngine.Quaternion.LookRotation(new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y)); raft.Body.rotation = q; raft.transform.rotation = q; Probe.Instance.Begin(\"3 away from the village by oar\", new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y)); Probe.Instance.Hurry(4f, 60f); return 1;" >/dev/null
hleg

# 4. Away from the village under sail: the sail up, the tiller held straight, bow out to sea.
r "$RAFT c.SkipToVillage(); raft.Sail.set = 1f; s.TestTake(Grip.Tiller, UnityEngine.Vector2.zero); var q = UnityEngine.Quaternion.LookRotation(new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y)); raft.Body.rotation = q; raft.transform.rotation = q; Probe.Instance.Begin(\"4 away from the village under sail\", new UnityEngine.Vector3(home.villageWay.x, 0f, home.villageWay.y)); Probe.Instance.Hurry(4f, 60f); return 1;" >/dev/null
hleg

# 5. The open sea: the sail up, running before the wind.
r "$RAFT c.SkipToSea(); raft.Sail.set = 1f; s.TestTake(Grip.Tiller, UnityEngine.Vector2.zero); var w = Sea.Instance.weather.windToward; Probe.Instance.Begin(\"5 the open sea before the wind\", new UnityEngine.Vector3(w.x, 0f, w.y)); Probe.Instance.Hurry(4f, 45f); return 1;" >/dev/null
hleg

# 13. Tied at the dock (B03): at the village, row for the dock's head, take the painter, look at the nearest post
# and let go; the sail up for a minute (how far the bow strays from the post); cast off and row out (how far
# off twenty seconds later). Probe.Moor, at eight times speed.
r "Probe.Instance.Moor(); return 1;" >/dev/null
hleg

# 11. Over the side of the raft in fair weather, under sail (B04): put in the water 8 m astern of it (3 m off
# the beam, as first written, is already within reach), swim at it
# hard, take hold when the ring is on it, haul up (Probe.Overboard, at twice speed, a minute at most).
r "Probe.Instance.Overboard(false, true, 8f); return 1;" >/dev/null
hleg

# 6. The storm, a hand on the anchor's post; and 7. the storm with empty hands.
r "$RAFT c.SkipToStorm(); s.TestTake(Grip.Anchor, UnityEngine.Vector2.zero); Probe.Instance.Begin(\"6 the storm, holding on\", UnityEngine.Vector3.zero); Probe.Instance.Hurry(4f, 40f); return 1;" >/dev/null
hleg
r "$RAFT c.SkipToStorm(); Probe.Instance.Begin(\"7 the storm, hands empty\", UnityEngine.Vector3.zero); Probe.Instance.Hurry(4f, 30f); return 1;" >/dev/null
hleg

# 12. Over the side in the storm, the sail down (B04): the same, a minute and a half at most.
r "Probe.Instance.Overboard(true, true, 8f); return 1;" >/dev/null
hleg

# 8. In the water by the raft, in fair weather: swim round it and under it.
r "$RAFT c.SkipToSea(); s.Strand(raft.transform.position + raft.transform.right * 3f - UnityEngine.Vector3.up * 1.5f, 0f); s.TestLook(() => raft.transform.position - UnityEngine.Vector3.up * 0.6f); typeof(Sailor).GetField(\"testMove\", B).SetValue(s, new UnityEngine.Vector2(0f, 1f)); typeof(Sailor).GetField(\"testHold\", B).SetValue(s, 2); Probe.Instance.Begin(\"8 swimming at and under the raft\", UnityEngine.Vector3.zero); Probe.Instance.Hurry(4f, 20f); return 1;" >/dev/null
hleg

# 9. The first crossing, in a fresh world (Play mode begun again: after the storm the sea stays high
# for minutes, D12, and the wind has moved on): wrecked, the raft built where it is built, the sail
# up, a helmsman (Probe.SteerTo) steering for the village's dock head, the whole world run eight
# times as fast (Probe.Hurry: the raft sails the same, within 5%, B01) until it is within 30 m or 40
# minutes of game time have gone. The Probe puts the time scale back itself, even if this script is
# stopped.
# (Play mode begun again may clear the console: count its errors first.)
before="$(unity command --no-banner console get --level error --result-only 2>&1 | grep -c '"message"')"
unity command --no-banner editor.playmode stop >/dev/null 2>&1; sleep 2
unity command --no-banner editor.playmode start --run-in-background true >/dev/null
ready
r "$RAFT c.SkipToRaft(); var way = new UnityEngine.Vector3(wreck.villageWay.x, 0f, wreck.villageWay.y); raft.Sail.set = 1f; s.TestTake(Grip.Tiller, UnityEngine.Vector2.zero); Probe.Instance.Begin(\"9 the first crossing\", way); Probe.Instance.SteerTo(Village.Instance.DockHead); Probe.Instance.Hurry(8f, 2400f); return 1;" >/dev/null
n=0; until [ "$(r 'return Probe.Instance.Finished ? 1 : 0;')" = 1 ] || [ $n -gt 200 ]; do sleep 3; n=$((n+1)); done
r "return Probe.Instance.Report() + (Probe.Instance.Finished ? \"\" : \" (stopped by the tour's clock)\");" | tee -a "$out.new"
r "Probe.Instance.SteerTo(null); UnityEngine.Time.timeScale = 1f; return 1;" >/dev/null

echo "errors in the console: $((before + $(unity command --no-banner console get --level error --result-only 2>&1 | grep -c '"message"')))" | tee -a "$out.new"
unity command --no-banner editor.playmode stop >/dev/null 2>&1
unity command --no-banner editor set_auto_tick --enabled false >/dev/null 2>&1
if [ -f "$out" ]; then echo "--- against the last run:"; diff "$out" "$out.new" | cut -c1-240; fi
mv "$out.new" "$out"
