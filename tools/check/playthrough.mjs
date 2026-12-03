#!/usr/bin/env node
// The playthrough of the problem areas (T42): Play mode in the open Editor, a fixed route of stops (walking the village and up the hill, into a hut, onto the dock, the raft the dock's bell brings taken, rowing, the sail raised, steering, a jump onto the dock and one into deep water, swimming under the raft, sailing toward the forest island, a sunset and a night at sea, a storm's edge), each set up by script and filmed for a few seconds from one's own eyes and again from a camera beside the body, as small MP4s named for the stop. Takes the graphics lock and leaves Play mode stopped.
import { mkdirSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../lib/editor.mjs';
import { take } from '../lib/lock.mjs';
import { evaluator, fresh, film, stop, wait } from '../lib/guard.mjs';

const usage = `node tools/check/playthrough.mjs <folder> [--only a,b] [--seconds 6] [--eyes-only]
    a film from one's own eyes (<stop>-eyes.mp4) and from beside (<stop>-beside.mp4) at each stop; stops.json lists them`;
const args = process.argv.slice(2);
if (!args[0] || args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (n, d) => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : d; };
const out = path.resolve(args[0]);
const only = flag('--only', null)?.split(',');
const seconds = Number(flag('--seconds', 6));

const ev = evaluator(`var v = Village.Instance; var plan = IslandPlan.Home(v.seed); var path = plan.path; var way = new UnityEngine.Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized; var side = new UnityEngine.Vector3(way.z, 0f, -way.x);
var raft = UnityEngine.GameObject.Find("Log raft").GetComponent<Boat>(); var c = Castaway.Instance;
UnityEngine.Vector3 On(UnityEngine.Vector2 xz) => new UnityEngine.Vector3(xz.x, plan.Height(xz) + 0.05f, xz.y);
float Yaw(UnityEngine.Vector3 d) => UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg;
void Lay(Boat b, UnityEngine.Vector3 at, UnityEngine.Vector3 facing) { at.y = 0.2f; var turn = UnityEngine.Quaternion.LookRotation(facing, up); b.Afloat.MakeFast(null, 0f); if (b.Anchor != null) b.Anchor.Stow(); b.Body.position = at; b.Body.rotation = turn; b.transform.SetPositionAndRotation(at, turn); b.Body.linearVelocity = b.Body.angularVelocity = UnityEngine.Vector3.zero; }`);

const reset = 's.TestLetGo(); s.TestMove(UnityEngine.Vector2.zero); s.TestRun(false); s.TestLook(() => null); SkyInScene.Handed.InScene.force = null; SkyInScene.Handed.InScene.held = null;';
const atSea = (out2 = 70) => `Lay(raft, v.DockHead + way * ${out2}f, side); s.Board(raft, raft.transform.position);`;
const hold = (grips, move) => `${grips.map((g, i) => `s.TestGrab(${i}, Grip.${g});`).join(' ')} s.TestMove(new UnityEngine.Vector2(${move}));`;
const forest = 'var f = IslandPlan.Forest(v.seed).centre; var toF = new UnityEngine.Vector3(f.x - v.DockHead.x, 0f, f.y - v.DockHead.z).normalized;';

export const stops = [
  { name: 'village-path', hour: 10, setup: 'var at = On(path.Start); var to = path.points[6] - path.points[0]; to.y = 0f; s.Strand(at, Yaw(to)); int along = 0; s.TestLook(() => path.Ahead(s.transform.position, 3f, ref along) + up * 1.4f); s.TestMove(new UnityEngine.Vector2(0f, 1f));' },
  { name: 'up-the-hill', hour: 10, setup: 'int mid = path.points.Count / 2; var m = path.points[mid]; s.Strand(On(new UnityEngine.Vector2(m.x, m.z)), 0f); int along = mid; s.TestLook(() => path.Ahead(s.transform.position, 3f, ref along) + up * 1.4f); s.TestMove(new UnityEngine.Vector2(0f, 1f));' },
  { name: 'into-a-hut', hour: 10, setup: 'var h = v.Huts[2]; var o = h.Door - h.middle; o.y = 0f; o.Normalize(); var at = h.Door + o * 4f; at.y = plan.Height(new UnityEngine.Vector2(at.x, at.z)) + 0.05f; s.Strand(at, Yaw(-o)); var target = h.middle + up * 1.5f; s.TestLook(() => target); s.TestMove(new UnityEngine.Vector2(0f, 1f));' },
  { name: 'onto-the-dock', hour: 10, setup: 'var at = new UnityEngine.Vector3(plan.dockFrom.x, 1.1f, plan.dockFrom.y) - way * 6f; at.y = plan.Height(new UnityEngine.Vector2(at.x, at.z)) + 0.05f; s.Strand(at, Yaw(way)); var target = v.DockHead + up * 1.4f; s.TestLook(() => target); s.TestMove(new UnityEngine.Vector2(0f, 1f));' },
  { name: 'the-bells-raft', hour: 10, setup: 'var o = OwnRafts.Instance; var r = o.AtBerth() ?? o.Strike(); if (r != null) { s.Board(r); r.Afloat.MakeFast(null, 0f); }', after: 's.TestGrab(0, Grip.Oar); s.TestGrab(1, Grip.Oar); s.TestMove(new UnityEngine.Vector2(0f, -1f));' },
  { name: 'rowing', hour: 10, setup: `${atSea()}`, after: hold(['Oar', 'Oar'], '0f, 1f') },
  { name: 'raising-the-sail', hour: 10, setup: `${atSea()} if (raft.Sail != null) raft.Sail.set = 0f;`, after: hold(['Halyard'], '0f, 1f') },
  { name: 'steering', hour: 10, setup: `${atSea()} if (raft.Sail != null) raft.Sail.set = 1f;`, after: hold(['Tiller'], '1f, 0f'), during: [hold(['Tiller'], '-1f, 0f')] },
  { name: 'jump-onto-the-dock', hour: 10, setup: 'var face = v.DockHead + way * 1.3f; float half = HullShape.HalfWidth(raft.design, 0f); Lay(raft, face + way * (half + 0.35f), side); var toDock = raft.transform.InverseTransformDirection(-way); toDock.y = 0f; s.Board(raft, raft.transform.TransformPoint(toDock.normalized * 5f)); var look = face - way * 1.3f + up * 1.2f; s.TestLook(() => look);', during: ['s.TestJump();'] },
  { name: 'jump-into-deep-water', hour: 10, setup: `${atSea(120)} var o = raft.transform.InverseTransformDirection(way); o.y = 0f; s.Board(raft, raft.transform.TransformPoint(o.normalized * 5f)); var look = raft.transform.position + way * 8f; s.TestLook(() => look);`, during: ['s.TestMove(new UnityEngine.Vector2(0f, 1f)); s.TestJump();', 's.TestMove(UnityEngine.Vector2.zero);'] },
  { name: 'swimming-under-the-raft', hour: 10, setup: `${atSea(120)} var at = raft.transform.position + side * 4f; at.y = -0.3f; s.Strand(at, Yaw(-side)); var look = raft.transform.position - up * 0.5f; s.TestLook(() => look); s.TestMove(new UnityEngine.Vector2(0f, 1f));` },
  { name: 'toward-the-forest-island', hour: 11, setup: `${forest} Lay(raft, v.DockHead + toF * 900f, toF); s.Board(raft, raft.transform.position); if (raft.Sail != null) raft.Sail.set = 1f; var look = raft.transform.position + toF * 400f + up * 2f; s.TestLook(() => look);`, after: hold(['Tiller'], '0f, 0f') },
  { name: 'sunset-at-sea', hour: 17.9, setup: `${atSea(400)} var sun = -UnityEngine.RenderSettings.sun.transform.forward; sun.y = 0f; var look = raft.transform.position + sun.normalized * 200f + up * 1.5f; s.TestLook(() => look);` },
  { name: 'night-at-sea', hour: 23, setup: `${atSea(400)} var look = raft.transform.position + UnityEngine.Vector3.forward * 200f + up * 60f; s.TestLook(() => look);` },
  { name: 'a-storms-edge', hour: 14, setup: `${atSea(400)} var at = raft.transform.position; SkyInScene.Handed.InScene.force = new WeatherCells.Local { humidity = 0.5f }; var look = at + UnityEngine.Vector3.forward * 200f + up * 6f; s.TestLook(() => look);`, weather: 'humidity=0.5,storm=6@0:0.8' },
];

async function main() {
  mkdirSync(out, { recursive: true });
  await take('playthrough.mjs');
  const made = [];
  const began = Date.now();
  try {
    await fresh();
    for (const st of stops.filter((x) => !only || only.includes(x.name))) {
      const t0 = Date.now();
      try {
        await ev(`${reset} SkyInScene.Handed.InScene.SetHour(${st.hour}f); return 1;`);
        if (st.weather) {
          const { held } = await import('../lib/views.mjs');
          const p = (await ev(`${atSea(400)} var p = raft.transform.position; return p.x.ToString(inv) + "," + p.z.ToString(inv);`)).split(',');
          await ev(`SkyInScene.Handed.InScene.held = ${held(st.weather, { x: p[0], z: p[1] })}; return 1;`);
        }
        await ev(`${st.setup} return 1;`);
        await wait(1500);
        if (st.after) { await ev(`${st.after} return 1;`); await wait(1000); }
        const during = st.during ? async () => { for (const d of st.during) { await wait((seconds * 1000) / (st.during.length + 1)); await ev(`${d} return 1;`); } } : null;
        const eyes = await film(out, `${st.name}-eyes`, { seconds, during });
        let beside = null;
        if (!args.includes('--eyes-only')) {
          await ev(`${reset} return 1;`);
          if (st.weather) await ev('return 1;');
          await ev(`${st.setup} return 1;`);
          await wait(1500);
          if (st.after) { await ev(`${st.after} return 1;`); await wait(1000); }
          beside = await film(out, `${st.name}-beside`, { seconds, beside: true, follow: 's.transform', during });
        }
        made.push({ name: st.name, eyes: eyes && path.basename(eyes), beside: beside && path.basename(beside), seconds: Math.round((Date.now() - t0) / 1000) });
        console.log(`${st.name}: ${[eyes, beside].filter(Boolean).map((f) => path.basename(f)).join(', ') || 'no film'} (${Math.round((Date.now() - t0) / 1000)} s)`);
      } catch (e) {
        made.push({ name: st.name, error: (e?.message ?? String(e)).split('\n')[0].slice(0, 200) });
        console.log(`${st.name}: could not be filmed: ${made.at(-1).error}`);
        if (!(await editor.playing().catch(() => false))) await fresh();
      }
      writeFileSync(path.join(out, 'stops.json'), JSON.stringify(made, null, 1));
    }
    const errs = await editor.gameErrors().catch(() => ({ ours: [] }));
    writeFileSync(path.join(out, 'stops.json'), JSON.stringify(made, null, 1));
    writeFileSync(path.join(out, 'errors.json'), JSON.stringify(errs, null, 1));
    console.log(`playthrough: ${made.filter((m) => !m.error).length} of ${made.length} stops filmed in ${Math.round((Date.now() - began) / 60000)} min; ${errs.ours.length} errors of ours in the console`);
  } finally {
    await ev(`${reset} GameClock.GiveUpSource("playthrough.mjs"); return 1;`).catch(() => { });
    await stop();
  }
}

if (process.argv[1] && path.resolve(process.argv[1]) === path.resolve(new URL(import.meta.url).pathname.replace(/^\/([A-Za-z]:)/, '$1'))) await main().catch((e) => editor.fail(e));
