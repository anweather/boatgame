// What grows and lives at the water of the strange islands (#1756), one or two things each, of what the island has already: small caps in clumps and glowing moss by the streams of the mushroom wood and the lantern moss, with newts on the wet stones; iron beard along the red streams, and rust beetles that run under a stone; lilac grass and pale shrimps in the geode's clear pools; fireweed and fire lilies on the ash. Plain sums, the same on every machine.
using System.Collections.Generic;
using UnityEngine;

public static class RiverStrange
{
    public const float Every = 0.95f, Wide = 7f, CompanyEvery = 11f;

    public static bool Is(RiverClad clad) => clad is RiverClad.Caps or RiverClad.Iron or RiverClad.Crystal or RiverClad.Ash;

    public static RiverClad Of(string biome) => biome switch
    {
        "fungus" or "glowmoss" => RiverClad.Caps,
        "rust" => RiverClad.Iron,
        "geode" => RiverClad.Crystal,
        PlantFields.ConeBiome => RiverClad.Ash,
        _ => RiverClad.Bare,
    };

    static float U(RiverLand land, int i, int j, int what) => RiverNoise.Hash(land.seed + 240 + what, i, j);

    public static List<PlantedPiece> Grow(RiverLand land, RiverThings things)
    {
        var into = new List<PlantedPiece>();
        var known = new HashSet<(int, int)>();
        foreach (var course in land.courses)
            for (int k = 0; k < course.steps.Length; k += 8) Round(land, things, course.steps[k].at, known, into);
        return into;
    }

    static void Round(RiverLand land, RiverThings things, Vector2 at, HashSet<(int, int)> known, List<PlantedPiece> into)
    {
        int i0 = Mathf.FloorToInt((at.x - Wide) / Every), j0 = Mathf.FloorToInt((at.y - Wide) / Every), wide = Mathf.CeilToInt(2f * Wide / Every) + 1;
        for (int o = 0; o < wide * wide; o++)
            if (known.Add((i0 + o % wide, j0 + o / wide))) One(land, things, i0 + o % wide, j0 + o / wide, into);
    }

    static void One(RiverLand land, RiverThings things, int i, int j, List<PlantedPiece> into)
    {
        var p = new Vector2((i + U(land, i, j, 0)) * Every, (j + U(land, i, j, 1)) * Every);
        var here = land.At(p);
        float level = here.level > -100f ? here.level : land.LevelBeside(p), up = here.ground - level;
        if (level < -100f || up < 0.05f || here.beyond > Wide || here.sand > 0.5f || things.kept.Exists(k => (new Vector2(k.x, k.y) - p).sqrMagnitude < k.z * k.z)) return;
        float steep = Mathf.Max(Mathf.Abs(land.At(p + new Vector2(0.5f, 0f)).ground - here.ground), Mathf.Abs(land.At(p + new Vector2(0f, 0.5f)).ground - here.ground)) * 2f;
        float clump = 0.65f * RiverNoise.At(land.seed + 251, p.x / 3.4f, p.y / 3.4f) + 0.35f * RiverNoise.At(land.seed + 252, p.x / 11f, p.y / 11f), wet = RiverNoise.Ease(1.1f, 0.2f, up) * RiverNoise.Ease(5f, 1f, here.beyond);
        if (!Picked(land.clad, U(land, i, j, 2), clump, wet, steep, up, out var kind, out int shapes, out float size, out float sunk)) return;
        float turn = U(land, i, j, 3);
        size *= 0.8f + 0.5f * U(land, i, j, 4);
        into.Add(new PlantedPiece { kind = kind, shape = (byte)((int)(turn * 97f) % shapes), at = new Vector3(p.x, here.ground - sunk, p.y), size = size, high = size, turn = turn * 360f, up = Vector3.up });
    }

