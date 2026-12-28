// A person in a cave from joints: standing, bent, on hands and knees, on the belly, or hanging by the hands. It says where each limb lies for a body as tall as the roof lets it be; hands go where they hold. For one's own body (its shadow, its legs) and for friends.
import { add, along, bent, clamp, cross, dot, facing, lerp, mix, soft, sub, unit } from './math.js';

const Keys = [
  { tall: 0.34, hip: [0, 0.16, -0.72], chest: [0, 0.17, -0.32], neck: [0, 0.2, 0.02], head: [0, 0.2, 0.1], face: [0, 0.35, 1], knee: [0.17, 0.09, -1.12], foot: [0.13, 0.05, -1.52], hand: [0.22, 0.03, 0.34] },
  { tall: 0.62, hip: [0, 0.42, -0.62], chest: [0, 0.4, -0.22], neck: [0, 0.43, 0.02], head: [0, 0.44, 0.1], face: [0, 0.3, 1], knee: [0.13, 0.08, -0.62], foot: [0.12, 0.05, -1.02], hand: [0.19, 0.03, 0.22] },
  { tall: 1.15, hip: [0, 0.74, -0.32], chest: [0, 0.86, -0.12], neck: [0, 0.96, 0.06], head: [0, 0.98, 0.09], face: [0, 0.1, 1], knee: [0.13, 0.46, 0.06], foot: [0.11, 0.09, -0.16], hand: [0.26, 0.62, 0.26] },
  { tall: 1.7, hip: [0, 0.93, -0.03], chest: [0, 1, -0.02], neck: [0, 1.46, 0], head: [0, 1.48, 0.02], face: [0, 0, 1], knee: [0.09, 0.5, 0.03], foot: [0.1, 0.09, 0], hand: [0.25, 0.84, 0.1] },
];

export function posed({ at, way, tall, stride = 0, moves = 0, climbs = false, turned = 0, hands = [null, null], look = [0, 0, 1], sit = 0 }) {
  let k = 0;
  while (k < 2 && tall > Keys[k + 1].tall) k++;
  const a = Keys[k], b = Keys[k + 1], t = clamp((tall - a.tall) / (b.tall - a.tall)), of = (name) => lerp(a[name], b[name], t);
  const yaw = Math.atan2(way[0], way[2]) + turned * 1.25, f = [Math.sin(yaw), 0, Math.cos(yaw)], r = [-f[2], 0, f[0]], put = (v) => [at[0] + r[0] * v[0] + f[0] * v[2], at[1] + v[1], at[2] + r[2] * v[0] + f[2] * v[2]];
  const hip = put(of('hip')), neck = put(of('neck')), head = put(of('head')), upright = soft(0.9, 1.4, tall), limbs = [], sides = [-1, 1];
  const spine = unit(sub(neck, hip)), front = unit(cross(r, spine).map((v) => -v)), fwd = dot(front, f) + (upright < 0.5 ? -spine[1] * 0 : 0) >= 0 || upright < 0.5 ? front : front.map((v) => -v);
  const belly = upright < 0.5 ? unit(cross(spine, r)) : fwd, faces = belly[1] > 0.3 && upright < 0.5 ? belly.map((v) => -v) : belly;
  limbs.push(['chest', facing(add(hip, spine, 0.02), spine, faces)], ['skirt', facing(hip, lerp([0, 1, 0], spine, 1 - upright * 0.5), faces)]);
  const asked = lerp(f, look, 0.75), aside = dot(asked, r), ahead = Math.max(dot(asked, f), Math.abs(aside) * 0.6), gaze = unit([r[0] * aside + f[0] * ahead, asked[1], r[2] * aside + f[2] * ahead]), nod = unit([gaze[0], clamp(gaze[1], -0.6, 0.7), gaze[2]]), crown = unit(sub([0, 1, 0], nod.map((v) => v * nod[1])));
  limbs.push(['face', facing(add(head, crown, 0.015), crown, nod)], ['hair', facing(add(head, crown, 0.015), crown, nod)]);
  const ends = [];
  sides.forEach((s, i) => {
    const beat = Math.sin(stride * Math.PI * 2 + (i ? Math.PI : 0)), lift = Math.max(0, Math.cos(stride * Math.PI * 2 + (i ? Math.PI : 0))), flip = (v) => [v[0] * s, v[1], v[2]];
    const root = add(hip, r, s * 0.095), foot = of('foot'), knee = of('knee');
    let ankle = put(flip([foot[0], foot[1] + lift * moves * 0.09 * mix(0.3, 1, upright), foot[2] + beat * moves * mix(0.1, 0.27, upright)])), pole = upright > 0.5 ? f : [0, -1, 0];
    if (climbs) {
      ankle = put(flip([0.17, 0.1 + 0.34 * (0.5 + 0.5 * beat), 0.13]));
      pole = add(f, r, s * 0.9);
    }
    const mid = upright < 0.5 && !climbs ? put(flip([knee[0], knee[1], knee[2] + beat * moves * 0.1])) : bent(root, ankle, 0.435, 0.435, pole);
    limbs.push(['leg', along(root, mid, f)], ['shin', along(mid, ankle, f)], ['boot', facing(add(ankle, [0, -0.08, 0]), upright < 0.5 ? f.map((v) => -v) : [0, 1, 0], upright < 0.5 ? [0, -1, 0] : f)]);
    const shoulder = add(add(neck, spine, -0.05), r, s * 0.185), h = hands[i], idle = put(flip(add(of('hand'), [0, 0, 1], (upright > 0.5 ? -beat * 0.12 : beat * 0.14) * moves)));
    const wrist = h ? h.wrist : idle, elbow = bent(shoulder, wrist, 0.29, 0.27, climbs ? add([0, -1, 0], r, s * 0.8) : add(add([0, -0.8, 0], r, s * 0.35), f, -0.5));
    limbs.push(['sleeve', along(elbow, shoulder, f, 1.12)], ['sleeve', along(wrist, elbow, f)]);
    ends.push({ wrist, elbow, shoulder, flat: upright < 0.5 });
    if (h) limbs.push([h.shape, h.laid]);
    else limbs.push(['open', upright < 0.5 ? held(wrist, f, [0, 1, 0], i) : held(wrist, unit(sub(wrist, elbow)), add(r.map((v) => v * s), f, 0.2), i)]);
  });
  return { limbs, ends, head: add(head, crown, 0.12) };
}

export function held(at, fingers, back, side) {
  const y = unit(fingers), z = unit(sub(back, y.map((v) => v * dot(back, y)))), x = cross(y, z).map((v) => (side ? -v : v)), k = 1;
  return new Float32Array([x[0] * k, x[1] * k, x[2] * k, 0, y[0] * k, y[1] * k, y[2] * k, 0, z[0] * k, z[1] * k, z[2] * k, 0, at[0], at[1], at[2], 1]);
}
