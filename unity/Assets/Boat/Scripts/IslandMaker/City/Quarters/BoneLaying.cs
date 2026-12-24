using System;
using System.Collections.Generic;
using UnityEngine;

// How a thing is laid in the bone town: at a place on its ground, clear of the ways, the houses and what is laid already, or near it where there is room.
public sealed class BoneLaying
{
    public readonly GroundWorks ground;
    public readonly List<(KitRecipe recipe, Vector3 corner, float turn)> pieces = new();
    public readonly List<(Vector2 at, float reach)> taken = new();
    public int seed = 1;

    public BoneLaying(GroundWorks ground) => this.ground = ground;

    public float High(Vector2 p) => ground.Height(p.x, p.y);

    public static float ToHouse(BoneHouse h, Vector2 p)
    {
        var d = p - h.at;
        float x = Mathf.Abs(Vector2.Dot(d, h.Across)) - h.wide * 0.5f, z = Mathf.Abs(Vector2.Dot(d, h.Front)) - h.deep * 0.5f;
        return Mathf.Max(x, z);
    }

    public bool Free(Vector2 p, float reach, bool besideWays = false)
    {
        foreach (var w in BoneLandingWays.All)
            if (w.Off(p, out _, out _) < w.half + (besideWays ? 0.05f : reach)) return false;
        foreach (var h in BoneLanding.Houses)
        {
            if (h.kit == BoneLandingKit.Skull ? BoneLandingWays.SkullFloor.Outside(p) < reach + 1.5f : ToHouse(h, p) < reach + 0.1f) return false;
            var d = p - h.Door;
            float ahead = Vector2.Dot(d, h.Front), across = Mathf.Abs(Vector2.Dot(d, h.Across));
            if (ahead > -0.5f && ahead < 2.2f && across < reach + 0.6f) return false;
        }
        foreach (var (at, r) in taken)
            if (Vector2.Distance(at, p) < reach + r) return false;
        return true;
    }

    public KitRecipe Put(string type, float x, float z, float turn, Action<KitRecipe, int> make, float up = 0f, float level = float.NaN, bool near = false)
    {
        var r = BoneParts.Piece(type, ++seed);
        r.nearOnly = near;
        r.Begin(KitPart.Arch, BoneSkin.Ivory);
        make(r, seed * 131 + 7);
        pieces.Add((r, new Vector3(x, (float.IsNaN(level) ? High(new Vector2(x, z)) : level) + up, z), turn));
        return r;
    }

    public bool Loose(string type, float x, float z, float turn, float reach, Action<KitRecipe, int> make, bool near = true, bool besideWays = false, int tries = 13)
    {
        for (int k = 0; k < tries; k++)
        {
            float a = k * 2.399f, off = k == 0 ? 0f : 0.35f * Mathf.Sqrt(k) * (0.6f + reach * 0.5f);
            var p = new Vector2(x + Mathf.Cos(a) * off, z + Mathf.Sin(a) * off);
            if (!Free(p, reach, besideWays)) continue;
            taken.Add((p, reach * 0.8f));
            Put(type, p.x, p.y, turn, make, near: near);
            return true;
        }
        return false;
    }
}
