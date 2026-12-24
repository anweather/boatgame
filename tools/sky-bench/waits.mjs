// How often a ray of the sky's shaders waits for the texture reads it has asked for (#1647): the compiled shader (SPIR-V as text) with a number added up in it. In a stretch of code with no branch the reads that do not hang on one another go out together, so the stretch waits as many times as its longest chain of reads, one needing the last one's answer; what a branch or a turn of a loop asks for waits on what was asked before it. The sum is given out in the red of the picture's last target. More in README.md.
const reads = /^OpImage(Sample|Fetch|Read|Gather|Dref)/;

const words = (line) => line.trim().split(/\s+/);

export function chainOf(block, constants = new Map()) {
  const level = new Map(), kept = new Map(), roots = new Map();
  const of = (ids) => ids.reduce((most, id) => Math.max(most, level.get(id) ?? 0), 0);
  const rooted = (id) => roots.get(id) ?? { base: id, way: '' };
  const met = ({ base, way }) => [...(kept.get(base) ?? [])].filter(([w]) => w === '*' || way === '*' || w.startsWith(way) || way.startsWith(w)).reduce((most, [, l]) => Math.max(most, l), 0);
  let most = 0;
  for (const line of block) {
    const w = words(line), given = w[1] === '=', op = given ? w[2] : w[0], ids = (given ? w.slice(4) : w.slice(1)).filter((x) => x.startsWith('%'));
    if (op === 'OpPhi' || op === 'OpLabel') continue;
    let here = of(ids);
    if (op === 'OpAccessChain' || op === 'OpInBoundsAccessChain') {
      const from = rooted(w[4]), ways = w.slice(5), known = ways.every((x) => constants.has(x)) && from.way !== '*';
      roots.set(w[0], { base: from.base, way: known ? `${from.way}${ways.map((x) => `.${constants.get(x)}.`).join('')}` : '*' });
    } else if (op === 'OpLoad') here = Math.max(here, met(rooted(w[4])));
    else if (op === 'OpStore') {
      const { base, way } = rooted(w[1]), held = kept.get(base) ?? new Map();
      held.set(way, way === '*' ? Math.max(held.get(way) ?? 0, of(w.slice(2))) : of(w.slice(1)));
      kept.set(base, held);
    } else if (reads.test(op)) most = Math.max(most, ++here);
    if (given) level.set(w[0], here);
  }
  return most;
}

export function waitsCounted(text) {
  const lines = text.split('\n'), begins = lines.findIndex((l) => / = OpFunction /.test(l));
  const head = lines.slice(0, begins), body = lines.slice(begins), constants = new Map();
  const typed = (what) => head.find((l) => new RegExp(`= ${what}\\s*$`).test(l))?.trim().split(' ')[0];
  for (const l of head) {
    const m = /^\s*(%\S+) = OpConstant %\S+ (-?\d+)\s*$/.exec(l);
    if (m) constants.set(m[1], m[2]);
  }
  const float = typed('OpTypeFloat 32'), void_ = typed('OpTypeVoid');
  if (!float || !void_) throw new Error('not a shader of the bench: no float');
  const outs = head.filter((l) => /OpVariable \S+ Output/.test(l)).map((l) => l.trim().split(' ')[0]);
  const at = (name) => Number(new RegExp(`OpDecorate ${name} Location (\\d+)`).exec(head.join('\n'))?.[1] ?? 0);
  const out = outs.sort((a, b) => at(b) - at(a))[0];
  const pointer = head.find((l) => l.trim().startsWith(`${out} = `)).trim().split(/\s+/)[3];
  const kind = head.find((l) => l.trim().startsWith(`${pointer} = `)).trim().split(/\s+/)[4];
  const blocks = [];
  let open = null;
  body.forEach((l, i) => {
    if (/= OpLabel/.test(l)) open = { first: i, lines: [] };
    else if (open) {
      open.lines.push(l);
      if (/^\s*Op(Branch|BranchConditional|Switch|Return|ReturnValue|Kill|Unreachable|TerminateInvocation)\b/.test(l)) {
        blocks.push({ ...open, ends: i });
        open = null;
      }
    }
  });
  const made = new Set(), more = new Map(), put = (i, l) => more.set(i, [...(more.get(i) ?? []), ...l]);
  let n = 0;
  for (const b of blocks) {
    const merge = /^\s*Op(Selection|Loop)Merge/.test(body[b.ends - 1] ?? '') ? b.ends - 1 : b.ends, chain = chainOf(b.lines, constants);
    if (chain > 0) {
      made.add(chain);
      put(merge, [`%bw_l${n} = OpLoad ${float} %bw_sum`, `%bw_s${n} = OpFAdd ${float} %bw_l${n} %bw_c${chain}`, `OpStore %bw_sum %bw_s${n}`]);
      n++;
    }
    if (/^\s*OpReturn\s*$/.test(body[b.ends])) {
put(merge, [`%bw_o${n} = OpLoad ${float} %bw_sum`, `%bw_w${n} = OpLoad ${kind} ${out}`, `%bw_v${n} = OpCompositeInsert ${kind} %bw_o${n} %bw_w${n} 0`, `OpStore ${out} %bw_v${n}`]);
      n++;
    }
  }
  const own = [`%bw_none = OpConstant ${float} 0`, `%bw_ptr = OpTypePointer Private ${float}`, '%bw_sum = OpVariable %bw_ptr Private %bw_none', ...[...made].map((c) => `%bw_c${c} = OpConstant ${float} ${c}`)];
  const laid = body.flatMap((l, i) => [...(more.get(i) ?? []), l]);
  return { text: [...head, ...own, ...laid].join('\n'), stretches: blocks.map((b) => chainOf(b.lines, constants)).filter((c) => c > 0) };
}
