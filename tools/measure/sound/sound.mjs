#!/usr/bin/env node
// The sound by number (B05), in Play mode in the open Editor: the level at the ears in each of the demo's places (the meter's own mix on the game clock, and what the speakers were sent), each voice's level there, a crew mate's voice by distance over a still day, a fair day and a great storm, every sound alone at one metre, and two ten-second recordings for a person to listen to.
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';

const usage = `node tools/measure/sound/sound.mjs [levels] [voice] [alone] [wade] [under] [record <folder>] [--seconds 10]
  levels          the wreck beach standing and walking, the raft at the village by day and by night, the open sea,
                  the storm, swimming under water: the level each second (worked out and heard), its peak, each voice
  voice           a still day, a fair day and a great storm, with a speaking crew mate (a voice made from numbers at
                  -18 dB, a stand-in for one through Vivox) at 1, 3, 8 and 20 m, and through the horn at 100 m too:
                  the voice, the rest, and how far over the rest it is (a table); and the rest with nobody speaking
  alone           every sound made, alone at one metre at its loudest
  wade            wading along the starting island's shore ankle, knee and waist deep: the level and each voice, and
                  the wading sounds' level and spectrum (above 4 kHz against below 1 kHz)
  under           under water (B104): off the wreck beach (4 m of water) and beside the raft in the storm, swimming at
                  the surface and then under water in the same place: the level of all and of the world (all but one's
                  own sounds under water), worked out and heard, and each recorded (beach-above.wav, beach-under.wav,
                  storm-above.wav, storm-under.wav, surfacing.wav: into record's folder, or Builds/under) with its
                  spectrum; how quickly the dulling comes and goes, the largest jump between two samples as it does
                  (a click), and how often it turned swimming at the surface in the storm and diving off the raft
  record <folder> beach.wav (the wreck beach, an ordinary day, walking), wading.wav (knee deep, along the shore) and
                  storm.wav, ten seconds each, as heard, each with its level and spectrum
With none, all but record.`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const span = flag('--seconds', 10);
const recordAt = args.indexOf('record');
const folder = recordAt >= 0 ? path.resolve(args[recordAt + 1]) : null;
const asked = ['levels', 'voice', 'alone', 'wade', 'under'].filter((w) => args.includes(w));
const doing = asked.length || folder ? asked : ['levels', 'voice', 'alone'];
const wait = (ms) => new Promise((r) => setTimeout(r, ms));
const inv = 'System.Globalization.CultureInfo.InvariantCulture';
const s = 'var s = Sailor.Mine; var c = Castaway.Instance; var m = SoundMeter.Instance;';
const still = `${s} s.TestTake(null, UnityEngine.Vector2.zero); s.TestRun(false); s.TestLook(() => null); s.TestMove(UnityEngine.Vector2.zero);`;

async function gameSeconds(n) {
  const from = Number(editor.text(await editor.evaluate('return GameClock.Time;')));
  await editor.until(`return GameClock.Time >= ${from + n}f;`, { seconds: n * 10 + 60, every: 500 });
}

async function measure(name, setUp, { keep = '', settle = 3 } = {}) {
  await editor.evaluate(`${setUp} return 1;`);
  await gameSeconds(settle);
  await editor.evaluate(`${s} SoundMeter.Measuring = true; m.BeginStretch(); return 1;`);
  const heard = [];
  const groups = new Map();
  const from = Number(editor.text(await editor.evaluate('return GameClock.Time;')));
  let t = from;
  while (t - from < span) {
    await wait(900);
    if (keep) await editor.evaluate(`${s} ${keep} return 1;`);
    const said = editor.text(await editor.evaluate(`${s} return string.Format(${inv}, "{0:0.00}|{1:0.0}|{2:0.0}|", GameClock.Time, m.HeardDb, m.HeardPeakDb) + m.Playing();`));
    const [now, db, peak, playing] = said.split('|');
    t = Number(now);
    heard.push({ db: Number(db), peak: Number(peak) });
    for (const g of playing.split(', ').filter(Boolean)) {
      const k = g.lastIndexOf(' ');
      const key = g.slice(0, k), v = Number(g.slice(k + 1));
      groups.set(key, Math.max(groups.get(key) ?? -200, v));
    }
  }
  const line = editor.text(await editor.evaluate(`${s} return m.Stretch();`));
  const power = heard.filter((h) => h.db > -119).map((h) => 10 ** (h.db / 10));
  const heardMean = power.length ? 10 * Math.log10(power.reduce((a, b) => a + b, 0) / power.length) : -120;
  const heardPeak = Math.max(...heard.map((h) => h.peak));
  const voices = [...groups].sort((a, b) => b[1] - a[1]).map(([k, v]) => `${k} ${v.toFixed(0)}`).join(', ');
  console.log(`${name}: ${line}\n    heard ${heardMean.toFixed(1)} dB, peak ${heardPeak.toFixed(1)} dB; voices at their loudest second: ${voices}`);
  const [all, world, own] = editor.text(await editor.evaluate(`${s} return string.Format(${inv}, "{0:0.0}|{1:0.0}|{2:0.0}", m.StretchMeanDb, m.StretchRestDb("Under"), m.StretchGroupDb("Under"));`)).split('|').map(Number);
  return { all, world, own, heard: heardMean };
}

