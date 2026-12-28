// The raft's lamp and the lights far off in the sea bench's pictures: the lamp by the game's own numbers (Boats/LampLight.cs, read as they stand), where the swing given hangs it, and what it takes from the eye; the far ones each a point. A craft's view asks for them: "lamp": 1, "swing": [degrees across, degrees along], "lights": [{ "at": [x, z] or "bearing" and "metres", "high": metres over the sea, "kind": "lamp" or "fire" }].
import { readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const scripts = resolve(dirname(fileURLToPath(import.meta.url)), '../../unity/Assets/Boat/Scripts'), rad = Math.PI / 180;
const text = (file) => readFileSync(join(scripts, file), 'utf8'), number = (from, name) => Number(new RegExp(`\\b${name} = (-?[\\d.e-]+)f?[,;]`).exec(from)[1]);
const unit = (v) => v.map((x) => x / Math.hypot(...v)), minus = (a, b) => a.map((x, i) => x - b[i]), dot = (a, b) => a.reduce((s, x, i) => s + x * b[i], 0), linear = (c) => c.map((x) => (x <= 0.04045 ? x / 12.92 : ((x + 0.055) / 1.055) ** 2.4));

const posed = (pose, [x, y, z]) => [0, 1, 2].map((i) => pose[i] * x + pose[3 + i] * y + pose[6 + i] * z);

export function eased(from, to, x) {
  const t = Math.min(1, Math.max(0, (x - from) / (to - from)));
  return t * t * (3 - 2 * t);
}

export function lampLight() {
  const light = text('Boats/LampLight.cs'), steps = text('Boats/RaftSteps.cs'), n = (name) => number(light, name);
  return {
    bright: n('Bright'), reach: n('Reach'), wide: n('ConeWide'), whole: n('ConeWhole'), near: n('ShadowFrom'), aim: unit([-n('AimAcross'), -n('AimDown'), n('AimAhead')]),
    glareWhole: n('GlareWhole'), felt: n('FeltNear'), glares: n('Glares'), warm: linear(/Warm = new\(([^)]+)\)/.exec(light)[1].split(',').map(parseFloat)),
    hook: [number(steps, 'LampX') - 0.2, number(steps, 'LampPole') - 0.055, number(steps, 'LampZ')], drop: number(steps, 'LampPole') - 0.055 - number(steps, 'LampHangs'),
    rests: number(steps, 'LampHangs'), candles: n('Candles'), darkEye: n('DarkEye'), pointWide: n('PointWide'), faintest: n('Faintest'), brightAt: n('BrightAt'),
  };
}

export const swungBy = ([across, along] = [0, 0]) => unit([Math.tan(across * rad), -1, Math.tan(along * rad)]);

export function dazzles(l, eye, looks, flame) {
  const to = minus(flame, eye), away = Math.hypot(...to), angle = Math.acos(Math.min(1, Math.max(-1, dot(unit(looks), to) / Math.max(away, 1e-3)))) / rad;
  return (l.glares * l.bright * Math.min(1, l.glareWhole ** 2 / Math.max(angle * angle, 1))) / (away * away + l.felt);
}

const fireDims = (atEye) => 1 / (1 + number(text('Sky/Sky.cs'), 'FireTakesTheEye') * Math.sqrt(atEye));

export const lampAtRest = (craft) => craft.lamp && (() => {
  const l = lampLight(), hangs = swungBy(craft.swing), flame = l.hook.map((x, i) => x + hangs[i] * l.drop), dim = fireDims(dazzles(l, craft.eye, minus(craft.at, craft.eye), flame)), clouds = text('Sky/NightClouds.cs');
  return { ...l, flame, hangs, dim, used: eased(number(clouds, 'FireLeaves'), number(clouds, 'FireSpares'), dim) };
})();

export function carriedAt(eye, cam) {
  const [aside, up, ahead] = /LampCarried = new\(([^)]+)\)/.exec(text('Land/LooseThingsHands.cs'))[1].split(',').map(parseFloat), flat = unit([cam.forward[0], 0, cam.forward[2]]);
  return eye.map((x, i) => x + flat[i] * ahead + cam.right[i] * aside + (i === 1 ? up : 0));
}

