// The raft on her sea for the bench (#1656): the game's own raft and dressing (RaftMade) posed on a sea of a few waves, with a stand-in sea's surface, people (the bench's one person, Body), fish that live under her, rain, spray and a far island, from an eye given in her own frame or the world's; its spec a JSON file, written as the raw meshes and facts raft.mjs draws. Stand-ins, no game code: the waves, the people, the fish, the rain, the island.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using UnityEngine;

public static class RaftScene
{
    sealed class Wave
    {
        public float way, length, high, phase;
    }

    static JsonElement spec;

    static float F(string name, float otherwise) => spec.TryGetProperty(name, out var v) ? v.GetSingle() : otherwise;

    static bool B(string name) => spec.TryGetProperty(name, out var v) && v.GetBoolean();

    static Vector3 V(JsonElement v) => new(v[0].GetSingle(), v[1].GetSingle(), v[2].GetSingle());

    static Vector3 V(JsonElement from, string name, Vector3 otherwise) => from.TryGetProperty(name, out var v) ? V(v) : otherwise;

    static readonly List<Wave> waves = new();
    static Vector4 ridge;
    static float ridgeSteep;

    static float Calm(float x, float z)
    {
        float h = 0f;
        foreach (var w in waves)
        {
            float a = w.way * Mathf.Deg2Rad, k = 2f * Mathf.PI / w.length, p = (x * Mathf.Sin(a) + z * Mathf.Cos(a)) * k + w.phase;
            h += w.high * (Mathf.Sin(p) + 0.18f * Mathf.Sin(2f * p + 1.4f));
        }
        return h;
    }

    static float Ridge(float x, float z)
    {
        if (ridge.w <= 0f) return 0f;
        float a = ridge.x * Mathf.Deg2Rad, along = x * Mathf.Sin(a) + z * Mathf.Cos(a) - ridge.y, across = x * Mathf.Cos(a) - z * Mathf.Sin(a);
        along += 0.16f * Mathf.Sin(across * 1.7f) + 0.09f * Mathf.Sin(across * 4.1f + 1f);
        float wide = along < 0f ? ridge.z / ridgeSteep : ridge.z;
        return ridge.w * MathF.Exp(-along * along / (wide * wide)) * MathF.Exp(-across * across / 26f);
    }

    static float Height(float x, float z) => Calm(x, z) + Ridge(x, z);

    static Vector3 Facing(float x, float z, float step) => new Vector3(Height(x - step, z) - Height(x + step, z), 2f * step, Height(x, z - step) - Height(x, z + step)).normalized;

    static RaftDressed Dressed(JsonElement r)
    {
        spec = r;
        var d = RaftDressed.After((int)F("steps", 8f), F("days", 12f));
        d.matDays = F("matDays", d.daysAfloat * 0.6f);
        d.cargo = F("cargo", 1f);
        d.blindDown = B("blind");
        d.boom = F("boom", 75f);
        d.fill = F("fill", 0.75f);
        d.helm = F("helm", 0f);
        d.mark = (int)F("mark", 0f);
        d.seaOverDeck = F("over", -1f);
        d.waterline = RaftSea.Waterline(F("carried", 160f));
        return d;
    }

