#!/usr/bin/env node
// Bytes the managed heap takes a frame while the player stands aboard the raft (B332): Play mode in the open Editor, the raft built and boarded, the player still, then Unity's own "GC Allocated In Frame" counter read each frame for --frames (300) frames; prints the median and the mean a frame, and then the bytes the player's own Update and LateUpdate take a frame (each called 200 times at once, Profiler.GetMonoUsedSizeLong before and after, no collection between): the number to set before beside after. The Editor's own work on the main thread is in it too, so it is a measure to set before beside after on one machine, not a build's number.
import * as editor from '../../lib/editor.mjs';

const usage = 'node tools/measure/play/allocs.mjs [--frames 300]\n    "standing aboard the raft: N bytes a frame (the median of F frames), M on average"';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const frames = Number(args.includes('--frames') ? args[args.indexOf('--frames') + 1] : 300);
const r = async (code) => editor.text(await editor.evaluate(code));

let ok = false;
try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.openScene();
  await editor.autoTick(true);
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Castaway.Instance != null && Sailor.Mine != null' });
  await r('if (!Castaway.Instance.CanSkip) Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 60, what: 'the skip points open' });
  await r('Castaway.Instance.SkipToRaft(); Sailor.Mine.TestMove(UnityEngine.Vector2.zero); return 1;');
  await editor.seconds(3);
  await r(`var rec = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Memory, "GC Allocated In Frame", ${frames + 5}); var got = new System.Collections.Generic.List<long>(); System.AppDomain.CurrentDomain.SetData("b332.got", got); int skip = 2;
UnityEngine.Events.UnityAction hook = () => { if (skip-- > 0) return; got.Add(rec.LastValue); if (got.Count >= ${frames}) rec.Dispose(); };
System.AppDomain.CurrentDomain.SetData("b332.hook", hook); UnityEngine.Application.onBeforeRender += hook; return 1;`);
  await editor.until(`return ((System.Collections.Generic.List<long>)System.AppDomain.CurrentDomain.GetData("b332.got")).Count >= ${frames};`, { seconds: 300, every: 500, what: `${frames} frames` });
  const line = await r(`var h = (UnityEngine.Events.UnityAction)System.AppDomain.CurrentDomain.GetData("b332.hook"); UnityEngine.Application.onBeforeRender -= h; var got = (System.Collections.Generic.List<long>)System.AppDomain.CurrentDomain.GetData("b332.got"); var s = new System.Collections.Generic.List<long>(got); s.Sort(); double sum = 0; foreach (var g in got) sum += g;
return string.Format(System.Globalization.CultureInfo.InvariantCulture, "standing aboard the raft: {0} bytes a frame (the median of {1} frames), {2:0} on average; aboard {3}", s[s.Count / 2], got.Count, sum / got.Count, Sailor.Mine.Aboard);`);
  console.log(line);
  console.log(await r(`var s = Sailor.Mine; var f = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
var up = (System.Action)System.Delegate.CreateDelegate(typeof(System.Action), s, typeof(Sailor).GetMethod("Update", f)); var late = (System.Action)System.Delegate.CreateDelegate(typeof(System.Action), s, typeof(Sailor).GetMethod("LateUpdate", f));
up(); late(); long a = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong(); for (int i = 0; i < 200; i++) { up(); late(); } long b = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong();
return string.Format(System.Globalization.CultureInfo.InvariantCulture, "the player's own Update and LateUpdate standing aboard: {0:0} bytes a frame (200 frames' worth called at once)", (b - a) / 200.0);`));
  ok = true;
} catch (e) { editor.fail(e); }
finally {
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
process.exit(ok ? 0 : 1);
