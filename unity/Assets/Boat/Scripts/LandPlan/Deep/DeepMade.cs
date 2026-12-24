// The whole quarter of the city under the sea made (briefs 316 and 361), for the game's kept file and for its page: its solid, every piece as it is drawn, lit once by the sky and the lamps, what grows and lies there with its light, who lives there, what is seen from where, the water's own light and the way to air. The same every time, on any number of workers.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public struct DeepLaid
{
    public DeepThing thing;
    public Vector3 lean, lamp;
    public float sky;
    public int box;
}

public sealed class DeepMade
{
    public const float Big = 2.5f;

    public readonly DeepField field;
    public readonly DeepLight light;
    public readonly DeepSight sight;
    public readonly List<DeepMesh> meshes = new();
    public readonly Dictionary<string, List<DeepLaid>> things = new();
    public readonly List<DeepSoul> souls;
    public readonly DeepMesh bell, ship;
    public Vector3Int32 airs;
    public byte[] air, toAir;
    public float airMost;

    public DeepMade(DeepField field, Action<string> says)
    {
        this.field = field;
        light = new DeepLight(field);
        sight = new DeepSight(field);
        var growth = new DeepGrowth(field);
        meshes.AddRange(DeepRockMade.Of(field));
        foreach (var m in meshes)
            if (m.part == DeepPart.Rock || m.alone)
                for (int i = 0; i < m.at.Count; i++) growth.OnRock(m.at[i], m.out_[i], m.stuff[i].stuff == (byte)DeepStuff.Sand);
        says($"rock: {Triangles(DeepPart.Rock):n0} triangles near, {Triangles(DeepPart.RockFar):n0} far");
        meshes.AddRange(DeepHomesMade.Of(field, growth));
        says($"homes: {Triangles(DeepPart.Home):n0} triangles near, {Triangles(DeepPart.HomeMid):n0} farther, {Triangles(DeepPart.HomeFar):n0} far, {Triangles(DeepPart.Cloth):n0} of cloth");
        foreach (var m in meshes)
        {
            m.Lit(light);
            foreach (var p in m.at) sight.held[sight.Of(p)] = true;
        }
        bell = DeepBell.Made();
        ship = DeepBell.Ship();
        says($"lit by {light.lamps.Count} lamps");
        growth.Banks();
        growth.Road();
        growth.RoundTheCorner();
        growth.Gardens();
        Lies(growth);
        says($"growth: {things.Sum(t => t.Value.Count):n0} things");
        souls = DeepLives.All(field);
        says($"people: {souls.Count}");
    }

    public long Triangles(DeepPart part) => meshes.Where(m => m.part == part).Sum(m => m.faces.Count / 3L);

    void Lies(DeepGrowth growth)
    {
        var all = growth.things;
        void Lay(DeepHome.Good g, Func<Vector3, Vector3> to, float yaw) => all.Add(new DeepThing { shape = g.shape, at = to(g.at), up = Vector3.up, turn = g.turn + yaw, size = g.size, colour = g.colour, gives = g.gives });
        foreach (var g in field.town.goods) Lay(g, p => p, 0f);
        foreach (var h in field.town.homes) foreach (var g in h.goods) Lay(g, h.World, h.yaw);
        foreach (var (at, lit) in light.lamps)
        {
            var c = lit.x > lit.z ? new Color(1f, 0.5f, 0.2f) : new Color(0.35f, 0.95f, 0.85f);
            all.Add(new DeepThing { shape = "lamp", at = at, up = Vector3.up, size = 1f, colour = c, turn = at.x * 50f });
            all.Add(new DeepThing { shape = "cage", at = at, up = Vector3.up, size = 1f, colour = DeepTown.Pale, turn = at.x * 50f });
        }
        var kelp = growth.kelp.OrderBy(k => sight.Of(k.at)).ToList();
        for (int i = 0; i < kelp.Count; i++) all.Add(new DeepThing { shape = "kelp", at = kelp[i].at, up = Vector3.up, size = kelp[i].high, turn = kelp[i].turn, colour = i % 4 == 0 ? DeepTown.Gold : DeepTown.Olive });
        var laid = new DeepLaid[all.Count];
        int first = all.Count - kelp.Count;
        LowWork.For(0, all.Count, i => laid[i] = Laid(all[i], i >= first ? kelp[i - first].lean : all[i].up.normalized * (1f + all[i].gives)));
        foreach (var by in laid.GroupBy(l => l.thing.shape)) things[by.Key] = by.OrderBy(l => l.box).ToList();
        foreach (var l in laid) sight.held[l.box] = true;
    }

    DeepLaid Laid(DeepThing t, Vector3 lean)
    {
        var over = t.at + t.up * Mathf.Min(0.45f, t.size * 0.5f + 0.1f) + (t.shape == "kelp" ? Vector3.up : Vector3.zero);
        return new DeepLaid { thing = t, lean = lean, lamp = t.shape is "lamp" or "cage" ? Vector3.one * 0.6f : light.Lamps(over, t.up, true), sky = light.Sky(over, t.up), box = sight.Of(t.at) };
    }

    public void Water()
    {
        airs = new Vector3Int32(Mathf.CeilToInt((DeepRock.Hi.x - DeepRock.Lo.x) / Big), Mathf.CeilToInt((0f - DeepRock.Lo.y) / Big), Mathf.CeilToInt((DeepRock.Hi.z - DeepRock.Lo.z) / Big));
        air = new byte[airs.x * airs.y * airs.z * 4];
        LowWork.For(0, air.Length / 4, LitWater);
        toAir = DeepAirward.Of(field, airs, Big, out airMost);
    }

    void LitWater(int i)
    {
        var p = DeepRock.Lo + new Vector3(i % airs.x + 0.5f, i / airs.x % airs.y + 0.5f, i / airs.x / airs.y + 0.5f) * Big;
        float d = field.Rock(p);
        if (d < -1.6f) return;
        if (d < 0.2f)
        {
            const float e = 0.6f;
            var n = new Vector3(field.Rock(p + Vector3.right * e) - field.Rock(p - Vector3.right * e), field.Rock(p + Vector3.up * e) - field.Rock(p - Vector3.up * e), field.Rock(p + Vector3.forward * e) - field.Rock(p - Vector3.forward * e)).normalized;
            p += n * (0.5f - d);
        }
        var l = light.Lamps(p, Vector3.up, true);
        air[i * 4] = DeepMesh.Small(DeepMesh.Rooted(l.x));
        air[i * 4 + 1] = DeepMesh.Small(DeepMesh.Rooted(l.y));
        air[i * 4 + 2] = DeepMesh.Small(DeepMesh.Rooted(l.z));
        air[i * 4 + 3] = DeepMesh.Small(light.Sky(p, Vector3.up));
    }
}
