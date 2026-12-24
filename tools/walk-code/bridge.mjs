// The rope bridge's rule from the game's C# in one page with nothing beside it (#203): turns LandPlan/Gorge/RopeBridge.cs and writes a page to walk the bridge on, a computer or a phone. Usage: node tools/walk-code/bridge.mjs [file.html]
import { spawnSync } from 'node:child_process';
import { mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { here, out, root, turner } from './make.mjs';

const Asked = ['RopeBridge:Until,Place,Over,Holds,Tipped,KeptBetweenTheRopes,PlankAt,Pose,new3,PlankEvery,HalfWide,RailWide,RailHigh', 'BridgeLoad:along', 'UnityEngine.Vector3:x,new3'];

export function bridgeRules() {
  const folder = mkdtempSync(join(tmpdir(), 'bridge-')), to = join(folder, 'rules.js');
  try {
    const said = spawnSync('dotnet', [turner(), root, to, '--small', ...Asked], { encoding: 'utf8', maxBuffer: 1e8 }), told = JSON.parse(said.stdout || '{}');
    if (!told.fine) throw new Error(`not turned:\n  ${(told.refused ?? [said.stderr]).join('\n  ')}`);
    return readFileSync(to, 'utf8');
  } finally {
    rmSync(folder, { recursive: true });
  }
}

export const pageOf = (rules, play) => `<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="utf-8">
<title>The rope bridge</title>
<meta name="viewport" content="width=device-width, initial-scale=1">
<style>html,body{margin:0;height:100%;background:#55605a;font:16px system-ui;color:#fff}canvas{display:block;width:100vw;height:100vh;touch-action:none}p{position:fixed;left:16px;top:10px;margin:0;text-shadow:0 1px 3px #000}div{position:fixed;right:16px;bottom:16px}button{font:inherit;padding:10px 14px;margin-left:8px;border:0;border-radius:6px;background:#2b2620;color:#fff}</style>
</head>
<body>
<canvas id="view"></canvas>
<p id="said"></p>
<div><button id="leap">Leap</button><button id="friend">A friend swings it</button></div>
<script type="module">
${rules.replace(/^export (?=const|class|function|let)/gm, '')}
${play}
</script>
</body>
</html>
`;

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) {
  const to = resolve(process.argv[2] ?? join(out, 'bridge.html'));
  mkdirSync(dirname(to), { recursive: true });
  writeFileSync(to, pageOf(bridgeRules(), readFileSync(join(here, 'page/bridge.js'), 'utf8')));
  console.log(to);
}
