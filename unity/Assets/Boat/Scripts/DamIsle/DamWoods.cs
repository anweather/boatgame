using System.Collections.Generic;
using UnityEngine;

// What grows on the dam's island (701), by the castle island's plants: pines on the ridges and in the cracks, broad-leaved wood where soil lies, ferns and tufts where the dam weeps, reeds at the lake's head, nothing on the ring the lake leaves bare.
public sealed class DamWoods
{
    public readonly List<CastleIsleWoods.Stand> all = new();
    readonly DamLand land;
    int turn;

    float U(float a, float b) => Mathf.Lerp(a, b, Seeded.Unit(DamSite.Seed, 97, turn++));

    public DamWoods(DamLand land, DamWall wall)
    {
        this.land = land;
        Woods();
        Weeping(wall);
        Shore();
        Broken();
        Rough();
    }

    void Rough()
    {
        for (int k = 0; k < 5200; k++)
        {
            var p = new Vector2(U(-66f, 66f), U(-240f, -118f));
            float y = land.Height(p), up = land.Up(p).y, rich = DamNoise.Heaped(p, 12f, 72);
            if (y < 2.6f || up > 0.93f && U(0f, 1f) < 0.35f || rich < 0.40f || !Clear(p) || Way(p) < 0.15f || land.stream.From(p, out _) < 6f) continue;
            bool steep = up < 0.62f;
            if (steep && U(0f, 1f) < 0.55f) continue;
            if (U(0f, 1f) < (steep ? 0.40f : 0.10f)) Thicket(p, steep ? 1 : 3, steep ? 0.7f : 1f);
            else Stand(CastleIsleTree.Tuft, new Vector3(p.x, y - (steep ? 0.22f : 0.03f), p.y), U(0.8f, 2.1f), U(-0.3f, 0.9f));
        }
    }

    void Thicket(Vector2 p, int most, float size)
    {
        int many = 1 + (int)U(0f, most + 0.99f);
        float way = U(0f, 6.283f), tone = U(-0.6f, 0.5f);
        for (int k = 0; k < many; k++)
        {
            var at = p + new Vector2(Mathf.Sin(way + k * 2.1f), Mathf.Cos(way + k * 2.1f)) * (k == 0 ? 0f : U(0.35f, 0.9f));
            if (Way(at) < 0.4f || !Clear(at)) continue;
            float own = size * (k == 0 ? U(0.42f, 0.78f) : U(0.22f, 0.5f));
            Stand(CastleIsleTree.Scrub, new Vector3(at.x, land.Height(at) - own * U(0.18f, 0.42f), at.y), own, tone + U(-0.25f, 0.25f));
        }
        for (int k = 0; k < most + 1; k++)
        {
            var at = p + new Vector2(U(-1.1f, 1.1f), U(-1.1f, 1.1f));
            if (Way(at) > 0.2f && Clear(at)) Stand(k % 3 == 0 ? CastleIsleTree.Hanging : CastleIsleTree.Tuft, new Vector3(at.x, land.Height(at) - 0.03f, at.y), U(0.9f, 1.9f), tone + U(-0.2f, 0.8f));
        }
    }

    void Stand(CastleIsleTree t, Vector3 at, float size, float tone) => all.Add(new CastleIsleWoods.Stand(t, (int)U(0f, CastlePlants.Forms(t) - 0.01f), at, U(0f, 6.283f), size, tone, 0));

    float Way(Vector2 p)
    {
        float far = 1e9f;
        foreach (var w in land.ways) far = Mathf.Min(far, w.From(p, out _) - w.half);
        return far;
    }

    static bool Clear(Vector2 p)
    {
        var (s, off) = DamSite.On(p);
        bool dam = Mathf.Abs(s) < 43f && off < 9f && off > -22f, spill = Mathf.Abs(Vector2.Dot(p - DamSpill.From, new Vector2(DamSpill.Goes.y, -DamSpill.Goes.x))) < 7.5f && Vector2.Dot(p - DamSpill.From, DamSpill.Goes) > -8f && Vector2.Dot(p - DamSpill.From, DamSpill.Goes) < DamSpill.Long + 6f;
        return !dam && !spill;
    }

    void Woods()
    {
        const float Each = 6.4f;
        for (float z = -300f; z < 290f; z += Each)
            for (float x = -310f; x < 310f; x += Each) Wood(new Vector2(x + U(-3f, 3f), z + U(-3f, 3f)));
    }

    bool Bare(Vector2 p, float y, float up, float soil)
    {
        float lake = DamLand.Lake(p), way = p.y < 60f && Mathf.Abs(p.x) < 115f && p.y > -260f ? Way(p) : 99f;
        bool drowned = lake < 1.06f && y < 33.5f || DamBody.InLake(p.x, p.y) && y < 31.9f && lake < 1.5f, gap = p.y < -120f && Mathf.Abs(p.x) < 34f && (y < 9f || soil < 0.5f);
        return y < 3.2f || drowned || gap || up < 0.56f || !Clear(p) || way < 2.2f || (p - DamSite.Lookout).magnitude < 8f;
    }

