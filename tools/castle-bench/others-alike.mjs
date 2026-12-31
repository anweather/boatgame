// Whether every other island is the same to the bit as before the castle island was made (#1823), with its switch off: the same questions (Alike/Program.cs) put to this checkout's plain code and to an older one's, on this machine. Usage: node tools/castle-bench/others-alike.mjs [<base>], the commit where this branch left develop when none is told; ends "all N parts are the same to the bit", or names what differs and exits 1. About two minutes.
import { copyFileSync, existsSync, mkdirSync, rmSync, writeFileSync } from 'node:fs';
import { spawnSync } from 'node:child_process';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { developTip } from '../lib/branches.mjs';

const here = dirname(fileURLToPath(import.meta.url)), root = resolve(here, '../..'), build = join(here, 'build');

function run(cmd, args, cwd = root) {
  const r = spawnSync(cmd, args, { cwd, encoding: 'utf8', maxBuffer: 64 << 20 });
  if (r.status !== 0) throw new Error(`${cmd} ${args.join(' ')} failed:\n${r.stdout}${r.stderr}`);
  return r.stdout.trim();
}

function asked(checkout, name) {
  const project = join(checkout, 'core/Experiments/AlikeAsked'), out = join(build, `alike-${name}`);
  mkdirSync(project, { recursive: true });
  try {
    copyFileSync(join(here, 'Alike/Program.cs'), join(project, 'Program.cs'));
    writeFileSync(join(project, 'AlikeAsked.csproj'), '<Project Sdk="Microsoft.NET.Sdk">\n  <PropertyGroup>\n    <OutputType>Exe</OutputType>\n    <AssemblyName>alike</AssemblyName>\n    <NoWarn>$(NoWarn);CS0436;CS8632</NoWarn>\n  </PropertyGroup>\n  <ItemGroup>\n    <ProjectReference Include="../../World/World.csproj" />\n  </ItemGroup>\n</Project>\n');
    run('dotnet', ['build', project, '-c', 'Release', '-v', 'q', '-o', out], checkout);
    return new Map(run('dotnet', [join(out, 'alike.dll')], checkout).split('\n').filter((l) => l.includes('\t')).map((l) => [l.split('\t')[0], l.split('\t').slice(1)]));
  } finally {
    rmSync(project, { recursive: true });
  }
}

const base = process.argv[2] ?? run('git', ['merge-base', 'HEAD', developTip]), old = join(build, 'before');
if (existsSync(old)) run('git', ['worktree', 'remove', '--force', old]);
run('git', ['worktree', 'add', '--detach', old, base]);
try {
  const was = asked(old, 'before'), now = asked(root, 'now'), wrong = [...new Set([...was.keys(), ...now.keys()])].filter((k) => was.get(k)?.[0] !== now.get(k)?.[0]);
  for (const [k, [sum, many]] of now) console.log(`${wrong.includes(k) ? 'DIFFERS' : 'same'}  ${k} (${many} numbers, ${sum})`);
  for (const k of wrong.filter((x) => !now.has(x))) console.log(`GONE  ${k}`);
  console.log(wrong.length ? `${wrong.length} of ${now.size} parts differ from ${base.slice(0, 9)}` : `all ${now.size} parts are the same to the bit as at ${base.slice(0, 9)}`);
  process.exitCode = wrong.length ? 1 : 0;
} finally {
  run('git', ['worktree', 'remove', '--force', old]);
}