async function record(file, seconds) {
  await editor.evaluate(`SoundMeter.Instance.Record("${file}", ${seconds}f); return 1;`);
  await editor.until('return !SoundMeter.Instance.Recording;', { seconds: seconds * 4 + 60, every: 1000, what: `${path.basename(file)} recorded` });
  return editor.text(await editor.evaluate(`return SoundCheck.BandsOfWav("${file}");`));
}

let ok = true;
try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null && SoundMeter.Instance != null' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
  await editor.evaluate(`${still} return 1;`);
  const walk = 's.TestMove(new UnityEngine.Vector2(0f, 1f));';
  if (doing.includes('levels')) {
    await measure('the wreck beach, standing', still, { settle: 4 });
    await measure('the wreck beach, walking', `${still} ${walk}`, { keep: walk });
    await measure('the raft at the village by day', `${still} c.SkipToVillage(); SkyInScene.Handed.InScene.SetHour(11f);`, { settle: 4 });
    await measure('the raft at the village by night', `${still} SkyInScene.Handed.InScene.SetHour(21f);`);
    await measure('the open sea', `${still} SkyInScene.Handed.InScene.SetHour(11f); c.SkipToSea();`, { settle: 4 });
    await measure('the storm', `${still} c.SkipToStorm();`, { settle: 6 });
    await measure('the storm, under water', `${still} Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) raft = b; s.Strand(raft.transform.position + raft.transform.right * 6f - UnityEngine.Vector3.up * 4f, s.Yaw);`,
      { keep: 's.TestLook(() => s.transform.position - UnityEngine.Vector3.up * 5f + s.transform.forward); s.TestMove(new UnityEngine.Vector2(0f, 1f));', settle: 1 });
  }
  if (doing.includes('voice')) {
    const hold = (wind, gusts, swell) => `SkyInScene.Handed.InScene.driveSea = false; var w = SeaInScene.Handed.InScene.weather; w.windStrength = ${wind}f; w.gusts = ${gusts}f; w.swellHeight = ${swell}f; SeaInScene.Handed.InScene.weather = w;`;
    const days = [
      ['a still day (wind 0, swell 0.2 m)', `${still} SkyInScene.Handed.InScene.SetHour(11f); c.SkipToSea(); ${hold(0, 0, 0.2)}`],
      ['a fair day (wind 2, swell 0.6 m)', `${still} ${hold(2, 0.15, 0.6)}`],
      ['a great storm', `${still} SkyInScene.Handed.InScene.driveSea = true; c.SkipToStorm();`],
    ];
    const plain = [1, 3, 8, 20], horned = [1, 3, 8, 20, 100];
    const levels = async (seconds) => {
      await editor.evaluate(`${s} SoundMeter.Measuring = true; m.BeginStretch(); return 1;`);
      await gameSeconds(seconds);
      const said = editor.text(await editor.evaluate(`${s} return string.Format(${inv}, "{0:0.0}|{1:0.0}", m.StretchGroupDb("Voice"), m.StretchRestDb("Voice"));`));
      return said.split('|').map(Number);
    };
    const table = [];
    for (const [name, setUp] of days) {
      await editor.evaluate(`${setUp} s.TestTake(Grip.Tiller, UnityEngine.Vector2.zero); return 1;`);
      await gameSeconds(6);
      const [, quiet] = await levels(span);
      await editor.evaluate('SoundCheck.Speak(1f, false); return 1;');
      await gameSeconds(1);
      const [, speaking] = await levels(span);
      console.log(`${name}: the rest ${quiet.toFixed(1)} dB with nobody speaking, ${speaking.toFixed(1)} dB with a crew mate speaking at 1 m (${(speaking - quiet).toFixed(1)} dB)`);
      const row = { name, rest: quiet, plain: [], horn: [] };
      for (const [horn, at] of [[false, plain], [true, horned]])
        for (const d of at) {
          await editor.evaluate(`SoundCheck.Speak(${d}f, ${horn}); return 1;`);
          await gameSeconds(0.5);
          const [voice, rest] = await levels(3);
          (horn ? row.horn : row.plain).push({ d, voice, over: voice - rest });
        }
      await editor.evaluate('SoundCheck.Quiet(); return 1;');
      table.push(row);
    }
    const cell = (x) => `${x.voice.toFixed(0).padStart(4)} (${x.over >= 0 ? '+' : ''}${x.over.toFixed(0)})`.padEnd(11);
    console.log(`
the voice's level, and how far over the rest (dB), at the distance from the ears:
${''.padEnd(36)}${plain.map((d) => (d + ' m').padEnd(11)).join('')}   horn: ${horned.map((d) => (d + ' m').padEnd(11)).join('')}`);
    for (const r of table) console.log(`${(r.name + ', rest ' + r.rest.toFixed(0)).padEnd(36)}${r.plain.map(cell).join('')}         ${r.horn.map(cell).join('')}`);
  }
  if (doing.includes('wade')) {
    if (doing.includes('levels') || doing.includes('voice')) {
      await editor.evaluate(`${still} c.Begin(); return 1;`);
      await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
    }
    await editor.evaluate(`${still} SkyInScene.Handed.InScene.SetHour(10f); return 1;`);
    for (const [name, depth] of [['ankle', 0.25], ['knee', 0.55], ['waist', 1.0]]) {
      const said = editor.text(await editor.evaluate(`${still} return SoundCheck.Wade(${depth}f);`));
      await measure(`wading ${name} deep (${said})`, 'var x = 1;', { settle: 2 });
    }
    console.log(editor.text(await editor.evaluate('return SoundCheck.Bands("Step: shallows", "Wade", "Into the water", "Out of the water");')));
    await editor.evaluate(`${still} return 1;`);
  }
  if (doing.includes('under')) {
    const into = (folder ?? path.resolve('unity/Builds/under')).replaceAll('\\', '/');
    if (doing.includes('levels') || doing.includes('voice') || doing.includes('wade')) {
      await editor.evaluate(`${still} SkyInScene.Handed.InScene.driveSea = true; c.Begin(); return 1;`);
      await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
    }
    await editor.evaluate(`${still} SkyInScene.Handed.InScene.SetHour(10f); return 1;`);
    const down = 's.TestLook(() => s.transform.position - UnityEngine.Vector3.up * 5f + s.transform.forward); s.TestMove(new UnityEngine.Vector2(0f, 0.6f));';
    const rows = [];
    for (const [place, setUp] of [
      ['beach', `${still} var said = SoundCheck.SwimAt(4f); if (said.StartsWith("no")) throw new System.Exception(said);`],
      ['storm', `${still} c.SkipToStorm(); Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && !b.Stowed) raft = b; s.Strand(raft.transform.position + raft.transform.right * 6f, s.Yaw);`],
    ]) {
      await editor.evaluate(`${setUp} return 1;`);
      await gameSeconds(place === 'storm' ? 6 : 2);
      await editor.evaluate('SoundCheck.Watch(); return 1;');
      const above = await measure(`${place}, swimming at the surface`, 'var x = 1;', { settle: 1 });
      const turned = editor.text(await editor.evaluate('return SoundCheck.Watched();'));
      console.log(`    at the surface: ${turned}`);
      const aboveWav = await record(`${into}/${place}-above.wav`, span);
      const under = await measure(`${place}, under water`, `${still} ${down}`, { keep: down, settle: 3 });
      const underWav = await record(`${into}/${place}-under.wav`, span);
      console.log(`    recorded ${aboveWav}\n    recorded ${underWav}`);
      rows.push({ place, above, under });
      if (place === 'beach') {
        await editor.evaluate(`${still} SoundCheck.SwimAt(4f); return 1;`);
        await gameSeconds(2);
        await editor.evaluate(`SoundMeter.Instance.Record("${into}/surfacing.wav", 9f); SoundCheck.Watch(); return 1;`);
        await gameSeconds(1);
        await editor.evaluate(`${still} ${down} return 1;`);
        await gameSeconds(2.5);
        await editor.evaluate(`${still} s.TestLook(() => s.transform.position + UnityEngine.Vector3.up * 5f + s.transform.forward); s.TestMove(new UnityEngine.Vector2(0f, 1f)); return 1;`);
        await editor.until('return !SoundMeter.Instance.Recording;', { seconds: 90, every: 1000, what: 'surfacing.wav recorded' });
        console.log(`diving 2.5 s off the beach and coming up: ${editor.text(await editor.evaluate('return SoundCheck.Watched();'))}`);
        console.log(`    recorded ${editor.text(await editor.evaluate(`return SoundCheck.BandsOfWav("${into}/surfacing.wav") + "; " + SoundCheck.Jumps("${into}/surfacing.wav");`))}`);
        await editor.evaluate(`${still} return 1;`);
      }
    }
    await editor.evaluate(`${still} SkyInScene.Handed.InScene.SetHour(11f); c.SkipToSea(); return 1;`);
    await gameSeconds(4);
    await editor.evaluate(`${still} SoundCheck.Watch(); SoundMeter.Instance.Record("${into}/dive.wav", 6f); s.TestLeap(true); return 1;`);
    await editor.until('return !SoundMeter.Instance.Recording;', { seconds: 90, every: 1000, what: 'dive.wav recorded' });
    console.log(`diving off the raft at sea, fair weather: ${editor.text(await editor.evaluate('return SoundCheck.Watched();'))}; ${editor.text(await editor.evaluate(`return SoundCheck.Jumps("${into}/dive.wav");`))}`);
    console.log('\nunder water against at the surface, the same place (dB): all worked out, the world worked out (all but one\'s own sounds under water), heard');
    for (const r of rows)
      console.log(`${r.place.padEnd(6)} at the surface ${r.above.all.toFixed(1)} / ${r.above.world.toFixed(1)} / ${r.above.heard.toFixed(1)}, under ${r.under.all.toFixed(1)} / ${r.under.world.toFixed(1)} / ${r.under.heard.toFixed(1)}: the world ${(r.under.world - r.above.world).toFixed(1)}, all ${(r.under.all - r.above.all).toFixed(1)}, heard ${(r.under.heard - r.above.heard).toFixed(1)}; one's own under water ${r.under.own.toFixed(1)}`);
    await editor.evaluate(`${still} return 1;`);
  }
  if (doing.includes('alone')) console.log(editor.text(await editor.evaluate('return SoundCheck.Alone();')));
  if (folder) {
    if (doing.length) {
      await editor.stopPlay();
      await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 });
      await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SkyInScene.Handed.InScene != null && UnityEngine.Camera.main != null && Castaway.Instance != null && SoundMeter.Instance != null' });
    }
    await editor.evaluate(`${still} c.Begin(); return 1;`);
    await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
    await editor.evaluate(`${still} SkyInScene.Handed.InScene.SetHour(10f); return 1;`);
    await gameSeconds(3);
    for (const [name, setUp] of [['beach', `${still} ${walk}`], ['wading', `${still} SoundCheck.Wade(0.55f);`], ['storm', `${still} c.SkipToStorm();`]]) {
      await editor.evaluate(`${setUp} return 1;`);
      await gameSeconds(name === 'storm' ? 6 : 1);
      const file = path.join(folder, `${name}.wav`).replaceAll('\\', '/');
      await editor.evaluate(`SoundMeter.Instance.Record("${file}", ${span}f); return 1;`);
      await editor.until('return !SoundMeter.Instance.Recording;', { seconds: span * 4 + 60, every: 1000, what: `the ${name} recorded` });
      console.log(`recorded ${editor.text(await editor.evaluate(`return SoundCheck.BandsOfWav("${file}");`))}`);
    }
  }
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.evaluate('SoundMeter.Measuring = false; SoundCheck.Quiet(); return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
process.exit(ok ? 0 : 1);