    void Wood(Vector2 p)
    {
        float y = land.Height(p), up = land.Up(p).y, soil = DamNoise.Heaped(p, 55f, 70);
        if (Bare(p, y, up, soil)) return;
        if (up < 0.76f || y > 84f + 20f * soil)
        {
            if (U(0f, 1f) < 0.55f) Stand(CastleIsleTree.BlackPine, new Vector3(p.x, y - 0.35f, p.y), U(0.45f, 0.95f), U(-0.5f, 0.4f));
            else if (U(0f, 1f) < 0.6f) Stand(CastleIsleTree.Scrub, new Vector3(p.x, y - 0.1f, p.y), U(0.8f, 1.5f), U(-0.5f, 0.6f));
            return;
        }
        if (soil < 0.36f)
        {
            Stand(CastleIsleTree.Scrub, new Vector3(p.x, y - 0.1f, p.y), U(0.8f, 1.6f), U(-0.3f, 0.8f));
            return;
        }
        float pick = U(0f, 1f) + (y - 45f) * 0.006f;
        var tree = pick > 0.72f ? CastleIsleTree.RedPine : pick > 0.45f ? CastleIsleTree.Oak : pick > 0.16f ? CastleIsleTree.Glossy : CastleIsleTree.Camphor;
        Stand(tree, new Vector3(p.x, y - 0.3f, p.y), U(0.72f, 1.2f), U(-0.6f, 0.6f));
    }

    void Weeping(DamWall wall)
    {
        foreach (var (at, wet, s) in wall.ledges)
        {
            bool climbed = s < -1f && s > -18f;
            if (U(0f, 1f) < wet * 0.8f) Stand(U(0f, 1f) < 0.5f ? CastleIsleTree.Hanging : CastleIsleTree.Tuft, at + new Vector3(U(-0.3f, 0.3f), -0.03f, 0f), U(0.8f, 1.7f), U(-0.8f, 0.1f));
            if (U(0f, 1f) < 0.17f + 0.30f * wet) Stand(CastleIsleTree.Tuft, at + new Vector3(U(-0.4f, 0.4f), -0.03f, 0f), U(0.6f, 1.3f), U(-0.5f, 0.6f));
            if (!climbed && at.y > 13f && U(0f, 1f) < 0.055f) Stand(CastleIsleTree.Scrub, at + new Vector3(0f, -0.15f, 0f), U(0.45f, 0.9f), U(-0.6f, 0.4f));
        }
    }

    void Shore()
    {
        for (int k = 0; k < 2600; k++)
        {
            float a = U(0f, 6.283f), r = U(0.97f, 1.12f);
            var p = DamSite.Basin + new Vector2(Mathf.Sin(a) * 64f, Mathf.Cos(a) * 76f) * r;
            float y = land.Height(p);
            if (p.y > 40f && y > 29.75f && y < 30.6f) Stand(CastleIsleTree.Reed, new Vector3(p.x, y - 0.1f, p.y), U(0.7f, 1.2f), U(-0.2f, 0.9f));
            else if (y > 32.2f && y < 36f && land.Up(p).y > 0.7f && Clear(p) && Way(p) > 0.4f) Stand(CastleIsleTree.Tuft, new Vector3(p.x, y - 0.02f, p.y), U(0.8f, 1.8f), U(-0.4f, 0.8f));
        }
        for (int k = 0; k < 1500; k++)
        {
            var p = new Vector2(U(-34f, 34f), U(-236f, -130f));
            float y = land.Height(p);
            if (y < 2.2f || land.Up(p).y < 0.7f || !Clear(p) || Way(p) < 0.3f || land.stream.From(p, out _) < 5.5f) continue;
            if (U(0f, 1f) < 0.93f) Stand(CastleIsleTree.Tuft, new Vector3(p.x, y - 0.03f, p.y), U(0.7f, 1.7f), U(-0.6f, 0.6f));
            else Thicket(p, 2, 0.8f);
        }
    }

    void Broken()
    {
        for (int k = 0; k < 620; k++)
        {
            var p = new Vector2(U(-32f, 32f), U(-244f, -132f));
            float y = land.Height(p), far = land.stream.From(p, out _);
            if (Way(p) < 1f || !Clear(p) || y > 14f || far < 2.2f && U(0f, 1f) < 0.7f) continue;
            float size = far < 8f ? U(0.25f, 0.7f) : U(0.2f, 0.6f);
            Stand(CastleIsleTree.Stone, new Vector3(p.x, y - 0.12f * size, p.y), size, U(-0.6f, 0.5f));
        }
        for (int k = 0; k < 420; k++)
        {
            float a = U(0f, 6.283f), r = U(0.45f, 1.05f);
            var p = DamSite.Basin + new Vector2(Mathf.Sin(a) * 64f, Mathf.Cos(a) * 76f) * r;
            if ((p - DamSite.Street).magnitude < 28f || Way(p) < 1.2f || p.y < -98f) continue;
            float size = 0.18f + 0.62f * U(0f, 1f) * U(0f, 1f);
            Stand(CastleIsleTree.Stone, new Vector3(p.x, land.Height(p) - 0.12f * size, p.y), size, U(-0.2f, 0.9f));
        }
    }
}
