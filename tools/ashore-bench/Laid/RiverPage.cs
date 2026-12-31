// The valley's river as its page draws it (#1756, tools/river-page): `ashorelaid.dll river-page <folder> [<seed> <key> <east> <north>]` writes the valley's, or an ordinary island's round a place on it: the ground (its fine skin, the grid near it and a coarser one round), the water, the stones and wood, the plants with their leaves' pictures, the heights a foot stands on, the way a walker takes and its places, all from the game's own making.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

public static class RiverPage
{
    const float Foot = 0.5f, Round = 125f;
    static float Low = -100f, High = 300f, South = -320f, North = 300f;
    const int Main = 4;
    public static bool Great;

    static bool Inside(Vector3 p, float more = 0f) => p.x > Low - more && p.x < High + more && p.z > South - more && p.z < North + more;

    static short Short(float v) => (short)Mathf.Clamp(Mathf.RoundToInt(v), short.MinValue, short.MaxValue);

    static byte Byte(float v) => (byte)Mathf.Clamp(Mathf.RoundToInt(v * 255f), 0, 255);

    static sbyte Signed(float v) => (sbyte)Mathf.Clamp(Mathf.RoundToInt(v * 127f), -127, 127);

    static IslandPlan Ordinary(int seed, int key, Vector2 at)
    {
        var source = MadeIslands.Use();
        source.rivered = true;
        IslandWorld.Current.GreatFalls = IslandWorld.Current.TornFalls = Great;
        var placed = source.PlacedIn(seed).First(p => p.key == key);
        (Low, High, South, North) = (at.x - Round, at.x + Round, at.y - Round, at.y + Round);
        IslandPlantsSwitch.On = true;
        source.Only = key;
        var found = new List<IslandPlan>();
        source.In(seed, placed.i, placed.j, found);
        foreach (var course in ((RiverGround)found[0].made).land.courses)
            Console.WriteLine($"{course.name}, {course.Length:0} m, head {course.steps[0].at}, falls {string.Join(" ", course.falls.Select(f => $"{f.at} {f.High:0.0} m"))}, mouth {course.steps[^1].at}");
        return found[0];
    }

    static void RoundTheFall(GreatFall great)
    {
        Vector2 low = Vector2.one * 1e9f, high = -low;
        for (int k = Mathf.Max(great.fall.lip - 110, 0); k < great.course.steps.Length; k += 4) (low, high) = (Vector2.Min(low, great.course.steps[k].at), Vector2.Max(high, great.course.steps[k].at));
        (Low, High, South, North) = (Mathf.Floor(low.x - 52f), Mathf.Ceil(high.x + 52f), Mathf.Floor(low.y - 40f), Mathf.Ceil(high.y + 30f));
    }

    static readonly (string name, Vector3 eye, Vector3 at)[] ByTheFall =
    {
        ("Before the fall", new(2f, 27f, 2.4f), new(0f, 0f, 6.2f)), ("The way in", new(16.6f, 13f, 3f), new(1f, -2f, 5f)), ("Behind the water", new(0.4f, -3.7f, 3.8f), new(-4f, 14f, 4.4f)), ("The dense stream", new(5.4f, -3.4f, 3.7f), new(-9f, -2f, 4.6f)), ("Out on the other side", new(-14.5f, 6f, 3.3f), new(3f, -1f, 5.5f)),
        ("From the rim", new(20.5f, 13f, 19.2f), new(-4f, 5f, 4f)), ("Over the lip", new(9.5f, -9f, 15.4f), new(-1f, 22f, 6f)),
    };

