// The eyes the Door is judged from (#1660), and what the experiment's quick ray tracer draws from them: the broken stone, the ground where no stone is broken, the fallen stones, each hit painted old or fresh, stained, grown over or wet.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class DoorEyes
{
    public static readonly Eye[] All =
    {
        new("far", new Vector3(-8000f, 6f, -10f), new Vector3(0f, 130f, -10f), 9f),
        new("three", new Vector3(-3000f, 6f, -300f), new Vector3(0f, 120f, 0f), 22f),
        new("one", new Vector3(-1350f, 6f, 60f), new Vector3(0f, 125f, 10f), 46f),
        new("off", new Vector3(-690f, 5f, -60f), new Vector3(-330f, 88f, 10f), 74f),
        new("gully", new Vector3(-640f, 5f, 330f), new Vector3(-330f, 82f, 190f), 66f),
        new("arch", new Vector3(-520f, 5f, -14f), new Vector3(-330f, 62f, -8f), 78f),
        new("leg", new Vector3(-425f, 5f, -30f), new Vector3(-350f, 26f, 60f), 72f),
        new("roof", new Vector3(-372f, 6f, -12f), new Vector3(-310f, 70f, -9f), 84f),
        new("bay", new Vector3(20f, 5f, -20f), new Vector3(-300f, 74f, 20f), 70f),
        new("sunset", new Vector3(-95f, 6f, -13f), new Vector3(-300f, 60f, -10f), 74f),
        new("wall", new Vector3(-30f, 5f, 90f), new Vector3(-110f, 82f, 230f), 78f),
        new("north", new Vector3(-420f, 5f, 760f), new Vector3(-120f, 100f, 380f), 62f),
        new("south", new Vector3(-420f, 5f, -760f), new Vector3(-150f, 100f, -360f), 62f),
        new("village", new Vector3(331f, 6.5f, -24f), new Vector3(-300f, 62f, -8f), 66f),
        new("path", new Vector3(-262f, 212f, -181f), new Vector3(-320f, 175f, -20f), 74f),
    };

    public static bool Sees(Eye e, Vector2 tile, float reach)
    {
        var to = tile - new Vector2(e.at.x, e.at.z);
        var way = new Vector2(e.look.x - e.at.x, e.look.z - e.at.z).normalized;
        float off = to.magnitude;
        if (off < 110f) return true;
        if (off > reach && e.at.magnitude < 2000f) return false;
        return Vector2.Angle(to, way) < e.lens * 0.5f + Mathf.Rad2Deg * 75f / off;
    }
}

public sealed class DoorSeen
{
    const int GroundMark = -1;
    readonly DoorBig big;
    readonly Rays rays;

    public DoorSeen(DoorBig big, IReadOnlyList<DoorPiece> pieces)
    {
        this.big = big;
        var at = new List<Vector3>();
        var tris = new List<int>();
        var marks = new List<int>();
        foreach (var p in pieces)
        {
            int from = at.Count;
            at.AddRange(p.at);
            foreach (int t in p.tris) tris.Add(from + t);
            foreach (byte l in p.look) marks.Add(l);
            foreach (var s in p.stones)
            {
                int first = at.Count;
                at.AddRange(s.stood);
                foreach (var r in s.rings)
                    for (int i = 1; i + 1 < r.Length; i++)
                    {
                        tris.Add(first + r[0]);
                        tris.Add(first + r[i]);
                        tris.Add(first + r[i + 1]);
                        marks.Add(256 + s.leaf + 64 * (s.winter > 36 ? 1 : 0));
                    }
            }
        }
        int ground = at.Count;
        for (int j = 0; j < DoorBig.Side; j++)
            for (int i = 0; i < DoorBig.Side; i++)
            {
                var p = DoorBig.At(i, j);
                at.Add(new Vector3(p.x, big.now[j * DoorBig.Side + i], p.y));
            }
        for (int j = 0; j < DoorBig.Side - 1; j++)
            for (int i = 0; i < DoorBig.Side - 1; i++)
            {
                int k = j * DoorBig.Side + i;
                if (pieces.Count > 0 && big.rocky[k] > 2f && big.rocky[k + 1] > 2f && big.rocky[k + DoorBig.Side] > 2f && big.rocky[k + DoorBig.Side + 1] > 2f || big.now[k] < -8f && pieces.Count > 0) continue;
                tris.AddRange(new[] { ground + k, ground + k + DoorBig.Side, ground + k + 1, ground + k + 1, ground + k + DoorBig.Side, ground + k + DoorBig.Side + 1 });
                marks.Add(GroundMark);
                marks.Add(GroundMark);
            }
        rays = new Rays(at, tris, marks);
    }

