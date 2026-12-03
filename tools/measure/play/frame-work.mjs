#!/usr/bin/env node
// What T86 and T85 spare a frame, counted in the open Editor's Play mode: standing still under the forest island's trees, the bytes of tree and plant places drawn a frame against those sent to the graphics card (ForestStand.DrawnBytes, UploadedBytes; before T86 every drawn byte was sent every frame); walking a beach for 10 s, how often the footprints' mesh was built (Footprints.Rebuilt; before T86 every frame while a print faded); aboard the raft at sea, the sails reshaped and skipped (BoatRig.SailsShaped, SailsSkipped) a frame.
import * as editor from '../../lib/editor.mjs';

const usage = 'node tools/measure/play/frame-work.mjs\n    a line each: "under the forest: ...", "walking the beach: ...", "aboard at sea: ..."';
if (process.argv.includes('--help') || process.argv.includes('-h')) { console.log(usage); process.exit(0); }
const r = async (code) => editor.text(await editor.evaluate(code));
const inv = 'var inv = System.Globalization.CultureInfo.InvariantCulture;';
const counts = 'return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}|{1}|{2}|{3}|{4}|{5}", ForestStand.DrawnBytes, ForestStand.UploadedBytes, Footprints.Instance != null ? Footprints.Instance.Rebuilt : 0, BoatRig.SailsShaped, BoatRig.SailsSkipped, UnityEngine.Time.frameCount);';
const read = async () => (await r(counts)).split('|').map(Number);
const over = async (seconds) => {
  const a = await read();
  await editor.seconds(seconds);
  const b = await read();
  const frames = Math.max(1, b[5] - a[5]);
  return { frames, drawn: (b[0] - a[0]) / frames, sent: (b[1] - a[1]) / frames, rebuilt: b[2] - a[2], shaped: (b[3] - a[3]) / frames, skipped: (b[4] - a[4]) / frames };
};

let ok = false;
try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.openScene();
  await editor.autoTick(true);
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Castaway.Instance != null && Sailor.Mine != null' });
  await r('if (!Castaway.Instance.CanSkip) Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 60, what: 'the skip points open' });
  await r('Castaway.Instance.SkipToOpenSea(); return 1;');
  await editor.seconds(4);
  let m = await over(6);
  console.log(`aboard at sea: ${m.shaped.toFixed(2)} sails reshaped and ${m.skipped.toFixed(2)} skipped a frame (${m.frames} frames)`);
  await r('Castaway.Instance.SkipToForest(); return 1;');
  await editor.seconds(8);
  await r(`${inv} var t = IslandPlan.Forest(Village.Instance.seed).tall; var s = Sailor.Mine; s.Strand(new UnityEngine.Vector3(t.centre.x, Islands.Instance.HeightAt(t.centre) + 0.1f, t.centre.y), 30f); return 1;`);
  await editor.seconds(6);
  m = await over(6);
  console.log(`under the forest: tree and plant places drawn ${(m.drawn / 1024).toFixed(1)} KB a frame, sent to the graphics card ${(m.sent / 1024).toFixed(1)} KB a frame (${m.frames} frames)`);
  await r('Castaway.Instance.SkipToVillage(); return 1;');
  await editor.seconds(4);
  await r(`var home = IslandPlan.Home(Village.Instance.seed); var s = Sailor.Mine; var at = home.DockHead - home.villageWay * 40f + new UnityEngine.Vector2(home.villageWay.y, -home.villageWay.x) * 30f; s.Strand(new UnityEngine.Vector3(at.x, Islands.Instance.HeightAt(at) + 0.1f, at.y), 0f); s.TestMove(new UnityEngine.Vector2(0f, 0.6f)); return 1;`);
  await editor.seconds(4);
  m = await over(10);
  await r('Sailor.Mine.TestMove(UnityEngine.Vector2.zero); return 1;');
  console.log(`walking the beach: the footprints' mesh built ${m.rebuilt} times in ${m.frames} frames; ${Math.round((await r('return Footprints.Instance != null ? Footprints.Instance.Book.prints.Count.ToString() : "0";')))} prints lying`);
  ok = true;
} catch (e) { editor.fail(e); }
finally {
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
process.exit(ok ? 0 : 1);