    static string PlacesByTheFall(GreatFall great)
    {
        Vector3 At(Vector3 v)
        {
            var p = great.Out(new Vector2(v.x, v.y));
            return new Vector3(p.x, great.fall.foot + v.z, p.y);
        }
        string Told(string name, Vector3 eye, Vector3 at) => $",{{\"name\":\"{name}\",\"eye\":{V(eye)},\"at\":{V(at)}}}";
        Vector3 Bank(float gone, float off, float up)
        {
            var s = great.course.At(great.fall.lip * RiverCourse.Every + gone);
            var p = s.at + new Vector2(-s.way.y, s.way.x) * (s.half * Mathf.Sign(off) + off);
            return new Vector3(p.x, Mathf.Max(great.Carved(p), s.level) + up, p.y);
        }
        float climbs = 0f, sea = great.course.Length - great.fall.lip * RiverCourse.Every;
        while (great.rim.Point(climbs).y > 40f) climbs += 0.5f;
        var ledge = great.Out(great.rim.Point(climbs) + great.rim.Out(climbs) * (great.Foot(climbs) + 1.6f));
        var (old, seat) = (great.old.On(0.05f, 0f) + Vector3.up * 0.25f, great.old.On(-0.9f, 2.2f) + Vector3.up * 1.65f);
        string landing = Told("Somebody's old fire", seat, old) + Told("The climb", new Vector3(ledge.x, great.LedgeAt(climbs) + 1.7f, ledge.y), At(new Vector3(3f, 2f, 7f))) + Told("Down the gorge", Bank(60f, 1.5f, 1.8f), At(new Vector3(0f, 0f, 7f))) + Told("The landing", Bank(sea - 34f, 2.5f, 1.9f), Bank(sea - 120f, 0.1f, 8f));
        return string.Join(",", ByTheFall.Select(p => $"{{\"name\":\"{p.name}\",\"eye\":{V(At(p.eye))},\"at\":{V(At(p.at))}}}")) + landing;
    }

    public static void Write(string folder, string[] other)
    {
        Directory.CreateDirectory(folder);
        CutLeaves.On = true;
        UnderfootLook.On = true;
        var world = new IslandWorld();
        ValleyIsleDress.HandIn(world, "unity/Assets/StreamingAssets/ValleyIsle", true);
        bool valley = other.Length == 0;
        var plan = valley ? world.Valley(1) : Ordinary(int.Parse(other[0]), int.Parse(other[1]), new Vector2(int.Parse(other[2]), int.Parse(other[3])));
        var great = RiverGround.In(plan.made).land.great;
        if (great != null) RoundTheFall(great);
        var island = new RaisedIsland(plan, 1);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        var g = RiverWhole.Of(island);
        var land = g.land;
        var ground = (RiverGround)plan.made;
        var json = new StringBuilder("{");
        using var into = new BinaryWriter(File.Create(Path.Combine(folder, "river.bin")));
        void Part(string name, Action write, string more = "")
        {
            long from = into.BaseStream.Position;
            write();
            while (into.BaseStream.Position % 4 != 0) into.Write((byte)0);
            json.Append(json.Length > 1 ? "," : "").Append($"\"{name}\":{{\"from\":{from},\"bytes\":{into.BaseStream.Position - from}{more}}}");
        }
        void Ints(List<int> of) => of.ForEach(k => into.Write((uint)k));

        void Even(float v, float parts) => into.Write(Mathf.Round(v * parts) / parts);

        var at = new List<(Vector3 p, Vector3 n, bool fine)>();
        var tris = new List<int>();
        var skin = island.Of<GroundStep.Made>().skin;
        var known = new Dictionary<int, int>();
        void Tri(int a, int b, int c, int key, Vector3[] verts, Vector3[] normals)
        {
            foreach (int k in new[] { a, b, c })
            {
                if (!known.TryGetValue(key + k, out int id))
                {
                    known[key + k] = id = at.Count;
                    at.Add((verts[k], normals[k], key == 0));
                }
                tris.Add(id);
            }
        }
        for (int t = 0; t < skin.tris.Length; t += 3)
            if (Inside(skin.verts[skin.tris[t]])) Tri(skin.tris[t], skin.tris[t + 1], skin.tris[t + 2], 0, skin.verts, skin.normals);
        int fineTo = tris.Count, n = island.n;
        const int Far = 4;
        bool Boxed(int i, int j) => Inside(island.verts[j / Far * Far * n + i / Far * Far], 60f);
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                int k = j * n + i;
                if (Boxed(i, j))
                {
                    if (skin.Holds(i, j) && Inside(new Vector3(island.verts[k].x + 2f, 0f, island.verts[k].z + 2f), -4f)) continue;
                    Tri(k, k + n, k + 1, 100000000, island.verts, island.normals);
                    Tri(k + 1, k + n, k + n + 1, 100000000, island.verts, island.normals);
                }
                else if (i % Far == 0 && j % Far == 0 && i + Far < n && j + Far < n)
                {
                    int e = k + Far, u = k + Far * n, d = u + Far;
                    if (Mathf.Max(Mathf.Max(island.heights[k], island.heights[e]), Mathf.Max(island.heights[u], island.heights[d])) < -9f) continue;
                    Tri(k, u, e, 100000000, island.verts, island.normals);
                    Tri(e, u, d, 100000000, island.verts, island.normals);
                }
            }
        Part("ground", () =>
        {
            foreach (var (p, normal, fine) in at)
            {
                var q = new Vector2(p.x, p.z);
                var here = land.At(q);
                var look = ground.UnderAt(q, out float sand);
                var c = !valley || Mathf.Abs(p.x) < 1296f ? ground.Look(look == MadeLook.Sea ? MadeLook.Beach : look, q).linear : Color.black;
                var open = ground.Open(q);
                float rocky = look == MadeLook.Cliff ? 1f : 0f, steep = 1f - normal.y;
                Even(p.x, 512f);
                Even(p.y, 512f);
                Even(p.z, 512f);
                foreach (float v in new[] { normal.x, normal.y, normal.z, 0f }) into.Write(Signed(v));
                foreach (float v in new[] { Mathf.Sqrt(c.r), Mathf.Sqrt(c.g), Mathf.Sqrt(c.b), Mathf.Max(rocky, land.Rocky(q, here)) }) into.Write(Byte(v));
                foreach (float v in new[] { open.x * 0.5f, open.y, Mathf.Clamp01(sand / 8f), fine ? 1f : 0f }) into.Write(Byte(v));
            }
        }, $",\"count\":{at.Count}");
        Part("groundTris", () => Ints(tris), $",\"count\":{tris.Count},\"fine\":{fineTo}");