    static bool Picked(RiverClad clad, float pick, float clump, float wet, float steep, float up, out IslandPlant kind, out int shapes, out float size, out float sunk)
    {
        (kind, shapes, size, sunk) = (IslandPlant.SmallCaps, 2, 1f, 0.03f);
        float open = Mathf.Clamp01(0.35f + 1.6f * clump);
        if (clad == RiverClad.Caps)
        {
            if (steep < 0.9f && pick < 0.34f * open * wet) return true;
            (kind, size, sunk) = (IslandPlant.GlowMoss, 0.85f, 0f);
            return steep < 0.5f && pick > 1f - 0.42f * wet * Mathf.Clamp01(0.4f - 1.5f * clump);
        }
        if (steep > 0.8f) return false;
        if (clad == RiverClad.Iron)
        {
            (kind, size) = (IslandPlant.IronBeard, 0.75f);
            return pick < 0.7f * open * wet;
        }
        if (clad == RiverClad.Crystal)
        {
            (kind, size) = (IslandPlant.LilacGrass, 0.8f);
            return pick < 0.55f * open * wet;
        }
        if (up < 0.35f) return false;
        (kind, size) = pick > 0.5f ? (IslandPlant.FireLily, 0.85f) : (IslandPlant.Fireweed, 0.8f);
        return pick > 0.965f || pick < 0.2f * Mathf.Clamp01(1.8f * clump);
    }

    public static void Lives(RiverLand land, RiverThings things, RiverLife life)
    {
        if (land.clad == RiverClad.Ash) return;
        for (int c = 0; c < land.courses.Count; c++)
        {
            float last = 0f;
            for (int k = 16; k < land.courses[c].steps.Length - 16; k++)
            {
                var s = land.courses[c].steps[k];
                float along = k * RiverCourse.Every;
                if (along - last < CompanyEvery || s.sand > 0.2f || s.fall > 0.4f || (land.clad == RiverClad.Crystal ? s.deep < 0.5f || s.quick > 0.12f : s.quick > 0.35f)) continue;
                last = along;
                int many = 2 + (int)(3.99f * U(land, k, c, 5));
                for (int n = 0; n < many; n++) Company(land, things, s, k * 7 + n, c, life);
            }
        }
    }

    static void Company(RiverLand land, RiverThings things, in RiverStep s, int own, int c, RiverLife life)
    {
        float side = Mathf.Abs(s.bend) > 0.15f ? Mathf.Sign(s.bend) : U(land, own, c, 6) < 0.5f ? -1f : 1f;
        var body = land.clad == RiverClad.Crystal ? RiverBody.Shrimp : land.clad == RiverClad.Iron ? RiverBody.Beetle : RiverBody.Newt;
        float off = body == RiverBody.Shrimp ? s.half * 0.7f * U(land, own, c, 7) : body == RiverBody.Beetle ? s.half + 0.3f + 1.2f * U(land, own, c, 7) : s.half * (0.78f + 0.3f * U(land, own, c, 7));
        var across = new Vector2(-s.way.y, s.way.x) * side;
        var home = s.at + across * off + s.way * (2.4f * (U(land, own, c, 8) - 0.5f));
        var hides = body == RiverBody.Shrimp ? home + s.way * 0.8f - across * 0.3f : body == RiverBody.Newt ? home - across * 0.9f : Shelter(things, home, home + across * 0.9f);
        var here = land.At(home);
        if (body == RiverBody.Beetle ? here.Deep > -0.02f : here.Deep < (body == RiverBody.Shrimp ? 0.25f : 0.03f) || here.Deep > 0.9f) return;
        float over = body == RiverBody.Shrimp ? here.Deep * 0.45f : 0f;
        life.trout.Add(new RiverTrout { body = body, home = new Vector3(home.x, here.ground + over, home.y), hides = new Vector3(hides.x, land.At(hides).ground + over * 0.3f, hides.y), up = new Vector3(-s.way.x, 0f, -s.way.y), own = U(land, own, c, 9), size = 0.8f + 0.5f * U(land, own, c, 10) });
    }

    static Vector2 Shelter(RiverThings things, Vector2 home, Vector2 otherwise)
    {
        float least = 2.6f * 2.6f;
        foreach (var stone in things.stones)
        {
            var at = new Vector2(stone.at.x, stone.at.z);
            if (stone.size.x < 0.35f || (at - home).sqrMagnitude >= least) continue;
            (least, otherwise) = ((at - home).sqrMagnitude, at);
        }
        return otherwise;
    }
}
