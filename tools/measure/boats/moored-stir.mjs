#!/usr/bin/env node
// A moored boat woken from rest stays where she lies (B416), in the open Editor's Play mode: the ship laid alongside her pier, then each own raft and the village canoe brought to the berth at the dock's head, tied to its post and resting; each is woken (BoatAfloat.Stir) and nothing else, and watched for 30 s: how far her middle moves over the sea (the swell's rise and fall left out), and her most heel (under 5 degrees, or under 5 beyond her own list awake over the last 10 s and inside the 8 the berth lets any boat rock freely, Berth.RocksFreely: the village canoe lists about 4 degrees on her outrigger awake, level resting). Each run is a fresh Play. Prints a line a boat a run and "moored-stir: as meant" when every boat moved under 0.2 m and heeled so in every run.
import * as editor from '../../lib/editor.mjs';

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log('node tools/measure/boats/moored-stir.mjs [--runs 3] [--seconds 30] [--only ship,raft1,...,raft5,canoe]'); process.exit(0); }
const opt = (name, fallback) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : fallback; };
const runs = opt('--runs', 3), seconds = opt('--seconds', 30);
const MovesUnder = 0.2, HeelsUnder = 5, Berth = 8;

const pre = 'var own = OwnRafts.Instance; var inv = System.Globalization.CultureInfo.InvariantCulture;';
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`, { timeoutSeconds: 120 }));
const gameSeconds = async (n) => { const t = Number(await ev('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 10 + 60, every: 200, what: `${n} s of play` }); };

const boatOf = (which) => which === 'ship' ? 'own.ship'
  : which === 'canoe' ? '((Boat)CanoeYard.Instance.LaunchNow())'
  : `own.rafts[${which}]`;

const lay = (which) => which === 'ship'
  ? 'own.LayShip(); return own.ship.Afloat.Resting ? "resting" : "awake";'
  : `var b = ${boatOf(which)}; if (!own.Berth(b, out var at, out var turned, out var post)) return "no berth"; b.Afloat.LayAt(at, turned); b.Afloat.ShowTie(post, (post.Top - b.transform.TransformPoint(b.Gear.PainterCleat)).magnitude + 0.3f); b.Afloat.Settle(); return b.Afloat.Resting ? "resting" : "awake";`;

const stow = (which) => which === 'ship' ? 'return 1;' : `var b = ${boatOf(which)}; b.Afloat.ShowTie(null, 0f); b.Stow(true); return 1;`;

const watch = async (which) => {
  const b = boatOf(which);
  const read = async () => (await ev(`var b = ${b}; var p = b.transform.position; return string.Format(inv, "{0}|{1}|{2}|{3}|{4}", GameClock.Time, p.x, p.z, UnityEngine.Vector3.Angle(b.transform.up, UnityEngine.Vector3.up), b.design.name);`)).split('|');
  let restHeel = 0;
  const restUntil = Number((await read())[0]) + 3;
  for (let t = 0; t < restUntil;) {
    await editor.until(`return GameClock.Time >= ${Math.max(t, 0) + 0.25}f;`, { seconds: 30, every: 50, what: 'a quarter second' });
    const r = await read();
    t = Number(r[0]);
    restHeel = Math.max(restHeel, Number(r[3]));
  }
  await ev(`${b}.Afloat.Stir(); return 1;`);
  const [t0, x0, z0, , name] = await read();
  let moved = 0, heel = 0, t = Number(t0);
  const late = [];
  while (t < Number(t0) + seconds) {
    await editor.until(`return GameClock.Time >= ${t + 0.25}f;`, { seconds: 30, every: 50, what: 'a quarter second' });
    const [tn, x, z, h] = await read();
    t = Number(tn);
    moved = Math.max(moved, Math.hypot(Number(x) - Number(x0), Number(z) - Number(z0)));
    heel = Math.max(heel, Number(h));
    if (t > Number(t0) + seconds - 10) late.push(Number(h));
  }
  const settled = late.length ? late.reduce((a, b) => a + b, 0) / late.length : 0;
  return { name, moved, heel, restHeel, settled };
};

const onlyAt = args.indexOf('--only');
const boats = ['ship', 0, 1, 2, 3, 4, 'canoe'].filter(b => onlyAt < 0 || args[onlyAt + 1].split(',').includes(typeof b === 'number' ? `raft${b + 1}` : b));
let ok = true;
try {
  await editor.ready();
  for (let run = 1; run <= runs; run++) {
    await editor.stopPlay().catch(() => { });
    await editor.openScene();
    await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && OwnRafts.Instance != null && Islands.Instance.Ready && Sailor.Mine != null' });
    const present = await ev('return own.rafts.Length.ToString(inv);');
    for (const which of boats) {
      if (typeof which === 'number' && which >= Number(present)) continue;
      const laid = await ev(lay(which));
      const r = await watch(which);
      const fine = laid === 'resting' && r.moved < MovesUnder && (r.heel < HeelsUnder || (r.heel - r.settled < HeelsUnder && r.heel < Berth));
      ok &&= fine;
      console.log(`${fine ? 'ok  ' : 'NOT '} run ${run} ${which === 'canoe' ? 'the village canoe' : r.name}${typeof which === 'number' ? ' ' + (which + 1) : ''}: laid ${laid}, woken, in ${seconds} s moved ${r.moved.toFixed(3)} m, heeled ${r.heel.toFixed(2)} degrees at the most (${r.restHeel.toFixed(2)} riding the swell at rest in the 3 s before, ${r.settled.toFixed(2)} her own list over the last 10 s)`);
      await ev(stow(which));
    }
  }
} catch (e) { editor.fail(e); ok = false; }
finally { await editor.stopPlay().catch(() => { }); }
console.log(ok ? 'moored-stir: as meant' : 'moored-stir: NOT as meant');
process.exit(ok ? 0 : 1);
