// What a shader really does at a pixel (#1647, 371): each block of a compiled fragment shader made to add up its own sums and texture reads as it is run, so a branch not taken costs nothing and one taken at half the pixels costs half; the picture is then the counts. The sums are scalar ones, a vector's counted by its width.
import { writeFileSync } from 'node:fs';
import { join } from 'node:path';

const Wide = /^\s*%(\w+) = OpTypeVector %(\w+) (\d)/;
const Free = /Op(Label|Phi|Variable|Load|Store|AccessChain|Composite\w+|VectorShuffle|CopyObject|SelectionMerge|LoopMerge|Branch\w*|Switch|Return\w*|Unreachable|Kill|Undef|SampledImage|Image|DemoteToHelperInvocation|Function\w*|Bitcast)$/;
const Dear = { Sin: 4, Cos: 4, Pow: 3, Atan2: 8, Acos: 6, Asin: 6, FMix: 2, SmoothStep: 6, Normalize: 3, Length: 2, Distance: 3, Cross: 3, Reflect: 4 };

export function weightOf(line, wide) {
  const m = line.match(/^\s*(?:%(\w+) = )?(Op\w+)\s*(.*)$/);
  if (!m || Free.test(m[2])) return { sums: 0, reads: 0 };
  if (/OpImage(Sample|Fetch|Read|Gather)/.test(m[2])) return { sums: 0, reads: 1 };
  const words = m[3].split(/\s+/), width = wide.get(words[0]?.slice(1)) ?? 1;
  if (m[2] === 'OpDot') return { sums: wide.get('of' + words[1]?.slice(1)) ?? 3, reads: 0 };
  if (m[2] === 'OpFDiv') return { sums: 2 * width, reads: 0 };
  if (m[2] === 'OpExtInst') return { sums: width * (Dear[words[2]] ?? 1), reads: 0 };
  if (/OpMatrixTimes|OpVectorTimesMatrix/.test(m[2])) return { sums: 4 * width, reads: 0 };
  return { sums: width, reads: 0 };
}

export function counting(text, thrown = false) {
  const lines = text.split('\n'), wide = new Map();
  let most = 0;
  for (const l of lines) {
    const t = l.match(Wide), made = l.match(/^\s*%(\w+) = Op\w+ %(\w+)/);
    if (t) wide.set(t[1], Number(t[3]));
    if (made && wide.has(made[2])) wide.set('of' + made[1], wide.get(made[2]));
    for (const id of l.matchAll(/%(\d+)/g)) most = Math.max(most, Number(id[1]));
  }
  const id = () => `%${++most}`, declared = [], constants = new Map();
  const float = lines.find((l) => /OpTypeFloat 32/.test(l)).match(/%\w+/)[0], four = lines.find((l) => l.includes(`OpTypeVector ${float} 4`)).match(/%\w+/)[0];
  const number = (v) => {
    if (!constants.has(v)) {
      constants.set(v, id());
      declared.push(`${constants.get(v)} = OpConstant ${float} ${v}`);
    }
    return constants.get(v);
  };
  const none = number(0), one = number(1), pointer = id(), sums = id(), reads = id();
  declared.push(`${pointer} = OpTypePointer Private ${float}`, `${sums} = OpVariable ${pointer} Private ${none}`, `${reads} = OpVariable ${pointer} Private ${none}`);
  const target = lines.find((l) => /OpName %\w+ "out\.var\.SV_Target0?"/.test(l))?.match(/%\w+/)[0];
  const written = (l) => (target ? l.includes(`OpStore ${target} `) : /^\s*OpImageWrite /.test(l));
  const from = lines.findIndex((l) => / OpFunction /.test(l)), out = [];
  let block = null;
  const closed = () => {
    if (!block) return;
    const cost = block.map((l) => weightOf(l, wide)).reduce((a, b) => ({ sums: a.sums + b.sums, reads: a.reads + b.reads }), { sums: 0, reads: 0 });
    const at = block.findIndex((l, i) => i > 0 && !/ OpPhi | OpVariable /.test(l)), added = [];
    for (const [kept, n] of [[sums, cost.sums], [reads, cost.reads]]) {
      if (n === 0) continue;
      const was = id(), now = id();
      added.push(`${was} = OpLoad ${float} ${kept}`, `${now} = OpFAdd ${float} ${was} ${number(n)}`, `OpStore ${kept} ${now}`);
    }
    out.push(...block.slice(0, at), ...added);
    for (const l of block.slice(at)) {
      const gone = thrown && target && /^\s*OpKill\s*$/.test(l);
      if (!gone && !written(l)) {
        out.push(l);
        continue;
      }
      const a = id(), b = id(), both = id();
      out.push(`${a} = OpLoad ${float} ${sums}`, `${b} = OpLoad ${float} ${reads}`, `${both} = OpCompositeConstruct ${four} ${a} ${b} ${none} ${one}`, target ? `OpStore ${target} ${both}` : l.replace(/(OpImageWrite %\w+ %\w+) %\w+/, `$1 ${both}`));
      if (gone) out.push('OpReturn');
    }
    block = null;
  };
  for (const l of lines.slice(from)) {
    if (/ OpLabel/.test(l)) {
      closed();
      block = [l];
    } else if (block && !/OpFunctionEnd/.test(l)) block.push(l);
    else {
      closed();
      out.push(l);
    }
  }
  closed();
  return [...lines.slice(0, from), ...declared, ...out].join('\n');
}

export function countedShader(run, t, folder, name, from = `${name}.frag.spv`) {
  const plain = join(folder, `${name}-counted.txt`), stage = from.split('.').at(-2);
  writeFileSync(plain, counting(run('spirv-dis', ['--raw-id', join(folder, from)], t.env), Boolean(process.env.BENCH_COUNT_THROWN)).replace(/^\s*OpDemoteToHelperInvocation\w*$/gm, ''));
  run('spirv-as', ['--target-env', 'vulkan1.0', plain, '-o', join(folder, `${name}-counted.${stage}.spv`)], t.env);
}

export function wholeOf(px) {
  let sums = 0, reads = 0, dots = 0;
  for (let at = 0; at < px.length; at += 4) {
    sums += px[at];
    reads += px[at + 1];
    if (px[at] > 0) dots++;
  }
  return { share: dots / (px.length / 4), sums: sums / (px.length / 4), reads: reads / (px.length / 4) };
}

const Fewest = 16;

export function saidOf(px, width, group = 1) {
  const isCount = (at) => px[at + 3] === 1 && px[at + 2] === 0 && px[at] >= Fewest;
  const sums = [], reads = [];
  const height = px.length / 4 / width;
  for (let y = 0; y + group <= height; y += group)
    for (let x = 0; x + group <= width; x += group) {
      let s = 0, r = 0;
      for (let j = 0; j < group; j++)
        for (let i = 0; i < group; i++) {
          const at = ((y + j) * width + x + i) * 4;
          if (!isCount(at)) continue;
          s = Math.max(s, px[at]);
          r = Math.max(r, px[at + 1]);
        }
      if (s > 0) {
        sums.push(s);
        reads.push(r);
      }
    }
  const mean = (a) => a.reduce((x, y) => x + y, 0) / Math.max(a.length, 1), sorted = [...sums].sort((a, b) => a - b);
  return { share: (sums.length * group * group) / (width * height), sums: mean(sums), reads: mean(reads), worst: sorted[Math.floor(sorted.length * 0.99)] ?? 0 };
}
