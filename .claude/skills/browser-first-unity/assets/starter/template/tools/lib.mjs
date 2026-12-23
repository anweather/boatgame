// What the tools share: where things are, .NET, the turner built when it is older than its source, and the numbers of a rule read out of its file and written back.
import { spawnSync } from 'node:child_process';
import { existsSync, readFileSync, readdirSync, statSync } from 'node:fs';
import { homedir } from 'node:os';
import { join, relative, resolve } from 'node:path';

export const root = resolve(import.meta.dirname, '..');
export const name = '__Game__';
export const at = (...parts) => join(root, ...parts);
export const rulesAt = at('unity/Assets', name, 'Rules'), playAt = at('unity/Assets', name, 'Play'), thingsAt = at('page/things'), madeAt = at('page/made');
export const shown = (file) => relative(root, file).replaceAll('\\', '/');
export const filesIn = (folder, end) => (existsSync(folder) ? readdirSync(folder, { recursive: true }).filter((f) => f.endsWith(end)).map((f) => join(folder, f)).sort() : []);

export function stops(why) {
  console.error(why);
  process.exit(1);
}

let found = null;
export function dotnet() {
  if (found) return found;
  const own = join(process.env.DOTNET_ROOT ?? join(homedir(), '.dotnet'), process.platform === 'win32' ? 'dotnet.exe' : 'dotnet');
  found = ['dotnet', own].find((d) => (spawnSync(d, ['--list-sdks'], { encoding: 'utf8' }).stdout ?? '').split('\n').some((l) => Number.parseInt(l, 10) >= 8));
  return found ?? stops('This needs the .NET SDK, 8 or later: https://dotnet.microsoft.com/download (or dotnet-install.sh into ~/.dotnet)');
}

export function turner() {
  const from = at('tools/turn'), made = at('tools/turn/out/turner.dll'), newest = Math.max(...readdirSync(from).filter((f) => /\.(cs|js|csproj)$/.test(f)).map((f) => statSync(join(from, f)).mtimeMs));
  if (existsSync(made) && statSync(made).mtimeMs > newest) return made;
  console.log('building the turner, once ...');
  const built = spawnSync(dotnet(), ['build', join(from, 'Turner.csproj'), '-c', 'Release', '-o', join(from, 'out'), '-v', 'q', '--nologo', '-p:Deterministic=false'], { encoding: 'utf8' });
  if (built.status) stops(`the turner does not build:\n${built.stdout}${built.stderr}`);
  return made;
}

export const turnerAsks = (to, ...more) => [turner(), to, '--rules', rulesAt, '--math', at('core/UnityMath'), ...more];

const Instead = [
  [/\bTime\b/, 'a rule has no clock: take dt as a parameter'],
  [/\b(?:Random|DateTime|Stopwatch|Guid)\b/, 'a rule throws no dice of its own: keep a Chance made from a seed in its State'],
  [/\b(?:Physics|Physics2D|RaycastHit|Collider|Rigidbody)\b/, 'a rule asks no physics: take what is there as numbers, or as a function such as Ground'],
  [/\b(?:Input|KeyCode|Keyboard|Gamepad)\b/, 'a rule reads no keys: take the wish as a parameter'],
  [/\b(?:MonoBehaviour|GameObject|Transform|ScriptableObject|Component)\b/, 'a rule knows no scene: take a position, give back a position, and let the component in Play move the thing'],
  [/\b(?:Resources|UnityEditor|SceneManager|AssetDatabase|Debug)\b/, 'this belongs to the component in Play, not to a rule'],
];
export const instead = (text) => Instead.find(([is]) => is.test(text))?.[1] ?? null;

export function unityIn(file) {
  const faults = [];
  readFileSync(file, 'utf8').split('\n').forEach((line, i) => {
    const code = line.replace(/\/\/.*/, '').replace(/"(?:\\.|[^"\\])*"/g, '""');
    const says = /\b(?:Time|Physics2?D?|Input|Random|Resources|SceneManager|AssetDatabase|Debug|DateTime|Guid)\s*\.|\bnew\s+(?:System\.)?Random\b|\b(?:MonoBehaviour|GameObject|Transform|ScriptableObject|Rigidbody|Collider|RaycastHit|UnityEditor|Stopwatch)\b/.exec(code)?.[0];
    if (says) faults.push(`${shown(file)}:${i + 1} ${says.replace(/\s*\.$/, '')}: ${instead(says)}`);
  });
  return faults;
}

export const kinder = (refusal) => { const says = /CS0103|CS0246|CS0234/.test(refusal) ? instead(/'(\w+)'/.exec(refusal)?.[1] ?? '') : null; return says ? `${refusal} (${says})` : refusal; };

const Number_ = /^(\s*(?:\[[^\]]*\]\s*)*public const (float|int) (\w+) = )(-?\d*\.?\d+(?:[eE]-?\d+)?)([fF]?)(;)/gm;

export function numbersIn(text) {
  return [...text.matchAll(Number_)].map((m) => {
    const whole = m[2] === 'int', value = Number(m[4]), range = /\bRange\(\s*(-?[\d.]+)f?\s*,\s*(-?[\d.]+)f?\s*\)/.exec(m[1]), least = range ? Number(range[1]) : Math.min(0, value * 2), most = range ? Number(range[2]) : value > 0 ? value * 2 : value < 0 ? 0 : 1;
    const step = whole ? 1 : 10 ** Math.floor(Math.log10((most - least) / 100));
    return { name: m[3], value, least: Math.min(least, value), most: Math.max(most, value), step };
  });
}

export function withNumber(text, which, value) {
  return text.replace(Number_, (all, head, type, called, was, f, end) => {
    if (called !== which) return all;
    let said = type === 'int' ? String(Math.round(value)) : String(Number(value.toPrecision(6)));
    if (type === 'float' && was.includes('.') && !/[.e]/.test(said) && !f) said += '.0';
    return head + said + f + end;
  });
}