    public static int Made(string folder, string specFile)
    {
        spec = JsonDocument.Parse(File.ReadAllText(specFile)).RootElement;
        var all = spec;
        foreach (var w in all.GetProperty("waves").EnumerateArray()) waves.Add(new Wave { way = w[0].GetSingle(), length = w[1].GetSingle(), high = w[2].GetSingle(), phase = w[3].GetSingle() });
        if (all.TryGetProperty("ridge", out var given)) ridge = new Vector4(given[0].GetSingle(), given[1].GetSingle(), given[2].GetSingle(), given[3].GetSingle());
        ridgeSteep = F("ridgeSteep", 1.6f);
        float rides = F("rides", 1f), lift = F("lift", 0f), sun = F("sunFrom", 0f);
        var dressed = Dressed(all.GetProperty("raft"));
        spec = all;
        var raft = RaftMade.Build(dressed);
        int triangles = raft.Triangles;
        var parts = raft.skins.ToDictionary(k => k.Key, k => k.Value.Triangles);
        float level = 0f, tx = 0f, tz = 0f, n = 0f, sx = 0f, sz = 0f;
        for (float x = -1.1f; x <= 1.11f; x += 0.55f)
            for (float z = -1.8f; z <= 1.81f; z += 0.6f)
            {
                float h = Calm(x, z);
                level += h; n++; tx += h * x; tz += h * z; sx += x * x; sz += z * z;
            }
        var up = new Vector3(-tx / sx * rides, 1f, -tz / sz * rides).normalized;
        var turn = Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(F("pitch", 0f), 0f, F("roll", 0f));
        var stands = new Vector3(0f, level / n * rides + lift, 0f) - turn * new Vector3(0f, dressed.waterline, 0f);
        Vector3 W(Vector3 p) => turn * p + stands;
        var things = new RaftSkins();
        things.Take(raft.Turned(turn, stands));
        var others = new RaftSkins();
        var crew = new PersonSkins();
        if (all.TryGetProperty("people", out var people))
            foreach (var p in people.EnumerateArray())
            {
                bool swims = p.TryGetProperty("swims", out var sw) && sw.GetBoolean();
                float G(string name, float o) => p.TryGetProperty(name, out var v) ? v.GetSingle() : o;
                int dye = (int)G("dye", 0f);
                var who = new PersonBody
                {
                    hips = V(p, "hips", Vector3.zero), handLeft = V(p, "left", Vector3.zero), handRight = V(p, "right", Vector3.zero), footLeft = V(p, "footLeft", Vector3.zero), footRight = V(p, "footRight", Vector3.zero),
                    yaw = G("yaw", 0f), lean = G("lean", 0f), headYaw = G("headYaw", 0f), headPitch = G("headPitch", 0f), number = dye, cloth = KitPalette.Dye(dye), wrap = Linen, own = p.TryGetProperty("own", out var o1) && o1.GetBoolean(), hat = !p.TryGetProperty("bare", out var b1) || !b1.GetBoolean(),
                };
                var body = who.Build();
                Shaded(who, W);
                foreach (var (look, skin) in body.all)
                {
                    var into = crew.Of(look, skin.colour);
                    int first = into.vertices.Count;
                    into.vertices.AddRange(skin.vertices.Select(v => swims ? v : W(v)));
                    into.normals.AddRange(skin.normals.Select(n => swims ? n : turn * n));
                    into.triangles.AddRange(skin.triangles.Select(t => t + first));
                }
            }
        Fish(others, dressed, (int)F("fish", -1f), stands);
        bool frame = !B("world");
        Vector3 eye = V(all, "eye", Vector3.zero), at = V(all, "at", Vector3.zero);
        if (frame) { eye = W(eye); at = W(at); }
        if (B("onSea")) eye.y += Height(eye.x, eye.z);
        Drops(others, eye, at, W, turn);
        Isle(others, F("isle", -1f));
        var plains = new List<(string look, PartsMesh.Piece piece)>();
        var sea = B("noSea") ? new PartsMesh.Piece() : Sea(eye, F("foam", 0.12f));

        Directory.CreateDirectory(folder);
        using var vertices = new BinaryWriter(File.Create(Path.Combine(folder, "vertices.bin")));
        using var indices = new BinaryWriter(File.Create(Path.Combine(folder, "triangles.bin")));
        int vertexAt = 0, indexAt = 0;
        object Put(string look, PartsMesh.Piece p, string paint, Color c, bool painted, float smooth, bool both)
        {
            for (int i = 0; i < p.vertices.Count; i++)
                foreach (float v in new[] { p.vertices[i].x, p.vertices[i].y, p.vertices[i].z, p.normals[i].x, p.normals[i].y, p.normals[i].z, p.uvs[i].x, p.uvs[i].y }) vertices.Write(v);
            foreach (int i in p.triangles) indices.Write(i + vertexAt);
            var said = new { look, paint, painting = painted ? KitMesh.Outdoors(look) is CityLooks.Plait or CityLooks.OldPlait or CityLooks.WornMat or CityLooks.DeckMat ? "plait" : KitPaintings.Of(look)?.name ?? "" : "none", colour = new[] { c.r, c.g, c.b }, first = indexAt, count = p.triangles.Count, smoothness = smooth, twoSided = both };
            vertexAt += p.vertices.Count;
            indexAt += p.triangles.Count;
            return said;
        }
        var skins = new List<object>();
        foreach (var (look, p) in things.skins)
        {
            if (look is CityLooks.Plait or CityLooks.OldPlait or CityLooks.WornMat or CityLooks.DeckMat) for (int i = 0; i < p.uvs.Count; i++) p.uvs[i] /= 0.34f;
            skins.Add(Put(look, p, KitMesh.PaintOf(look), KitMesh.ColourOf(look), true, look is CityLooks.WetLog ? 0.62f : look is CityLooks.SeaWeed ? 0.5f : look is CityLooks.BlackGlass ? 0.93f : -1f, RaftSkins.SeenFromBothSides.Contains(look)));
        }
        foreach (var (look, p) in others.skins)
        {
            skins.Add(Put(look, p, "", Extra[look], false, look.StartsWith("fish") ? 0.6f : 0.05f, true));
        }
        foreach (var (look, skin) in crew.all)
        {
            var p = new PartsMesh.Piece();
            for (int i = 0; i < skin.vertices.Count; i++) RaftSkins.Vertex(p, skin.vertices[i], skin.normals[i], Vector2.zero);
            p.triangles.AddRange(skin.triangles);
            skins.Add(Put(look, p, "", skin.colour, false, 0.2f, true));
        }
        var water = Put("water", sea, "", Color.white, false, 0.9f, true);
        using (var plait = new BinaryWriter(File.Create(Path.Combine(folder, "plait.rgb"))))
            foreach (var c in Paint.Plait().pixels)
                foreach (float v in new[] { c.r, c.g, c.b }) plait.Write((byte)Mathf.RoundToInt(Mathf.Clamp01(v) * 255f));
        var paintings = new Dictionary<string, object>();
        foreach (var painting in things.skins.Keys.Select(KitPaintings.Of).Where(p => p != null).Distinct())
        {
            File.WriteAllBytes(Path.Combine(folder, painting.name + ".rgb"), painting.Pixels().SelectMany(c => new[] { c.r, c.g, c.b }).Select(f => (byte)Mathf.RoundToInt(Mathf.Clamp01(f) * 255f)).ToArray());
            paintings[painting.name] = new { file = painting.name + ".rgb", painting.width, painting.height };
        }
        var lamp = W(RaftMade.LampAt);
        float[] A(Vector3 v) => new[] { v.x, v.y, v.z };
        ShadesLaid.Said(folder);
        File.WriteAllText(Path.Combine(folder, "raft.json"), JsonSerializer.Serialize(new
        {
            triangles, parts, paintings, skins, water, eye = A(eye), at = A(at), lamp = dressed.Has(RaftStep.Lamp) ? A(lamp) : null, up = A(turn * Vector3.up),
            under = eye.y < Height(eye.x, eye.z), waterline = dressed.waterline, plait = new { width = Paint.Plait().width, height = Paint.Plait().height },
            weed = RaftSea.Weed(dressed.daysAfloat), fish = RaftSea.FishBeneath(dressed.daysAfloat, 40f, 0f),
        }));
        return 0;
    }

