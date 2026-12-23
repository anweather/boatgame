using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The bone city's country cousins' buildings, each a building kit recipe: their low house and their round hut are the city's own (BoneHouses), poor and mended, and their byre is one bay open to the lee; every rib, drum and thatch in them is of their own island's stuff (HomeStuff: pine poles bent to the rib's shape on a pine island, oak and straw on the downs, true bone only where whales come to die), as docs/design/cities/bone/region.md says.
public sealed class HomeStuff
{
    public string rib, young, old, thatch, dark, turf, hide = CityLooks.BoneHide;
}

public static class CountryBoneKit
{
    public const string House = "country bone house", Hut = "country bone hut", Byre = "country bone byre";
    public static readonly string[] Kinds = { House, Hut, Byre };

    static readonly HomeStuff bone = new() { rib = CityLooks.BoneIvory, young = CityLooks.BoneHoney, old = CityLooks.BoneGrey, thatch = CityLooks.KelpThatch, dark = CityLooks.DarkKelp, turf = CityLooks.BoneTurf };

    static readonly Dictionary<string, HomeStuff> stuffs = new()
    {
        ["whalefall"] = bone,
        ["pines"] = new() { rib = CityLooks.Drift, young = CityLooks.Log, old = CityLooks.GreyLog, thatch = CityLooks.OldThatch, dark = CityLooks.HomeDark, turf = CityLooks.FarTurf },
        ["downs"] = new() { rib = CityLooks.Drift, young = CityLooks.Log, old = CityLooks.OldLog, thatch = CityLooks.Thatch, dark = CityLooks.OldThatch, turf = CityLooks.BoneTurf },
        ["cone"] = new() { rib = CityLooks.GreyLog, young = CityLooks.DarkWood, old = CityLooks.OldLog, thatch = CityLooks.HomeGrey, dark = CityLooks.HomeDark, turf = CityLooks.FarTurf },
    };

    static readonly HomeStuff drift = new() { rib = CityLooks.Drift, young = CityLooks.Log, old = CityLooks.GreyLog, thatch = CityLooks.OldThatch, dark = CityLooks.HomeDark, turf = CityLooks.BoneTurf };

    public static HomeStuff StuffOf(string biome) => stuffs.TryGetValue(biome, out var s) ? s : drift;

    static HomeStuff Read(string wall) => StuffOf(wall.StartsWith("country ") ? wall.Substring(8) : "");

    public static string Wall(string biome) => $"country {biome}";

    public static void Restuffed(KitRecipe r, HomeStuff s)
    {
        if (s == bone) return;
        string Of(string look) => look switch
        {
            CityLooks.BoneIvory or BoneParts.Rib => s.rib,
            CityLooks.BoneHoney or BoneParts.Oiled => s.young,
            CityLooks.BoneGrey or CityLooks.BoneMoss or BoneParts.OldRib or BoneParts.OldBone => s.old,
            BoneParts.Vertebra => s.rib,
            BoneParts.Baleen => CityLooks.OldPlank,
            BoneParts.OldBaleen => CityLooks.WornPlank,
            CityLooks.KelpThatch or BoneParts.Kelp or BoneParts.NewKelp => s.thatch,
            CityLooks.DarkKelp or BoneParts.OldKelp => s.dark,
            CityLooks.BoneTurf => s.turf,
            _ => look,
        };
        foreach (var list in new[] { r.near, r.block, r.within, r.inside, r.plain })
            for (int i = 0; i < list.Count; i++)
                if (Of(list[i].look) is var to && to != list[i].look) list[i] = list[i].Looked(to);
        for (int i = 0; i < r.partLooks.Count; i++) r.partLooks[i] = Of(r.partLooks[i]);
        var grown = r.grown.ToList();
        r.grown.Clear();
        foreach (var g in grown)
        {
            string to = Of(g.look);
            var into = r.grown.Find(o => o.look == to && o.shown == g.shown && o.within == g.within);
            if (into == null)
            {
                r.grown.Add(to == g.look ? g : g.Looked(to));
                continue;
            }
            int from = into.vertices.Count;
            into.vertices.AddRange(g.vertices);
            into.normals.AddRange(g.normals);
            into.uvs.AddRange(g.uvs);
            foreach (int i in g.triangles) into.triangles.Add(from + i);
        }
    }

    static float U(int seed, int k, int salt) => BoneSkin.U(seed, k, salt);

    public static KitRecipe Make(SettlementBuilding h, Func<Vector2, float> below = null)
    {
        var r = new KitRecipe(BoneLandingKit.Id, h.kit, h.kit == Byre ? BuildingRole.Works : BuildingRole.PoorHouse, h.kit == Byre, h.wide, h.deep, h.seed) { floor = BoneParts.Floor };
        var own = new SettlementBuilding(h.at, h.front, h.wide, h.deep, h.floor, h.eaves, h.rise, h.wall, h.roof, h.lean, h.chimney, h.seed, h.household, h.walling, h.kit == House ? BoneLandingKit.RibHouse : BoneLandingKit.KelpHut);
        switch (h.kit)
        {
            case House:
                BoneHouses.Make(r, own);
                Mended(r, h);
                BoneLight.Of(r, own);
                break;
            case Hut:
                BoneHouses.Hut(r, own);
                BoneLight.Of(r, own);
                break;
            case Byre: Byred(r, h); break;
            default: throw new ArgumentException($"the bone country has no kind {h.kit}: one of {string.Join(", ", Kinds)}");
        }
        Restuffed(r, Read(h.wall));
        return r;
    }

    public static string Said(SettlementBuilding h) => $"{h.household.name}: {h.household.use}";

    public static string[] Features(SettlementBuilding h) => new[] { h.household.use, h.wall };

    static void Mended(KitRecipe r, SettlementBuilding h)
    {
        var f = BoneHouses.FrameOf(h);
        int seed = h.seed, patches = 1 + (int)(U(seed, 1, 9801) * 2.4f);
        for (int k = 0; k < patches; k++)
        {
            int side = U(seed, k, 9803) < 0.5f ? -1 : 1;
            float t0 = 0.24f + 0.3f * U(seed, k, 9805), t1 = t0 + 0.26f, z0 = Mathf.Lerp(f.shell.front + 0.6f, f.shell.back - 1.9f, U(seed, k, 9807)), z1 = z0 + 1f + 0.7f * U(seed, k, 9809);
            new Grown(r).Sheet(2, 2, (i, j) =>
            {
                float t = Mathf.Lerp(t0, t1, j / 2f);
                Vector2 p = f.shell.At(t), o = f.shell.Out(t);
                return new Vector3(f.mid + side * (p.x + o.x * 0.27f), p.y + o.y * 0.27f, Mathf.Lerp(z0, z1, i / 2f) + 0.06f * j);
            }, (_, _) => k == 0 ? CityLooks.BoneHide : CityLooks.OldOchre, false, side < 0);
            for (int c = 0; c < 2; c++)
            {
                Vector3 On(float t)
                {
                    Vector2 p = f.shell.At(t), o = f.shell.Out(t);
                    return new Vector3(f.mid + side * (p.x + o.x * 0.33f), p.y + o.y * 0.33f, Mathf.Lerp(z0, z1, 0.15f + 0.7f * c));
                }
                BoneSkin.Rod(r, BoneSkin.Honey, On(t0 - 0.03f), On(t1 + 0.03f), 0.06f, 0.05f);
            }
        }
        if (U(seed, 9, 9811) > 0.55f) return;
        float lean = f.hand * (f.shell.half + 0.1f), at = Mathf.Lerp(f.shell.front, f.shell.back, 0.6f);
        BoneSkin.Rod(r, BoneSkin.Grey, new Vector3(f.mid + lean * 1.42f, -0.3f, at), new Vector3(f.mid + f.hand * f.shell.HalfAt(1.9f), 1.95f, at + 0.1f), 0.13f, 0.1f);
    }

    static void Byred(KitRecipe r, SettlementBuilding h)
    {
        int seed = h.seed;
        float mid = h.wide * 0.5f, front = 0.45f;
        var s = new BoneShell(mid - 0.12f, h.eaves, front, h.deep - 0.25f, 0.25f, 1.4f);
        BoneSkin.Thatch(r, s, mid, seed, 0.45f + 0.3f * U(seed, 1, 9821), true);
        BoneSkin.Lining(r, s, mid, CityLooks.OldPlank, BoneParts.OldRye);
        BoneSkin.End(r, s, mid, s.back, BoneSkin.DarkKelp, false);
        foreach (int side in new[] { -1, 1 })
        {
            foreach (float z in new[] { front - 0.1f, s.back + 0.06f })
            {
                var line = new List<Vector3>();
                for (int i = 0; i <= 6; i++)
                {
                    Vector2 p = s.At(i / 6f), o = s.Out(i / 6f);
                    line.Add(new Vector3(mid + side * (p.x + o.x * 0.05f), p.y + o.y * 0.05f, z));
                }
                line.Add(line[^1] + new Vector3(-side * 0.3f, 0.45f + 0.3f * U(seed, side + 3, 9823), -0.05f));
                BoneSkin.Rib(r, line, 0.13f, 0.06f, seed + side, BoneSkin.Grey, 0.2f, 6, 8);
            }
            float from = mid + side * 0.62f, to = mid + side * (s.half - 0.12f);
            BoneSkin.Rod(r, BoneSkin.Grey, new Vector3(from, -0.2f, front), new Vector3(from, 1.95f, front), 0.09f, 0.08f);
            foreach (float y in new[] { 0.42f, 0.86f }) BoneSkin.Rod(r, y > 0.5f ? BoneSkin.Honey : BoneSkin.Grey, new Vector3(from, y, front - 0.04f), new Vector3(to, y + 0.03f * side, front - 0.04f), 0.07f, 0.06f);
        }
        BoneSkin.Rod(r, BoneSkin.Grey, new Vector3(mid - s.HalfAt(1.98f) + 0.05f, 2f, front - 0.02f), new Vector3(mid + s.HalfAt(1.98f) - 0.05f, 2.03f, front - 0.02f), 0.1f, 0.09f);
        BoneParts.InnerFloor(r, mid - s.half + 0.15f, front - 0.05f, mid + s.half - 0.15f, s.back, BoneParts.OldRye);
        r.Door(mid, 1.1f, 1.92f, front, BoneParts.Floor);
        r.Threshold(new Vector3(mid - 0.5f, BoneParts.Floor, front - 0.25f), new Vector3(mid + 0.5f, 1.9f, front + 0.5f), front);
        r.Room(new Vector3(mid - 0.75f, BoneParts.Floor, front + 0.3f), new Vector3(mid + 0.75f, 1.9f, s.back - 1.6f));
        BoneHomes.Set(r, new Vector3(mid, BoneParts.Floor, s.back - 0.9f), 0f, p =>
        {
            for (int i = 0; i < 4; i++) CountryBone.Mound(p, BoneParts.Rye, new Vector3((i - 1.5f) * 0.55f, 0f, 0.15f * (i % 2)), new Vector3(1.1f, 0.75f + 0.3f * U(seed, i, 9825), 1f), seed + i);
        });
        BoneHomes.Set(r, new Vector3(mid - s.half + 0.65f, BoneParts.Floor, front + 1f), 90f, p => BoneHomes.Work(p, "casks", seed));
        var room = new KitStorey { lo = new Vector3(mid - s.half + 0.3f, BoneParts.Floor, front + 0.1f), hi = new Vector3(mid + s.half - 0.3f, h.eaves - 0.25f, s.back - 0.1f), faces = true };
        room.doors.Add(new Vector3(mid, 1.1f, front));
        r.storeys.Add(room);
        r.Block(SolidShape.Prism, BoneSkin.Turf, new Vector3(0.1f, 0f, 0.3f), new Vector3(h.wide - 0.1f, h.eaves, h.deep - 0.2f));
    }
}
