// Pictures of the page of the wing (tools/wing-page/out) from under the wing, held still: each view is name:x,altitude over the page's sea,z:heading,bank,look aside,look up[:key=value;...] in metres and degrees; `raft` or `swims` in place of the numbers stands one there. Usage: node tools/wing-page/see.mjs <sheet.jpg> [<view> ...] [--phone] [--great (under the game's own clouds, slow without a card)] [--size 1280x720] [--each] [--across 2]; without a view, the round's own set (Views).
import { execFileSync } from 'node:child_process';
import { mkdirSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { opened } from '../walk-page/look.mjs';

const here = dirname(fileURLToPath(import.meta.url)), args = process.argv.slice(2), flag = (n) => args.includes(`--${n}`) && args.splice(args.indexOf(`--${n}`), 1).length > 0, taken = (n) => (args.includes(`--${n}`) ? args.splice(args.indexOf(`--${n}`), 2)[1] : undefined);
export const Views = {
  lip: '30.4,1421.5,111.2:-90,0,0,-4:foot=1;first=1', steps: '24.5,1421.5,111.2:-90,0,-12,-14:foot=1;run=5', silence: '-160,1402,105:-90,0,24,-3', bank: '-700,1150,-150:-128,28,10,-8', down: '-1200,900,-80:-100,0,0,-38', back: '-210,1330,-130:-120,6,150,-4', two: '-900,1080,-120:-100,-6,14,-6:second=16', flare: '-2352,3.4,372:45,0,0,2:wet=0.1;bar=-0.4', edge: '-1500,730,150:-95,8,0,-5', white: '-1700,790,250:-95,0,0,2:wet=1', slides: '-1700,790,250:-95,24,0,2:wet=1;slip=0.12', cloth: '-1700,790,250:-95,0,0,34:wet=1', out: '-1800,455,330:-140,0,30,-12:wet=1', blue: '-1450,390,-200:-60,0,0,-16:wet=0.7', harbour: '-2700,150,250:62,-8,0,-10:wet=0.3', low: '-2430,9,300:47,0,0,-5:wet=0.1', isle: '-4300,230,-1100:-115,0,0,-8', swims: 'swims:14:50,0', raft: 'raft::95,9',
};

export async function still(page, name, said) {
  return page.evaluate(async ([name, said]) => {
    const w = window.walk, g = w.wing, turn = () => new Promise((r) => requestAnimationFrame(r)), { ClothWing$, Vector3$ } = await import('./rules.js'), rad = (v) => (Number(v) * Math.PI) / 180, [place, way, more = ''] = said.split(':'), set = Object.fromEntries(more.split(';').filter((v) => v.includes('=')).map((v) => v.split('=').map((o, i) => (i ? Number(o) : o))));
    g.lonely = !set.first;
    g.begins();
    g.stilled = true;
    g.quick = Math.max(-0.9, Math.min(0.9, ((set.slip ?? 0) * 3.4 * 9) / 9.81));
    g.clock = 40;
    if (place === 'swims' || place === 'raft') {
      const [yaw, pitch] = (more || '0,0').split(',').map(rad), at = g.raft.at;
      g.w.stage = 3;
      g.w.end = 2;
      g.swum = { at: place === 'raft' ? [...at] : [at[0] - Math.sin(yaw) * Number(way), at[1] - Math.cos(yaw) * Number(way)], s: 20, wing: { at: [at[0] - 22, at[1] - 9], heading: 0.4 }, aboard: place === 'raft' ? 1 : 0 };
      Object.assign(w.state, { yaw, pitch });
    } else {
      const [x, y, z] = place.split(',').map(Number), [heading, bank, aside, up] = way.split(',').map(rad);
      g.w = ClothWing$.make(Vector3$.make_Single_Single_Single(x, y - 1400, z), heading);
      Object.assign(g.w, { stage: set.foot ? 0 : 1, fast: set.fast ?? 11, climb: set.foot ? 0 : -0.21, bank, slip: set.slip ?? 0, foot: set.run ?? 0 });
      Object.assign(g, { wet: set.wet ?? 0, bar: set.bar ?? 0, lean: set.lean ?? 0, point: set.point ?? 0, hands: 2 });
      g.within = g.air.rule.Within(g.w.at);
      g.rolled = g.within > 0.5 ? 1 : 0;
      Object.assign(w.state, { yaw: heading + aside, pitch: up });
      if (set.second) {
        const c = Math.cos(heading), s = Math.sin(heading);
        g.second = ClothWing$.make(Vector3$.make_Single_Single_Single(x + s * 30 + c * set.second, y - 1400 + (set.over ?? 2), z + c * 30 - s * set.second), heading + 0.1);
        Object.assign(g.second, { stage: 1, fast: 11, climb: -0.21, bank: -0.12 });
      }
    }
    w.state.share = 0.3;
    for (let i = 0; i < 60; i++) {
      await turn();
      if (i > 2 && (!w.state.left || g.w.at.y < -500)) break;
    }
    w.state.share = 1;
    if (g.great?.heaven && window.greatly) {
      const from = performance.now(), sky = g.great.heaven;
      while (!sky.ready && performance.now() - from < 90000) await new Promise((r) => setTimeout(r, 200));
      sky.clouds.forced = 1;
      for (let i = 0, more = 26; (sky.clouds.come < 1 || more-- > 0) && i < 120; i++) await turn();
      g.great.within = g.great.met;
    } else if (g.great) g.great.heaven = null;
    for (let i = 0; i < 3; i++) await turn();
    return { ...w.drawn.counted, within: g.great?.within };
  }, [name, said]);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const phone = flag('phone'), greatly = flag('great'), each = flag('each'), across = Number(taken('across') ?? 2), size = taken('size')?.split('x').map(Number) ?? (phone ? [390, 844] : [1280, 720]), [sheet, ...given] = args, views = (given.length ? given : Object.keys(Views)).map((v) => (v.includes(':') ? [v.split(':')[0], v.slice(v.indexOf(':') + 1)] : [v, Views[v]])), folder = resolve(dirname(sheet), 'each');
  mkdirSync(folder, { recursive: true });
  const many = Math.min(3, views.length);
  await Promise.all(Array.from({ length: many }, async (_, i) => {
    const { page, said, close } = await opened(join(here, 'out'), greatly ? 'peak-hanging&great' : 'peak-hanging', { size, phone });
    await page.addStyleTag({ content: '#bar,#hint,#debug,#birds,#house,#dark{display:none!important}' });
    await page.evaluate((v) => (window.greatly = v), greatly);
    for (const [name, v] of views.filter((_, k) => k % many === i)) {
      const facts = await still(page, name, v);
      await page.screenshot({ path: join(folder, `${name}.png`), timeout: 90000 });
      console.log(`see: ${name}: ${Math.round(facts.triangles).toLocaleString('en')} triangles, ${facts.draws} draws${greatly ? `, within ${facts.within?.toFixed(2)}` : ''}`);
    }
    if (said.length) console.log(said.join('\n').slice(0, 3000));
    await close();
  }));
  execFileSync('python3', ['-c', 'import sys\nfrom PIL import Image\nn=int(sys.argv[2]);a=[Image.open(f).convert("RGB") for f in sys.argv[3:]];w=min(1920//min(n,len(a)),a[0].width);a=[i.resize((w,int(i.height*w/i.width))) for i in a];h=a[0].height\nc=Image.new("RGB",(w*min(n,len(a)),h*((len(a)+n-1)//n)))\nfor k,i in enumerate(a): c.paste(i,(k%n*w,k//n*h))\nc.save(sys.argv[1],quality=84)', resolve(sheet), String(across), ...views.map(([n]) => join(folder, `${n}.png`))]);
}
