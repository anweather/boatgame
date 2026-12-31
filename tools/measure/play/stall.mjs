#!/usr/bin/env node
// A forced stall and the frame after it (T85), in the open Editor's Play mode aboard the raft at sea: the main thread held for --ms (40) in one frame's update (FramePhases.Now.StallMs), then the next frame's length and its physics steps (FramePhases.Now.StepsAfterStall), against the most that Unity's catch-up cap allows (Maximum Allowed Timestep over the physics step); the raft's speed before and a second after; --cap <s> sets the cap for the run (0.333 was the old one); exits 1 when a frame after a stall ran more steps than the cap allows.
import * as editor from '../../lib/editor.mjs';

const usage = 'node tools/measure/play/stall.mjs [--ms 40] [--times 5] [--cap <seconds>]\n    a line a stall: the frame after it, its steps and the most the cap allows; the raft\'s speed before and after';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const arg = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const ms = arg('--ms', 40), times = arg('--times', 5), cap = arg('--cap', 0);
const r = async (code) => editor.text(await editor.evaluate(code));
const inv = 'var inv = System.Globalization.CultureInfo.InvariantCulture;';
const speed = async () => Number(await r(`${inv} var raft = Sailor.Mine != null ? Sailor.Mine.boat : null; return raft != null && raft.Body != null ? raft.Body.linearVelocity.magnitude.ToString("0.000", inv) : "-1";`));

let ok = false, over = 0;
try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.openScene();
  await editor.autoTick(true);
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Castaway.Instance != null && Sailor.Mine != null' });
  await r('if (!Castaway.Instance.CanSkip) Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 60, what: 'the skip points open' });
  await r('Castaway.Instance.SkipToOpenSea(); return 1;');
  await r(`FramePhases.Now.Install(); ${cap > 0 ? `UnityEngine.Time.maximumDeltaTime = ${cap}f;` : ''} return 1;`);
  await editor.seconds(6);
  const [most, step] = (await r(`${inv} return string.Format(inv, "{0}|{1}", UnityEngine.Time.maximumDeltaTime, UnityEngine.Time.fixedDeltaTime);`)).split('|').map(Number);
  const allowed = Math.ceil(most / step - 1e-6);
  console.log(`cap ${most.toFixed(3)} s, a physics step ${(step * 1000).toFixed(1)} ms: at most ${allowed} steps in a frame`);
  for (let i = 0; i < times; i++) {
    const before = await speed();
    await r(`FramePhases.Now.StallMs = ${ms}; return 1;`);
    await editor.until('return FramePhases.Now.StepsAfterStall >= 0;', { seconds: 30, what: 'the frame after the stall' });
    const [steps, took] = (await r(`${inv} return string.Format(inv, "{0}|{1:0.0}", FramePhases.Now.StepsAfterStall, FramePhases.Now.MsAfterStall);`)).split('|').map(Number);
    await editor.seconds(1);
    const after = await speed();
    if (steps > allowed) over++;
    console.log(`stall ${i + 1} of ${ms} ms: the next frame ${took.toFixed(1)} ms with ${steps} physics steps (at most ${allowed}); the raft ${before.toFixed(2)} m/s before, ${after.toFixed(2)} a second after${steps > allowed ? '  OVER' : ''}`);
    await editor.seconds(1);
  }
  ok = over === 0;
  console.log(ok ? 'every frame after a stall within the cap' : `${over} frame(s) after a stall over the cap`);
} catch (e) { editor.fail(e); }
finally {
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
process.exit(ok ? 0 : 1);
