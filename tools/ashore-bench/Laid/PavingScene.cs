// A paved way of the material library's (Paving, #1769) laid over an island's own ground for the ashore bench, once for each eye with that eye's age and upkeep: its mesh, the map of its stones, the grass brought to its edge by the path kit's near map, and what grows in it as plants the island has. --paving <laying>:<kind of stone>:<half its width>[~<how long, 30 m>][:<x>:<z>:<degrees>] (the flattest open grass when no place is said), --dials <age>/<upkeep>[><age>/<upkeep>],... one an eye, the second where the way ends. Eyes: p<metres along>:<aside>:<up>>...
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

public sealed class PavingScene
{
    const float Lift = 0.05f, Side = 0.7f;
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    readonly Scene.Subject of;
    readonly List<string> said = new();
    readonly float half, Long = 30f;
    Vector2 from, way;

    public string Said => "[" + string.Join(",", said) + "]";

    static float N(string s) => float.Parse(s, Inv);

    float Ground(Vector2 p) => BeachPlants.GroundAt(of.island.heights, of.island.n, of.island.step, of.plan.half, p);
    Vector2 Aside => new(way.y, -way.x);
    Vector2 At(float along, float aside) => from + way * along + Aside * aside;

    PavingScene(Scene.Subject of, string[] asked)
    {
        this.of = of;
        var wide = asked[2].Split('~');
        half = N(wide[0]);
        if (wide.Length > 1) Long = N(wide[1]);
        if (asked.Length > 3)
        {
            from = new Vector2(N(asked[3]), N(asked[4]));
            way = Heading(N(asked[5]));
        }
        else Found();
    }

    static Vector2 Heading(float degrees) => new(Mathf.Sin(degrees * Mathf.Deg2Rad), Mathf.Cos(degrees * Mathf.Deg2Rad));

    void Found()
    {
        float best = 1e9f, reach = of.plan.half * 0.7f;
        var things = of.stands.Where(s => s.shadow).SelectMany(s => s.places).Select(m => new Vector2(m.m03, m.m23)).ToList();
        for (float x = -reach; x <= reach; x += 14f)
            for (float z = -reach; z <= reach; z += 14f)
                for (int turn = 0; turn < 180; turn += 30)
                {
                    from = new Vector2(x, z);
                    way = Heading(turn);
                    float low = 1e9f, high = -1e9f, bent = 0f;
                    for (float a = -4f; a <= Long + 4f; a += 2f)
                    {
                        float h = Ground(At(a, 0f));
                        low = Mathf.Min(low, h);
                        high = Mathf.Max(high, h);
                        bent = Mathf.Max(bent, Mathf.Abs(Ground(At(a, 3f)) - Ground(At(a, -3f))));
                    }
                    if (low < 6f) continue;
                    float cost = high - low + 2f * bent;
                    if (cost >= best) continue;
                    var middle = At(Long * 0.5f, 0f);
                    if (things.Any(t => (t - middle).sqrMagnitude < 900f && Mathf.Abs(Vector2.Dot(t - middle, Aside)) < half + 1.5f)) continue;
                    best = cost;
                    said.Clear();
                    said.Add($"{x.ToString(Inv)}:{z.ToString(Inv)}:{turn}");
                }
        if (best > 1e8f) throw new Exception("no open ground for a paved way");
        var at = said[0].Split(':');
        Console.WriteLine($"paved at {said[0]}, {best:0.00}");
        from = new Vector2(N(at[0]), N(at[1]));
        way = Heading(N(at[2]));
        said.Clear();
    }

    public static PavingScene Laid(string folder, Scene.Subject of, View view, int eyes)
    {
        var asked = view.paving.Split(':');
        var paving = new PavingSubstance(SubstanceKind.Named(asked[1].Replace('_', ' ')), PavingLaying.All.First(l => l.name.EndsWith(asked[0], StringComparison.OrdinalIgnoreCase) || l.name.StartsWith(asked[0], StringComparison.OrdinalIgnoreCase)));
        var s = new PavingScene(of, asked);
        var dials = view.dials.Split(',').Select(d => d.Split('>').Select(x => x.Split('/').Select(N).ToArray()).ToArray()).ToArray();
        for (int k = 0; k < Math.Min(dials.Length, eyes); k++) s.One(folder, k, paving, dials[k][0], dials[k][^1]);
        for (int k = of.stands.Count - 1; k >= 0; k--)
            if (of.stands[k].eye == null) of.stands[k].places.RemoveAll(m => s.On(new Vector2(m.m03, m.m23)));
        return s;
    }

