using System.Collections.Generic;
using UnityEngine;

// Who lives on the castle island in flower time and what each is at (#1823), by the place's own reasons: a row of planters bent over a flooded field, one bringing them seedlings along the channel, one carrying water on a yoke, a sweeper at the shrine and one at the temple, two guards at the gate and two at the keep, a fisher at the landing's end and one with a net, sellers, talkers and children in the village street, an old man with his cup at the tea room, pilgrims on the two ways. A person is a role: one of the game's bodies (People/) in an act of the game's (PersonActs) or one of this island's own (`planting rice`, `carrying on a yoke`, `on guard`, `fishing with a rod`), in the clothes of the island. Whoever walks has a line. CastleFolkGoes moves them.
public sealed class CastleIsleFolk
{
    public sealed class One
    {
        public string body, act, hat, holds;
        public Color upper, lower;
        public Vector3 at;
        public float facing, pace, starts;
        public Vector3[] line;
    }

    public static readonly Color Indigo = C(0x2E4058), Faded = C(0x5C7488), Brown = C(0x6A5140), Buff = C(0xB9A477), Rust = C(0x8C4A32), White = C(0xE4DFD2), Red = C(0xA83224), Dark = C(0x2C2B2E), Moss = C(0x5F6B47), Plum = C(0x6D4456);
    public readonly List<One> all = new();
    readonly CastleIsleRaised land;
    readonly CastleSteps steps;

    static Color C(int hex) => new((hex >> 16) / 255f, ((hex >> 8) & 255) / 255f, (hex & 255) / 255f, 1f);

    public CastleIsleFolk(CastleIsleRaised land)
    {
        this.land = land;
        steps = new CastleSteps(land);
        Planters();
        Ways();
        Holy();
        Guards();
        Shore();
        Street();
    }

    One Stand(string body, string act, Vector2 p, float high, float facing, Color upper, Color lower, string hat = null, string holds = null)
    {
        var one = new One { body = body, act = act, at = new Vector3(p.x, high, p.y), facing = facing, upper = upper, lower = lower, hat = hat, holds = holds, starts = all.Count * 0.731f };
        all.Add(one);
        return one;
    }

    static float Toward(Vector2 from, Vector2 to) => Mathf.Atan2(to.x - from.x, to.y - from.y);

    void Planters()
    {
        var low = land.plan.Way("the low way").at[104];
        var field = land.fields.planted;
        var first = Nearest(field, low, new List<Vector2>(), 0f);
        float high = field.Find(q => (new Vector2(q.at.x, q.at.z) - first).sqrMagnitude < 0.001f).at.y;
        var had = new List<Vector2>();
        var bodies = new[] { "woman", "grower", "man", "weaver", "old-woman" };
        for (int k = 0; k < 5; k++)
        {
            var p = Nearest(field.FindAll(q => Mathf.Abs(q.at.y - high) < 0.01f), first, had, 1.9f);
            had.Add(p);
            Stand(bodies[k], "planting rice", p + new Vector2(0.3f, 0.3f), land.fields.Feet(p, 0f), Toward(p, land.plan.Of("the shrine").at) + 0.3f * (k % 3 - 1), k % 2 == 0 ? Indigo : Faded, k % 2 == 0 ? Brown : Indigo, "sedge", "seedlings");
        }
    }

    static Vector2 Nearest(List<(Vector3 at, float turn)> field, Vector2 to, List<Vector2> had, float apart)
    {
        float best = 1e9f;
        var found = to;
        foreach (var (at, _) in field)
        {
            var p = new Vector2(at.x, at.z);
            float d = (p - to).magnitude;
            if (d >= best || had.Exists(q => (q - p).magnitude < apart)) continue;
            best = d;
            found = p;
        }
        return found;
    }

    const int Finer = 2;

    One Walk(string body, string act, string way, float from, float to, float aside, float pace, Color upper, Color lower, string hat = null, string holds = null)
    {
        var w = land.plan.Way(way);
        int a = (int)(from * (w.at.Length - 1)), b = (int)(to * (w.at.Length - 1)), many = Mathf.Abs(b - a) * Finer + 1;
        var line = new Vector3[many];
        for (int k = 0; k < many; k++)
        {
            float at = a + (b > a ? 1f : -1f) * k / Finer;
            int near = Mathf.Min((int)at, w.at.Length - 2);
            var p = Vector2.Lerp(w.Beside(near, aside), w.Beside(near + 1, aside), at - near);
            line[k] = new Vector3(p.x, steps.Under(w, at), p.y);
        }
        var one = Stand(body, act, new Vector2(line[0].x, line[0].z), line[0].y, 0f, upper, lower, hat, holds);
        (one.line, one.pace) = (line, pace);
        return one;
    }

