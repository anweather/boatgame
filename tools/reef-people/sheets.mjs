// Sheets of the people of the reef: `node tools/reef-people/sheets.mjs <sheet> <file.jpg>`; sheets: ideas (the four ideas from the front, the side, the face, swimming, beside one of ours), ten, faces, moves, feelings. Each cell is one picture (picture.mjs), put together by Pillow, with no words but the names above.
import { execFileSync } from 'node:child_process';
import { mkdtempSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { opened } from './picture.mjs';

const [sheet, file, only] = process.argv.slice(2), folder = mkdtempSync(join(tmpdir(), 'reef-sheet-'));
const Ten = ['herder', 'gossip-round', 'gossip-long', 'child', 'elder', 'deepling', 'grower', 'keeper', 'father', 'small'], Ideas = ['idea-a', 'idea-b', 'idea-c', 'idea-d'];
const Ways = ['hanging still', 'swimming', 'turning', 'darting', 'sitting in a current', 'sleeping, tied to a kelp', 'holding a child', 'carrying a load', 'greeting', 'speaking', 'listening', 'holding out a bell'];
const Feel = [['calm', 'hanging still'], ['glad', 'glad, all of it'], ['afraid', 'afraid, drawn in'], ['angry', 'angry, made large'], ['joke', 'laughing at it']];
const s = await opened([600, 700]);

const cell = ({ who, act = 'hanging still', t = 1.6, feeling = 'calm', yaw = 0.35, wide = 420, high = 560, face = false, swim = false, others = [], fov = 30, far, deep = 0, holds = true, level = 0 }) => {
  const make = (o) => {
    const p = new Person(stage.folk, o.who, { off: o.off ?? 0, size: o.size ?? 1 });
    p.does(o.act ?? 'hanging still', { from: 0 });
    p.share = 1;
    p.time = o.t ?? 1.6;
    p.clock = 3 + (o.t ?? 1.6);
    p.mood.much = p.mood.much.map((_, i) => (['calm', 'glad', 'afraid', 'angry', 'joke'][i] === (o.feeling ?? 'calm') ? 1 : 0));
    p.mood.feeling = o.feeling ?? 'calm';
    p.look = o.look ?? [0, 1.5, -4];
    p.yaw = o.yaw ?? 0;
    p.at = o.at ?? [0, 0, 0];
    p.level = o.level ?? 0;
    p.holds = o.holds ?? true;
    p.goes(0);
    return p;
  };
  const p = make({ who, act, t, feeling, yaw: Math.PI + yaw, level, holds });
  window.people = [p];
  for (const o of others) window.people.push(make({ ...o, yaw: Math.PI + (o.yaw ?? 0) }));
  stage.clock = t + 2;
  stage.deepness = deep;
  const hips = p.place(1), chest = p.place(12), head = p.place(22, [0, 0.07, 0.05]);
  if (p.body.child) {
    const c = p.body.child, q = make({ who: 'small', act: 'held, as a child', t, feeling: 'calm', yaw: Math.PI + yaw + c.yaw });
    const s2 = Math.sin(p.yaw), c2 = Math.cos(p.yaw), at = [c.at[0] * c2 + c.at[2] * s2, c.at[1] - 0.42, -c.at[0] * s2 + c.at[2] * c2];
    q.at = at.map((v, i) => v + p.at[i]);
    q.goes(0);
    window.people.push(q);
  }
  if (face) stage.looksAt([head[0] - 0.02, head[1] + 0.02, head[2] - 1.15 * p.b.height / 1.76 ** 0.5], head, 22);
  else if (swim) stage.looksAt([hips[0] - 0.25, hips[1] + 0.35, hips[2] - (far ?? 4.0)], [hips[0], hips[1], hips[2]], fov);
  else stage.looksAt([0, 1.05, -(far ?? 3.9)], [0, 0.93, 0], fov);
  return taken(wide, high);
};

const rows = [];
if (sheet === 'ideas') for (const who of Ideas) rows.push([{ who, act: 'standing easy', yaw: 0 }, { who, act: 'standing easy', yaw: Math.PI / 2 }, { who, face: true, yaw: 0.25 }, { who, act: 'swimming', swim: true, yaw: 1.35, wide: 620, t: 1.1 }, { who, act: 'hanging still', yaw: -0.25, wide: 620, others: [{ who: 'ours', act: 'standing easy', at: [0.85, 0, 0.1], yaw: 0.2 }] }]);
if (sheet === 'ten') for (const list of [Ten.slice(0, 5), Ten.slice(5)]) rows.push(list.map((who) => ({ who, yaw: 0.3, act: 'hanging still' })));
if (sheet === 'faces') for (const list of [Ten.slice(0, 5), Ten.slice(5)]) rows.push(list.map((who) => ({ who, face: true, yaw: 0.35, high: 420 })));
if (sheet === 'moves') for (let i = 0; i < Ways.length; i += 4) rows.push(Ways.slice(i, i + 4).map((act, k) => ({ who: only ?? Ten[(i + k) % 8], act, swim: ['swimming', 'turning', 'darting'].includes(act), yaw: ['swimming', 'turning', 'darting'].includes(act) ? 1.2 : 0.4, wide: 560, t: 1.2 })));
if (sheet === 'feelings') for (const who of only ? only.split(',') : ['herder', 'gossip-round', 'keeper']) rows.push(Feel.map(([feeling, act]) => ({ who, feeling, act, yaw: 0.2, face: process.argv.includes("--faces"), high: process.argv.includes("--faces") ? 420 : 560 })));
if (sheet === 'told') for (const f of [2, 0, 4, 1, 3]) rows.push([0, 1, 2, 3, 4, 5].map((k) => ({ who: only.split(',')[0], feeling: Feel[f][0], act: only.includes('still') ? 'hanging still' : Feel[f][1], yaw: 0.15, t: 1.2 + k * 0.17, wide: 330, high: 500 })));
if (sheet === 'one') rows.push(JSON.parse(only));

const files = [];
for (const [r, row] of rows.entries()) for (const [c, o] of row.entries()) files.push([r, await s.shot(cell, o, join(folder, `${r}-${c}.png`))]);
if (s.said.length) console.log(s.said.join('\n').slice(0, 3000));
await s.close();
writeFileSync(join(folder, 'list.json'), JSON.stringify(files));
execFileSync('python3', ['-c', 'import sys,json\nfrom PIL import Image\nl=json.load(open(sys.argv[1]))\nR={}\nfor r,f in l: R.setdefault(r,[]).append(Image.open(f).convert("RGB"))\nW=max(sum(i.width+6 for i in v)-6 for v in R.values());H=sum(max(i.height for i in v)+6 for v in R.values())-6\nc=Image.new("RGB",(W,H),(12,24,32));y=0\nfor v in R.values():\n x=0\n for i in v: c.paste(i,(x,y));x+=i.width+6\n y+=max(i.height for i in v)+6\nc.save(sys.argv[2],quality=88)', join(folder, 'list.json'), file]);