    static float Breath(Vector2 q) => 1f + (PathVerge.Noise(new Vector2(q.x * 0.12f + 6.6f, q.y * 0.12f + 6.6f)) - 0.5f) * PathVerge.Breathes;

    bool On(Vector2 p)
    {
        float along = Vector2.Dot(p - from, way), aside = Mathf.Abs(Vector2.Dot(p - from, Aside));
        return along > -2f && along < Long + 2f && aside < half + 0.4f;
    }

    void One(string folder, int id, PavingSubstance paving, float[] near, float[] far)
    {
        PavingAt Lies(Vector2 p)
        {
            var off = p - from;
            float along = Vector2.Dot(off, way), aside = Vector2.Dot(off, Aside), t = Mathf.Clamp01(along / Long);
            float edge = half + 0.06f * Mathf.Sin(along * 0.9f) - Mathf.Abs(aside);
            return new PavingAt(Mathf.Min(edge, Mathf.Min(along, Long - along)), half, Mathf.Lerp(near[0], far[0], t), Mathf.Lerp(near[1], far[1], t), 0.55f);
        }
        Vector2 a = At(0f, -half), b = At(0f, half), c = At(Long, -half), d = At(Long, half), low = Vector2.Min(Vector2.Min(a, b), Vector2.Min(c, d)), high = Vector2.Max(Vector2.Max(a, b), Vector2.Max(c, d));
        var laid = new PavingLaid(paving, 487, low, high, Lies, Mathf.Atan2(-way.x, way.y) * Mathf.Rad2Deg);
        var corners = new List<float>();
        var tris = new List<int>();
        int across = Mathf.CeilToInt((half + Side) * 2f / 0.1f), long_ = Mathf.CeilToInt((Long + 2f * Side) / 0.25f);
        Vector3 Skin(float along, float aside)
        {
            var p = At(along, aside);
            float edge = Lies(p).edge, sinks = Mathf.Clamp01((0.02f - edge + 0.35f * (PathVerge.Noise(p * 1.7f) - 0.5f)) / 0.35f);
            return new Vector3(p.x, Ground(p) + Mathf.Lerp(Lift + 0.03f * Mathf.Clamp01(edge / half), -0.06f, sinks), p.y);
        }
        for (int j = 0; j <= long_; j++)
            for (int i = 0; i <= across; i++)
            {
                float along = -Side + (Long + 2f * Side) * j / long_, aside = -(half + Side) + (half + Side) * 2f * i / across;
                var p = Skin(along, aside);
                var n = Vector3.Cross(Skin(along + 0.2f, aside) - Skin(along - 0.2f, aside), Skin(along, aside + 0.2f) - Skin(along, aside - 0.2f)).normalized;
                if (n.y < 0f) n = -n;
                var here = Lies(new Vector2(p.x, p.z));
                var mean = PavingLaid.Mean(here);
                var row = laid.Way(new Vector2(p.x, p.z));
                corners.AddRange(new[] { p.x, p.y, p.z, n.x, n.y, n.z, here.edge, mean.earth, mean.green, mean.age, row.x, row.y, row.z, row.w });
                if (i == across || j == long_) continue;
                int at = j * (across + 1) + i;
                tris.AddRange(new[] { at, at + across + 1, at + 1, at + 1, at + across + 1, at + across + 2 });
            }
        Bytes.Write(Path.Combine(folder, $"paving-{id}.bin"), corners);
        Bytes.Write(Path.Combine(folder, $"paving-{id}-tris.bin"), tris);
        Bytes.Write(Path.Combine(folder, $"paving-{id}.map"), laid.cells.Select(x => x / 255f).ToArray());
        var worn = new WornPath { wear = 1f, ground = PathGround.Lawn, seed = 1, stony = false };
        for (float along = -0.2f; along <= Long + 0.3f; along += 1f)
        {
            float t = along / Long;
            worn.line.Add(of.plan.centre + At(along, 0f));
            float wanted = half + Mathf.Lerp(-0.3f, 0.12f, Mathf.Lerp(near[1], far[1], t));
            worn.halfWide.Add(Mathf.Min(PathNear.MostHalfWide, wanted / Breath(At(along, 0f))));
        }
        var map = PathNear.Of(of.plan.WornPaths().Append(worn).ToList(), of.plan.centre);
        Bytes.Write(Path.Combine(folder, $"paving-{id}-near.map"), map.cells.Select(x => x / 255f).ToArray());
        Grown(laid, id);
        var ground = GroundPalette.Of(of.plan.made);
        string V(Vector4 v) => string.Format(Inv, "[{0},{1},{2},{3}]", v.x, v.y, v.z, v.w);
        int held = 0, gone = 0;
        for (int k = 0; k < laid.Count; k++)
        {
            if (laid.Lies(k).edge < 0.12f) continue;
            if (laid[k].held) held++;
            else gone++;
        }
        Console.WriteLine($"paving {id}: age {near[0]}, upkeep {near[1]}: {held} stones, {gone} gone, {laid.Growths().Count()} plants, a map of {laid.wide} by {laid.deep}");
        said.Add($"{{\"id\":{id},\"cut\":{(paving.laying.coursed ? "true" : "false")},\"count\":{tris.Count},\"map\":[{laid.wide},{laid.deep}],\"near\":[{map.wide},{map.deep}],\"nearRect\":{V(map.Rect)},\"numbers\":{{{string.Join(",", laid.Numbers(ground.worn.linear * 0.9f, ground.lush.linear * 0.85f).Select(n => $"\"{n.name}\":{V(n.value)}"))}}}}}");
    }

    static readonly Dictionary<PavingGrowth.Kind, (IslandPlant plant, float size)[]> Plants = new()
    {
        [PavingGrowth.Kind.Tuft] = new[] { (IslandPlant.Marram, 0.3f), (IslandPlant.MeadowGrass, 0.6f), (IslandPlant.Marram, 0.42f) },
        [PavingGrowth.Kind.Weed] = new[] { (IslandPlant.Bracken, 0.3f), (IslandPlant.ScurvyGrass, 0.7f), (IslandPlant.Bracken, 0.2f) },
        [PavingGrowth.Kind.Flower] = new[] { (IslandPlant.Daisy, 0.6f), (IslandPlant.Poppy, 0.5f), (IslandPlant.Daisy, 0.5f) },
    };

    void Grown(PavingLaid laid, int id)
    {
        var by = new Dictionary<int, Stand>();
        foreach (var g in laid.Growths())
        {
            var (plant, size) = Plants[g.kind][(int)(g.turn * 7.3f) % 3];
            int slot = IslandPlantStand.Slot(plant, (int)(g.turn * 3.1f) % Mathf.Max(1, IslandPlantShapes.ShapesOf(plant)));
            if (!by.TryGetValue(slot, out var stand))
            {
                var to = IslandPlantShapes.LevelsOf(plant);
                var leafed = Stands.Sheet is { } sheet ? IslandPlantStand.LeafedOf(slot, sheet) : null;
                var shapes = leafed ?? IslandPlantStand.ShapesOf(slot);
                by[slot] = stand = new Stand("Growth " + plant, (shapes[0], to.whole), (shapes[1], to.low), (shapes[2], to.far)) { tint = IslandPlantStand.Tint, foot = IslandPlantStand.FootLight, shadow = true, alike = true, by = StandBy.Own, leaves = LeafGrowth.Of(plant), leafed = leafed != null, eye = id };
                of.stands.Add(stand);
            }
            stand.places.Add(Matrix4x4.TRS(new Vector3(g.at.x, Ground(g.at) + Lift - laid.DropAt(g.at) - 0.005f, g.at.y), Quaternion.Euler(0f, g.turn, 0f), Vector3.one * (g.size * size)));
        }
    }

    public (Vector3 eye, Vector3 at) Eye(string name)
    {
        var v = name.Substring(1).Split('_')[0].Split('>').Select(x => x.Split(':').Select(N).ToArray()).ToArray();
        Vector3 On(float[] w)
        {
            var p = At(w[0], w[1]);
            return new Vector3(p.x, Ground(p) + w[2], p.y);
        }
        return (On(v[0]), On(v[1]));
    }
}