    void Ways()
    {
        Walk("girl", "carrying a basket", "the channel path", 0.1f, 0.8f, 0.5f, 0.95f, Rust, Brown, "sedge");
        Walk("man", "carrying on a yoke", "the low way", 0.12f, 0.62f, -0.7f, 1.05f, Brown, Indigo, "band", "yoke");
        Walk("old-man", "walking", "the high way", 0.35f, 0.9f, 0.5f, 0.8f, White, White, "sedge", "staff");
        Walk("woman", "walking", "the high way", 0.37f, 0.92f, -0.4f, 0.82f, White, White, "sedge", "staff");
        Walk("weaver", "walking", "the cherry way", 0.15f, 0.85f, 0.6f, 0.9f, Plum, Dark);
        Walk("grower", "walking", "the cherry way", 0.17f, 0.87f, -0.2f, 0.9f, Moss, Brown);
        Walk("fisher", "walking", "the pond's shore", 0.1f, 0.9f, 0.3f, 0.75f, Indigo, Dark);
    }

    void Holy()
    {
        var shrine = land.plan.Of("the shrine");
        var temple = land.plan.Of("the temple");
        Stand("weaver", "sweeping", shrine.at + Toward2(shrine.at, land.plan.Way("the high way").at[^8]) * 4.4f, shrine.high, 0.7f, White, Red);
        Stand("old-man", "sweeping", temple.at + Toward2(temple.at, land.plan.Way("the temple way").at[^2]) * 5f, temple.high, 2.6f, Dark, Dark);
        var tea = land.plan.Of("the tea room");
        Stand("woman", "carrying a basket", tea.at + Toward2(tea.at, CastlePond.At) * (tea.radius - 0.6f), tea.high, Toward(tea.at, CastlePond.At) + 2.6f, Moss, Dark).act = "talking, standing";
        Stand("old-man", "a cup in the hand, standing", tea.at + Toward2(tea.at, CastlePond.At) * (tea.radius - 1.5f) + new Vector2(1.1f, 0.6f), tea.high, Toward(tea.at, CastlePond.At) - 0.4f, Brown, Dark);
    }

    static Vector2 Toward2(Vector2 from, Vector2 to) => (to - from).normalized;

    void Guards()
    {
        var mid = CastleKeep.Middle;
        float gate = mid.x - CastleKeep.Court.x;
        foreach (float s in new[] { -1f, 1f })
        {
            Stand(s < 0f ? "man" : "boatwright", "on guard", new Vector2(gate - 2.6f, mid.y + CastleKeep.GateZ + s * 2.1f), CastleIslePlan.CourtHigh + CastleKeep.GateDown + 0.02f, -0.5f * Mathf.PI + 0.12f * s, Dark, Dark, "lacquer", "spear");
            Stand(s < 0f ? "fisher" : "man", "on guard", new Vector2(mid.x + CastleKeep.KeepAt.x - CastleKeep.HalfA[0] - 12.2f, mid.y + s * 2.9f), CastleIslePlan.CourtHigh + 0.03f, -0.5f * Mathf.PI, Dark, Dark, "lacquer", "spear");
        }
    }

    void Shore()
    {
        var quay = land.plan.Of("the landing");
        Vector2 from = quay.at + new Vector2(-1.2f, -5.5f), way = new Vector2(-0.22f, -1f).normalized, side = new(-way.y, way.x);
        Vector2 On(float along, float across) => from + way * along + side * across;
        Stand("old-man", "fishing with a rod", On(25.55f, -2.4f), 1.02f, Toward(Vector2.zero, way), Faded, Brown, "sedge", "rod");
        Stand("fisher", "mending a net", quay.at + new Vector2(3.6f, 2.2f), quay.high, 3.6f, Indigo, Brown, "band");
        Stand("boy", "pointing the way, standing", On(23.6f, -2.7f), 1.02f, Toward(Vector2.zero, way) + 0.5f, Rust, Brown);
    }

    void Street()
    {
        var w = land.plan.Way("the village street");
        void Beside(string body, string act, float t, float aside, float turned, Color upper, Color lower, string hat = null)
        {
            int k = (int)(t * (w.at.Length - 1));
            var p = w.Beside(k, aside);
            Stand(body, act, p, steps.Under(w, k), Toward(p, w.at[k]) + turned, upper, lower, hat);
        }
        Beside("cook", "beckoning, standing", 0.10f, w.half - 0.1f, 0.3f, White, Indigo, "band");
        Beside("woman", "talking, standing", 0.18f, -w.half + 0.5f, 0.9f, Plum, Dark);
        Beside("grower", "listening, standing", 0.185f, -w.half + 1.3f, -1.9f, Moss, Brown);
        Beside("boatwright", "hammering", 0.27f, w.half - 0.1f, 1.1f, Brown, Indigo, "band");
        Beside("old-woman", "sweeping", 0.34f, -w.half + 0.1f, 0.4f, Faded, Dark);
        Beside("weaver", "a jar on the head, standing", 0.42f, w.half - 0.2f, -0.6f, Rust, Brown);
        Walk("boy", "chasing", "the village street", 0.08f, 0.32f, 0.7f, 2.3f, Rust, Brown);
        Walk("girl", "chasing", "the village street", 0.1f, 0.34f, 0.4f, 2.3f, Buff, Indigo);
        Walk("man", "walking", "the village street", 0.05f, 0.9f, -0.6f, 1.1f, Dark, Dark, "sedge");
    }
}
