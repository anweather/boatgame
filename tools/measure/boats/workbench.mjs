#!/usr/bin/env node
// The boat workbench's clips (C179, Scenes/Modules/BoatWorkbench.unity, unity/Assets/Boat/Scripts/Boats/CLAUDE.md "The boat workbench"): in the open Editor, the workbench scene played, one vessel (or all) filmed by the workbench's eye on a turntable, in a close orbit, aboard, on a turntable in a storm's sea, or from alongside as she sails on a reach (sail) or is rowed (row), let off her mooring and laid clear of the row (WorkbenchRun); or swept close (sweep: z-fighting, jagged edges and the sea seen inside her hull from above, into sweep.txt, no clip), each an MP4 and its middle frame a still, a contact sheet of the stills and each vessel's numbers and faults (parts by group, triangles, draws, parts floating clear, bare shapes) in faults.txt. Takes the graphics lock.
import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { here, root } from '../../lib/machine.mjs';
import { take } from '../../lib/lock.mjs';

const usage = `node tools/measure/boats/workbench.mjs <vessel|all> [turntable|orbit|aboard|storm|sail|row|sweep|cloth|quarter] [--seconds 12] [--out <folder>]
  vessels: start-raft, own-raft, village-canoe, motor-canoe, ship, wreck`;
const args = process.argv.slice(2);
if (!args[0] || args[0] === '--help' || args[0] === '-h') { console.log(usage); process.exit(args[0] ? 0 : 1); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const all = ['start-raft', 'own-raft', 'village-canoe', 'motor-canoe', 'ship', 'wreck'];
const mode = args[1] && !args[1].startsWith('--') ? args[1] : 'turntable';
const vessels = args[0] === 'all' ? all.filter((v) => !(['sail', 'row', 'quarter'].includes(mode) && v === 'wreck')) : [args[0]];
if (!['turntable', 'orbit', 'aboard', 'storm', 'sail', 'row', 'sweep', 'cloth', 'quarter'].includes(mode)) { console.log(usage); process.exit(1); }
const seconds = Number(flag('--seconds', 12));
const out = path.resolve(flag('--out', path.join(root, 'unity', 'Builds', 'pictures', 'boat-workbench')));
const scene = 'Assets/Boat/Scenes/Modules/BoatWorkbench.unity';
mkdirSync(out, { recursive: true });
const r = async (code) => editor.text(await editor.evaluate(code));

try {
  await take('workbench.mjs');
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { what: 'Play mode stopped' }); }
  await r(`UnityEditor.SceneManagement.EditorSceneManager.OpenScene("${scene}"); return 1;`);
  await editor.play({ when: 'UnityEngine.Application.isPlaying && UnityEngine.Time.time > 3f' });
  await r('var m = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); if (m != null) m.show = false; return 1;');
  const wind = mode === 'storm' ? 6 : 1.5;
  const eye = mode === 'storm' ? 'turntable' : ['sail', 'row'].includes(mode) ? 'alongside' : mode;
  const run = { sail: 'sailing', row: 'rowing', quarter: 'sailing' }[mode];
  const faults = [];
  if (mode === 'cloth') {
    await editor.seconds(3);
    for (const v of vessels) {
      faults.push(await r(`return WorkbenchFaults.ClothReport("${v}");`));
      console.log(faults.at(-1));
    }
    writeFileSync(path.join(out, 'cloth.txt'), faults.join('\n') + '\n');
    await editor.stopPlay();
    process.exit(faults.some((f) => !/through the rigging or another sail 0,/.test(f)) ? 1 : 0);
  }
  if (mode === 'sweep') {
    for (const v of vessels) {
      await r(`FrameMeter.Set(new BenchView { name = "${v}", clock = 1200, hour = 12f, at = BoatWorkbenchPlan.Middle + new UnityEngine.Vector3(0f, 10f, -60f), weather = ViewWeather.Fair(${wind}f, 0.3f) }); return WorkbenchEye.Show("${v}", "turntable");`);
      await editor.seconds(3);
      await r(`return WorkbenchSeaInside.Measure("${v}");`);
      await editor.until('return !WorkbenchSeaInside.Busy;', { seconds: 60, what: `${v} looked into` });
      faults.push(await r(`return WorkbenchFaults.SweepReport("${v}");`));
      console.log(faults.at(-1));
    }
    writeFileSync(path.join(out, 'sweep.txt'), faults.join('\n') + '\n');
    await editor.stopPlay();
    process.exit(0);
  }
  for (const v of vessels) {
    console.log(await r(`FrameMeter.Set(new BenchView { name = "${v}", clock = 1200, hour = 15.5f, at = BoatWorkbenchPlan.Middle + new UnityEngine.Vector3(0f, 10f, -60f), weather = ViewWeather.Fair(${wind}f, ${mode === 'storm' ? '0.9f' : '0.3f'}) }); return WorkbenchEye.Show("${v}", "${eye}");`));
    await editor.seconds(4);
    faults.push(await r(`return WorkbenchFaults.Report("${v}");`));
    const frames = path.join(out, `${v}-${mode}-frames`);
    rmSync(frames, { recursive: true, force: true });
    mkdirSync(frames, { recursive: true });
    if (run) console.log(await r(`var said = WorkbenchRun.Start("${v}", "${run}"); WorkbenchEye.Here.turnSeconds = ${seconds + 3}f; WorkbenchEye.Show("${v}", "${eye}"); return said;`));
    if (run) await editor.seconds(3);
    await r(`${run ? '' : `WorkbenchEye.Show("${v}", "${eye}"); `}UnityEngine.Object.FindFirstObjectByType<FrameMeter>().Record(@"${frames}", ${seconds}f, 30f); return 1;`);
    await editor.until('return !UnityEngine.Object.FindFirstObjectByType<FrameMeter>().IsRecording;', { seconds: seconds * 20 + 120, what: `${v} filmed` });
    const shots = readdirSync(frames).filter((f) => f.endsWith('.jpg')).sort();
    const first = shots[Math.floor(shots.length / 2)];
    if (first) copyFileSync(path.join(frames, first), path.join(out, `${v}-${mode}.jpg`));
    execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-framerate', '30', '-i', path.join(frames, 'f%04d.jpg'), '-pix_fmt', 'yuv420p', path.join(out, `${v}-${mode}.mp4`)]);
    rmSync(frames, { recursive: true, force: true });
    if (run) await r(`return WorkbenchRun.Start("${v}", "moored");`);
    console.log(path.join(out, `${v}-${mode}.mp4`));
  }
  writeFileSync(path.join(out, `faults-${mode}.txt`), faults.join('\n') + '\n');
  console.log(faults.join('\n'));
  await editor.stopPlay();
  if (vessels.length > 1 && existsSync(path.join(root, 'tools', 'views', 'sheet.py'))) {
    const stills = path.join(out, `stills-${mode}`);
    mkdirSync(stills, { recursive: true });
    for (const v of vessels) if (existsSync(path.join(out, `${v}-${mode}.jpg`))) execFileSync('ffmpeg', ['-y', '-loglevel', 'error', '-i', path.join(out, `${v}-${mode}.jpg`), path.join(stills, `${v}.png`)]);
    execFileSync(here.python, [path.join(root, 'tools', 'views', 'sheet.py'), stills], { stdio: 'ignore' });
    console.log(path.join(stills, 'sheet.png'));
  }
} catch (e) { await editor.tryEvaluate('UnityEditor.EditorApplication.isPlaying = false; return 1;'); editor.fail(e); }
