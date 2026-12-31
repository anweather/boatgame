// What grows at a river (#1756), by how high over the water it stands: reeds in the lake's shallows and the slack water, sword grass at the edge, ferns on the shaded banks and by the falls, tall meadow and foxgloves over the flood, bracken beyond; birches and hawthorns along the banks in groves with gaps between them, oaks behind; marram and sea kale on the sand at the mouth. Nothing on a bar the floods still turn, in the way over the stepping stones or before the spring.
using System.Collections.Generic;
using UnityEngine;

public static class RiverGrowth
{
    public const float Every = 1.05f, Wide = 15f, TreesEvery = 5.2f, TreesWide = 21f, ReedDeep = 0.55f;

    public static List<PlantedPiece> Grow(RiverLand land, RiverThings things)
    {
        var into = new List<PlantedPiece>();
        if (land.clad == RiverClad.Bare) return into;
        if (RiverStrange.Is(land.clad)) return RiverStrange.Grow(land, things);
        var trees = land.clad == RiverClad.North ? Trees(land, things) : new List<PlantedPiece>();
        into.AddRange(trees);
        var known = new HashSet<long>();
        for (int c = 0; c < land.courses.Count; c++)
        {
            var course = land.courses[c];
            float wide = course.steps[course.steps.Length / 2].half > 1.4f ? Wide : 5f;
            for (int k = 0; k < course.steps.Length; k += 8) Round(land, things, trees, course.steps[k].at, wide, known, into);
        }
        foreach (var still in land.stills)
            if (still.kind == RiverStill.Kind.Lake)
                for (int k = 0; k < 90; k++) Round(land, things, trees, still.at + new Vector2(RiverNoise.Wave(k / 90f + 0.25f) * still.half.x, RiverNoise.Wave(k / 90f) * still.half.y), 9f, known, into);
        if (land.great != null) into.AddRange(GreatFallGrowth.Grow(land));
        if (land.clad == RiverClad.Warm) into.RemoveAll(p => p.kind is not (IslandPlant.SwordGrass or IslandPlant.WoodFern));
        return into;
    }

