#!/usr/bin/env node
// Islands bend the swell, measured in play (B114): Play mode in the open Editor, the view taken to three places by the home island (upswell in the open, behind it in its lee, and beside its lee where the bent swell crosses the open), and at each the sea's height as the boats float on it (SeaSampler) read every quarter second of game time for a while: its significant height and the swell's share there from the core's sums (SwellBend), the open swell's height, the lee's and the crossing's. --pictures <folder>: a picture from 2 m over the water at each, looking downswell.
import { existsSync, mkdirSync, statSync } from 'node:fs';
import path from 'node:path';
import * as editor from '../../lib/editor.mjs';
import { take } from '../../lib/lock.mjs';

const usage = 'node tools/measure/sea/swell-lee.mjs [--seconds 60] [--pictures <folder>] [--hold-wind 1]';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const flag = (name, d) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : d; };
const seconds = Number(flag('--seconds', 60));
const pictures = flag('--pictures', null);
const r = async (code) => editor.text(await editor.evaluate(code, { timeoutSeconds: 120 }));

const pre = `var sea = SeaInScene.Handed.InScene; var inv = System.Globalization.CultureInfo.InvariantCulture; var home = IslandPlan.Home(Islands.Instance.seed);`;

try {
  if (pictures) { mkdirSync(path.resolve(pictures), { recursive: true }); await take('swell-lee.mjs'); }
  await editor.ready();
  if (await editor.playing()) { await editor.stopPlay(); await editor.until('return !UnityEngine.Application.isPlaying;', { seconds: 120 }); }
  await editor.play({ when: 'UnityEngine.Application.isPlaying && GameClock.Time > 3f && SeaInScene.Handed.InScene != null && Islands.Instance != null' });
  await r('var h = UnityEngine.Object.FindFirstObjectByType<Helm>(); h.Aboard(false); h.overview.enabled = false; SkyInScene.Handed.InScene.SetHour(10f); return 1;');
  const plan = (await r(`${pre} var w = sea.weather; var t = SwellBend.Unit(w.swellToward); var isl = SwellBend.Of(home, t);
var across = new UnityEngine.Vector2(-t.y, t.x); var c = home.centre;
var open = c - t * (isl.reach + 800f); var lee = c + t * (isl.lee * 0.35f);
var probe = new SwellBend(); probe.Set(t, isl);
UnityEngine.Vector2 cross = lee; float best = 0f;
for (float a = 0.8f; a <= 3f; a += 0.1f) foreach (float along in new[] { 0.2f, 0.35f, 0.5f }) { var p = c + t * (isl.lee * along) + across * (isl.width * a); float x = probe.Crossing(p); if (x > best) { best = x; cross = p; } }
return string.Format(inv, "{0} {1} {2} {3} {4} {5} {6} {7} {8:0.00} {9:0.00} {10:0}", t.x, t.y, open.x, open.y, lee.x, lee.y, cross.x, cross.y, w.swellHeight, w.swellLength, isl.width);`)).split(' ').map(Number);
  const [tx, ty, ox, oz, lx, lz, cx, cz, open, length, width] = plan;
  console.log(`the swell ${open.toFixed(2)} m, ${length.toFixed(0)} m long, toward (${tx.toFixed(2)}, ${ty.toFixed(2)}); the home island ${(2 * width).toFixed(0)} m across it`);
  const places = [['open', ox, oz], ['lee', lx, lz], ['crossing', cx, cz]];
  const rows = [];
  for (const [name, x, z] of places) {
    const yaw = Math.atan2(tx, ty) * 180 / Math.PI;
    await r(`var c = UnityEngine.Camera.main; c.transform.SetPositionAndRotation(new UnityEngine.Vector3(${x}f, 2f, ${z}f), UnityEngine.Quaternion.Euler(-2f, ${yaw}f, 0f)); c.fieldOfView = 60f; return 1;`);
    await editor.frames(60);
    const said = await r(`${pre} var p = new UnityEngine.Vector2(${x}f, ${z}f); var b = sea.Bend; var sw = b.Swell(1f, p);
return string.Format(inv, "{0} {1:0.000} {2:0.000}", b.count, sw.swell, sw.crossing);`);
    const [found, lee, crossing] = said.split(' ').map(Number);
    const heights = [];
    const end = Number(await r('return GameClock.Time.ToString(System.Globalization.CultureInfo.InvariantCulture);')) + seconds;
    let now = 0;
    while (now < end) {
      const got = (await r(`var at = new UnityEngine.Vector3(${x}f, 0f, ${z}f); var (h, v) = SeaSampler.One(SeaInScene.Handed.InScene, at); return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} {1}", GameClock.Time, h - SeaInScene.Handed.InScene.level);`)).split(' ').map(Number);
      now = got[0];
      heights.push(got[1]);
      await editor.seconds(0.25);
    }
    const mean = heights.reduce((s, h) => s + h, 0) / heights.length;
    const sd = Math.sqrt(heights.reduce((s, h) => s + (h - mean) ** 2, 0) / heights.length);
    rows.push(`${name.padEnd(9)} ${x.toFixed(0)},${z.toFixed(0)}: the sea ${(4 * sd).toFixed(2)} m significant over ${heights.length} samples; the swell's share ${lee.toFixed(2)}, the crossing's ${crossing.toFixed(2)} (${found} islands felt)`);
    console.log(rows[rows.length - 1]);
    if (pictures) {
      const shot = path.resolve(pictures, `${name}.png`);
      await editor.capture(shot);
      for (let n = 0; n < 50 && !(existsSync(shot) && statSync(shot).size > 0); n++) await editor.tryEvaluate('return 1;');
    }
  }
  await editor.stopPlay();
} catch (e) { editor.fail(e); }