        bool Ours(Vector3 p) => Inside(p);
        foreach (bool falls in new[] { false, true })
        {
            var pieces = g.all.water.Where(p => p.falls == falls && Ours(p.at[0])).ToList();
            var order = new List<int>();
            int from = 0;
            foreach (var p in pieces)
            {
                order.AddRange(p.tris.Select(t => t + from));
                from += p.at.Count;
            }
            Part(falls ? "falls" : "water", () =>
            {
                foreach (var p in pieces)
                    for (int k = 0; k < p.at.Count; k++)
                        foreach (float v in new[] { p.at[k].x, p.at[k].y, p.at[k].z, p.run[k].x, p.run[k].y % 977f, p.run[k].z, p.run[k].w, p.more[k].x, p.more[k].y, p.more[k].z, p.more[k].w, p.way[k].x, p.way[k].y, p.way[k].z, p.way[k].w }.Concat(great == null || falls ? Array.Empty<float>() : p.pool.Count > 0 ? new[] { p.pool[k].x, p.pool[k].y, p.pool[k].z, p.pool[k].w } : new float[4])) Even(v, 512f);
            }, $",\"count\":{from}");
            Part(falls ? "fallsTris" : "waterTris", () => Ints(order), $",\"count\":{order.Count}");
        }

        var lying = Enumerable.Range(0, 2).SelectMany(level => g.all.laid[level].Where(p => Ours(new Vector3(p.corner.x + 24f, 0f, p.corner.y + 24f)) && level == (great == null || (p.corner + new Vector2(24f, 24f) - great.fall.at).magnitude < 58f ? 0 : 1))).ToList();
        var lies = new List<int>();
        int began = 0;
        foreach (var p in lying)
        {
            lies.AddRange(p.tris.Select(t => t + began));
            began += p.at.Count;
        }
        Part("things", () =>
        {
            foreach (var p in lying)
                for (int k = 0; k < p.at.Count; k++)
                {
                    Even(p.at[k].x, 512f);
                    Even(p.at[k].y, 512f);
                    Even(p.at[k].z, 512f);
                    foreach (float v in new[] { p.normal[k].x, p.normal[k].y, p.normal[k].z, 0f }) into.Write(Signed(v));
                    if (great == null) foreach (float v in new[] { p.tint[k].x, p.tint[k].y, p.tint[k].z, p.tint[k].w }) Even(v, 512f);
                    else foreach (float v in new[] { p.tint[k].x, p.tint[k].y, p.tint[k].z, p.tint[k].w }) into.Write(BitConverter.HalfToUInt16Bits((Half)(Mathf.Round(v * 256f) / 256f)));
                    foreach (float v in new[] { p.more[k].x, p.more[k].y, p.more[k].z, p.more[k].w }) into.Write(BitConverter.HalfToUInt16Bits((Half)(great == null ? v : Mathf.Round(v * 128f) / 128f)));
                }
        }, $",\"count\":{began}");
        Part("thingsTris", () => Ints(lies), $",\"count\":{lies.Count}");