    static void Shaded(PersonBody who, Func<Vector3, Vector3> W)
    {
        var ahead = Quaternion.Euler(0f, who.yaw, 0f) * Vector3.forward;
        Vector3 Knee(Vector3 foot)
        {
            var way = foot - who.hips;
            float off = Mathf.Sqrt(Mathf.Max(0f, PersonBody.Thigh * PersonBody.Thigh - way.sqrMagnitude * 0.25f));
            return who.hips + way * 0.5f + (ahead * 0.5f + Vector3.up).normalized * off;
        }
        ShadesLaid.Body(0, W(who.hips), W(who.Eyes), W(Knee(who.footLeft)), W(who.footLeft), W(Knee(who.footRight)), W(who.footRight), 1f);
    }

    static readonly Color Linen = new(0.74f, 0.69f, 0.58f);

    static readonly Dictionary<string, Color> Extra = new()
    {
        { "fish silver", new Color(0.45f, 0.5f, 0.52f) }, { "fish back", new Color(0.1f, 0.24f, 0.3f) }, { "fish gold", new Color(0.5f, 0.46f, 0.26f) }, { "fish stripe", new Color(0.08f, 0.1f, 0.14f) },
        { "rain", new Color(0.62f, 0.68f, 0.72f) }, { "spray", new Color(0.88f, 0.93f, 0.95f) }, { "isle", new Color(0.16f, 0.24f, 0.13f) }, { "isle rock", new Color(0.3f, 0.27f, 0.22f) }, { "isle sand", new Color(0.62f, 0.55f, 0.4f) },
    };

