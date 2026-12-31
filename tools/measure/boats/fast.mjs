#!/usr/bin/env node
// The motor canoe at full throttle on autopilot in open water, four kilometres from land: each ten seconds its speed, how long it has been clear of the water, its longest flight, its hardest landing and the water in it.
import * as editor from '../../lib/editor.mjs';

const usage = 'node tools/measure/boats/fast.mjs [wind strength 0-6, default 2] [degrees off the wind, default 0: into the waves] [seconds, default 60]';
const args = process.argv.slice(2);
if (args.includes('--help') || args.includes('-h')) { console.log(usage); process.exit(0); }
const wind = args[0] ?? '2', off = args[1] ?? '0', run = Number(args[2] ?? 60);
const motorBoat = 'var boat = System.Array.Find(UnityEngine.Object.FindObjectsByType<Boat>(UnityEngine.FindObjectsSortMode.None), b => b.design.motorPush > 0f);';

try {
  await editor.ready();
  await editor.play({ when: 'UnityEngine.Application.isPlaying && UnityEngine.Time.time > 2' });
  console.log(editor.text(await editor.evaluate(`${motorBoat}
if (boat == null) return "no boat with a motor";
var open = CastawayPlaces.StormAt; boat.Body.position = open; boat.transform.position = open; boat.Body.linearVelocity = UnityEngine.Vector3.zero; boat.Body.angularVelocity = UnityEngine.Vector3.zero;
var sea = SeaInScene.Handed.InScene; var w = sea.weather; w.windStrength = ${wind}f; sea.weather = w;
if (SkyInScene.Handed.InScene != null) SkyInScene.Handed.InScene.driveSea = false;
var pilot = boat.GetComponent<Autopilot>(); if (pilot == null) pilot = boat.gameObject.AddComponent<Autopilot>();
pilot.offWind = ${off}f; pilot.trim = false; pilot.bail = false; pilot.row = 0f; boat.throttle = 1f;
return "wind " + w.Name + ", " + ${off} + " degrees off it, the sea " + sea.Waves.SignificantHeight.ToString("0.0") + " m";`)));
  const from = await editor.evaluate('return (int)UnityEngine.Time.time;');
  let last = from;
  while (last < from + run) {
    await editor.until(`return (int)UnityEngine.Time.time >= ${last + 10};`, { seconds: 600, every: 500 });
    last = await editor.evaluate('return (int)UnityEngine.Time.time;');
    console.log(editor.text(await editor.evaluate(`${motorBoat}
var v = boat.Body.linearVelocity; v.y = 0f;
return (UnityEngine.Time.time - ${from}).ToString("0") + " s: " + v.magnitude.ToString("0.0") + " m/s (" + (v.magnitude * 1.944f).ToString("0") + " kn), clear of the water " + boat.Afloat.TimeFlying.ToString("0.0") + " s in all, longest " + boat.Afloat.LongestFlight.ToString("0.00") + " s, hardest landing " + boat.Afloat.HardestSlam.ToString("0.0") + " weights, sea " + SeaInScene.Handed.InScene.Waves.SignificantHeight.ToString("0.0") + " m, water aboard " + (boat.Bilge.Fill * 100f).ToString("0") + "%, upright " + UnityEngine.Vector3.Dot(boat.transform.up, UnityEngine.Vector3.up).ToString("0.00");`)));
  }
  await editor.evaluate(`${motorBoat} boat.throttle = 0f; return 1;`);
} catch (e) { editor.fail(e); }
