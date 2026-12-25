// Counts, over the very talk of the page and with no browser: how many lines a minute the village says, how many of them each way shows as words, how much of the time words are in the picture and how many at once, for somebody sitting by the fire who looks about, and for somebody who walks past. Usage: node tools/three-ways-to-speak/count.mjs [minutes] [--walk made page's folder].
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), minutes = Number(args.find((a) => /^\d+$/.test(a)) ?? 20), out = args.includes('--walk') ? args[args.indexOf('--walk') + 1] : join(here, 'out');
if (!existsSync(join(out, 'walk/talk.js'))) throw new Error('make the page first: node tools/three-ways-to-speak/make.mjs');
const from = (f) => import(pathToFileURL(join(out, f)).href), { beatsOf } = await from('walk/talk.js'), { People, Circles, Answers, Fire } = await from('lines.js'), { Round, aimOf, luck } = await from('round.js'), { Listens, Ways, shown, Mouth, OverhearsAt } = await from('ways.js'), { murmur } = JSON.parse(readFileSync(join(out, 'talk.json'), 'utf8'));
const Step = 0.1, Up = { sit: 1.15, floor: 0.8, stand: 1.55 };

export const lasts = (text, who) => beatsOf(text, murmur, 0, who.n);
export const standing = () => People.map((p) => ({ ...p, head: [p.at[0], 3.6 + Up[p.kind], p.at[2]] }));

const looks = (me, at) => {
  const d = at.map((v, i) => v - me[i]);
  return { yaw: Math.atan2(d[0], d[2]), pitch: Math.atan2(d[1], Math.hypot(d[0], d[2])) };
};

const Goes = {
  'by the fire, looking about': (t, people) => {
    const eye = [1289.2, 4.8, 869.4], k = Math.floor(t / 7), who = luck(k, 3) < 0.45 ? people[Math.floor(luck(k, 4) * people.length)] : null;
    return { eye, ...(who ? looks(eye, who.head) : { yaw: 2.4 + 3.6 * luck(k, 5), pitch: 0.05 }) };
  },
  'walking past, there and back': (t) => {
    const u = ((t * 1.4) % 48) / 24, back = u > 1, x = 1274 + 24 * (back ? 2 - u : u);
    return { eye: [x, 5.2, 871.6], yaw: back ? -Math.PI / 2 : Math.PI / 2, pitch: 0 };
  },
};

const seen = ({ aside }) => aside < 0.82;

for (const [name, goes] of Object.entries(Goes)) {
  const people = standing(), round = new Round({ people, circles: Circles, answers: Answers, lasts }), listens = new Listens(), all = new Map(), by = Ways.map(() => ({ read: new Set(), whole: new Set(), some: 0, words: 0, most: 0 }));
  let three = 0, two = 0;
  for (let t = 0; t < minutes * 60; t += Step) {
    const me = { ...goes(t, people), hand: false };
    round.step(Step, me);
    listens.step(Step, round, me);
    const now = round.lines.filter((l) => !round.over(l));
    now.forEach((l) => all.set(l.id, l));
    if (now.length > 2) three += Step;
    if (now.length === 2) two += Step;
    by.forEach((w, way) => {
      let many = 0;
      for (const l of round.lines) {
        const aim = aimOf(l.who, me), lasting = way === 0 ? l.words.length / 3 + 1 : 1.1;
        if (round.now > (way ? round.gives(l, lasting) : round.ends(l) + lasting)) continue;
        const { words } = shown(way, l, { round, me, listens });
        if (words <= 0 || (way && way !== 2 && !seen(aim))) continue;
        many += way === 3 && words < 0.12 ? 0 : 1;
        w.read.add(l.id);
        if (words >= 1) w.whole.add(l.id);
      }
      w.some += many ? Step : 0;
      w.most = Math.max(w.most, many);
    });
  }
  const a = (n) => (n / minutes).toFixed(1), share = (s) => `${Math.round((100 * s) / (minutes * 60))}%`;
  console.log(`${name}, ${minutes} minutes: ${a(all.size)} lines a minute are said; two talks at once ${share(two)} of the time, three ${share(three)}`);
  by.forEach((w, way) => console.log(`  ${way + 1} ${Ways[way]}: ${a(w.read.size)} lines a minute with words (${a(w.whole.size)} whole), words in the picture ${share(w.some)} of the time, at most ${w.most} at once`));
}