        var grown = new List<string>();
        var others = new List<int>();
        void Pictured(int file, Color[] of) => File.WriteAllBytes(Path.Combine(folder, $"leaves{file}.rgba"), of.SelectMany(c => new[] { Byte(Mathf.LinearToGammaSpace(Mathf.Clamp01(c.r))), Byte(Mathf.LinearToGammaSpace(Mathf.Clamp01(c.g))), Byte(Mathf.LinearToGammaSpace(Mathf.Clamp01(c.b))), Byte(c.a) }).ToArray());
        var stoods = g.stood.Select(s => (laid: s, off: plan.centre)).ToList();
        if (!valley && IslandPlantsStep.WholeLaid(island) is { } own) stoods.Add((own, Vector2.zero));
        for (int which = 0; which < stoods.Count; which++)
        {
            var off = stoods[which].off;
            var sheet = stoods[which].laid.sheet ?? IslandLeaves.Of(Biome).Value;
            foreach (int slot in stoods[which].laid.slots)
            {
                var kind = IslandPlantStand.KindOf(slot);
                var leafed = IslandPlantStand.LeafedOf(slot, sheet);
                var shapes = leafed ?? IslandPlantStand.ShapesOf(slot);
                var places = stoods[which].laid.patches.SelectMany(p => p.kinds.TryGetValue(slot, out var list) ? leafed != null ? IslandPlantStand.Leafed(slot, sheet, list) : list : new List<Matrix4x4>()).Where(m => Ours(new Vector3(m.m03 - off.x, 0f, m.m23 - off.y))).ToList();
                if (places.Count == 0) continue;
                string name = $"plant{grown.Count}";
                int picture = which;
                if (leafed == null && shapes[0].Cut)
                {
                    if (!others.Contains(shapes[0].cutSheet)) others.Add(shapes[0].cutSheet);
                    picture = stoods.Count + others.IndexOf(shapes[0].cutSheet);
                }
                var levels = new List<string>();
                for (int l = 0; l < 2; l++)
                {
                    var s = shapes[l];
                    var second = s.Second();
                    Part($"{name}v{l}", () =>
                    {
                        for (int k = 0; k < s.verts.Count; k++)
                        {
                            Even(s.verts[k].x, 2048f);
                            Even(s.verts[k].y, 2048f);
                            Even(s.verts[k].z, 2048f);
                            foreach (float v in new[] { s.normals[k].x, s.normals[k].y, s.normals[k].z, 0f }) into.Write(Signed(v));
                            foreach (float v in new[] { Mathf.Sqrt(Mathf.Clamp01(s.colors[k].r)), Mathf.Sqrt(Mathf.Clamp01(s.colors[k].g)), Mathf.Sqrt(Mathf.Clamp01(s.colors[k].b)), k < s.sway.Count ? Mathf.Clamp01(s.sway[k].x) : 0f }) into.Write(Byte(v));
                            Even(second[k].x, 4096f);
                            Even(second[k].y, 4096f);
                        }
                    });
                    Part($"{name}t{l}", () => Ints(s.tris));
                    levels.Add($"{{\"tris\":{s.tris.Count},\"cut\":{(s.Cut ? s.CutFrom : s.tris.Count)}}}");
                }
                Part($"{name}p", () =>
                {
                    foreach (var m in places)
                        foreach (float v in new[] { m.m00, m.m10, m.m20, m.m01, m.m11, m.m21, m.m02, m.m12, m.m22, m.m03 - off.x, m.m13, m.m23 - off.y }) Even(v, 1024f);
                });
                var to = IslandPlantShapes.LevelsOf(kind);
                grown.Add(FormattableString.Invariant($"{{\"kind\":\"{kind}\",\"count\":{places.Count},\"sheet\":{picture},\"levels\":[{string.Join(",", levels)}],\"whole\":{to.whole},\"far\":{to.far},\"shadow\":{(to.shadow ? "true" : "false")}}}"));
            }
            Pictured(which, IslandSprayPaint.Sheet(sheet)[0]);
        }

