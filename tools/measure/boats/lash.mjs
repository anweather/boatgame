#!/usr/bin/env node
// Two rafts lashed (B340), checked in play alone: Play mode in the open Editor, the raft in the open sea, the first own raft laid alongside and lashed to it with two beams as a crew lashes (BoatLashing.Lash). Then a minute under full sail in a fresh wind and a minute in a gale, read every second: how far the lashed raft has moved from the place it was lashed at (in the craft's own frame, metres), the largest spin of either body, the beams left, and whether the lashed raft still has a free body of its own.
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/boats/lash.mjs [--seconds 60]
    the lashed pair's drift apart and spin in a fresh wind and in a gale, then "lash: one craft" or "lash: NOT one craft"`;
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const seconds = Number(flag('--seconds', '60'));

const pre = `var s = Sailor.Mine; var c = Castaway.Instance; var sea = SeaInScene.Handed.InScene; var inv = System.Globalization.CultureInfo.InvariantCulture; var up = UnityEngine.Vector3.up;
var raft = UnityEngine.GameObject.Find("Log raft").GetComponent<Boat>(); var mate = OwnRafts.Instance.rafts[0];`;
const ev = async (code) => editor.text(await editor.evaluate(`${pre} ${code}`));
const gameSeconds = async (n) => { const t = Number(await ev('return GameClock.Time;')); await editor.until(`return GameClock.Time >= ${t + n}f;`, { seconds: n * 10 + 60, every: 200, what: `${n} s of play` }); };

let ok = true;
const check = (good, line) => { console.log(`${good ? 'ok  ' : 'NOT '} ${line}`); ok = ok && good; };

const read = `var own = mate.GetComponent<UnityEngine.Rigidbody>(); var off = raft.transform.InverseTransformPoint(mate.transform.position);
float strain = 0f, load = 0f; foreach (var bm in raft.Lashing.Beams) { strain = UnityEngine.Mathf.Max(strain, bm.Strain); load = UnityEngine.Mathf.Max(load, bm.Load); }
float spin = UnityEngine.Mathf.Max(raft.Body.angularVelocity.magnitude, own != null && !own.isKinematic ? own.angularVelocity.magnitude : 0f);
return off.x.ToString("0.000", inv) + "|" + off.y.ToString("0.000", inv) + "|" + off.z.ToString("0.000", inv) + "|" + spin.ToString("0.000", inv) + "|" + raft.Lashing.BeamsTo(mate) + "|" + (mate.LashedTo == raft) + "|" + (own == null ? "none" : own.isKinematic ? "held" : "free") + "|" + strain.ToString("0.00", inv) + "|" + load.ToString("0", inv);`;

async function minute(what) {
  const first = (await ev(read)).split('|');
  const at = first.slice(0, 3).map(Number);
  let load = 0, strain = 0, apart = 0, spin = 0, beams = Number(first[4]), lashed = first[5], body = first[6];
  for (let t = 0; t < seconds; t++) {
    await gameSeconds(1);
    const r = (await ev(read)).split('|');
    const d = Math.hypot(Number(r[0]) - at[0], Number(r[1]) - at[1], Number(r[2]) - at[2]);
    apart = Math.max(apart, d);
    spin = Math.max(spin, Number(r[3]));
    strain = Math.max(strain, Number(r[7]));
    load = Math.max(load, Number(r[8]));
    beams = Number(r[4]);
    lashed = r[5];
    body = r[6];
  }
  console.log(`  ${what}: moved from its lashed place at most ${apart.toFixed(3)} m, the largest spin ${spin.toFixed(2)} rad/s, the beams' strain at most ${strain.toFixed(2)} (1 snaps; ${load.toFixed(0)} N m), ${beams} beams, lashed ${lashed}, the lashed raft's own body ${body}`);
  return { apart, spin, beams, lashed };
}

try {
  await editor.ready();
  await editor.stopPlay().catch(() => { });
  await editor.openScene();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null && OwnRafts.Instance != null && Sailor.Mine != null' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready' });
  await editor.evaluate('Castaway.Instance.SkipToOpenSea(); return 1;');
  await editor.until('return Islands.Instance.Ready && Sailor.Mine.Aboard;', { seconds: 120, what: 'aboard in the open sea' });
  await editor.command('console clear');
  await ev('SkyInScene.Handed.InScene.SetHour(10f); SkyInScene.Handed.InScene.driveSea = false; var w = sea.weather; w.windStrength = 2f; w.gusts = 0f; sea.weather = w; return 1;');
  await gameSeconds(5);
  await ev('var at = raft.transform.position + raft.transform.right * (raft.design.beam + 1.2f); OwnRafts.Instance.Lay(mate, at, raft.transform.rotation); return 1;');
  await gameSeconds(1);
  if (flag('--strength', null)) await ev(`raft.beamStrength = ${Number(flag('--strength', null))}f; return 1;`);
  const said = await ev('var a = BoatLashing.Lash(raft, mate); var b = BoatLashing.Lash(raft, mate); return a.said + " / " + b.said;');
  console.log(`lashed: ${said}`);
  if (args.includes('--closely')) for (let i = 0; i < 30; i++) {
    await ev('return 1;');
    console.log('  ' + await ev('string o = GameClock.Time.ToString("0.00", inv); foreach (var bm in raft.Lashing.Beams) o += " " + bm.Load.ToString("0", inv) + "/" + bm.Age.ToString("0.0", inv); var off = raft.transform.InverseTransformPoint(mate.transform.position); return o + " off " + off.ToString("F3") + " lashed " + (mate.LashedTo == raft) + " raft v " + raft.Body.linearVelocity.ToString("F2") + " mate.Hull.Force " + mate.Hull.Force.ToString("F0") + " mate.Sail.Force " + mate.Sail.Force.ToString("F0") + " m " + (mate.design.mass + mate.Bilge.Mass).ToString("0");'));
  }
  await ev('raft.Sail.set = 1f; mate.Sail.set = 1f; return 1;');
  await gameSeconds(2);
  const fresh = await minute(`a minute under full sail in a fresh wind`);
  await ev('var w = sea.weather; w.windStrength = 4f; w.gusts = 0.5f; sea.weather = w; raft.Sail.set = 0.4f; mate.Sail.set = 0.4f; return 1;');
  const gale = await minute(`a minute in a gale, the sails reefed`);
  check(fresh.lashed === 'True' && fresh.apart < 0.1, `in a fresh wind the pair stays one craft (moved ${fresh.apart.toFixed(3)} m, under 0.1)`);
  check(gale.lashed === 'True' && gale.apart < 0.1, `in a gale the pair stays one craft (moved ${gale.apart.toFixed(3)} m, under 0.1)`);
  check(gale.spin < 3, `no flying apart: the largest spin ${Math.max(fresh.spin, gale.spin).toFixed(2)} rad/s (under 3)`);
  const { ours } = await editor.gameErrors();
  check(ours.length === 0, `errors in the console: ${ours.length}${ours.length ? ` (${String(ours[0]).slice(0, 200)})` : ''}`);
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.evaluate('if (SkyInScene.Handed.InScene != null) SkyInScene.Handed.InScene.driveSea = true; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
console.log(ok ? 'lash: one craft' : 'lash: NOT one craft');
process.exit(ok ? 0 : 1);
