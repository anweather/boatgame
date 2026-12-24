// Where in its own text a shader's work lies (#1647): a compiled fragment shader that still knows the line each of its sums came from (dxc's -fspv-debug=line) is made to write down which of its blocks were run at each dot, and how often, and each block's sums and reads are laid to their lines; so the dear lines of a long shader are read off a list.
import { weightOf } from './counting.mjs';

const Bits = 22, LoopBits = 11, LoopMost = 2 ** LoopBits - 1;

export function blocksOf(text) {
  const lines = text.split('\n'), names = new Map(), wide = new Map(), blocks = [], plain = [];
  let at = null, block = null, until = null;
  for (const l of lines) {
    const named = l.match(/^\s*%(\w+) = OpString "(.*)"/), t = l.match(/^\s*%(\w+) = OpTypeVector %(\w+) (\d)/), made = l.match(/^\s*%(\w+) = Op\w+ %(\w+)/), line = l.match(/^\s*OpLine %(\w+) (\d+)/);
    if (named) names.set(named[1], named[2].split('/').at(-1));
    if (t) wide.set(t[1], Number(t[3]));
    if (made && wide.has(made[2])) wide.set('of' + made[1], wide.get(made[2]));
    if (line) {
      at = `${names.get(line[1])}:${line[2]}`;
      continue;
    }
    if (/^\s*OpNoLine/.test(l)) {
      at = null;
      continue;
    }
    plain.push(l);
    const label = l.match(/^\s*%(\w+) = OpLabel/);
    if (label) {
      if (label[1] === until) until = null;
      block = { id: label[1], loops: until !== null, costs: new Map() };
      blocks.push(block);
      continue;
    }
    if (!block) continue;
    const merge = l.match(/^\s*OpLoopMerge %(\w+)/);
    if (merge && until === null) {
      until = merge[1];
      block.loops = true;
    }
    const cost = weightOf(l, wide);
    if (cost.sums + cost.reads === 0) continue;
    const had = block.costs.get(at ?? 'no line:0') ?? { sums: 0, reads: 0 };
    block.costs.set(at ?? 'no line:0', { sums: had.sums + cost.sums, reads: had.reads + cost.reads });
  }
  return { text: plain.join('\n'), blocks };
}

export function roundsOf(blocks) {
  const dear = blocks.filter((b) => b.costs.size), slots = [];
  const packed = (some, each) => {
    for (let i = 0; i < some.length; i += each) slots.push(some.slice(i, i + each).map((b, k) => ({ id: b.id, by: each === Bits ? 2 ** k : 2 ** (k * LoopBits), each })));
  };
  packed(dear.filter((b) => !b.loops), Bits);
  packed(dear.filter((b) => b.loops), 2);
  return Array.from({ length: Math.ceil(slots.length / 3) }, (_, i) => slots.slice(i * 3, i * 3 + 3));
}

export function marked(text, round) {
  const lines = text.split('\n');
  let most = 0;
  for (const l of lines) for (const id of l.matchAll(/%(\d+)/g)) most = Math.max(most, Number(id[1]));
  const id = () => `%${++most}`, float = lines.find((l) => /OpTypeFloat 32/.test(l)).match(/%\w+/)[0], four = lines.find((l) => l.includes(`OpTypeVector ${float} 4`)).match(/%\w+/)[0];
  const constants = new Map(), declared = [], number = (v) => {
    if (!constants.has(v)) {
      constants.set(v, id());
      declared.push(`${constants.get(v)} = OpConstant ${float} ${v}`);
    }
    return constants.get(v);
  };
  const none = number(0), one = number(1), pointer = id(), kept = round.map(() => id()), adds = new Map(round.flatMap((slot, c) => slot.map((b) => [b.id, [kept[c], number(b.by)]])));
  declared.push(`${pointer} = OpTypePointer Private ${float}`, ...kept.map((k) => `${k} = OpVariable ${pointer} Private ${none}`));
  const target = lines.find((l) => /OpName %\w+ "out\.var\.SV_Target0?"/.test(l)).match(/%\w+/)[0], from = lines.findIndex((l) => / OpFunction /.test(l)), out = [];
  let owed = null;
  for (const l of lines.slice(from)) {
    if (owed && !/ OpPhi | OpVariable /.test(l)) {
      const was = id(), now = id();
      out.push(`${was} = OpLoad ${float} ${owed[0]}`, `${now} = OpFAdd ${float} ${was} ${owed[1]}`, `OpStore ${owed[0]} ${now}`);
      owed = null;
    }
    const label = l.match(/^\s*%(\w+) = OpLabel/);
    if (label) owed = adds.get(label[1]) ?? null;
    if (l.includes(`OpStore ${target} `)) {
      const read = kept.map((k) => {
        const v = id();
        out.push(`${v} = OpLoad ${float} ${k}`);
        return v;
      });
      while (read.length < 3) read.push(none);
      const all = id();
      out.push(`${all} = OpCompositeConstruct ${four} ${read.join(' ')} ${one}`, `OpStore ${target} ${all}`);
    } else out.push(l);
  }
  return [...lines.slice(0, from), ...declared, ...out].join('\n');
}

export function hitsIn(px, round, isDot) {
  const hits = new Map(round.flat().map((b) => [b.id, 0]));
  let dots = 0;
  for (let at = 0; at < px.length; at += 4) {
    if (!isDot(at / 4)) continue;
    dots++;
    round.forEach((slot, c) => {
      const v = Math.round(px[at + c]);
      slot.forEach((b) => {
        const n = b.each === Bits ? Math.floor(v / b.by) % 2 : Math.floor(v / b.by) & LoopMost;
        hits.set(b.id, hits.get(b.id) + n);
      });
    });
  }
  return { hits, dots };
}

export function byLine(blocks, hits, dots) {
  const lines = new Map();
  for (const b of blocks)
    for (const [at, cost] of b.costs) {
      const had = lines.get(at) ?? { sums: 0, reads: 0, run: 0 }, n = (hits.get(b.id) ?? 0) / Math.max(dots, 1);
      lines.set(at, { sums: had.sums + cost.sums * n, reads: had.reads + cost.reads * n, run: Math.max(had.run, n) });
    }
  return [...lines].map(([at, l]) => ({ at, ...l })).sort((a, b) => b.sums + 30 * b.reads - a.sums - 30 * a.reads);
}
