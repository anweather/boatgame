#!/usr/bin/env node
// A meteor cast in play (D41), checked in the open Editor's Play mode on a flat sea: one cast from the raft into the sea ahead of her (the rock falling for the spell's fall, the splash, the steam, the ring wave), the raft's rise as the ring passes under her against the ring's own height there and its arrival against WaveGroup.ArrivesAt; one cast from the eyes where the look meets the sea (Meteors.CastAtLook, the dev cast); one onto the raft herself (the blow on her hull, a smaller ring); one onto the home island's ground (the burst, the cells' cast waiting). Then the charm shelves (X22): one at home and one in the ship's cabin; at the home shelf a meteor charm taken by looking at it and closing a hand (a copy; the shelf keeps its own), its aim ring on the sea, a cast by closing the other hand (one at a time), a second copy into the other hand without a cast, each charm in its own hand's palm, both laid on the ground, one picked up again, one let go over the sea (it sinks, gone), the shelf handing out another, and the iceberg's peg giving the other hand its charm (X25) without a cast. With --pictures <folder>: the rock falling, the splash, the steam and the ring, the ring with the raft on it, the shelf, the aim ring, the charm's cast and its splash.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/meteor/meteor.mjs [--pictures <folder>] [--verbose]
    each check, then "meteor: as meant" or "meteor: NOT as meant"`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const pictures = flag('--pictures', null);
const verbose = args.includes('--verbose');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

const pre = `var inv = System.Globalization.CultureInfo.InvariantCulture; var m = Meteors.Here; var sea = SeaInScene.Handed.InScene;
Boat Raft() { foreach (var b in Every<Boat>.All) if (b.IsTheRaft && !b.Stowed) return b; return null; }
string F(double v) => v.ToString("0.000", inv);`;
const ev = async (code) => {
  const said = editor.text(await editor.evaluate(`${pre} ${code}`));
  if (verbose) console.log(`    ${code.slice(0, 110).replace(/\s+/g, ' ')} => ${said}`);
  return said;
};
const numbers = (s) => s.split(' ').map(Number);

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };
async function picture(name) {
  if (!pictures) return;
  const file = path.join(path.resolve(pictures), `${name}.png`);
  console.log(`     picture ${file}: ${(await editor.capture(file)) ? 'taken' : 'NOT taken'}`);
}
const view = (x, z, back, up, lookUp) => ev(`var go = UnityEngine.GameObject.Find("Meteor view"); if (go == null) go = new UnityEngine.GameObject("Meteor view"); var c = go.GetComponent<UnityEngine.Camera>(); if (c == null) c = go.AddComponent<UnityEngine.Camera>(); c.depth = 100; c.farClipPlane = 20000f; var level = (float)Meteors.SeaAt(${x}, ${z}); go.transform.position = new UnityEngine.Vector3(${x}f + ${back}f * 0.6f, level + ${up}f, ${z}f + ${back}f * 0.8f); go.transform.LookAt(new UnityEngine.Vector3(${x}f, level + ${lookUp}f, ${z}f)); return 1;`);
const unview = () => ev('var go = UnityEngine.GameObject.Find("Meteor view"); if (go != null) UnityEngine.Object.Destroy(go); return 1;');

if (pictures) mkdirSync(pictures, { recursive: true });
if (await editor.playing()) {
  await editor.stopPlay();
  await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 });
}
await editor.play();
await editor.gizmos(false);
await ev('sea.flat = true; return 1;');
await wait(3000);

const base = Number(await ev('return m.Landed;'));
const [tps, fallTicks] = numbers(await ev(`return m.Play.Spell.TicksPerSecond + " " + m.Play.Spell.FallTicks;`));
let landings = 0;
const landing = (every = 100) => editor.until(`return Meteors.Instance.Landed >= ${base + ++landings};`, { seconds: 20, every });

await wait(6000);
let hit = '', hitBefore = '', tries = 0;
while (tries < 6 && !hit.startsWith('Boat')) {
  tries++;
  const was = numbers(await ev(`var r = Raft(); return F(r.transform.position.x) + " " + F(r.transform.position.z) + " " + F(GameClock.World);`));
  await wait(500);
  hitBefore = await ev(`var r = Raft(); var p = r.transform.position; double s = (GameClock.World - ${was[2]}) > 0.1 ? ${(fallTicks / tps).toFixed(3)} / (GameClock.World - ${was[2]}) : 0.0; var aim = new UnityEngine.Vector3(p.x + (float)((p.x - ${was[0]}) * s), 0f, p.z + (float)((p.z - ${was[1]}) * s)); m.Cast(p, aim); return F(p.y);`);
  await landing(30);
  hit = await ev(`var r = Raft(); var s = m.LastStrike; var b = s.Boats.Count > 0 ? s.Boats[0] : null; return s.On + " " + (b != null ? F(b.Blow.Size) + " " + F(b.Blow.Y) + " " + b.Heat.Count : "0 0 0") + " " + F(r.Body.linearVelocity.y) + " " + F(r.Body.mass) + " " + (s.Wave != null ? F(s.Wave.Height) : "0") + " " + F(m.Patches.Unpatched.Taken);`);
  if (!hit.startsWith('Boat')) await wait(2500);
}
let lowest = Infinity;
for (let i = 0; i < 25; i++) lowest = Math.min(lowest, Number(await ev('return F(Raft().transform.position.y);')));
const h = hit.split(' ');
check(h[0] === 'Boat', `a cast aimed where the raft will be lands on her (${tries} cast${tries > 1 ? 's' : ''}, the rest near misses as she turns): ${hit}`);
check(Number(h[1]) > 0 && Number(h[2]) < 0 && lowest < Number(hitBefore) - 0.15, `the blow (${h[1]} N s, ${h[2]} of it down, on her ${h[5]} kg) drives her down: from ${hitBefore} m to ${lowest.toFixed(3)} in the second after`);
check(Math.abs(Number(h[6]) - 0.6) < 0.01, `she sends a smaller ring, ${h[6]} m high (a sea hit's 1.2 times wave.boatShare 0.5)`);
check(Number(h[3]) > 0 && Number(h[7]) > 0, `her points in the burst take its heat (${h[3]} of them, ${h[7]} in all), counted: she has no patches`);
if (pictures) {
  const [rx, rz] = numbers(await ev('var r = Raft(); return F(r.transform.position.x) + " " + F(r.transform.position.z);'));
  await view(rx, rz, 22, 7, 0);
  await wait(1000);
  await picture('0-boat-hit-ring');
  await unview();
}
await wait(22000);
await wait(15000);
const [aimX, aimY, aimZ] = numbers(await ev(`var r = Raft(); var p = r.transform.position + r.transform.forward * 26f + r.Body.linearVelocity * 7f; return F(p.x) + " " + F(Meteors.SeaAt(p.x, p.z)) + " " + F(p.z);`));
if (pictures) await view(aimX, aimZ, 90, 8, 40);
const [castTick, landsAt] = numbers(await ev(`var r = Raft(); var f = m.Cast(r.transform.position, new UnityEngine.Vector3(${aimX}f, 0f, ${aimZ}f)); return f.Cast.Tick + " " + f.Fall.LandsAt;`));
check(landsAt - castTick === fallTicks, `the rock lands ${landsAt - castTick} ticks after the cast (${((landsAt - castTick) / tps).toFixed(2)} s, the spell's fall ${fallTicks})`);
await wait(1100);
const midFall = numbers(await ev(`var f = m.Play.Flying.Count > 0 ? m.Play.Flying[0] : null; if (f == null) return "-1 0 0"; var (x, y, z) = f.Fall.At(GameClock.World * ${tps}); return F(y) + " " + F(f.Fall.ToY) + " " + F(f.Fall.FromY);`));
check(midFall[0] > midFall[1] + 20 && midFall[0] < midFall[2], `the rock is in the sky while it falls: ${midFall[0].toFixed(0)} m up, from ${midFall[2].toFixed(0)} to ${midFall[1].toFixed(1)}`);
await picture('1-rock-falling');
await landing(100);
if (pictures) await view(aimX, aimZ, 45, 5, 4);
await wait(250);
await picture('2-splash');
if (pictures) await view(aimX, aimZ, 55, 28, 0);
const landed = await ev(`var s = m.LastStrike; return s.On + " " + F(s.X) + " " + F(s.Z) + " " + s.LandsAt + " " + (s.Wave != null ? F(s.Wave.Height) : "none") + " " + (s.Splash.Height) + " " + F(s.Steam.Radius);`);
check(landed.startsWith('Sea'), `it lands in the sea: ${landed}`);

const samples = [];
const end = Date.now() + 16000;
let shot = false, riding = false;
while (Date.now() < end) {
  const s = numbers(await ev(`var r = Raft(); var p = r.transform.position; var w = GameClock.World; var s = m.LastStrike; double dx = p.x - s.X, dz = p.z - s.Z; return F(w * ${tps}) + " " + F(p.y) + " " + F(new RingRise(s.Wave).HeightAt(p.x, p.z, w)) + " " + F(System.Math.Sqrt(dx * dx + dz * dz)) + " " + s.Wave.ArrivesAt(System.Math.Sqrt(dx * dx + dz * dz));`));
  samples.push({ tick: s[0], y: s[1], ring: s[2], far: s[3], arrives: s[4] });
  if (!shot && samples.length > 20) { shot = true; await picture('3-steam-and-ring'); }
  if (pictures && !riding && s[2] > 0.2) {
    riding = true;
    const [rx, rz] = numbers(await ev('var r = Raft(); return F(r.transform.position.x) + " " + F(r.transform.position.z);'));
    await view(rx, rz, 30, 3, 1);
    await picture('3b-the-raft-on-the-ring');
  }
}
const first = samples.find((s) => Math.abs(s.ring) > 0.002);
const before = samples.filter((s) => first && s.tick < first.tick);
const rest = before.reduce((a, s) => a + s.y, 0) / Math.max(1, before.length);
const crest = samples.reduce((a, s) => (s.ring > a.ring ? s : a), samples[0]);
const rose = crest.y - rest;
const passing = samples.filter((s) => Math.abs(s.ring) > 0.05);
const apart = Math.sqrt(passing.reduce((a, s) => a + (s.y - rest - s.ring) ** 2, 0) / Math.max(1, passing.length));
check(before.length >= 3 && crest.ring > 0.15, `the ring reaches the raft: its crest ${crest.ring.toFixed(3)} m there at tick ${crest.tick.toFixed(1)}, ${crest.far.toFixed(1)} m from the strike`);
check(Math.abs(rose - crest.ring) < Math.max(0.08, 0.3 * crest.ring), `at that tick the raft stands ${rose.toFixed(3)} m over her rest (${rest.toFixed(3)}, before the ring), against the ring's ${crest.ring.toFixed(3)} m`);
check(passing.length >= 5 && apart < 0.1, `she rides it: her rise and the ring's height under her ${apart.toFixed(3)} m apart (root mean square) over the ${passing.length} samples it passes`);
check(first && Math.abs(first.tick - first.arrives) <= 2 * tps, `the ring arrives at tick ${first ? first.tick.toFixed(1) : '?'}, ArrivesAt said ${first ? first.arrives : '?'} for her ${first ? first.far.toFixed(1) : '?'} m`);

if (pictures) await unview();
const atLook = await ev(`var r = Raft(); var p = r.transform.position + r.transform.forward * 40f; Sailor.Mine.TestLook(() => new UnityEngine.Vector3(p.x, 0f, p.z)); return 1;`);
await wait(1500);
const looked = await ev(`var f = m.CastAtLook(UnityEngine.Camera.main); if (f == null) return "none"; var r = Raft(); double dx = f.Fall.ToX - r.transform.position.x, dz = f.Fall.ToZ - r.transform.position.z; return F(System.Math.Sqrt(dx * dx + dz * dz)) + " " + F(f.Fall.ToY);`);
check(atLook === '1' && looked !== 'none' && Number(looked.split(' ')[0]) > 25 && Number(looked.split(' ')[0]) < 55, `the dev cast from the eyes lands where the look meets the sea, ${looked.split(' ')[0]} m from the raft`);
await landing(200);
await wait(3500);
await picture('4-ring-from-the-look');


const land = await ev(`var home = IslandPlan.Home(Village.Instance.seed); for (float d = 0f; d < home.half; d += 4f) { var p = new UnityEngine.Vector3(home.centre.x, 0f, home.centre.y - home.half + d); if (MeteorTargets.OverLand(p.x, p.z, out float g)) { var r = Raft(); var from = new UnityEngine.Vector3(p.x, g, p.z - 60f); m.Cast(from, new UnityEngine.Vector3(p.x, g, p.z + 10f)); return F(p.x) + " " + F(p.z + 10f) + " " + F(g); } } return "none";`);
await landing(200);
const onLand = await ev(`var s = m.LastStrike; return s.On + " " + s.Cells.X + " " + s.Cells.Y + " " + (s.Wave == null) + " " + SeaHeightSources.Count;`);
check(onLand.startsWith('Cells') && onLand.includes('True'), `a cast onto the home island's ground (${land}) bursts on the cells with no ring: ${onLand}`);

await editor.until('return CharmHands.Instance != null && CharmHands.Instance.Home != null && CharmHands.Instance.Cabin != null;', { seconds: 30 });
const shelves = await ev(`var h = CharmHands.Instance; return h.Home.transform.parent == null ? "home " + (h.Cabin.transform.parent == OwnRafts.Instance.ship.transform ? "cabin" : "astray") : "astray";`);
check(shelves === 'home cabin', `a charm shelf stands at home and one rides in the ship's cabin: ${shelves}`);
const charm = (code) => ev(`var h = CharmHands.Instance; var shelf = h.Home; var s = Sailor.Mine; ${code}`);
await charm('var at = shelf.transform.TransformPoint(new UnityEngine.Vector3(0f, 0f, -1.1f)); s.Strand(at + UnityEngine.Vector3.up * 0.3f, shelf.transform.eulerAngles.y); return 1;');
await wait(2500);
await charm('var p = shelf.SlotAt(0); s.TestLook(() => p); return 1;');
await wait(1500);
await picture('6-charm-shelf-at-home');
const lookedAtShelf = await charm('return (h.LookedShelf == shelf) + " " + h.LookedSlot;');
await charm('s.TestHands(false, true); return 1;');
await wait(600);
const taken = await charm('var c = CharmHands.Held(1); return (c != null ? c.Kind : "none") + " " + h.Copies + " " + (shelf.transform.Find("Charm, meteor") != null);');
check(lookedAtShelf === 'True 0' && taken === 'meteor 1 True', `looked at on the shelf within reach, a closed right hand takes a copy and the shelf keeps its own (looked at ${lookedAtShelf}, taken ${taken})`);
await charm('var p = shelf.transform.position + shelf.transform.right * 25f + shelf.transform.forward * 8f; s.TestLook(() => new UnityEngine.Vector3(p.x, 0f, p.z)); s.TestHands(false, true); return 1;');
await wait(1500);
const aim = numbers(await charm('var c = SpellCharm.Last; return (c.Aiming ? 1 : 0) + " " + F(c.AimAt.x) + " " + F(c.AimAt.z) + " " + F((c.AimAt - UnityEngine.Camera.main.transform.position).magnitude);'));
check(aim[0] === 1 && aim[3] > 15 && aim[3] < 40, `holding it, the look's point on the sea shows as the burst's ring, ${aim[3].toFixed(1)} m off`);
await picture('7-charm-aim-ring');
await charm('s.TestHands(true, true); return 1;');
await wait(900);
await picture('8-charm-cast-rock');
await charm('s.TestHands(false, true); return 1;');
await wait(300);
await charm('s.TestHands(true, true); return 1;');
await wait(300);
const casts = await charm('return SpellCharm.Last.Casts.ToString();');
check(casts === '1', `closing the empty left hand casts it there, once: a second close while it falls casts nothing (${casts} cast)`);
await landing(50);
const charmStrike = await ev(`var s = m.LastStrike; var c = SpellCharm.Last; double dx = s.X - c.CastAt.x, dz = s.Z - c.CastAt.z; return s.On + " " + F(System.Math.Sqrt(dx * dx + dz * dz));`);
check(charmStrike.startsWith('Sea') && Number(charmStrike.split(' ')[1]) < 0.01, `it lands in the sea where the ring showed as it was cast: ${charmStrike}`);
await wait(1500);
await picture('9-charm-splash');
await charm('s.TestHands(false, true); return 1;');
await wait(300);
await charm('var p = shelf.SlotAt(0); s.TestLook(() => p); s.TestHands(false, true); return 1;');
await wait(1200);
await charm('s.TestHands(true, true); return 1;');
await wait(600);
const both = await charm('var l = CharmHands.Held(0); var r = CharmHands.Held(1); return (l != null && r != null && l != r) + " " + h.Copies + " " + ((SpellCharm)l).Casts + " " + ((SpellCharm)r).Casts;');
const bothWant = 'True 2 0 1';
check(both === bothWant, `looking at the shelf, the left hand closing takes a second copy and casts nothing with the right's (${both})`);
const inHands = numbers(await charm('string o = ""; for (int i = 0; i < 2; i++) o += (i > 0 ? " " : "") + F((CharmHands.Held(i).transform.position - s.Robot.HandAt(i)).magnitude); return o;'));
check(inHands.every((d) => d < 0.1), `each held charm sits in its own hand, within 10 cm of the wrist, not out between the hands (left ${inHands[0]} m, right ${inHands[1]} m)`);
await charm('s.TestLook(() => null); s.TestHands(false, false); return 1;');
await wait(800);
const lying = await charm('return CharmHands.Lying.Count + " " + (CharmHands.Held(0) == null && CharmHands.Held(1) == null);');
check(lying === '2 True', `opening both hands on the ground lays both there (${lying})`);
await charm('var c = CharmHands.Lying[0]; var p = c.transform.position; s.TestLook(() => p); return 1;');
await wait(1200);
await charm('s.TestHands(false, true); return 1;');
await wait(600);
const again = await charm('return CharmHands.Lying.Count + " " + (CharmHands.Held(1) != null) + " " + h.Copies;');
check(again === '1 True 2', `one lying looked at and a hand closed picks it up again, no copy made (${again})`);
await charm('var plan = IslandPlan.Home(Village.Instance.seed); for (float d = 2f; d < 60f; d += 1f) { var p = shelf.transform.position + shelf.transform.forward * d; if (plan.Height(new UnityEngine.Vector2(p.x, p.z)) < -1.2f) { s.Strand(new UnityEngine.Vector3(p.x, 0f, p.z), shelf.transform.eulerAngles.y + 180f); return 1; } } return 0;');
await wait(2500);
await charm('s.TestHands(false, false); return 1;');
await wait(500);
const sinking = await charm('int n = 0; foreach (var c in UnityEngine.Object.FindObjectsByType<SpellCharm>(UnityEngine.FindObjectsSortMode.None)) if (c.Sinking) n++; return n == 1 && CharmHands.Held(1) == null ? "sinking" : "not " + n;');
await wait(3000);
const gone = await charm('int n = 0; foreach (var c in UnityEngine.Object.FindObjectsByType<SpellCharm>(UnityEngine.FindObjectsSortMode.None)) if (c.Sinking) n++; return n.ToString();');
check(sinking === 'sinking' && gone === '0', `let go over the sea it sinks and is gone (${sinking}, ${gone} left sinking)`);
await charm('var at = shelf.transform.TransformPoint(new UnityEngine.Vector3(0f, 0f, -1.1f)); s.Strand(at + UnityEngine.Vector3.up * 0.3f, shelf.transform.eulerAngles.y); return 1;');
await wait(2500);
await charm('var p = shelf.SlotAt(0); s.TestLook(() => p); return 1;');
await wait(1200);
await charm('s.TestHands(false, true); return 1;');
await wait(600);
const another = await charm('var c = CharmHands.Held(1); return (c != null ? c.Kind : "none") + " " + h.Copies;');
check(another === 'meteor 3', `with one lost to the sea, the shelf hands out another (${another})`);
await charm('var p = shelf.SlotAt(3); s.TestLook(() => p); s.TestHands(false, true); return 1;');
await wait(1200);
await charm('s.TestHands(true, true); return 1;');
await wait(600);
const coming = await charm('var c = CharmHands.Held(0); return h.LookedSlot + " " + (c != null ? c.Kind : "none") + " " + h.Copies + " " + ((SpellCharm)CharmHands.Held(1)).Casts;');
check(coming === '3 iceberg 4 0', `the iceberg's peg gives the other hand an iceberg charm and that close casts nothing (${coming})`);
await picture('10-the-board-with-a-charm-in-hand');
await charm('s.TestHands(false, false); s.TestLook(() => null); return 1;');

const errors = (await editor.gameErrors()).ours.filter((e) => /Meteor|Charm|SeaHeight|RingRise|NullReference/.test(e));
check(errors.length === 0, `no errors from the meteors${errors.length ? `: ${errors[0]}` : ''}`);
await ev('sea.flat = false; return 1;');
await editor.stopPlay();
console.log(`meteor: ${ok ? 'as meant' : 'NOT as meant'}`);
process.exit(ok ? 0 : 1);