    static PartsMesh.Piece Sea(Vector3 eye, float foam)
    {
        var p = new PartsMesh.Piece();
        foreach (var (from, to, step) in new[] { (0f, 9f, 0.05f), (8.9f, 40f, 0.2f), (39f, 260f, 1.3f), (255f, 4200f, 22f) })
        {
            float ox = step < 0.1f ? 0f : eye.x, oz = step < 0.1f ? 0f : eye.z;
            int n = Mathf.CeilToInt(to / step), ci = Mathf.RoundToInt(ox / step), cj = Mathf.RoundToInt(oz / step), size = 2 * n + 2;
            var at = new Vector3[size * size];
            var facing = new Vector3[size * size];
            var white = new float[size * size];
            float low = step > 0.1f ? step * 0.02f : 0f;
            System.Threading.Tasks.Parallel.For(0, size, i =>
            {
                for (int j = 0; j < size; j++)
                {
                    float x = (ci + i - n) * step, z = (cj + j - n) * step, d = Mathf.Sqrt((x - ox) * (x - ox) + (z - oz) * (z - oz));
                    if (d > to + step * 2f) continue;
                    float swell = Mathf.Clamp01(1.3f - d / 900f), h = step > 10f ? -0.4f : Height(x, z) * swell;
                    at[i * size + j] = new Vector3(x, h - low, z);
                    facing[i * size + j] = step > 10f ? Vector3.up : Vector3.Lerp(Vector3.up, Facing(x, z, Mathf.Max(step, 0.06f)), swell).normalized;
                    float r = Ridge(x, z);
                    white[i * size + j] = Mathf.Clamp01((h - 0.42f) * 0.9f * foam * 8f) * 0.6f + (ridge.w > 0f ? Mathf.Clamp01(r / ridge.w * 1.5f - 0.45f) * 0.95f : 0f);
                }
            });
            var known = new int[size * size];
            Array.Fill(known, -1);
            int Of(int i, int j)
            {
                int k = i * size + j;
                if (known[k] < 0) known[k] = RaftSkins.Vertex(p, at[k], facing[k], new Vector2(white[k], 0f));
                return known[k];
            }
            for (int i = 0; i + 1 < size; i++)
                for (int j = 0; j + 1 < size; j++)
                {
                    float x = (ci + i - n + 0.5f) * step - ox, z = (cj + j - n + 0.5f) * step - oz, d = Mathf.Sqrt(x * x + z * z);
                    if (d < from - step || d > to) continue;
                    if (step is > 0.1f and < 10f)
                    {
                        float wx = (ci + i - n + 0.5f) * step, wz = (cj + j - n + 0.5f) * step;
                        if (step < 1f ? wx * wx + wz * wz < 8.8f * 8.8f : false) continue;
                    }
                    int a = Of(i, j), b = Of(i + 1, j), c = Of(i + 1, j + 1), e = Of(i, j + 1);
                    p.triangles.AddRange(new[] { a, e, c, a, c, b });
                }
        }
        return p;
    }

    static float U(int i, int k) => Seeded.Unit(5151, i, k);

    static void Fish(RaftSkins s, RaftDressed d, int asked, Vector3 raft)
    {
        int count = asked >= 0 ? asked : RaftSea.FishBeneath(d.daysAfloat, 40f, d.seaOverDeck);
        for (int i = 0; i < count; i++)
        {
            bool big = i % 4 == 1;
            float size = big ? 0.75f + 0.25f * U(i, 1) : 0.24f + 0.1f * U(i, 2), deep = big ? 1.1f + 0.7f * U(i, 3) : 0.5f + 0.6f * U(i, 3);
            var at = new Vector3((U(i, 4) - 0.5f) * (big ? 3.6f : 2.1f), -deep, (U(i, 5) - 0.5f) * 3.6f + (big ? 0.6f : 0f));
            One(s, at, 18f * (U(i, 6) - 0.5f) + (i % 7 == 3 ? 160f : 0f), size, big, i);
        }
        if (!B("shoal")) return;
        for (int i = 0; i < 70; i++) One(s, new Vector3(3.5f + 2.6f * U(i, 7) + 0.4f * Mathf.Sin(i), -2.6f - 1.5f * U(i, 8), 3f + 4.5f * U(i, 9)), -60f + 14f * U(i, 10), 0.16f, false, i);
    }

