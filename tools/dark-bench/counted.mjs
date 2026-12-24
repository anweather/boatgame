// A compiled fragment shader made to draw what it costs in place of its colour: into every block of its SPIR-V goes a sum of the instructions and of the texture reads that block holds, so each dot's red is the instructions it truly went through, by the branches it took and the rounds its loops made, its green the texture reads. A dot that is thrown away is not counted. Used by hollow.mjs --count.
import { spawnSync } from 'node:child_process';
import { join } from 'node:path';

const plain = /\bOp(Function|FunctionEnd|FunctionParameter|Label|Variable|Phi|SelectionMerge|LoopMerge|Line|NoLine)\b/, read = /\bOpImage(Sample|Fetch|Read|Gather)/;

export function countedText(text) {
  const lines = text.split('\n'), id = (name) => `%counted_${name}`;
  const float = lines.map((l) => l.match(/^\s*(%\S+) = OpTypeFloat 32\s*$/)?.[1]).find(Boolean), four = lines.map((l) => l.match(/^\s*(%\S+) = OpTypeVector (%\S+) 4\s*$/)).find((m) => m?.[2] === float)?.[1];
  const outs = new Set(lines.filter((l) => /OpDecorate %\S+ Location 0\b/.test(l)).map((l) => l.trim().split(/\s+/)[1])), out = lines.map((l) => l.match(/^\s*(%\S+) = OpVariable \S+ Output\b/)?.[1]).find((v) => v && outs.has(v)), entry = lines.map((l) => l.match(/OpEntryPoint \S+ (%\S+)/)?.[1]).find(Boolean);
  if (!float || !four || !out || !entry) throw new Error('no single picture of four numbers to count into');
  const consts = new Map(), of = (n) => { if (!consts.has(n)) consts.set(n, id(`n${n}`)); return consts.get(n); }, start = lines.findIndex((l) => /= OpFunction /.test(l)), body = [];
  let block = null, unique = 0, within = null;
  const close = () => {
    if (!block) return;
    const sums = block.filter((l) => /\bOp[A-Z]/.test(l) && !plain.test(l)).length, reads = block.filter((l) => read.test(l)).length, first = block.findIndex((l, i) => i > 0 && !/\bOp(Phi|Variable|Line|NoLine)\b/.test(l)), add = [];
    for (const [to, n] of [['sums', sums], ['reads', reads]]) if (n) add.push(`${id(`l${++unique}`)} = OpLoad ${float} ${id(to)}`, `${id(`a${unique}`)} = OpFAdd ${float} ${id(`l${unique}`)} ${of(n)}`, `OpStore ${id(to)} ${id(`a${unique}`)}`);
    block.splice(first, 0, ...add);
    const back = block.findIndex((l) => /^\s*OpReturn\s*$/.test(l));
    if (within === entry && back >= 0) block.splice(back, 0, `${id(`s${++unique}`)} = OpLoad ${float} ${id('sums')}`, `${id(`r${unique}`)} = OpLoad ${float} ${id('reads')}`, `${id(`v${unique}`)} = OpCompositeConstruct ${four} ${id(`s${unique}`)} ${id(`r${unique}`)} ${of(0)} ${of(1)}`, `OpStore ${out} ${id(`v${unique}`)}`);
    body.push(...block);
    block = null;
  };
  for (const l of lines.slice(start)) {
    const fn = l.match(/^\s*(%\S+) = OpFunction /);
    if (fn) within = fn[1];
    if (/= OpLabel\b/.test(l)) { close(); block = [l]; } else if (/OpFunctionEnd/.test(l)) { close(); body.push(l); } else if (block) block.push(l); else body.push(l);
  }
  of(0);
  const more = [`${id('ptr')} = OpTypePointer Private ${float}`, ...[...consts].map(([n, name]) => `${name} = OpConstant ${float} ${n}`), ...['sums', 'reads'].map((v) => `${id(v)} = OpVariable ${id('ptr')} Private ${of(0)}`)];
  return [...lines.slice(0, start).map((l) => (/OpEntryPoint/.test(l) && /Version: 1\.[4-9]/.test(text) ? `${l} ${id('sums')} ${id('reads')}` : l)), ...more, ...body].join('\n');
}

export function count(folder, name) {
  const file = join(folder, `${name}.frag.spv`), dis = spawnSync('spirv-dis', [file, '--raw-id'], { encoding: 'utf8', maxBuffer: 256 << 20 });
  if (dis.status !== 0) throw new Error(`spirv-dis: ${dis.stderr ?? dis.error}`);
  const as = spawnSync('spirv-as', ['--target-env', `spv${dis.stdout.match(/Version: (1\.\d)/)[1]}`, '--preserve-numeric-ids', '-o', file, '-'], { input: countedText(dis.stdout), encoding: 'utf8', maxBuffer: 256 << 20 });
  if (as.status !== 0) throw new Error(`spirv-as: ${as.stderr ?? as.error}`);
}
