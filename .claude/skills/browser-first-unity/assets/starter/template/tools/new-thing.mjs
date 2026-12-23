// Lays out a new thing the right way round: its rule, its test, its component for Unity and its card on the page, already working together. Usage: node tools/new-thing.mjs <Name> [--shape] [--at x,z]     (--shape: something made and stood on, instead of something that moves; --at: where it stands, in metres)
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { at, name as game, playAt, rulesAt, shown, stops, thingsAt } from './lib.mjs';

const args = process.argv.slice(2), made = args.includes('--shape'), given = args.includes('--at') ? args[args.indexOf('--at') + 1] ?? '' : null, name = args.find((a, i) => !a.startsWith('--') && args[i - 1] !== '--at');
if (!name || !/^[A-Z][A-Za-z0-9]+$/.test(name)) stops('node tools/new-thing.mjs <Name> [--shape]     a name with a capital and no spaces: Moth, ToyTrain');
if ([game, 'Rules', 'Play', 'Ground', 'Field', 'Bodies', 'Laid', 'Numbers', 'Vector2', 'Vector3', 'Color', 'Mathf', 'Quaternion', 'Object', 'Light', 'Camera', 'Input', 'Time', 'Random', 'Physics', 'Transform', 'Component'].includes(name)) stops(`${name} is taken, by Unity or by the kit: choose another`);
const card = name.replace(/(?<=[a-z0-9])(?=[A-Z])/g, '-').toLowerCase(), words = card.replaceAll('-', ' ');
const files = { rule: join(rulesAt, `${name}.cs`), test: at('core/Tests', `${name}Tests.cs`), component: join(playAt, `${name}Shown.cs`), card: join(thingsAt, `${card}.js`) };
for (const f of Object.values(files)) if (existsSync(f)) stops(`${shown(f)} is there already`);

const placesFile = join(rulesAt, 'Places.cs'), places = readFileSync(placesFile, 'utf8'), taken = [[0, 0], ...[...places.matchAll(/new Vector3\((-?[\d.]+)f?, [^,]+, (-?[\d.]+)f?\)/g)].map((m) => [Number(m[1]), Number(m[2])])];
let spot = given === null ? null : given.split(',').map(Number);
if (spot && (spot.length !== 2 || !spot.every(Number.isFinite))) stops('--at wants two numbers, x and z: --at 4,-7.5');
for (let far = 12; !spot; far += 6) for (const turned of [50, 80, -80, 110, -110, 145, -145, 180]) {
  const x = Math.round(far * Math.sin(turned * Math.PI / 180)), z = Math.round(far * Math.cos(turned * Math.PI / 180));
  if (!spot && taken.every(([a, b]) => Math.hypot(a - x, b - z) > 9)) spot = [x, z];
}

const moves = {
  rule: `using UnityEngine;

// The ${words}: say here in one sentence what one should see. For now it turns to look at you when you come near.
namespace ${game}.Rules
{
    public static class ${name}
    {
        [Range(1f, 20f)] public const float NoticesAt = 6f;
        [Range(20f, 720f)] public const float TurnsBy = 200f;

        public sealed class State
        {
            public Vector3 at;
            public float turned;
            public bool notices;
        }

        public static State Make(Vector3 home) => new State { at = home };

        public static void Step(State s, Vector3 walker, float dt)
        {
            Vector3 to = walker - s.at;
            s.notices = to.magnitude < NoticesAt;
            if (s.notices) s.turned = Mathf.MoveTowardsAngle(s.turned, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, TurnsBy * dt);
        }
    }
}
`,
  test: `using System.Collections.Generic;
using ${game}.Rules;
using UnityEngine;
using Xunit;

// What must hold for the ${words}, however it is tuned. The Run is played in .NET and on the page, and its numbers must be the same.
public static class ${name}Run
{
    public static List<float> Numbers()
    {
        var said = new List<float>();
        var s = ${name}.Make(Vector3.zero);
        for (int i = 0; i < 1000; i++)
        {
            ${name}.Step(s, new Vector3(Mathf.Sin(i * 0.01f) * 9f, 0f, 3f), 1f / 60f);
            if (i % 20 == 0) said.Add(s.turned);
        }
        return said;
    }
}

public class ${name}Tests
{
    [Fact]
    public void It_leaves_alone_whoever_is_far()
    {
        var s = ${name}.Make(Vector3.zero);
        for (int i = 0; i < 1000; i++) ${name}.Step(s, new Vector3(${name}.NoticesAt + 1f, 0f, 0f), 1f / 60f);
        Assert.Equal(0f, s.turned);
    }
}
`,
  component: `using ${game}.Rules;
using UnityEngine;

// Shows the ${words}: asks ${name} for the next moment and puts a body there. No decision and no number of its own.
namespace ${game}.Play
{
    public sealed class ${name}Shown : MonoBehaviour
    {
        Bodies bodies;

        public ${name}.State State { get; private set; }

        void Awake()
        {
            State = ${name}.Make(Places.${name});
            bodies = new Bodies(transform, 1, 1.2f, 0.3f, new Color(0.25f, 0.5f, 0.55f));
        }

        void Update()
        {
            ${name}.Step(State, Field.Here.Walker.State.at, Time.deltaTime);
            bodies.Put(0, State.at, State.turned);
        }
    }
}
`,
  card: `export default {
  title: '${name.replace(/(?<=[a-z0-9])(?=[A-Z])/g, ' ')}',
  says: 'Say here what one should see. For now: come near and it turns to look at you.',
  place: ({ rules }) => rules.Places.${name},
  make: ({ rules }) => rules.${name}.Make(rules.Places.${name}),
  step: ({ rules, it, world, dt }) => rules.${name}.Step(it, world.walker.at, dt),
  draw({ rules, it, see }) {
    see.body(it.at, it.turned, { tall: 1.2, wide: 0.3, colour: it.notices ? '#d9734e' : '#40808c' });
    see.ring(it.at, rules.${name}.NoticesAt, '#40808c99');
  },
};
`,
};