export function lampOnTheCay(at, eye, looks, inHand) {
  const l = lampLight(), found = text('Boats/FoundLampLight.cs');
  return {
    dim: fireDims(dazzles(l, eye, looks, at)), point: { at: [at[0], at[2]], high: at[1], kind: 'lamp' },
    globals: { _FireLightAt: [...at, number(found, 'Reach')], _FireLightOf: [...l.warm.map((c) => c * l.bright), 1], _FireLightSoft: [1], _SeaLamp: [...at, l.bright * (inHand ? number(found, 'InTheSea') : 1)] },
  };
}

export function lampOf(craft, g, lifted) {
  const l = lampAtRest(craft), pose = g._BenchCraftPose;
  return { ...l, at: posed(pose, [l.flame[0], l.flame[1] + lifted, l.flame[2]]).map((x, i) => x + pose[9 + i]), aimed: posed(pose, l.aim), upward: posed(pose, [0, 1, 0]) };
}

const through = (metres, seen) => Math.exp((-3 * metres) / seen);

export function overTheSeas(eyeHigh, lightHigh, metres, seas, radius = 2e6) {
  const rule = text('Sea/OverTheSeas.cs'), from = Math.min(number(rule, 'CrestsFrom') / metres, 1), bend = (metres * metres) / (2 * radius), soft = number(rule, 'Soft');
  if (from >= 1) return 1;
  const t = Math.min(1, Math.max(from, 0.5 - (lightHigh - eyeHigh) / (2 * bend)));
  return eased(-soft, soft, eyeHigh + (lightHigh - eyeHigh) * t - bend * t * (1 - t) - seas * number(rule, 'CrestShare'));
}

export function pointsOf(craft, lamp, eye, seas = 0, seen = 24000) {
  const l = lampLight(), all = (craft.lights ?? []).map((p) => {
    const at = p.at ? [p.at[0], p.high, p.at[1]] : [eye[0] + p.metres * Math.sin(p.bearing * rad), p.high, eye[2] + p.metres * Math.cos(p.bearing * rad)], far = Math.hypot(...minus(at, eye)), air = through(far, p.seen ?? seen), share = overTheSeas(eye[1], p.high, far, seas);
    if (p.kind === 'fire') return { at, wide: Math.max(1.2, far * number(text('Land/VillageLights.cs'), 'WideInTheDark')), light: linear([1, 0.55, 0.2]).map((c) => c * air * share) };
    const over = ((p.candles ?? l.candles) * air) / (far * far) / l.darkEye, bright = over < 1 ? 0 : l.faintest + (1 - l.faintest) * Math.min(1, Math.log10(over) / Math.log10(l.brightAt));
    return { at, wide: Math.max(0.55, far * l.pointWide), light: linear([1, 0.74, 0.4]).map((c) => c * 0.85 * bright * share) };
  });
  return lamp ? [...all, { at: lamp.at, wide: 0.55, light: linear([1, 0.74, 0.4]).map((c) => c * 0.85), before: 0.1 }] : all;
}

export function drawnLights(seq, reflects, g, craft, lamp, seas) {
  const eye = g._WorldSpaceCameraPos.slice(0, 3), corners = [], order = [], points = pointsOf(craft, lamp, eye, seas).filter((p) => Math.max(...p.light) > 0);
  if (!points.length) return;
  points.forEach((p, k) => {
    const to = unit(minus(p.at, eye)), right = unit([to[2], 0, -to[0]]), up = [to[1] * right[2] - to[2] * right[1], to[2] * right[0] - to[0] * right[2], to[0] * right[1] - to[1] * right[0]], at = p.at.map((x, i) => x - to[i] * (p.before ?? 0));
    for (const [a, b] of [[-1, -1], [1, -1], [1, 1], [-1, 1]]) corners.push(...at.map((x, i) => x + (right[i] * a + up[i] * b) * p.wide * 0.5), ...p.light, a, b);
    order.push(...[0, 1, 2, 0, 2, 3].map((i) => i + 4 * k));
  });
  writeFileSync(join(seq.folder, 'lights-vertices.bin'), Buffer.from(new Float32Array(corners).buffer));
  writeFileSync(join(seq.folder, 'lights-triangles.bin'), Buffer.from(new Uint32Array(order).buffer));
  seq.lines.push('mesh lights lights-vertices.bin lights-triangles.bin');
  seq.step('light.vert.spv', 'light', reflects.light, { globals: g, outputs: ['lit'], depth: 'deep', draw: { mesh: 'lights', count: order.length }, mix: true });
}
