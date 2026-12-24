// Walks the one mountain in a real browser with the page's own body, by keys turned toward the next point: from the shoulder into the hoist, out on to the hanging side, along its street, up the ladder way and over the seam on to the crown, and back; says where it stuck. Usage: node tools/mountain-page/walk.mjs [--out folder] [--only hoist,ladder,back].
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), taken = (n) => (args.includes(`--${n}`) ? args[args.indexOf(`--${n}`) + 1] : undefined), out = resolve(taken('out') ?? join(here, 'out')), only = taken('only')?.split(',');
const Out = [91.1, 93.2, 95.9, 99, 102.2, 105.4, 108.8, 112.4], ladder = [[130.6, 92.6], [132, 91.1], [133.6, 91.1], ...Out.flatMap((z, k) => (k === 7 ? [] : [[k % 2 ? 125.4 : 143.4, z], [k % 2 ? 125.4 : 143.4, Out[k + 1]]]))], onto = [[126.6, 112.4], [125, 112.4], [125, 121], [125, 125.4]];
const Ways = {
  hoist: { from: 'shoulder', piece: 'the-way-up', points: [[1097, 662], [1097, 668]], waits: 'peak-hanging', then: [[154, 86], [154, 92]], ends: ['peak-hanging', 4] },
  ladder: { from: 'ladder', piece: 'peak-hanging', points: [...ladder, ...onto], ends: ['peak-crown', 4] },
  back: { from: 'crown', piece: 'peak-crown', points: [[250, 176], [250, 172]], then: [...onto.slice(0, 3).reverse(), ...ladder.slice(-6).reverse()], ends: ['peak-hanging', 72.3] },
};

async function walked([name, way]) {
  const w = window.walk, { state } = w, turn = () => new Promise((r) => requestAnimationFrame(r)), said = [];
  w.goes(way.from);
  state.share = 0.1;
  for (let i = 0; i < 200; i++) {
    await turn();
    if (i > 5 && !state.left) break;
  }
  const goes = async (points) => {
    for (const [x, z] of points) {
      const began = performance.now();
      let best = 1e9, since = began;
      for (;;) {
        const [a, , b] = w.body.at, dx = x - a, dz = z - b, far = Math.hypot(dx, dz);
        if (far < 0.35) break;
        state.yaw = Math.atan2(dx, dz);
        state.keys.add('KeyW');
        await turn();
        if (w.key !== (way.now ?? way.piece)) {
          state.keys.delete('KeyW');
          return null;
        }
        if (far < best - 0.05) [best, since] = [far, performance.now()];
        if (performance.now() - since > 5000) {
          state.keys.delete('KeyW');
          return `stuck ${far.toFixed(2)} m from ${x}, ${z} at ${w.key} ${w.body.at.map((v) => v.toFixed(2))}`;
        }
      }
      state.keys.delete('KeyW');
    }
    return null;
  };
  let stuck = await goes(way.points);
  if (!stuck && way.waits) {
    const began = performance.now();
    while (performance.now() - began < 110000 && !(w.key === way.waits && w.mountain.hoist.down < 0.03)) await turn();
    said.push(`rode ${((performance.now() - began) / 1000).toFixed(0)} s`);
  }
  way.now = way.ends[0] === 'peak-crown' ? way.piece : way.ends[0];
  if (!stuck && way.then) stuck = await goes(way.then);
  state.keys.delete('KeyW');
  const [key, high] = way.ends, right = !stuck && w.key === key && Math.abs(w.body.at[1] - high) < 6;
  return `${name}: ${right ? 'walked' : 'NOT walked'} ${stuck ?? ''} ${said.join(' ')}; ends in ${w.key} at ${w.body.at.map((v) => v.toFixed(2))}`;
}

const all = Object.entries(Ways).filter(([n]) => !only || only.includes(n)), told = await Promise.all(all.map(async (own) => {
  const { page, said, close } = await opened(out, 'the-way-up', { size: [320, 200] });
  await page.waitForFunction(() => window.walk?.mountain?.whole, null, { timeout: 90000 });
  const line = await page.evaluate(walked, own);
  await close();
  return [line, ...new Set(said)].join('\n  ');
}));
console.log(told.join('\n'));
if (told.some((t) => /NOT walked/.test(t))) process.exitCode = 1;
