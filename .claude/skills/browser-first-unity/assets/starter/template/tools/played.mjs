// The field without a browser: the rules and the cards as the page runs them, stepped as fast as one likes, for finding out what becomes of a thing in minutes of play.
//   import { played } from './tools/played.mjs';
//   const { world, step } = await played();
//   for (let i = 0; i < 60 * 60; i++) { const moth = world.of('moth'); step(1 / 60, world.towards(moth.at)); if (i % 60 === 0) console.log(i / 60, moth.at.x, moth.at.z); }
import { basename, join } from 'node:path';
import { pathToFileURL } from 'node:url';
import { filesIn, madeAt, stops, thingsAt } from './lib.mjs';
import { turned } from './turn.mjs';

const plain = (s) => s.toLowerCase().replace(/[^a-z0-9]/g, '');

export async function plays(rules, wrong) {
  const all = new Map(), point = (x, y, z) => rules.Vector3.make_Single_Single_Single(x, y, z);
  const tries = (c, what, does) => { try { return does(); } catch (e) { wrong(c.name, what, e); return null; } };
  const world = { walker: rules.Walker.Make(point(0, 0, 0)), seconds: 0, point, of: (n) => all.get(plain(n))?.it ?? null, ground, towards: (at) => { const x = at.x - world.walker.at.x, z = at.z - world.walker.at.z, far = Math.hypot(x, z) || 1; return [x / far, z / far]; } };
  const given = (c, more) => ({ rules, it: c.it, built: c.built, world, ...more });
  function ground(at) {
    let high = 0;
    for (const c of all.values()) if (c.thing.ground) high = Math.max(high, tries(c, 'ground', () => { const h = c.thing.ground(given(c, { at })); if (!Number.isFinite(h)) throw new Error('gives no number'); return h; }) ?? 0);
    return high;
  }
  for (const f of filesIn(thingsAt, '.js')) {
    const c = { name: basename(f, '.js'), thing: null, it: null, built: null };
    c.thing = (await import(pathToFileURL(f)).catch((e) => { wrong(c.name, 'its file', e); return {}; })).default;
    if (!c.thing) continue;
    c.it = tries(c, 'make', () => c.thing.make?.({ rules })) ?? null;
    c.built = tries(c, 'build', () => c.thing.build?.({ rules, it: c.it })) ?? null;
    all.set(plain(c.name), c);
  }
  world.walker.at.y = ground(point(0, 1000, 0));
  return {
    rules, world, things: [...all.values()],
    step(dt = 1 / 60, [x, z] = [0, 0], jump = false) {
      rules.Walker.Step(world.walker, rules.Vector2.make(x, z), jump, ground, dt);
      world.seconds += dt;
      for (const c of all.values()) if (c.thing.step) tries(c, 'step', () => c.thing.step(given(c, { dt })));
    },
    draw(see) { for (const c of all.values()) if (c.thing.draw) tries(c, 'draw', () => c.thing.draw(given(c, { see }))); },
  };
}

export async function played() {
  const { fine, refused } = turned();
  if (!fine) stops(`not turned:\n  ${refused.join('\n  ')}`);
  const { rules } = await import(pathToFileURL(join(madeAt, 'rules.js')));
  return plays(rules, (name, what, e) => { throw new Error(`${name}: ${what}: ${e.message}`, { cause: e }); });
}