        for (int k = 0; k < others.Count; k++) Pictured(stoods.Count + k, SprayPaint.Sheet(others[k])[0]);

        int wide = (int)((High - Low) / Foot) + 1, tall = (int)((North - South) / Foot) + 1;
        var feet = new short[wide * tall];
        var wet = new short[wide * tall];
        var turf = new byte[wide * tall];
        GridRows.Each(tall, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                var p = new Vector2(Low + i * Foot, South + j * Foot);
                var here = land.At(p);
                float h = here.ground, over = here.level > -100f ? here.level : -20f;
                (feet[j * wide + i], wet[j * wide + i]) = (Short(h * 100f), Short(Mathf.Max(over, -20f) * 100f));
                var look = ground.UnderAt(p, out float sand);
                turf[j * wide + i] = Byte(look is MadeLook.Cliff or MadeLook.Beach or MadeLook.Sea || sand > 0f ? 0f : Mathf.Clamp01(1f - here.bare * 1.6f) * (here.Deep > -0.03f && here.level > -100f ? 0f : 1f));
            }
        });
        void Stood(Vector3 p, float round, float top)
        {
            for (int j = Mathf.CeilToInt((p.z - round - South) / Foot); j <= (p.z + round - South) / Foot; j++)
                for (int i = Mathf.CeilToInt((p.x - round - Low) / Foot); i <= (p.x + round - Low) / Foot; i++)
                    if (i >= 0 && j >= 0 && i < wide && j < tall) feet[j * wide + i] = (short)Math.Max(feet[j * wide + i], Short(top * 100f));
        }
        if (great != null) Part("below", () =>
        {
            for (int k = 0; k < feet.Length; k++)
            {
                var p = new Vector2(Low + k % wide * Foot, South + k / wide * Foot);
                if (great.UnderTheBed(p, out float along, out float beyond) && beyond >= 0f) feet[k] = Short(great.Floor(along, beyond) * 100f);
                if (!great.rim.Near(great.In(p), out along, out beyond) || beyond < -great.rim.Under(along) - 4f || beyond >= 0f) into.Write(short.MinValue);
                else into.Write(Short((great.Floor(along, Mathf.Max(beyond, great.Foot(along))) + 6f * Mathf.Max(great.Foot(along) - beyond, 0f)) * 100f));
            }
        });
        foreach (var s in g.things.stones)
            if (great != null && s.broken && s.size.x > 1.2f) Stood(s.at, s.size.x * 0.42f, s.at.y + s.size.y * 0.42f);
        foreach (var s in g.things.stones)
            if (s.stepping) Stood(s.at, 0.42f, s.level + 0.15f);
        foreach (var t in g.things.trunks)
            for (int k = 0; t.across && k <= 40; k++) Stood(Vector3.Lerp(t.from, t.to, k / 40f), 0.4f, Mathf.Lerp(t.from.y, t.to.y, k / 40f) + t.thick * 0.8f);
        Part("feet", () => { foreach (short v in feet) into.Write(v); }, FormattableString.Invariant($",\"wide\":{wide},\"tall\":{tall},\"low\":[{Low},{South}],\"step\":{Foot}"));
        Part("wet", () => { foreach (short v in wet) into.Write(v); });
        Part("turf", () => into.Write(turf));

        var walk = great != null ? Walked(great, land) : valley ? RiverWalk.Of(land, g.things, ValleyRiver.Mouth, ValleyRiver.End) : Within(land, g.things);
        json.Append(",\"way\":[").Append(string.Join(",", walk.way.Select(V))).Append(']');
        json.Append(FormattableString.Invariant($",\"walked\":{{\"metres\":{walk.length:0},\"minutes\":{walk.seconds / 60f:0.0}}}"));
        var stood = new List<string>();
        foreach (var (name, eye) in valley ? Places : great != null ? Array.Empty<(string, string)>() : Found(land))
        {
            var (e, to) = RiverLaid.Eye(eye, land);
            stood.Add($"{{\"name\":\"{name}\",\"eye\":{V(e)},\"at\":{V(to)}}}");
        }
        json.Append(",\"places\":[").Append(string.Join(",", stood)).Append(great != null ? PlacesByTheFall(great) : "").Append(']');
        if (great != null) json.Append(FormattableString.Invariant($",\"fall\":{{\"at\":{V(new Vector3(great.fall.at.x, great.fall.foot, great.fall.at.y))},\"way\":[{great.fall.way.x},{great.fall.way.y}],\"top\":{great.fall.top},\"half\":{great.fall.half},\"peat\":{TornFall.Peat(land.biome)}}}"));
        if (great != null) json.Append($",\"fire\":{{\"at\":{V(great.old.at)},\"laid\":{All(great.old.laid, t => $"[{V(t.from)},{V(t.to)}]")}}}");
        json.Append(Lives(g.things.life)).Append(Sounds(new RiverHeard(land, null)));
        json.Append(",\"plants\":[").Append(string.Join(",", grown)).Append("]}");
        File.WriteAllText(Path.Combine(folder, "river.json"), json.ToString());
        Console.WriteLine($"{at.Count} corners of ground, {tris.Count / 3} triangles; {lies.Count / 3} of stones and wood; {grown.Count} plants; {into.BaseStream.Length / 1048576f:0.0} MB");
    }

    static RiverWalk Walked(GreatFall great, RiverLand land)
    {
        var walk = new RiverWalk();
        foreach (var p in great.way)
        {
            bool under = great.Stands(p, great.fall.foot + 3f, out float h);
            walk.way.Add(new Vector3(p.x, under ? h : land.At(p).ground, p.y));
        }
        return walk;
    }

    static string V(Vector3 v) => FormattableString.Invariant($"[{v.x:0.00},{v.y:0.00},{v.z:0.00}]");

    static string All<T>(IEnumerable<T> of, Func<T, string> said) => "[" + string.Join(",", of.Select(said)) + "]";

    static string Lives(RiverLife life) => FormattableString.Invariant($",\"life\":{{\"trout\":{All(life.trout, t => FormattableString.Invariant($"[{V(t.home)},{V(t.hides)},{V(t.up)},{t.own:0.000},{t.size:0.000}]"))},\"frogs\":{All(life.frogs, f => FormattableString.Invariant($"[{V(f.sits)},{V(f.dives)},{f.own:0.000}]"))},\"perches\":{All(life.perches, V)},\"pools\":{All(life.pools, V)},\"stands\":{All(life.stands, V)}}}");

    static string Sounds(RiverHeard heard) => ",\"heard\":" + All(heard.points, kind => All(kind, p => FormattableString.Invariant($"[{V(p.at)},{p.strength:0.000}]")));

    public static void WriteSounds(string folder)
    {
        void Wave(string name, float[] samples)
        {
            using var to = new BinaryWriter(File.Create(Path.Combine(folder, name + ".wav")));
            to.Write(Encoding.ASCII.GetBytes("RIFF"));
            to.Write(36 + samples.Length * 2);
            to.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
            to.Write(16);
            to.Write((short)1);
            to.Write((short)1);
            to.Write(Noise.Rate);
            to.Write(Noise.Rate * 2);
            to.Write((short)2);
            to.Write((short)16);
            to.Write(Encoding.ASCII.GetBytes("data"));
            to.Write(samples.Length * 2);
            foreach (float s in samples) to.Write((short)Mathf.RoundToInt(Mathf.Clamp(s, -1f, 1f) * 32767f));
        }
        Directory.CreateDirectory(folder);
        System.Threading.Tasks.Parallel.For(0, RiverHeard.Kinds, k => Wave($"loop{k}", RiverRecipes.Of(k).Looped()));
        Wave("whistle", RiverRecipes.Whistle.Once());
        Wave("plop", RiverRecipes.Plop.Once());
        for (int k = 0; k < 4; k++) Wave($"frog{k}", HereRecipes.TakesOf(HeardHere.Frog)[k].Once());
    }

    const string Biome = "pines";

    static float First(RiverCourse course, bool last)
    {
        float found = -1f;
        for (float s = 6f; s < course.Length - 6f; s += 1f)
        {
            var at = course.At(s).at;
            if (!Inside(new Vector3(at.x, 0f, at.y), -14f) || course.At(s).level < 0.15f) continue;
            found = s;
            if (!last) break;
        }
        return found;
    }

    static RiverWalk Within(RiverLand land, RiverThings things)
    {
        var course = land.courses[0];
        Vector2 At(float along)
        {
            var s = course.At(along);
            for (float off = 1.2f; off < 5f; off += 0.4f)
                for (int side = -1; side <= 1; side += 2)
                {
                    var p = s.at + new Vector2(-s.way.y, s.way.x) * (side * (s.half + off));
                    if (land.At(p).Deep < 0.2f && land.At(p).ground > 0.1f) return p;
                }
            return s.at;
        }
        return RiverWalk.Of(land, things, At(First(course, true)), At(First(course, false)), 16f);
    }

    static (string, string)[] Found(RiverLand land)
    {
        var course = land.courses[0];
        float from = First(course, false), to = First(course, true);
        var places = new List<(string, string)>();
        void Add(string name, float at, float ahead, float over) => places.Add((name, FormattableString.Invariant($"r0:{Mathf.Min(at, to)}:{0.6f}:1.7>0:{Mathf.Max(at - ahead, from)}:0:{over}")));
        float last = course.falls.Select(f => f.lip * RiverCourse.Every).Where(s => s < to - 40f).DefaultIfEmpty(to - 40f).Max();
        Add("Below its falls", last + 38f, 34f, 2.2f);
        foreach (var fall in course.falls.Where(f => f.lip * RiverCourse.Every > from + 5f && f.lip * RiverCourse.Every < to - 25f).OrderByDescending(f => f.High).Take(1)) Add("Its fall", fall.lip * RiverCourse.Every + 19f, 20f, 1.8f);
        int bend = Enumerable.Range((int)(from * 2f) + 60, Math.Max((int)((to - from) * 2f) - 120, 1)).OrderByDescending(k => Mathf.Abs(course.steps[k].bend) * (1f - course.steps[k].fall)).First();
        Add("A bend in the pines", bend * RiverCourse.Every + 16f, 24f, 1.2f);
        Add("Upstream", from + 26f, 24f, 1.6f);
        return places.ToArray();
    }

    static readonly (string, string)[] Places =
    {
        ("The mouth", "r1:205:-9:1.7>1:150:0:1"), ("The gap in the ridge", "r1:78:0:1.7>1:36:0:2"), ("The lake", "r0:432:9:1.7>0:385:0:2"), ("The stepping stones", "r0:352:1:1.7>0:310:0:1.2"), ("The bend with the birches", "r0:300:0:1.7>0:262:0:1.5"),
        ("Where the rill comes in", "r0:206:2:1.7>0:170:0:1.5"), ("The trunk across", "r0:152:1:1.7>0:112:0:2.5"), ("The fall", "r0:106:4:1.7>0:83:0:2.4"), ("The steps", "r0:66:4:1.7>0:46:0:2"), ("The spring", "r0:15:-3:2.2>0:-2:0:0"),
    };
}
