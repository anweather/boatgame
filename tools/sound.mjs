#!/usr/bin/env node
// The sound by number (B05), in Play mode in the open Editor: the level at the ears in each of the demo's places (the meter's own mix on the game clock, and what the speakers were sent), each voice's level there, a crew mate's voice at 3 m over the storm, every sound alone at one metre, and two ten-second recordings for a person to listen to.
import path from 'node:path';
import * as editor from './lib/editor.mjs';

const usage = `node tools/sound.mjs [levels] [voice] [alone] [record <folder>] [--seconds 10]
  levels          the wreck beach standing and walking, the raft at the village by day and by night, the open sea,
                  the storm, swimming under water: the level each second (worked out and heard), its peak, each voice
  voice           the storm, with a speaking crew mate 3 m off (a voice made from numbers at -18 dB, a stand-in for
                  one through Vivox): the voice, the rest, and how far over the rest it is, with and without the duck
  alone           every sound made, alone at one metre at its loudest
  record <folder> beach.wav (the wreck beach, an ordinary day, walking) and storm.wav, ten seconds each, as heard
With none, all but record.`;

const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? Number(args[i + 1]) : d; };
const span = flag('--seconds', 10);
const recordAt = args.indexOf('record');
const folder = recordAt >= 0 ? path.resolve(args[recordAt + 1]) : null;
const asked = ['levels', 'voice', 'alone'].filter((w) => args.includes(w));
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
}

let ok = true;
try {
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sky.Instance != null && UnityEngine.Camera.main != null && Castaway.Instance != null && SoundMeter.Instance != null' });
  await editor.evaluate('Castaway.Instance.Begin(); return 1;');
  await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
  await editor.evaluate(`${still} return 1;`);
  const walk = 's.TestMove(new UnityEngine.Vector2(0f, 1f));';
  if (doing.includes('levels')) {
    await measure('the wreck beach, standing', still, { settle: 4 });
    await measure('the wreck beach, walking', `${still} ${walk}`, { keep: walk });
    await measure('the raft at the village by day', `${still} c.SkipToVillage(); Sky.Instance.SetHour(11f);`, { settle: 4 });
    await measure('the raft at the village by night', `${still} Sky.Instance.SetHour(21f);`);
    await measure('the open sea', `${still} Sky.Instance.SetHour(11f); c.SkipToSea();`, { settle: 4 });
    await measure('the storm', `${still} c.SkipToStorm();`, { settle: 6 });
    await measure('the storm, under water', `${still} Boat raft = null; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.design.awash && !b.Stowed) raft = b; s.Strand(raft.transform.position + raft.transform.right * 6f - UnityEngine.Vector3.up * 4f, s.Yaw);`,
      { keep: 's.TestLook(() => s.transform.position - UnityEngine.Vector3.up * 5f + s.transform.forward); s.TestMove(new UnityEngine.Vector2(0f, 1f));', settle: 1 });
  }
  if (doing.includes('voice')) {
    for (const duck of [true, false]) {
      await measure(duck ? 'the storm, a crew mate speaking 3 m off' : 'the same, the weather not ducked', `${still} ${duck ? 'c.SkipToStorm();' : ''} s.TestTake(Grip.Tiller, UnityEngine.Vector2.zero); SoundCheck.Speak(${duck});`, { settle: duck ? 6 : 2 });
      const said = editor.text(await editor.evaluate(`${s} return string.Format(${inv}, "{0:0.0}|{1:0.0}", m.StretchGroupDb("Voice"), m.StretchRestDb("Voice"));`));
      const [voice, rest] = said.split('|').map(Number);
      console.log(`    the voice ${voice.toFixed(1)} dB, the rest together ${rest.toFixed(1)} dB: the voice ${(voice - rest).toFixed(1)} dB over the storm`);
    }
    await editor.evaluate('SoundCheck.Quiet(); return 1;');
  }
  if (doing.includes('alone')) console.log(editor.text(await editor.evaluate('return SoundCheck.Alone();')));
  if (folder) {
    if (doing.length) {
      await editor.stopPlay();
      await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 });
      await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && Sky.Instance != null && UnityEngine.Camera.main != null && Castaway.Instance != null && SoundMeter.Instance != null' });
    }
    await editor.evaluate(`${still} c.Begin(); return 1;`);
    await editor.until('return Castaway.Instance.CanSkip;', { seconds: 120, what: 'the start ready on the beach' });
    await editor.evaluate(`${still} Sky.Instance.SetHour(10f); return 1;`);
    await gameSeconds(3);
    for (const [name, setUp] of [['beach', `${still} ${walk}`], ['storm', `${still} c.SkipToStorm();`]]) {
      await editor.evaluate(`${setUp} return 1;`);
      await gameSeconds(name === 'storm' ? 6 : 1);
      const file = path.join(folder, `${name}.wav`).replaceAll('\\', '/');
      await editor.evaluate(`SoundMeter.Instance.Record("${file}", ${span}f); return 1;`);
      await editor.until('return !SoundMeter.Instance.Recording;', { seconds: span * 4 + 60, every: 1000, what: `the ${name} recorded` });
      console.log(`recorded ${file}`);
    }
  }
} catch (e) {
  editor.fail(e);
  ok = false;
} finally {
  await editor.evaluate('SoundMeter.Measuring = false; SeaSound.TestSpeaker = null; return 1;').catch(() => { });
  await editor.stopPlay().catch(() => { });
  await editor.autoTick(false).catch(() => { });
}
process.exit(ok ? 0 : 1);
