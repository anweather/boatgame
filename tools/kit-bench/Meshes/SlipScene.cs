// The crew's ship on her slip and her launch for the bench to picture (-ship-on-the-slip, #1655), in the world's own frame (the sea at 0, z up the slip): the yard and the ship as the game's plain code lays them on a city's slip (SlipLie.Bench), her stage and days' works from the key (slip-ribs-3 is her ribs and three eighths of the way to her planks), the people at their places, and with --time the launch that many seconds after the wright's call. Stand-ins, no game code: the ground, the quay, the houses behind, the sea and its foam.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public sealed class SlipScene : IScene
{
    readonly Dictionary<string, Scene.Plain> plain = new();
    public List<KitMesh> Built { get; } = new();
    public Vector3 Lo { get; } = new(-30f, -4f, -62f);
    public Vector3 Hi { get; } = new(30f, 27f, 34f);
    public List<(Vector3 at, float size, string look)> Lamps { get; } = new();
    public IEnumerable<Scene.Plain> Plains => plain.Values;
    public string Said { get; }
    public Vector3 Eye { get; private set; }
    public Vector3 At { get; private set; }

    readonly SlipLie lie = SlipLie.Bench;
    readonly ShipDress d = new() { onSlip = true, played = true, age = ShipAge.New, sailsSet = false, oarsDrawn = false, keepsakes = Array.Empty<string>() };
    readonly List<PlacePerson> people = new();
    int triangles, draws;

    public static bool Has(string key) => key.StartsWith("slip-");

    static float U(int a, int b) => 0.5f + 0.5f * KitNoise.Hash(a, b, 1655);

    public SlipScene(string key, Vector3 eye, Vector3 at, float? time)
    {
        var words = key.Split('-').Skip(1).ToList();
        foreach (string s in words)
            switch (s)
            {
                case "keel": d.stage = ShipStage.Keel; break;
                case "ribs": d.stage = ShipStage.Ribs; break;
                case "planks": d.stage = ShipStage.Planks; break;
                case "deck": d.stage = ShipStage.DeckAndMasts; break;
                case "whole": d.stage = ShipStage.SailsAndName; break;
                case "grey": d.greyed = 3; break;
                case "none": d.unlaid = true; d.stage = ShipStage.Keel; break;
                default:
                    if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int done)) d.done = done;
                    break;
            }
        bool launching = words.Contains("launch");
        float t = launching ? time ?? 0f : 0f;
        SlipLaunch.Pose pose = default;
        SlipLaunch launch = null;
        Vector3 her = lie.World(Vector3.zero);
        var turn = lie.Turn;
        if (launching)
        {
            d.stage = ShipStage.SailsAndName;
            launch = new SlipLaunch(lie);
            pose = launch.At(t);
            her = pose.at;
            turn = pose.Turn;
        }
        if (words.Contains("aboard"))
        {
            eye = her + turn * eye;
            at = her + turn * at;
        }
        else if (words.Contains("inher"))
        {
            eye = lie.World(eye);
            at = lie.World(at);
        }
        Eye = eye;
        At = at;
        Lay(SlipYard.Laid(d, lie, launching), lie.World(Vector3.zero), lie.Turn, true);
        int yard = triangles, yardDraws = draws, inside = 0;
        foreach (var p in ShipMade.Pieces(d))
        {
            if (p.name == ShipMade.RoomsPiece) inside += p.Triangles(true);
            Lay(p.recipe, her, turn, p.name != ShipMade.RoomsPiece);
        }
        Said = $"slip: {d.stage} {d.done}: {triangles} triangles in {draws} draws outside, {yard} in {yardDraws} of them the yard's, {inside} inside";
        if (launching)
        {
            if (t < launch.AfloatAt + 1.5f)
            {
                var cradle = new ShipWright("the cradle");
                SlipYard.Cradle(cradle);
                Lay(cradle.r, her, turn, true);
            }
            var w = new ShipWright("the props");
            for (int k = 0; k < SlipLaunch.Props; k++) SlipYard.Prop(w, d, k, SlipLaunch.Fallen(k, t));
            Lay(w.r, lie.World(Vector3.zero), lie.Turn, true);
            var r = new ShipWright("the rollers");
            foreach (var (where, turned) in launch.Rollers(t)) SlipYard.Roller(r, where, turned);
            Lay(r.r, Vector3.zero, Quaternion.identity, true);
            Said += string.Format(CultureInfo.InvariantCulture, "; {0:0.0} s: {1:0.0} m down at {2:0.0} m/s, pitch {3:0.0}, roll {4:0.0}; wet at {5:0.0}, afloat at {6:0.0}", t, pose.along, pose.speed, pose.pitch, pose.roll, launch.WetAt, launch.AfloatAt);
        }
        var bench = new ShipWright("the tallies");
        SlipTallies.Lay(bench, launching || d.unlaid ? launching ? 5 : 0 : (int)d.stage + 1, words.Contains("pay") ? 0.62f : 0f);
        Lay(bench.r, lie.World(Vector3.zero), lie.Turn, true);
        Ground();
        Sea(launch, t, pose);
        Town();
        if (!words.Contains("alone"))
            foreach (var h in launching ? SlipFolk.Launching(t) : SlipFolk.Of(d, 11f)) Person(lie.World(h.at), h.facing, h.deed);
        if (words.Contains("crew"))
        {
            if (launching)
            {
                Person(her + turn * new Vector3(0.9f, ShipPlan.ForeDeck, 9.6f), 180f, SlipDeed.Stand);
                Person(her + turn * new Vector3(-2.2f, ShipPlan.WheelDeck, -9.4f), 160f, SlipDeed.Wave);
            }
            else
            {
                Person(lie.World(new Vector3(2.9f, SlipYard.G, 20f)), 190f, SlipDeed.Stand);
                Person(lie.World(new Vector3(1.6f, SlipYard.G, 20.4f)), 175f, SlipDeed.Give);
            }
        }
        if (launching && !words.Contains("alone"))
            for (int k = 0; k < 14; k++) Person(new Vector3((k % 2 == 0 ? -1f : 1f) * (12f + 2.2f * (k / 2) + U(k, 4)), 1.5f, -12f + 1.5f * U(k, 5) + 2f * (k % 3)), k % 2 == 0 ? 60f : -60f, t > launch.WetAt && k % 3 != 0 ? SlipDeed.Wave : SlipDeed.Stand);
        Peopled();
    }

    void Lay(KitRecipe r, Vector3 corner, Quaternion turn, bool counted)
    {
        var mesh = new KitMesh();
        mesh.Add(r, corner, turn);
        Built.Add(mesh);
        if (counted)
            foreach (var k in mesh.skins)
            {
                triangles += k.triangles.Count / 3;
                draws++;
            }
        foreach (var g in r.glows) Lamps.Add((corner + turn * g.at, Mathf.Max(g.size.x, g.size.z), g.look));
    }

    Scene.Plain Skin(string look, Color colour, float smoothness, bool twoSided = false)
    {
        if (!plain.TryGetValue(look, out var p)) plain[look] = p = new Scene.Plain { look = look, paint = "", colour = colour, smoothness = smoothness, twoSided = twoSided };
        return p;
    }

    const float YardHalf = 8.3f, QuayHigh = 1.5f, QuayAt = -13.2f;

    float High(float x, float z)
    {
        float yard = lie.Ground(z), rough = 0.04f * KitNoise.Noise(x * 0.8f, z * 0.8f, 5);
        if (Mathf.Abs(x) <= YardHalf) return yard + (z > -13f ? rough : 0f);
        float far = Mathf.Max(0f, z - 32f);
        return z < QuayAt ? -4f : Mathf.Max(QuayHigh + 0.02f * Mathf.Max(0f, z) + 0.11f * far, yard) + rough;
    }

    void Ground()
    {
        const float step = 0.55f;
        var xs = new List<float>();
        for (float x = -70f; x <= 70f; x += Mathf.Abs(x) < 24f ? step : 2.2f) xs.Add(x);
        foreach (float e in new[] { -YardHalf - 0.02f, -YardHalf, YardHalf, YardHalf + 0.02f }) xs.Add(e);
        xs.Sort();
        var zs = new List<float>();
        for (float z = -52f; z <= 120f; z += z < 34f ? step : 3f) zs.Add(z);
        foreach (float e in new[] { QuayAt - 0.02f, QuayAt }) zs.Add(e);
        zs.Sort();
        for (int i = 1; i < xs.Count; i++)
            for (int j = 1; j < zs.Count; j++)
            {
                float x0 = xs[i - 1], x1 = xs[i], z0 = zs[j - 1], z1 = zs[j], x = (x0 + x1) * 0.5f, z = (z0 + z1) * 0.5f;
                Vector3 a = new(x0, High(x0, z0), z0), b = new(x1, High(x1, z0), z0), c = new(x1, High(x1, z1), z1), e = new(x0, High(x0, z1), z1);
                bool wall = Mathf.Max(Mathf.Max(a.y, b.y), Mathf.Max(c.y, e.y)) - Mathf.Min(Mathf.Min(a.y, b.y), Mathf.Min(c.y, e.y)) > 0.5f && z < 32f;
                bool paved = !wall && Mathf.Abs(x) > YardHalf && z < 30f, chip = Mathf.Abs(x) < 7f && U(i * 7 + j * 131, 3) > 0.7f;
                float green = z > 30f ? Mathf.Clamp01((z - 30f) * 0.1f) : 0f, tone = Mathf.Round((0.86f + 0.16f * U(i * 211 + j, 21) + 0.1f * KitNoise.Noise(x * 0.4f, z * 0.4f, 8)) * 16f) / 16f, wet = a.y < 0.25f && !wall ? 0.6f : 1f;
                var col = wall ? new Color(0.62f, 0.6f, 0.54f) : paved ? new Color(0.58f, 0.55f, 0.48f) : chip ? new Color(0.62f, 0.5f, 0.34f) : new Color(0.45f, 0.39f, 0.3f);
                col = Color.Lerp(col, new Color(0.32f, 0.38f, 0.2f), Mathf.Round(green * 5f) / 5f);
                var s = Skin($"earth {col.r * tone * wet:0.000} {col.g * tone * wet:0.000}", new Color(col.r * tone * wet, col.g * tone * wet, col.b * tone * wet), 0.05f);
                var n = Vector3.Cross(e - a, b - a);
                if (n.sqrMagnitude < 1e-9f) n = Vector3.up;
                n = n.normalized;
                s.Face(a, b, c, n, n, n);
                s.Face(a, c, e, n, n, n);
            }
    }

    void Sea(SlipLaunch launch, float t, SlipLaunch.Pose pose)
    {
        var s = Skin("water", new Color(0.1f, 0.2f, 0.215f), 0.9f);
        var shore = new Vector3(0f, 0f, launch != null ? launch.Shore.z - 5f : -20f);
        float since = launch != null ? t - launch.WetAt : -1f;
        float Rise(Vector3 p)
        {
            if (since <= 0f) return 0f;
            float far = (p - shore).magnitude, high = 0f;
            for (int k = 0; k < 4; k++)
            {
                var (out_, tall) = SlipLaunch.Ring(since, k);
                float off = (far - out_) / 1.5f;
                high += tall * (float)Math.Exp(-off * off);
            }
            return high;
        }
        void Quad(float x0, float x1, float z0, float z1)
        {
            Vector3 P(float x, float z) => new(x, Rise(new Vector3(x, 0f, z)), z);
            Vector3 a = P(x0, z0), b = P(x1, z0), c = P(x1, z1), e = P(x0, z1), n = Vector3.Cross(e - a, b - a).normalized;
            if (launch != null)
            {
                var local = Quaternion.Inverse(pose.Turn) * (new Vector3((x0 + x1) * 0.5f, 0f, (z0 + z1) * 0.5f) - pose.at);
                if (Mathf.Abs(local.z) < 13.8f && local.y < 0f && local.y > HullPlan.BottomAt(ShipPlan.Lines, local.z) && Mathf.Abs(local.x) < HullPlan.HalfWidthAt(ShipPlan.Lines, local.z, local.y) - 0.4f) return;
            }
            s.Face(a, b, c, n, n, n);
            s.Face(a, c, e, n, n, n);
        }
        const float near = 0.8f;
        for (float x = -44f; x < 44f; x += near)
            for (float z = -78f; z < -10f; z += near) Quad(x, x + near, z, z + near);
        foreach (var (x0, x1, z0, z1) in new[] { (-1450f, 1450f, -1450f, -78f), (-1450f, -44f, -78f, -10f), (44f, 1450f, -78f, -10f) }) Quad(x0, x1, z0, z1);
        foreach (var _ in s.vertices) s.own.Add(new Vector2(9f, 0f));
        if (since <= 0f) return;
        var foam = Skin("foam", new Color(0.78f, 0.83f, 0.82f), 0.1f, true);
        void Fleck(Vector3 p, float size, float a)
        {
            for (int i = 0; i < 6; i++)
            {
                Vector3 b = p + new Vector3(Mathf.Cos(a + 1.05f * i) * size, 0f, Mathf.Sin(a + 1.05f * i) * size), c = p + new Vector3(Mathf.Cos(a + 1.05f * (i + 1)) * size, 0f, Mathf.Sin(a + 1.05f * (i + 1)) * size);
                foam.Face(p, b, c, Vector3.up, Vector3.up, Vector3.up);
            }
        }
        for (int k = 0; k < 7800; k++)
        {
            float born = launch.WetAt + 22f * U(k, 1) * U(k, 1), age = t - born;
            if (age < 0f || age > 3f + 7f * U(k, 2)) continue;
            var was = launch.At(born);
            float side = k % 2 == 0 ? -1f : 1f, z = Mathf.Lerp(-13.8f, 13.6f, U(k, 3) * U(k, 3)), y = -(was.at.y) / Mathf.Max(0.5f, (was.Turn * Vector3.up).y) - z * (float)Math.Tan(-was.pitch * Mathf.Deg2Rad);
            if (y < HullPlan.BottomAt(ShipPlan.Lines, z) || was.speed < 0.25f) continue;
            float half = HullPlan.HalfWidthAt(ShipPlan.Lines, z, Mathf.Min(y, -0.05f)), spread = 0.15f + age * (0.9f + 0.7f * U(k, 4)) * Mathf.Min(1.5f, was.speed * 0.4f);
            var p = was.at + was.Turn * new Vector3(side * (half + spread), y, z);
            p.y = Rise(p) + 0.03f + 0.55f * was.speed * 0.3f * U(k, 7) * Mathf.Max(0f, 0.7f - age);
            if (p.z > launch.Shore.z + 0.3f || lie.Ground(p.z) > 0f) continue;
            Fleck(p, (0.03f + 0.1f * U(k, 5) * U(k, 5)) * Mathf.Clamp01(was.speed * 0.6f) * Mathf.Clamp01(1.4f - age / 9f), 6.3f * U(k, 6));
        }
        for (int ring = 0; ring < 4; ring++)
        {
            var (out_, tall) = SlipLaunch.Ring(since, ring);
            if (tall < 0.05f) continue;
            for (int k = 0; k < 900; k++)
            {
                float a = Mathf.PI * (1f + U(k + ring * 1000, 8)), far = out_ + 0.5f + 1.1f * U(k + ring * 1000, 9);
                var p = shore + new Vector3(Mathf.Cos(a) * far, 0f, Mathf.Sin(a) * far);
                if (p.z > -14f || U(k + ring * 1000, 10) > tall * 3.2f) continue;
                p.y = Rise(p) + 0.03f;
                Fleck(p, 0.03f + 0.1f * U(k, 11) * tall * 2.4f, 6.3f * U(k, 12));
            }
        }
    }

    void Town()
    {
        var w = new ShipWright("the houses behind");
        foreach (var (x, z, turn, wide, deep, high) in new[] { (-27f, 9f, 88f, 9f, 6f, 3f), (-28f, -4f, 93f, 8f, 5.5f, 2.8f), (21f, 5f, -86f, 10f, 6.5f, 3.2f), (-9f, 37f, 8f, 9f, 6f, 3f), (8f, 40f, -6f, 11f, 6.5f, 3.4f), (24f, 30f, -40f, 9f, 6f, 3f), (-26f, 28f, 40f, 10f, 6f, 3.2f), (-6f, 58f, 5f, 12f, 7f, 3.4f), (18f, 56f, -12f, 10f, 6f, 3f) })
        {
            var q = Quaternion.Euler(0f, turn, 0f);
            float y = High(x, z) - 0.2f;
            Vector3 P(float px, float py, float pz) => new Vector3(x, y, z) + q * new Vector3(px, py, pz);
            w.Box(CityLooks.Limewash, P(0f, high * 0.5f, 0f), new Vector3(wide, high, deep), q);
            foreach (float s in new[] { -1f, 1f })
            {
                w.Flat(CityLooks.OldThatch, P(-wide * 0.55f, high - 0.35f, s * deep * 0.64f), P(wide * 0.55f, high - 0.35f, s * deep * 0.64f), P(wide * 0.55f, high + deep * 0.55f, 0f), P(-wide * 0.55f, high + deep * 0.55f, 0f), Vector3.up + q * Vector3.forward * s);
                w.Flat(CityLooks.Limewash, P(s * wide * 0.5f, high, -deep * 0.5f), P(s * wide * 0.5f, high, deep * 0.5f), P(s * wide * 0.5f, high + deep * 0.52f, 0f), P(s * wide * 0.5f, high + deep * 0.52f, 0f), q * Vector3.right * s);
            }
            w.Box(CityLooks.ShipOakDark, P(0f, 1f, -deep * 0.5f), new Vector3(1f, 2f, 0.1f), q);
        }
        Lay(w.r, Vector3.zero, Quaternion.identity, false);
    }

    void Person(Vector3 foot, float facing, SlipDeed deed)
    {
        var pose = deed switch { SlipDeed.Work => PlacePose.Work, SlipDeed.Carry => PlacePose.Carry, SlipDeed.Reach => PlacePose.Reach, SlipDeed.Sit => PlacePose.Sit, SlipDeed.Give => PlacePose.Give, SlipDeed.Wave => PlacePose.Wave, _ => PlacePose.Stand };
        people.Add(new PlacePerson(foot, facing, pose, people.Count + 1, 1.62f + 0.04f * (people.Count * 3 % 5), null, people.Count == 0));
    }

    void Peopled()
    {
        var made = new PersonSkins();
        foreach (var p in people) PersonBody.Drawn(p, made);
        foreach (var (look, k) in made.all) Skin(look, k.colour, 0.15f, true).Laid(k.vertices, k.normals, k.triangles);
    }
}
