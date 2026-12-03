#!/usr/bin/env node
// The sailing measurer: sails each boat on autopilot at fixed angles off the wind in the open Editor (PolarProbe) and prints its boat speed table: speed, tilt, sideways drift, speed made good upwind, the most water shipped.
import * as editor from '../../lib/editor.mjs';

const usage = 'node tools/measure/boats/polar.mjs [Canoe|Raft|Longship ...] [--seconds 60] [--row 0] [--wind 2] [--sail 1] [--pair 0] [--outrigger] [--flat] [--woven] [--tow] [--masts n: only the first n masts set, the middle first] [--sails mfa: only the sails of those masts set (m middle, f fore, a aft)] [--free: the helm left centred, the drift of the heading reported]';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const o = { seconds: '60', row: '0', sail: '1', pair: '0', masts: '0', sails: '', free: false, outrigger: false, wind: '', flat: false, woven: false, tow: false };
const boats = [];
for (let i = 0; i < args.length; i++) {
  const a = args[i];
  if (['--seconds', '--row', '--wind', '--sail', '--pair', '--masts', '--sails'].includes(a)) o[a.slice(2)] = args[++i];
  else if (a === '--outrigger') o.outrigger = true;
  else if (a === '--free') o.free = true;
  else if (a === '--flat') o.flat = true;
  else if (a === '--woven') o.woven = true;
  else if (a === '--tow') o.tow = true;
  else boats.push(a);
}
if (!boats.length) boats.push('Raft', 'Canoe', 'Longship');
const wait = (ms) => new Promise((r) => setTimeout(r, ms));

try {
  await editor.ready();
  if (!editor.yes(await editor.script('return Application.isPlaying;'))) {
    await editor.openScene();
    await editor.command('editor.playmode start', ['--run-in-background', 'true']);
    for (const end = Date.now() + 240000; !editor.yes(await editor.script('return Application.isPlaying && SeaInScene.Handed.InScene != null;').catch(() => false));) {
      if (Date.now() > end) throw new editor.EditorError('Play mode did not begin within 240 s');
      await wait(2000);
    }
    await wait(3000);
  }
  await editor.script(`SeaInScene.Handed.InScene.flat = ${o.flat}; return SeaInScene.Handed.InScene.flat;`);
  if (o.wind) await editor.script(`SkyInScene.Handed.InScene.driveSea = false; var w = SeaInScene.Handed.InScene.weather; w.windStrength = ${o.wind}f; SeaInScene.Handed.InScene.weather = w; return w.windStrength;`);
  for (const b of boats) {
    await editor.script(`PolarProbe.Begin(BoatDesign.${b}, ${o.seconds}f, ${o.row}f, 4f, ${o.sail}f, ${o.pair}, ${o.outrigger}, ${o.woven}, ${o.tow}, ${o.masts}, ${[...o.sails].reduce((n, c) => n | ({ m: 1, f: 2, a: 4 }[c] ?? 0), 0)}, ${o.free}); return PolarProbe.Running;`);
    while (editor.yes(await editor.script('return PolarProbe.Running;'))) await wait(3000);
    console.log(editor.text(await editor.script('return PolarProbe.Report;')));
  }
} catch (e) { editor.fail(e); }