    static float N(float x, float y, int salt) => Shaping.Noise(x, y, salt);

    Glow Paint(int mark, Vector3 at, Vector3 n, float far)
    {
        float s = at.x * 0.8f + at.z * 0.9f, grain = far < 160f ? 0.5f * N(s / 0.22f, at.y / 0.22f + at.x, 71) + 0.7f * N(s / 0.9f, at.y / 0.8f + at.x * 0.5f, 72) : 0f, broad = N(at.x / 17f + at.y / 29f, at.z / 17f - at.y / 31f, 73);
        Glow old = new Glow(0.17f, 0.146f, 0.118f), fresh = new Glow(0.33f, 0.295f, 0.245f), stain = new Glow(0.06f, 0.054f, 0.048f);
        var turf = new Glow(0.062f + 0.015f * broad, 0.08f + 0.012f * broad, 0.027f) * (0.85f + 0.3f * grain);
        Glow c;
        if (mark == GroundMark)
        {
            if (at.y < 2.2f) return new Glow(0.5f, 0.42f, 0.29f);
            return Glow.Lerp(turf, old, Mathf.Clamp01((0.62f - n.y) * 5f));
        }
        if (mark >= 256)
        {
            int k = mark - 256;
            c = Glow.Lerp(old, fresh, k >= 64 ? 0.85f : 0.25f) * (0.85f + 0.3f * Shaping.Unit(k, 1, 74) + 0.2f * grain);
            return at.y < 1.3f + 0.5f * broad ? Glow.Lerp(c, stain, 0.75f) : c;
        }
        float tone = (mark >> 2 & 7) / 7f, young = (mark & 3) / 3f;
        bool soft = (mark & 32) != 0, column = (mark & 64) != 0, heap = (mark & 128) != 0;
        if (heap)
        {
            c = Glow.Lerp(old, fresh, 0.3f) * (0.8f + 0.35f * grain + 0.2f * broad);
            c = Glow.Lerp(c, turf, Mathf.Clamp01((at.y - 5f) / 6f + 1.4f * broad + 0.4f * grain - 0.5f));
            return at.y < 1.2f ? Glow.Lerp(c, stain, 0.7f) : c;
        }
        c = Glow.Lerp(old, new Glow(0.2f, 0.115f, 0.075f), soft ? 0.45f + 0.3f * broad : 0f) * ((column ? 0.62f + 0.62f * tone : 0.78f + 0.4f * tone) + 0.16f * broad + 0.16f * grain);
        float run = N(s / 2.1f, at.y / 34f, 74) + 0.6f * N(s / 0.7f, at.y / 15f, 75);
        float dirty = Mathf.Clamp01(0.28f + 0.75f * run + 0.5f * broad) * Mathf.Clamp01(1.1f - Mathf.Abs(n.y));
        c = Glow.Lerp(c, stain, dirty * 0.74f * (1f - young));
        c = Glow.Lerp(c, fresh * (0.9f + 0.2f * tone + 0.15f * grain), young * (soft ? 0.35f : 0.8f));
        float moss = Mathf.Clamp01((n.y - 0.18f) * 1.7f + 0.8f * broad + 0.35f * grain - 0.15f) * (1f - young) * Mathf.Clamp01((at.y - 5f) / 8f);
        c = Glow.Lerp(c, new Glow(0.1f, 0.115f, 0.05f), 0.7f * moss);
        float grass = Mathf.Clamp01((n.y - 0.56f + 0.13f * broad + 0.1f * grain) * 6f) * Mathf.Clamp01((at.y - 5f) / 5f) * (1f - 0.92f * young);
        c = Glow.Lerp(c, turf, grass);
        return at.y < 1.9f + 0.7f * broad ? Glow.Lerp(c, stain * 0.7f, 0.85f) : c;
    }

    public void Draw(Eye e, string light, int wide, bool grey, int each, string path)
    {
        var (high, from) = light switch { "low" => (14f, 262f), "sunset" => (7.5f, 270f), "dawn" => (6f, 90f), "west" => (38f, 246f), "side" => (40f, 190f), _ => (58f, 205f) };
        new Picture { eye = e.at, look = e.look, lens = e.lens, wide = wide, high = wide * 9 / 16, each = each, skies = 3, sea = 0f, haze = 14000f, sunHigh = high, sunFrom = from, paint = grey ? (_, _, _, _) => new Glow(0.17f, 0.17f, 0.17f) : Paint }.Draw(rays, path);
    }
}