    static void Round(RiverLand land, RiverThings things, List<PlantedPiece> trees, Vector2 at, float reach, HashSet<long> known, List<PlantedPiece> into)
    {
        int i0 = Mathf.FloorToInt((at.x - reach) / Every), i1 = Mathf.FloorToInt((at.x + reach) / Every), j0 = Mathf.FloorToInt((at.y - reach) / Every), j1 = Mathf.FloorToInt((at.y + reach) / Every);
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++)
            {
                var middle = new Vector2((i + 0.5f) * Every, (j + 0.5f) * Every);
                if ((middle - at).sqrMagnitude > reach * reach || !known.Add(((long)i << 32) ^ (uint)j)) continue;
                One(land, things, trees, i, j, into);
            }
    }

    static float U(RiverLand land, int i, int j, int what) => RiverNoise.Hash(land.seed + 80 + what, i, j);

    static bool Sheer(RiverLand land, Vector2 p, float ground) => Mathf.Max(Mathf.Abs(land.At(p + new Vector2(0.5f, 0f)).ground - ground), Mathf.Abs(land.At(p + new Vector2(0f, 0.5f)).ground - ground)) > 0.42f;

    static bool Kept(RiverLand land, RiverThings things, Vector2 p, float more)
    {
        foreach (var k in things.kept)
            if ((new Vector2(k.x, k.y) - p).sqrMagnitude < (k.z + more) * (k.z + more)) return true;
        foreach (var still in land.stills)
            if (still.kind == RiverStill.Kind.Spring && p.y < still.at.y && Mathf.Abs(p.x - still.at.x + (still.at.y - p.y) * 0.35f) < 4f + more) return true;
        return false;
    }

    static void One(RiverLand land, RiverThings things, List<PlantedPiece> trees, int i, int j, List<PlantedPiece> into)
    {
        float pick = U(land, i, j, 0), grown = U(land, i, j, 1), turn = U(land, i, j, 2);
        var p = new Vector2((i + U(land, i, j, 3)) * Every, (j + U(land, i, j, 4)) * Every);
        var here = land.At(p);
        float level = here.level > -100f && here.sand <= 0f ? here.level : land.LevelBeside(p);
        if (level < -100f) return;
        float up = here.ground - level, drift = RiverNoise.At(land.seed + 90, p.x / 8.5f, p.y / 8.5f), clump = RiverNoise.At(land.seed + 91, p.x / 3.1f, p.y / 3.1f);
        float quick = 0f, fall = 0f, beyond = Wide, sand = here.sand;
        for (int c = 0; c < land.courses.Count; c++)
            if (land.Beside(p, c, out var spot))
            {
                float off = Mathf.Abs(spot.aside) - spot.step.half;
                if (off > beyond) continue;
                (beyond, quick, fall) = (off, spot.step.quick, spot.step.fall);
                sand = Mathf.Max(sand, spot.step.sand);
            }
        void Put(IslandPlant kind, int shapes, float size, float high, float sunk = 0.04f) => into.Add(new PlantedPiece { kind = kind, shape = (byte)((int)(turn * 97f) % shapes), at = new Vector3(p.x, here.ground - sunk, p.y), size = size, high = size * high, turn = turn * 360f, up = Vector3.up });
        if (up < 0.12f && up > -ReedDeep && here.still > 0.4f && quick < 0.12f && here.sand < 0.4f && beyond > -0.9f)
        {
            float lake = here.still >= 1f ? 1f : 0.45f;
            if (drift * 0.7f + clump * 0.3f > 0.05f - 0.12f * lake && pick < 0.95f * lake && beyond > 1.2f && up < -0.03f) Put(IslandPlant.SwordGrass, 3, 0.62f + 0.38f * grown, 1.05f + 0.2f * drift);
            return;
        }
        if (up < 0.04f || Kept(land, things, p, 0f) || Sheer(land, p, here.ground)) return;
        if (sand > 0.5f)
        {
            if (up > 0.6f && beyond > ClearOfTheWet && pick < 0.7f * Mathf.Clamp01(0.25f + 1.6f * drift + 0.5f * (up - 0.9f))) Put(IslandPlant.Marram, 2, 0.7f + 0.5f * grown, 1f, 0.05f);
            else if (up > 0.5f && pick > 0.985f) Put(IslandPlant.SeaKale, 2, 0.8f + 0.4f * grown, 1f);
            return;
        }
        if (here.bare > 0.45f && fall < 0.5f) return;
        float shade = 0f;
        foreach (var t in trees) shade = Mathf.Max(shade, 1f - (t.Local - p).sqrMagnitude / (t.kind == IslandPlant.Oak ? 34f : 9f));
        if (up < 0.5f && beyond < 2.2f && fall < 0.5f)
        {
            if (pick < 0.42f + 0.3f * clump) Put(IslandPlant.SwordGrass, 3, 0.42f + 0.3f * grown, 1f);
            return;
        }
        float spray = 0f;
        foreach (var wall in land.walls)
            if (wall.sprayTo > 0f) spray = Mathf.Max(spray, RiverNoise.Ease(wall.sprayTo * 1.5f, wall.sprayTo * 0.6f, (wall.sprayFrom - p).magnitude));
        if (fall > 0.4f && beyond < 5.5f || shade > 0.25f && up < 3f || spray > 0.1f)
        {
            float lush = Mathf.Max(0.8f * spray, fall > 0.4f ? 0.6f * RiverNoise.Ease(5.5f, 1.5f, beyond) : 0.3f * shade);
            if (pick < lush * Mathf.Clamp01(0.55f + 1.3f * clump)) Put(IslandPlant.WoodFern, 3, 0.65f + 0.6f * grown, 1f);
            else if (pick > 0.95f) Put(IslandPlant.Foxglove, 2, 0.75f + 0.4f * grown, 1f);
            else if (shade > 0.35f && pick > 0.45f && drift > 0f) Put(IslandPlant.Bluebell, 2, 0.8f + 0.4f * grown, 1f);
            return;
        }
        if (beyond > 7f && drift > 0.28f || beyond > 3.5f && up > 1.4f && drift > 0.16f)
        {
            if (pick < 0.5f) Put(IslandPlant.Bracken, 2, 0.7f + 0.5f * grown, 1f);
            return;
        }
        if (pick < 0.36f * Mathf.Clamp01(0.6f - 1.4f * drift)) Put(IslandPlant.MeadowGrass, 3, 0.75f + 0.5f * grown, 1f);
        else if (up > 1.4f && beyond > 3f && pick > 0.965f) Put(clump > 0.1f ? IslandPlant.Gorse : IslandPlant.Foxglove, 2, 0.6f + 0.5f * grown, 1f);
        else if (pick > 0.86f && drift < 0.1f) Put(clump > 0f ? IslandPlant.Daisy : IslandPlant.Poppy, 2, 0.8f + 0.4f * grown, 1f);
        else if (pick > 0.885f) Put(IslandPlant.Foxglove, 2, 0.75f + 0.4f * grown, 1f);
    }

    public const float OffColumns = 2.2f, ClearOfTheWet = 2.6f;

    static List<PlantedPiece> Trees(RiverLand land, RiverThings things)
    {
        var all = new List<PlantedPiece>();
        for (int c = 0; c < land.courses.Count; c++)
        {
            var course = land.courses[c];
            int rows = course.steps[course.steps.Length / 2].half > 1.4f ? 3 : 1;
            for (float along = 3f; along < course.Length - 3f; along += TreesEvery)
                for (int k = 0; k < 2 * rows; k++) Tree(land, things, all, c, along, k < rows ? -1 : 1, k % rows);
        }
        return all;
    }

    static void Tree(RiverLand land, RiverThings things, List<PlantedPiece> all, int c, float along, int side, int row)
    {
        var course = land.courses[c];
        int i = (int)along * 2 + (side + 1) / 2, j = 500 + c * 10 + row;
        var s = course.At(along + (U(land, i, j, 1) - 0.5f) * 4f);
        if (s.sand > 0.3f) return;
        float off = s.half + (row == 0 ? 1.7f + 2.4f * U(land, i, j, 2) : row == 1 ? 5f + 4f * U(land, i, j, 2) : 10f + (TreesWide - 10f) * U(land, i, j, 2));
        var p = s.at + new Vector2(-s.way.y, s.way.x) * (side * off);
        float grove = RiverNoise.At(land.seed + 95, p.x / 31f, p.y / 31f) + 0.35f * RiverNoise.At(land.seed + 96, p.x / 9f, p.y / 9f);
        if (U(land, i, j, 3) > Mathf.Clamp01(0.42f + 1.5f * grove) || RiverMouth.SandBeside(land, p) > 0.25f || Kept(land, things, p, 1.2f)) return;
        var here = land.At(p);
        float level = land.LevelBeside(p), up = here.ground - level;
        if (here.bare > 0.15f || here.level > here.ground - 0.35f || level < -100f && row < 2 || up < 0.45f && row < 2) return;
        if (Mathf.Abs(land.At(p + Vector2.right).ground - land.At(p - Vector2.right).ground) > 2.4f || Mathf.Abs(land.At(p + Vector2.up).ground - land.At(p - Vector2.up).ground) > 2.4f) return;
        if (RiverColumnsLaid.By(land.walls, p, OffColumns)) return;
        bool oak = row == 2 ? U(land, i, j, 4) < 0.7f : row == 1 && U(land, i, j, 4) < 0.25f, may = !oak && U(land, i, j, 5) < 0.45f;
        float room = oak ? 7f : may ? 3.2f : 2.7f;
        if (all.Exists(t => (t.Local - p).magnitude < room + (t.kind == IslandPlant.Oak ? 3f : 0.4f))) return;
        float size = oak ? Mathf.Lerp(0.75f, 1.15f, U(land, i, j, 6)) : may ? Mathf.Lerp(0.7f, 1.2f, U(land, i, j, 6)) : Mathf.Lerp(0.75f, 1.2f, U(land, i, j, 6));
        all.Add(new PlantedPiece { kind = oak ? IslandPlant.Oak : may ? IslandPlant.Hawthorn : IslandPlant.Birch, shape = (byte)(U(land, i, j, 7) * (oak ? 2.99f : 1.99f)), at = new Vector3(p.x, here.ground - 0.12f, p.y), size = size, high = size, turn = U(land, i, j, 8) * 360f, stem = (oak ? 0.45f : 0.16f) * size, up = Vector3.up });
    }
}
