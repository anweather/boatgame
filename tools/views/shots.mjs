#!/usr/bin/env node
// Screenshots of the sailing test for checking the look: aboard each boat, then from the overview camera. Leaves Play mode stopped.
import { mkdirSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../lib/editor.mjs';
import { take } from '../lib/lock.mjs';
import { onExit } from '../lib/steps.mjs';

const usage = 'node tools/views/shots.mjs <folder> [seconds to wait first, default 4]';
const args = process.argv.slice(2);
if (!args[0] || args[0] === '--help' || args[0] === '-h') { console.log(usage); process.exit(args[0] ? 0 : 1); }
onExit('shots.mjs', 'measure');
const out = path.resolve(args[0]);
const wait = args[1] ?? '4';
mkdirSync(out, { recursive: true });

const tick = async (n) => { for (let i = 0; i < n; i++) await editor.tryEvaluate('return 1;'); };
const shot = async (name) => {
  await tick(4);
  const file = path.join(out, `${name}.png`);
  if (!(await editor.capture(file))) console.log(`capture failed: ${name}`);
  console.log(file);
};

try {
  await take('shots.mjs');
  await editor.ready();
  await editor.openScene();
  await editor.command('editor.playmode start', ['--run-in-background', 'true']);
  await editor.until(`return UnityEngine.Application.isPlaying && UnityEngine.Time.time > ${wait};`, { seconds: 240, every: 200, what: 'Play mode begun' });
  const boats = Number(await editor.evaluate('return UnityEngine.Object.FindFirstObjectByType<Helm>().boats.Length;')) || 1;
  for (let b = 0; b < boats; b++) {
    await editor.evaluate(`var h=UnityEngine.Object.FindFirstObjectByType<Helm>(); h.current=${b}; h.sailor.Board(h.Boat); return 1;`);
    await shot(`aboard${b}`);
  }
  await editor.evaluate('var h=UnityEngine.Object.FindFirstObjectByType<Helm>(); h.current=0; h.Aboard(false); return 1;');
  await shot('overview');
  await editor.stopPlay();
} catch (e) { editor.fail(e); }