    static void One(RaftSkins s, Vector3 at, float yaw, float size, bool big, int key)
    {
        var turn = Quaternion.Euler(4f * (U(key, 11) - 0.5f), yaw, 0f);
        const int around = 16;
        var line = new (float z, float high, float wide)[] { (0.5f, 0.01f, 0.01f), (0.47f, 0.045f, 0.03f), (0.41f, big ? 0.082f : 0.085f, 0.05f), (0.3f, big ? 0.1f : 0.14f, 0.064f), (0.12f, big ? 0.1f : 0.165f, 0.068f), (-0.08f, big ? 0.085f : 0.14f, 0.058f), (-0.25f, 0.06f, 0.036f), (-0.38f, 0.026f, 0.014f), (-0.43f, 0.03f, 0.008f) };
        float Bend(float z) => 0.05f * Mathf.Sin(z * 5f + key * 1.7f) * (0.5f - z);
        Vector3 On(int k, float a) => at + turn * (new Vector3(Mathf.Cos(a) * line[k].wide + Bend(line[k].z), Mathf.Sin(a) * line[k].high, line[k].z) * size);
        Vector3 Way(float a) => turn * new Vector3(Mathf.Cos(a), Mathf.Sin(a) * 0.55f, 0f).normalized;
        for (int k = 0; k + 1 < line.Length; k++)
            for (int j = 0; j < around; j++)
            {
                float a0 = 2f * Mathf.PI * j / around, a1 = 2f * Mathf.PI * (j + 1) / around, m = (a0 + a1) * 0.5f;
                string look = Mathf.Sin(m) > 0.35f ? "fish back" : !big && k % 3 == 1 ? "fish stripe" : big ? "fish gold" : "fish silver";
                var p = s.Of(look);
                int q0 = RaftSkins.Vertex(p, On(k, a0), Way(a0), Vector2.zero), q1 = RaftSkins.Vertex(p, On(k, a1), Way(a1), Vector2.zero), q2 = RaftSkins.Vertex(p, On(k + 1, a1), Way(a1), Vector2.zero), q3 = RaftSkins.Vertex(p, On(k + 1, a0), Way(a0), Vector2.zero);
                p.triangles.AddRange(new[] { q0, q1, q2, q0, q2, q3 });
            }
        Vector3 L(float y, float z) => at + turn * (new Vector3(Bend(z), y, z) * size);
        var side = turn * Vector3.right;
        s.Triangle(big ? "fish gold" : "fish back", L(0f, -0.38f), L(0.17f, -0.62f), L(0.02f, -0.5f), side);
        s.Triangle(big ? "fish gold" : "fish back", L(0f, -0.38f), L(-0.17f, -0.62f), L(-0.02f, -0.5f), side);
        s.Triangle("fish back", L(0.09f, 0.28f), L(big ? 0.2f : 0.24f, 0.08f), L(0.08f, -0.24f), side);
    }

