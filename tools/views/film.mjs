#!/usr/bin/env node
// Films Play mode in the open Editor (begun if it is not) for some seconds to find a flicker or a hitch: small pictures thirty times a second and frames.csv (FrameMeter.Record), then where the picture changed far more from one frame to the next than it usually does.
import { mkdirSync, readFileSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../lib/editor.mjs';
import { filmSummary } from '../lib/frames.mjs';
import { take } from '../lib/lock.mjs';

const usage = 'node tools/views/film.mjs <folder> [seconds, default 10]';
const args = process.argv.slice(2);
if (!args[0] || args[0] === '--help' || args[0] === '-h') { console.log(usage); process.exit(args[0] ? 0 : 1); }
const out = path.resolve(args[0]);
const seconds = args[1] ?? '10';
mkdirSync(out, { recursive: true });

try {
  await take('film.mjs');
  await editor.ready();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && SeaInScene.Handed.InScene != null && UnityEngine.Time.time > 4f' });
  await editor.evaluate(`var fm = UnityEngine.Object.FindFirstObjectByType<FrameMeter>(); fm.show = false; var hud = UnityEngine.Object.FindFirstObjectByType<HelmHud>(); if (hud != null) hud.show = false; fm.Record(@"${out}", ${seconds}f, 30f); return 1;`);
  await editor.until('return !UnityEngine.Object.FindFirstObjectByType<FrameMeter>().IsRecording;', { seconds: Number(seconds) * 20 + 120, what: 'the film finished' });
  for (const l of filmSummary(readFileSync(path.join(out, 'frames.csv'), 'utf8'))) console.log(l);
} catch (e) { editor.fail(e); }
