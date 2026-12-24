#!/usr/bin/env node
// A new behaviour laid out the right way, moving on a page a few seconds later: `node tools/make/new-rule.mjs <Name> --in <Module> ["what one should see"] [--shown-in <Module>] [--no-page]`. It writes the rule (plain C#: Settings, Seen, State, Step), its test in core/Tests.<Module>/, the thin component that only calls it, their .meta files and their rows (core/World, core/Tests.props, core/GameModules.props, tools/crossing/crosses.txt, tools/rule-page/cards.txt), then opens the page. A name already taken is refused and nothing is written.
import { execFileSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { existsSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';
import { CrossesFile, listText, namesIn } from '../work/rules/crossing.mjs';
import { allowed, moduleOf, readMap } from '../work/rules/modules.mjs';
import { KeptFile, measure, readKept } from '../work/core-share.mjs';
import { gameModulesText, propsPath, readGameModules } from '../lib/testprojects.mjs';
import { CardsFile } from '../rule-page/serve.mjs';

const root = join(dirname(fileURLToPath(import.meta.url)), '../..'), boat = 'unity/Assets/Boat/', scripts = boat + 'Scripts/';
const read = (p) => readFileSync(join(root, p), 'utf8');

export const rule = (name, see) => `using UnityEngine;

// ${see} Plain numbers in and out, so the page, the tests and Unity run this very file: node tools/rule-page/serve.mjs ${name}
public static class ${name}
{
    public struct Settings
    {
        public float near, calm, speed, rises;

        public static Settings Usual => new Settings { near = 3f, calm = 6f, speed = 4f, rises = 2f };
    }

    public struct Seen
    {
        public Vector3 who;
    }

    public struct State
    {
        public Vector3 at, home;
        public bool away;
    }

    public static State Begin(Vector3 home) => new State { at = home, home = home };

    public static State Step(State was, Seen seen, Settings by, float dt)
    {
        var next = was;
        var off = new Vector3(was.at.x - seen.who.x, 0f, was.at.z - seen.who.z);
        float far = off.magnitude;
        next.away = far < (was.away ? by.calm : by.near);
        var way = far > 0.001f ? off / far : Vector3.forward;
        var over = new Vector3(was.at.x, was.home.y, was.at.z);
        var to = next.away ? over + way * by.speed : was.home;
        var on = Vector3.MoveTowards(over, to, by.speed * dt);
        next.at = new Vector3(on.x, Mathf.MoveTowards(was.at.y, was.home.y + (next.away ? by.rises : 0f), by.speed * dt), on.z);
        return next;
    }
}
`;

export const tests = (name, see) => `using NUnit.Framework;
using UnityEngine;

// ${see} What must never happen, and what always does, over thousands of steps.
public class ${name}Tests
{
    const float Dt = 1f / 60f;

    [Test]
    public void NobodyWalksUpToIt()
    {
        var by = ${name}.Settings.Usual;
        var now = ${name}.Begin(Vector3.zero);
        var who = new Vector3(0.5f, 0f, -8f);
        for (int n = 0; n < 2000; n++)
        {
            who = Vector3.MoveTowards(who, new Vector3(now.at.x, 0f, now.at.z), 1.8f * Dt);
            now = ${name}.Step(now, new ${name}.Seen { who = who }, by, Dt);
            Assert.That(new Vector2(now.at.x - who.x, now.at.z - who.z).magnitude, Is.GreaterThan(by.near * 0.9f), $"step {n}");
        }
    }

    [Test]
    public void LeftAloneItComesHome()
    {
        var by = ${name}.Settings.Usual;
        var now = ${name}.Begin(Vector3.zero);
        now.at = new Vector3(5f, by.rises, 5f);
        for (int n = 0; n < 1000; n++) now = ${name}.Step(now, new ${name}.Seen { who = new Vector3(100f, 0f, 0f) }, by, Dt);
        Assert.That((now.at - now.home).magnitude, Is.LessThan(0.001f));
        Assert.That(now.away, Is.False);
    }
}
`;

export const component = (name) => `using UnityEngine;

// ${name} in the game: hands the rule what it sees and puts the thing where the rule says; what is decided is decided in ${name}.cs.
public class ${name}Shown : MonoBehaviour
{
    public Transform who;
    ${name}.State now;

    void OnEnable() => now = ${name}.Begin(transform.position);

    void Update()
    {
        using var cost = Cost.Of("${name}Shown.Update");
        if (who == null) return;
        now = ${name}.Step(now, new ${name}.Seen { who = who.position }, ${name}.Settings.Usual, GameClock.Step);
        transform.position = now.at;
    }
}
`;

const meta = (path) => `fileFormatVersion: 2\nguid: ${createHash('md5').update('boat ' + path).digest('hex')}\n`;
const lines = (text) => text.trimEnd().split('\n').length;
const hasComponents = (folder) => existsSync(join(root, folder)) && readdirSync(join(root, folder)).some((f) => f.endsWith('.cs') && /\bclass \w+ : MonoBehaviour\b/.test(read(`${folder}/${f}`)));
const asmdefIn = (folder) => { const f = existsSync(join(root, folder)) && readdirSync(join(root, folder)).find((x) => x.endsWith('.asmdef')); return f ? JSON.parse(read(`${folder}/${f}`)) : null; };

export function homes(map) {
  const out = new Map();
  for (const d of [...readdirSync(join(root, scripts), { recursive: true, withFileTypes: true })].filter((e) => e.name.endsWith('.asmdef') && !/[\\/](Tests|Editor)$/.test(e.parentPath))) {
    const folder = d.parentPath.replace(/\\/g, '/').slice(root.replace(/\\/g, '/').length + 1), module = moduleOf(`${folder}/New.cs`, map);
    if (module && (!out.has(module) || folder.length < out.get(module).length)) out.set(module, folder);
  }
  return out;
}

function shownIn(module, map, at, ruleLines, asked) {
  const assembly = asmdefIn(at.get(module)).name, kept = readKept(read(KeptFile)), rows = new Map(measure(root).map((r) => [r.module, r])), size = lines(component('X'));
  const share = (m) => { const r = rows.get(m) ?? { lines: 0, core: 0 }, own = m === module ? ruleLines : 0; return Math.floor((1000 * (r.core + own)) / (r.lines + own + size)) / 10; };
  const can = (m) => at.has(m) && allowed(map, m, module) && allowed(map, m, 'world') && (m === module || asmdefIn(at.get(m)).references?.includes(assembly)) && hasComponents(at.get(m));
  if (asked) { if (!can(asked)) throw new Error(`${asked} cannot show it: it has no components, or may not use ${module} (tools/work/modules.txt, its .asmdef)`); return asked; }
  const all = [module, ...map.order.filter((m) => m !== module && !['measure', 'editor', 'tests', 'net', 'menu', 'chemistry'].includes(m))].filter(can);
  return all.find((m) => share(m) >= (kept.get(m) ?? 0)) ?? null;
}

export function plan(name, asked, see, shown) {
  if (!/^[A-Z][A-Za-z0-9]{2,}$/.test(name ?? '')) throw new Error('a name like GullStartle: a capital first, letters and numbers only');
  const map = readMap(read('tools/work/modules.txt')), at = homes(map);
  const module = [...at.keys()].find((m) => m === asked?.toLowerCase() || at.get(m).split('/').pop().toLowerCase() === asked?.toLowerCase());
  const project = module && `core/Tests.${module[0].toUpperCase()}${module.slice(1)}`;
  const able = [...at.keys()].filter((m) => existsSync(join(root, `core/Tests.${m[0].toUpperCase()}${m.slice(1)}`)) && allowed(map, m, 'world'));
  if (!module || !able.includes(module)) throw new Error(`--in a module with tests of its own: ${able.sort().join(', ')}`);
  const names = [name, `${name}Shown`, `${name}Tests`], taken = execFileSync('git', ['-C', root, 'ls-files', '--cached', '--others', '--exclude-standard', '*.cs'], { encoding: 'utf8', maxBuffer: 1 << 27 }).split('\n').find((f) => names.includes(f.split('/').pop().replace(/\.cs$/, '')));
  if (taken) throw new Error(`the name is taken: ${taken}`);
  let said = (see || `Walk at it and it lifts off before you can touch it; walk away and it comes back.`).trim();
  if (!/[.!?]$/.test(said)) said += '.';
  const text = rule(name, said), where = shownIn(module, map, at, lines(text), shown?.toLowerCase()), file = `${at.get(module)}/${name}.cs`;
  const files = new Map([[file, text], [`${file}.meta`, meta(file)], [`${project}/${name}Tests.cs`, tests(name, said)]]);
  if (where) { const c = `${at.get(where)}/${name}Shown.cs`; files.set(c, component(name)).set(`${c}.meta`, meta(c)); }
  const inScripts = file.slice(scripts.length), world = read('core/World/World.csproj'), props = read('core/Tests.props');
  const covered = [...world.matchAll(/Include="\$\(Game\)([^"]+)\*\.cs"/g)].some((m) => m[1] === inScripts.slice(0, -`${name}.cs`.length));
  if (!covered) files.set('core/World/World.csproj', world.replace(/(\n {2}<\/ItemGroup>\n {2}<ItemGroup>\n {4}<ProjectReference)/, (all) => `\n    <Compile Include="$(Game)${inScripts}" Link="Game/%(Filename)%(Extension)" />${all}`));
  const row = `    <BoatTest Include="$(MSBuildThisFileDirectory)${project.slice(5)}/${name}Tests.cs" Project="${module}" />\n`, end = props.lastIndexOf('    <BoatTest '), after = props.indexOf('\n', end) + 1;
  files.set('core/Tests.props', props.slice(0, after) + row + props.slice(after));
  const order = (r) => map.order.indexOf(r.module);
  files.set(propsPath, gameModulesText([...readGameModules(read(propsPath)), { file, module }].sort((a, b) => order(a) - order(b) || (a.file < b.file ? -1 : 1))));
  files.set(CrossesFile, listText(read(CrossesFile), [...namesIn(read(CrossesFile)), inScripts]));
  files.set(CardsFile, `${read(CardsFile).trimEnd()}\n${name} ${inScripts} ${said}\n`);
  if (!covered && files.get('core/World/World.csproj') === world) throw new Error('core/World/World.csproj has changed its shape: its new line has no place');
  return { files, module, where, file, project };
}

async function main() {
  const began = Date.now(), args = process.argv.slice(2), of = (n) => (args.includes(n) ? args[args.indexOf(n) + 1] : undefined);
  const plain = args.filter((a, i) => !a.startsWith('--') && !['--in', '--shown-in', '--port'].includes(args[i - 1]));
  let made;
  try { made = plan(plain[0], of('--in'), plain[1], of('--shown-in')); } catch (e) { console.error(`${e.message}\nnode tools/make/new-rule.mjs <Name> --in <Module> ["what one should see"]`); process.exit(1); }
  for (const [path, text] of made.files) writeFileSync(join(root, path), text);
  for (const path of made.files.keys()) if (path.endsWith('.cs')) console.log(path);
  if (!made.where) console.log(`no component: whichever module showed it would fall under its kept share (${KeptFile}); name one with --shown-in <Module> when it is ready for Unity`);
  console.log(`tests: dotnet test ${made.project} --filter ${plain[0]}Tests`);
  if (args.includes('--no-page')) return;
  const { serve } = await import('../rule-page/serve.mjs');
  const { url } = await serve(plain[0], Number(of('--port') ?? 8160));
  console.log(`on the page ${((Date.now() - began) / 1000).toFixed(1)} s after the command: ${url}\nsave ${made.file} and it moves by the new rule`);
}

if (process.argv[1] && resolve(process.argv[1]) === fileURLToPath(import.meta.url)) await main();
