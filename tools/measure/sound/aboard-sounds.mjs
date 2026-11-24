#!/usr/bin/env node
// The sounds aboard alone, for a person to judge (B190): Play mode in the open Editor, then SoundCheck.Aboard mixes the game's own clips as it plays them into three short wav files in a folder: five strokes of both oars at the raft's stroke (the dip and the pull), the sail hauled up for four seconds and then filling, and eight steps on the deck followed by five on sand; each with its level and where its energy lies. With --m4a each is also written as a small .m4a (ffmpeg) for the pictures folder.
import { spawnSync } from 'node:child_process';
import { readdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';

const usage = 'node tools/measure/sound/aboard-sounds.mjs <folder> [--m4a]';
const args = process.argv.slice(2);
if (!args[0] || args[0] === '--help' || args[0] === '-h') { console.log(usage); process.exit(args[0] ? 0 : 1); }
const out = path.resolve(args[0]);

try {
  await editor.ready();
  if (!(await editor.playing())) await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && UnityEngine.Object.FindFirstObjectByType<DeedSound>() != null' });
  const said = editor.text(await editor.evaluate(`float period = 1.6f; foreach (var b in UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None)) if (b.IsTheRaft && b.Oars != null) period = b.Oars.period; return "the raft's stroke " + period.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + " s\\n" + SoundCheck.Aboard(@"${out}", period);`));
  console.log(said);
  if (args.includes('--m4a'))
    for (const f of readdirSync(out).filter((n) => n.endsWith('.wav'))) {
      const r = spawnSync('ffmpeg', ['-y', '-loglevel', 'error', '-i', path.join(out, f), '-c:a', 'aac', '-b:a', '96k', path.join(out, f.replace(/\.wav$/, '.m4a'))], { stdio: 'inherit' });
      if (r.status !== 0) console.log(`ffmpeg failed on ${f}`);
    }
  await editor.stopPlay();
} catch (e) { editor.fail(e); }