    static void Drops(RaftSkins s, Vector3 eye, Vector3 at, Func<Vector3, Vector3> world, Quaternion turn)
    {
        int rain = (int)F("rain", 0f);
        var look = (at - eye).normalized;
        var right = Vector3.Cross(Vector3.up, look).normalized;
        var fall = new Vector3(0.22f, -1f, -0.1f).normalized;
        for (int i = 0; i < rain; i++)
        {
            float far = 2.6f + 13f * Mathf.Pow(U(i, 20), 0.7f);
            var p = eye + look * far + right * ((U(i, 21) - 0.5f) * far * 2.6f) + Vector3.up * ((U(i, 22) - 0.45f) * far * 1.6f);
            var own = Quaternion.Inverse(turn) * (p - world(Vector3.zero));
            if (own.x > -1.5f && own.x < -0.5f && own.z > -2.05f && own.z < -0.2f && own.y < 1.65f || p.y < Height(p.x, p.z)) continue;
            var side = Vector3.Cross(fall, (p - eye).normalized).normalized * (0.0007f + 0.00026f * far);
            var end = p + fall * (0.2f + 0.2f * U(i, 23));
            s.Triangle("rain", p - side, p + side, end + side, -look);
            s.Triangle("rain", p - side, end + side, end - side, -look);
        }
        for (int i = 0; i < rain / 18; i++)
        {
            float z = Mathf.Lerp(RaftSteps.HutAft, RaftSteps.HutFore, U(i, 24)), y = Mathf.Lerp(0.05f, RaftSteps.EavesHigh - 0.05f, U(i, 25));
            var p = world(new Vector3(i % 2 == 0 ? -RaftSteps.HutIn + 0.03f : -RaftSteps.HutOut - 0.03f, y, z));
            s.Triangle("rain", p - right * 0.0014f, p + right * 0.0014f, p + Vector3.up * 0.03f, -look);
        }
        int spray = (int)F("spray", 0f);
        if (spray == 0) return;
        var from = V(spec, "sprayFrom", new Vector3(0f, 0.2f, 1.9f));
        for (int i = 0; i < spray; i++)
        {
            float t = Mathf.Pow(U(i, 30), 1.6f), size = 0.003f + 0.014f * Mathf.Pow(U(i, 31), 4f);
            var p = world(from + new Vector3((U(i, 32) - 0.5f) * 2.9f, t * 1.15f, -(0.1f + 1.6f * t) * U(i, 33) + 0.35f * (U(i, 34) - 0.5f)));
            for (int k = 0; k < 4; k++)
            {
                var a = Quaternion.Euler(0f, 90f * k + 40f * i, 0f);
                s.Triangle("spray", p + a * Vector3.forward * size, p + a * Vector3.right * size, p + Vector3.up * size * 1.3f, a * new Vector3(1f, 0.8f, 1f));
                s.Triangle("spray", p + a * Vector3.forward * size, p + a * Vector3.right * size, p - Vector3.up * size * 1.3f, a * new Vector3(1f, -0.8f, 1f));
            }
        }
    }

    static void Isle(RaftSkins s, float way)
    {
        if (way < 0f) return;
        float far = F("isleFar", 1700f), a = way * Mathf.Deg2Rad;
        var middle = new Vector3(Mathf.Sin(a) * far, -3f, Mathf.Cos(a) * far);
        const int n = 90;
        float size = far * 0.26f;
        float H(float u, float v)
        {
            float r = Mathf.Sqrt(u * u + v * v), top = MathF.Exp(-((u - 0.18f) * (u - 0.18f) + v * v) * 9f) + 0.55f * MathF.Exp(-((u + 0.35f) * (u + 0.35f) + v * v) * 14f);
            float rough = 0.035f * Mathf.Sin(u * 13f + v * 7f + 2f * Mathf.Sin(v * 5f)) + 0.018f * Mathf.Sin(u * 29f - v * 23f) + 0.012f * Mathf.Sin(u * 61f + v * 47f);
            return size * (0.34f * top * (1f + rough * 2.2f) + 0.012f * (1f + rough * 6f)) * Mathf.Clamp01((0.95f - r) * 5f) - (r > 0.8f ? 40f : 0f);
        }
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
            {
                Vector3 P(int x, int z) { float u = 2f * x / n - 1f, v = 2f * z / n - 1f; return middle + new Vector3(u * size, H(u, v), v * size); }
                Vector3 p0 = P(i, j), p1 = P(i + 1, j), p2 = P(i + 1, j + 1), p3 = P(i, j + 1);
                if (Mathf.Max(p0.y, p2.y) < 0.5f) continue;
                var normal = Vector3.Cross(p3 - p0, p1 - p0).normalized;
                float y = (p0.y + p2.y) * 0.5f;
                string look = y < 3f ? "isle sand" : normal.y < 0.72f ? "isle rock" : "isle";
                s.Triangle(look, p0, p1, p2, normal);
                s.Triangle(look, p0, p2, p3, normal);
            }
    }
}
