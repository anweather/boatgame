#!/usr/bin/env node
// Picking up the raft's parts and where they go, checked in play (B75): Play mode in the open Editor, the game begun wrecked. How far off the aim ring finds a log and the mast where they lie (the farthest a player standing by it, looking at it, sees the ring on it), and whether a hand takes each; holding a log at the frame, the ring on the next empty log place and letting go lays it; holding the mast with a log missing, the empty log places shown and the socket not; with every log laid, from 3 m, the angle off the socket at which the ring first shows on it, and letting go there steps the mast. With --pictures <folder>: the ring on the lying mast, the ring on the next log place, the empty log places with the mast in hand, the ring on the socket.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/land/mast.mjs [--pictures <folder>] [--verbose]
    each step's numbers, then "mast: as meant" or "mast: NOT as meant"`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const pictures = flag('--pictures', null);
const verbose = args.includes('--verbose');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var s = Sailor.Mine; var c = Castaway.Instance; var cam = UnityEngine.Camera.main.transform; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up; var plan = IslandPlan.Wreck(c.seed);
UnityEngine.Vector3 Ground(UnityEngine.Vector3 p) { p.y = UnityEngine.Mathf.Max(plan.Height(new UnityEngine.Vector2(p.x, p.z)), -0.3f) + 0.05f; return p; }
float Yaw(UnityEngine.Vector3 d) => UnityEngine.Mathf.Atan2(d.x, d.z) * UnityEngine.Mathf.Rad2Deg;
UnityEngine.Vector3 Flat(UnityEngine.Vector3 v) { v.y = 0f; return v; }
int Part(int kind) { for (int i = 0; i < c.PartCount; i++) if (c.PartKind(i) == kind && c.PartPlace(i).w == 0f) return i; return -1; }`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 100).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

async function picture(name) {
  if (!pictures) return;
  await wait(2000);
  const file = path.join(path.resolve(pictures), `${name}.png`);
  if (!(await editor.capture(file))) console.log(`capture failed: ${name}`);
  else console.log(`    picture ${file}`);
}

const standBy = (part, metres) => `var p = (UnityEngine.Vector3)c.PartPlace(${part}); var inland = Flat(c.Camp - p).normalized; var at = Ground(p + inland * ${metres}f); s.Strand(at, Yaw(-inland)); s.TestLook(() => (UnityEngine.Vector3)c.PartPlace(${part})); return 1;`;

async function farthestRing(part) {
  for (let m = 5.5; m >= 0.99; m -= 0.1) {
    await ev(standBy(part, m.toFixed(2)));
    await wait(350);
    const seen = (await ev(`var near = LooseThings.Instance.Find(${part}).Solid.ClosestPoint(cam.position); return string.Format(inv, "{0} {1:0.00}", s.LooseAt.HasValue && s.Carrying == 0 && Marks.For(s) == Mark.None ? 1 : 0, (cam.position - near).magnitude);`)).split(' ');
    if (seen[0] === '1') return { farthest: Number(m.toFixed(1)), eye: Number(seen[1]) };
  }
  return { farthest: 0, eye: 0 };
}

async function take(part) {
  await ev(standBy(part, '1.5'));
  await wait(500);
  const ring = await ev('return s.LooseAt.HasValue ? Marks.For(s).ToString() : "none";');
  await ev('s.TestClose(true); return 1;');
  await wait(600);
  return { ring, carrying: Number(await ev('return s.Carrying;')) };
}

const awayFromSocket = (metres) => `var flat = Flat(c.Camp - c.Socket).normalized; var at = Ground(c.Socket + flat * ${metres}f); s.Strand(at, Yaw(-flat));`;
const lookOff = (degrees) => `s.TestLookAndHold(() => { var e = cam.position; return e + UnityEngine.Quaternion.Euler(0f, ${degrees}f, 0f) * (c.Socket - e); });`;
const onSocket = 'return s.LooseAt.HasValue && (s.LooseAt.Value - c.Socket).magnitude < 0.05f ? 1 : 0;';

try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null && LooseThings.Instance != null' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
  await editor.command('console clear');
  await editor.evaluate('SkyInScene.Handed.InScene.SetHour(10f); return 1;');
  if (pictures) mkdirSync(path.resolve(pictures), { recursive: true });
  await wait(1500);

  const log = Number(await ev('return Part(1);'));
  const mast = Number(await ev('return Part(2);'));
  const logFar = await farthestRing(log);
  const mastFar = await farthestRing(mast);
  check(mastFar.farthest > 0 && mastFar.eye >= logFar.eye - 0.15, `walking up to each where it lies, the ring first shows on a log ${logFar.eye} m from the eyes to its nearest side (standing ${logFar.farthest} m off its middle), on the mast ${mastFar.eye} m (${mastFar.farthest} m)`);

  const tookLog = await take(log);
  check(tookLog.carrying === 1, `a log taken (the ring's mark ${tookLog.ring}), carrying ${tookLog.carrying}`);
  const laidBefore = Number(await ev('return c.LogsPlaced;'));
  await ev(`${awayFromSocket(3)} s.TestLookAndHold(() => c.LogPlace(c.LogsPlaced)); return 1;`);
  await wait(700);
  const logRing = await ev('var next = c.LogPlace(c.LogsPlaced); return s.LooseAt.HasValue && (s.LooseAt.Value - next).magnitude < 0.05f ? "on the next log place, mark " + Marks.For(s) + ", empty places shown " + c.ShowsEmptyPlaces(s) : "not on the next log place";');
  check(/^on the next log place, mark Plus, empty places shown True/.test(logRing), `holding a log 3 m from the frame, looking at it: the ring ${logRing}`);
  await picture('log-next-place');
  await ev('s.TestClose(false); return 1;');
  await wait(700);
  const laidAfter = Number(await ev('return c.LogsPlaced;'));
  check(laidAfter === laidBefore + 1, `let go there: ${laidBefore} logs laid, then ${laidAfter}`);

  await ev(standBy(mast, '1.6'));
  await wait(600);
  await picture('mast-lying');
  const tookMast = await take(mast);
  check(tookMast.ring === 'None' && tookMast.carrying === 2, `the mast taken by a hand closing on it (the ring's mark ${tookMast.ring}, as on a log: ${tookLog.ring}), carrying ${tookMast.carrying}`);

  await ev(`${awayFromSocket(3)} ${lookOff(0)} return 1;`);
  await wait(700);
  const missing = await ev(`return string.Format(inv, "{0} logs laid; empty places shown {1}; the ring on the socket {2}", c.LogsPlaced, c.ShowsEmptyPlaces(s), s.LooseAt.HasValue && (s.LooseAt.Value - c.Socket).magnitude < 0.05f);`);
  check(/empty places shown True; the ring on the socket False/.test(missing), `holding the mast with logs missing, 3 m off the socket, looking at it: ${missing}`);
  await ev(`${awayFromSocket(4.5)} var p = c.Site + up * 1.2f; ${lookOff(0).replace('c.Socket - e', 'p - e')} return 1;`);
  await picture('mast-logs-missing');

  await ev('while (c.LogsPlaced < Castaway.Logs) { int before = c.LogsPlaced; c.Lay(1); if (c.LogsPlaced == before) break; } return c.LogsPlaced;');
  await ev(`${awayFromSocket(3)} return 1;`);
  let first = -1;
  for (let a = 45; a >= 0; a -= 1) {
    await ev(`${lookOff(a)} return 1;`);
    await wait(150);
    if ((await ev(onSocket)) === '1') { first = a; break; }
  }
  const shown = await ev(`return string.Format(inv, "{0} logs laid, {1:0.0} m from the socket, empty places shown {2}", c.LogsPlaced, Flat(s.transform.position - c.Socket).magnitude, c.ShowsEmptyPlaces(s));`);
  check(first >= 20, `every log laid (${shown}): turning toward the socket, the ring first shows on it ${first} degrees off it`);
  await ev(`${lookOff(20)} return 1;`);
  await wait(500);
  const at20 = await ev(onSocket);
  check(at20 === '1', `looking 20 degrees off the socket the ring is on it: ${at20 === '1'}`);
  await ev(`${lookOff(0)} return 1;`);
  await picture('mast-socket');
  await ev(`${lookOff(20)} return 1;`);
  await wait(400);
  await ev('s.TestClose(false); return 1;');
  await wait(1200);
  const stepped = await ev('return string.Format("mast stepped {0}, the raft built {1}", c.MastPlaced, c.Done);');
  check(/mast stepped True, the raft built True/.test(stepped), `let go 20 degrees off the socket: ${stepped}`);

  const r = await editor.command('console get', ['--level', 'error'], { timeoutSeconds: 60 });
  let entries = [];
  try { entries = JSON.parse(r.out).entries ?? []; } catch { }
  const errs = entries.filter((e) => !/UnityEditor\.Search|Unity\.Pipeline/.test(e.stackTrace ?? '') && !/^Failed to handle \/api\//.test(e.message ?? '') && !/Starter Assets|RobotKit/.test(e.message ?? '')).map((e) => e.message ?? '');
  check(errs.length === 0, `errors in the console: ${errs.length}${errs.length ? ` (${errs[0].slice(0, 160)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'mast: as meant' : 'mast: NOT as meant');
process.exit(ok ? 0 : 1);
