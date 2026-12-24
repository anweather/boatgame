// A component may not decide: what the rule catches in what a change adds, and what it leaves alone.
import assert from 'node:assert/strict';
import { test } from 'node:test';
import { decidingFindings, splitComponents, watched, weighed } from './deciding.mjs';

const path = 'unity/Assets/Boat/Scripts/Life/Gulls.cs';
const found = (body, more = {}) => decidingFindings([{ path, text: `public class Gulls : MonoBehaviour\n{\n${body}\n}\n`, added: 'all', ...more }], more.split).map((f) => f.kind);

test('several new numbers a designer would turn are caught; how far a thing is drawn and how big it is are not', () => {
  assert.deepEqual(found('    public const float Startles = 3f, Calms = 6f, Flees = 4f;'), ['numbers']);
  assert.deepEqual(found('    public const float Startles = 3f, Calms = 6f;'), []);
  assert.deepEqual(found('    public const float DrawnTo = 300f, LooksEvery = 0.5f, Wide = 0.6f, LampBright = 2f, FadesOver = 40f;'), []);
  assert.deepEqual(found('    public const float FlamesRate = 34f, Rise = 0.9f, Lean = 0.12f, Dies = 2f;'), []);
  assert.deepEqual(found('    Vector3 Way => Turned(0f, yaw, 2f) * 3f;'), []);
});

test('a number that stood there before is not new', () => {
  assert.deepEqual(found('    public const float Startles = 3.5f, Calms = 6f, Flees = 4f;', { before: () => 'const float Startles = 3f, Calms = 6f;' }), []);
});

test('a sum that moves something by itself is caught, one that fades a colour is not', () => {
  assert.deepEqual(found('    void Update()\n    {\n        at = Vector3.MoveTowards(at, home, 4f * dt);\n    }'), ['sum']);
  assert.deepEqual(found('    void Update()\n    {\n        alpha = Mathf.MoveTowards(alpha, 1f, dt);\n    }'), []);
});

test('many choices by a number in what runs every frame are caught, also in what it calls; guards and places in a list are not', () => {
  const ten = Array.from({ length: 10 }, (_, i) => `        if (far < ${i + 1}f) Go(${i});`).join('\n');
  assert.deepEqual(found(`    void Update()\n    {\n        Look();\n    }\n\n    void Look()\n    {\n${ten}\n    }`), ['choices']);
  assert.deepEqual(found(`    void Laid()\n    {\n${ten}\n    }`), []);
  assert.deepEqual(found(`    void Update()\n    {\n${ten.replace(/far < \d+f/g, 'cam == null || i < 0 || i >= all.Count')}\n    }`), []);
});

test('only what is added counts, only in components, and not in the measurers, the network and the menu', () => {
  const text = 'public class Gulls : MonoBehaviour\n{\n    float a;\n    public const float Startles = 3f, Calms = 6f, Flees = 4f;\n}\n';
  assert.deepEqual(decidingFindings([{ path, text, added: new Set([3]) }]), []);
  assert.equal(decidingFindings([{ path, text, added: new Set([4]) }]).length, 1);
  assert.deepEqual(decidingFindings([{ path, text: text.replace(' : MonoBehaviour', ''), added: 'all' }]), []);
  for (const p of ['Measure/Probe.cs', 'Net/Peers.cs', 'Menu/PauseMenu.cs', 'Life/Editor/X.cs', 'Play/HelmHud.cs']) assert.equal(watched(`unity/Assets/Boat/Scripts/${p}`), false, p);
});

test('a class in several files is a component in all of them, and is weighed as one', () => {
  const one = 'public partial class Gulls : MonoBehaviour\n{\n}\n', two = 'public partial class Gulls\n{\n    public const float Startles = 3f, Calms = 6f, Flees = 4f;\n    void Fly() { if (far > 3f) Go(); }\n}\n', split = splitComponents([one, two]);
  assert.deepEqual([...split], ['Gulls']);
  assert.equal(decidingFindings([{ path, text: two, added: 'all' }], split).length, 1);
  const [w, ...rest] = weighed([['unity/Assets/Boat/Scripts/Life/GullsFly.cs', two], [path, one]]);
  assert.deepEqual([w.paths[0], w.decides, rest.length], [path, 1, 0]);
});
