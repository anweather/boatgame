// The Evening Door lived on, for its pictures (#1625): the new village's scene (core/Islands/NewVillageScene) on the island as the game holds it, at a day since the landing ("day:<days>[,<seed>]" among a view's words), its worn ground, its pads and its fire; and what grows there by the island maker's own growth, thinned as the village's scene fells its palms.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

public sealed class DoorHome
{
    static readonly Lazy<EveningDoorIsle> isle = new(() => EveningDoorHanded.Read(Folder()));

    public readonly NewVillageScene scene;

    static string Folder()
    {
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", EveningDoorHanded.FolderName);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(EveningDoorHanded.FolderName);
    }

    DoorHome(double days, int seed) => scene = new NewVillageScene(isle.Value.Home(seed), isle.Value.VillageGround(seed), days, "brings timber");

    public static DoorHome Of(SongIsland land, string with)
    {
        if (land.Key != "door") return null;
        foreach (var word in with.Split(' '))
        {
            if (!word.StartsWith("day:")) continue;
            var n = word.Substring(4).Split(',');
            return new DoorHome(double.Parse(n[0], CultureInfo.InvariantCulture), n.Length > 1 ? int.Parse(n[1], CultureInfo.InvariantCulture) : 1);
        }
        return null;
    }

    public Vector3 Fire
    {
        get
        {
            var at = scene.rising.SmokeOverTheCamp ? scene.plan.camp.fire : scene.plan.village.site.middle;
            return new Vector3(at.x, scene.plan.village.Ground(at) + 0.1f, at.y);
        }
    }

    public bool Laid(Vector2 p, out float floor)
    {
        floor = 0f;
        foreach (var pad in scene.plan.village.pads)
            if (pad.pad.Outside(p) < 5f)
            {
                floor = scene.Height(p.x + scene.shift.x, p.y + scene.shift.y);
                return true;
            }
        return false;
    }

    public bool Wild(Vector2 p) => scene.Trodden(p) < 0.2f && scene.Stands(p);

    public Look Worn(Vector2 p, Look l)
    {
        float bare = scene.Trodden(p) * (1f - 0.6f * l.sand);
        return bare < 0.01f ? l : new Look(Color.Lerp(l.soft, new Color(0.3f, 0.21f, 0.12f), bare), l.stone, l.sand, l.grass * (1f - bare));
    }

    static Matrix4x4? Blown(ForestTrees.Tree t)
    {
        if (t.blown <= 0f) return null;
        var m = ForestShapes.Placed(t, Vector2.zero);
        float unit = ForestShapes.HeightOf(t.kind);
        (m.m00, m.m10, m.m20) = (m.m00 * unit, m.m10 * unit, m.m20 * unit);
        (m.m01, m.m11, m.m21) = (m.m01 * unit, m.m11 * unit, m.m21 * unit);
        (m.m02, m.m12, m.m22) = (m.m02 * unit, m.m12 * unit, m.m22 * unit);
        return m;
    }

    public static List<Grown> Grows(SongIsland land, DoorHome lived)
    {
        var all = new List<Grown>();
        foreach (var g in Woods.Of(land))
            if (g.plant == Plant.Stone) all.Add(g);
        var growth = EveningDoorHanded.Growth(isle.Value, 1);
        foreach (var tile in growth.Every())
        {
            foreach (var p in tile.palms)
            {
                if (lived != null && !lived.scene.Stands(p.Foot)) continue;
                float u = Shaping.Unit(Mathf.RoundToInt(p.foot.x * 3f), Mathf.RoundToInt(p.foot.z * 3f), 1201);
                all.Add(new Grown { plant = Plant.Palm, shape = (int)(u * 4.99f), foot = p.foot, high = p.height, turn = p.leanTurn * Mathf.Deg2Rad, tone = 0.8f + 0.45f * u });
            }
            foreach (var t in tile.trees)
            {
                var foot = new Vector2(t.foot.x, t.foot.z);
                if (lived != null && !lived.Wild(foot)) continue;
                float u = Shaping.Unit(Mathf.RoundToInt(t.foot.x * 3f), Mathf.RoundToInt(t.foot.z * 3f), 1202), v = Shaping.Unit(Mathf.RoundToInt(t.foot.x * 3f), Mathf.RoundToInt(t.foot.z * 3f), 1203);
                var plant = t.kind switch
                {
                    _ when Shapes.AsGame => Plant.Broadleaf,
                    ForestTrees.Kind.Timber => u < 0.45f ? Plant.Broadleaf : u < 0.8f ? Plant.Dome : Plant.Tiers,
                    ForestTrees.Kind.Sapling => Plant.Dome,
                    ForestTrees.Kind.Bush => Plant.Bush,
                    _ => Plant.Fern,
                };
                int shape = Shapes.AsGame ? Shapes.Wild(t) : plant is Plant.Tiers or Plant.Spreading or Plant.Bush && v > 0.6f ? 1 : 0;
                all.Add(new Grown { plant = plant, shape = shape, foot = t.foot, high = t.height, turn = v * 6.283f, tone = 0.8f + 0.45f * u, placed = Blown(t), shownTo = Shapes.AsGame && ForestTrees.Low(t.kind) ? TreeLevels.LowGrowthTo : float.MaxValue });
            }
        }
        return all;
    }
}