const stands = {
  rule: `using UnityEngine;

// The ${words}: say here in one sentence what one should see. For now a block with a roof, out of a few numbers.
namespace ${game}.Rules
{
    public static class ${name}
    {
        [Range(0.5f, 10f)] public const float Tall = 3f;
        [Range(0.5f, 10f)] public const float Wide = 3f;
        [Range(0.1f, 5f)] public const float Roof = 1.2f;

        public static Shape Make()
        {
            var shape = new Shape();
            Color wall = new Color(0.85f, 0.8f, 0.7f), roof = new Color(0.72f, 0.36f, 0.27f);
            shape.Box(new Vector3(0f, Tall * 0.5f, 0f), new Vector3(Wide, Tall, Wide), wall);
            var top = new Vector3(0f, Tall + Roof, 0f);
            for (int i = 0; i < 4; i++) shape.Triangle(top, Corner(i + 1), Corner(i), roof);
            return shape;
        }

        public static float Height(Vector3 home, Vector3 at)
        {
            float far = Mathf.Max(Mathf.Abs(at.x - home.x), Mathf.Abs(at.z - home.z));
            return far > Wide * 0.5f ? 0f : Tall + Roof * (1f - far / (Wide * 0.5f));
        }

        static Vector3 Corner(int i) => Shape.Way(45f - 90f * i) * (Wide * 0.5f * Mathf.Sqrt(2f)) + new Vector3(0f, Tall, 0f);
    }
}
`,
  test: `using System.Collections.Generic;
using ${game}.Rules;
using UnityEngine;
using Xunit;

// What must hold for the ${words}, however its numbers are set. The Run is made in .NET and on the page, and its numbers must be the same.
public static class ${name}Run
{
    public static List<float> Numbers()
    {
        var said = new List<float>();
        foreach (var c in ${name}.Make().corners)
        {
            said.Add(c.x);
            said.Add(c.y);
            said.Add(c.z);
        }
        return said;
    }
}

public class ${name}Tests
{
    [Fact]
    public void One_stands_on_what_one_sees()
    {
        foreach (var c in ${name}.Make().corners)
            if (c.y > 0f) Assert.Equal(c.y, ${name}.Height(Vector3.zero, c * 0.9999f + new Vector3(0f, c.y * 0.0001f, 0f)), 2);
    }
}
`,
  component: `using ${game}.Rules;
using UnityEngine;

// Shows the ${words}, and says how high it is under one's feet. No decision and no number of its own.
namespace ${game}.Play
{
    public sealed class ${name}Shown : MonoBehaviour, IStoodOn
    {
        public float Height(Vector3 at) => ${name}.Height(Places.${name}, at);

        void Awake()
        {
            Laid.Shape(${name}.Make(), transform);
            transform.position = Places.${name};
        }
    }
}
`,
  card: `export default {
  title: '${name.replace(/(?<=[a-z0-9])(?=[A-Z])/g, ' ')}',
  says: 'Say here what one should see. For now: a small house one can jump on.',
  place: ({ rules }) => rules.Places.${name},
  build: ({ rules }) => rules.${name}.Make(),
  ground: ({ rules, at }) => rules.${name}.Height(rules.Places.${name}, at),
  draw: ({ rules, built, see }) => see.shape(built, rules.Places.${name}),
};
`,
};

const changes = [
  [placesFile, places.replace(/\n(\s*\}\s*\}\s*)$/, (_, end) => `\n        public static readonly Vector3 ${name} = new Vector3(${spot[0]}f, 0f, ${spot[1]}f);\n${end}`)],
  [join(playAt, 'Field.cs'), readFileSync(join(playAt, 'Field.cs'), 'utf8').replace(/(things =\s*\{\n(?:\s*typeof\(\w+\),\n)*)/, `$1            typeof(${name}Shown),\n`)],
];
for (const [file, text] of changes) if (!text.includes(name)) stops(`${shown(file)} is not as it was laid out: nothing is written`);
for (const [what, text] of Object.entries(made ? stands : moves)) { mkdirSync(dirname(files[what]), { recursive: true }); writeFileSync(files[what], text); }
for (const [file, text] of changes) writeFileSync(file, text);
console.log(`${name} stands at x ${spot[0]}, z ${spot[1]}, and works already:\n  the rule       ${shown(files.rule)}     begin here\n  the card       ${shown(files.card)}\n  the test       ${shown(files.test)}\n  the component  ${shown(files.component)}\n(and a line each in Rules/Places.cs, where it can be moved, and Play/Field.cs)`);
