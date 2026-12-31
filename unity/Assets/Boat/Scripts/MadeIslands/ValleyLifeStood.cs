using System.Collections.Generic;
using UnityEngine;

// What stands by itself on the Valley Island (#1770, ValleyLife): a few great oaks alone in the meadow, the alders and willows of the river's banks and the lake's shore, each on its own dry foot of ground, and the ashes and thorns behind the crag at the valley's head, and the ferns in the steep ground beside each fall.
public sealed partial class ValleyLife
{
    const float SlotLeast = 3f, SlotMost = 26f, UnderTheRim = 5.5f, BareTower = 12f;

    float Round(int c, Grows of, int reach)
    {
        int found = 0, all = 0, i = c % land.wide, j = c / land.wide;
        for (int y = Mathf.Max(0, j - reach); y <= Mathf.Min(land.wide - 1, j + reach); y++)
            for (int x = Mathf.Max(0, i - reach); x <= Mathf.Min(land.wide - 1, i + reach); x++, all++)
                if (grows[y * land.wide + x] == of) found++;
        return found / (float)all;
    }

    void Old()
    {
        var found = new List<(float worth, int c)>();
        for (int c = 0; c < grows.Length; c++)
            if (grows[c] == Grows.Meadow && soil.v[c] > 0.5f && slope.v[c] < 0.2f && land.v[c] > 3f && toStream.v[c] is > 17f and < 200f && Round(c, Grows.Meadow, 3) > 0.9f) found.Add((soil.v[c] + 0.4f * herds.v[c] + 0.6f * U(c, 21), c));
        found.Sort((a, b) => a.worth != b.worth ? b.worth.CompareTo(a.worth) : a.c.CompareTo(b.c));
        var at = new List<Vector2>();
        foreach (var (_, c) in found)
        {
            var p = land.At(c) + new Vector2(U(c, 22) - 0.5f, U(c, 23) - 0.5f) * Cell;
            if (at.Count >= OldOaks) break;
            if (at.Exists(q => (q - p).magnitude < 75f)) continue;
            at.Add(p);
            Stand(IslandPlant.Oak, p, Mathf.Lerp(1.5f, 2.1f, U(c, 24)), 0.45f, 5.4f, c, 0.2f, true);
        }
    }

    void Stand(IslandPlant kind, Vector2 p, float size, float stem, float crown, int salted, float sunk, bool old = false) => grown.stood.Add(new LivingStood { kind = kind, shape = (byte)(U(salted, 31) * 2.99f), at = p, size = size, high = size * Mathf.Lerp(0.92f, 1.1f, U(salted, 32)), turn = 360f * U(salted, 33), stem = stem * size, crown = crown * size, sunk = sunk, old = old, footed = !old, foot = river.At(p).ground });

    void Banks()
    {
        for (int c = 0; c < river.courses.Count; c++)
        {
            float length = river.courses[c].Length;
            for (int k = 0; 5f + 3.1f * k < length - 5f; k++)
            {
                Beside(c, 5f + 3.1f * k, -1);
                Beside(c, 5f + 3.1f * k, 1);
            }
        }
        foreach (var still in river.stills)
            for (int k = 0; still.kind == RiverStill.Kind.Lake && k < 72; k++) Round(still, k);
    }

    void Beside(int c, float along, int side)
    {
        var course = river.courses[c];
        int salted = c * 40009 + (int)(along * 10f) * 2 + (side + 1) / 2;
        var s = course.At(along);
        if (s.sand > 0.2f || s.fall > 0.6f) return;
        float wide = course.steps[course.steps.Length / 2].half > 1.4f ? 13f : 7f;
        var p = s.at + new Vector2(-s.way.y, s.way.x) * (side * (s.half + Mathf.Lerp(1.8f, wide, U(salted, 61) * U(salted, 62) + 0.15f * U(salted, 63))));
        float grove = Grove(p) + 0.4f * RiverNoise.At(Seed + 6, p.x / 11f, p.y / 11f);
        if (grove > 0.02f + 0.5f * U(salted, 64)) Bank(p, s.quick < 0.35f && U(salted, 65) < 0.22f, salted, 0.35f);
    }

    static float Grove(Vector2 p) => RiverNoise.At(Seed + 5, p.x / 37f, p.y / 37f);

    void Round(RiverStill still, int k)
    {
        int salted = 900001 + still.seed * 101 + k;
        float turn = (k + 0.7f * U(salted, 66)) / 72f, wide = 1.02f + 0.16f * U(salted, 67);
        var p = still.at + new Vector2(RiverNoise.Wave(turn + 0.25f) * still.half.x, RiverNoise.Wave(turn) * still.half.y) * wide;
        if (Grove(p) > -0.05f) Bank(p, U(salted, 68) < 0.5f, salted, 0.3f);
    }

    void Crag()
    {
        var wall = river.walls.Find(w => w.hollowDeep > 1f);
        if (wall == null) return;
        for (int k = 1; k < wall.line.Count; k++)
        {
            Vector2 a = wall.line[k - 1], along = wall.line[k] - a, behind = new Vector2(-along.y, along.x).normalized;
            for (float gone = 0f; gone < along.magnitude; gone += 0.62f) Behind(wall, a + along.normalized * gone, behind, 700001 + k * 997 + (int)(gone * 10f));
        }
    }

    float ToTheTop(RiverWall wall, Vector2 at, Vector2 behind)
    {
        float off = SlotLeast;
        while (off < SlotMost && river.At(at + behind * off).ground < wall.top(at + behind * off) - UnderTheRim) off += 1f;
        return off;
    }

    void Behind(RiverWall wall, Vector2 at, Vector2 behind, int salted)
    {
        float off = ToTheTop(wall, at, behind);
        if (off >= SlotMost) return;
        bool ash = U(salted, 74) < 0.55f, may = !ash && U(salted, 74) < 0.85f;
        var p = at + behind * (off + 3.5f * U(salted, 72) * U(salted, 78));
        if (U(salted, 71) < 0.5f || Mathf.Abs(p.x - ValleyRiver.Tower) < ValleyRiver.TowerHalf + BareTower) return;
        if (under.rock == ValleyRock.Broken && p.x > BrokenCrag.BareFrom && p.x < BrokenCrag.BareTo) return;
        float size = (0.75f + 0.5f * U(salted, 73)) * (ash ? 0.62f : 1.1f);
        grown.stood.Add(new LivingStood
        {
            kind = ash ? IslandPlant.Ash : may ? IslandPlant.Hawthorn : IslandPlant.Gorse, shape = (byte)(U(salted, 75) * 1.99f), at = p, size = size, high = size, turn = 360f * U(salted, 76),
            stem = (ash ? 0.45f : may ? 0.16f : 0f) * size, crown = (ash ? 5.4f : may ? 2f : 0f) * size, sunk = 0.1f, old = true, footed = true, foot = river.At(p).ground,
        });
    }

    void FallSides()
    {
        foreach (var fall in river.EveryFall)
            for (int k = 0; fall.High > 1.2f && k < 900; k++) FallSide(fall, k);
    }

    void InTheCracks()
    {
        foreach (var wall in river.walls)
        {
            if (!wall.broken || wall.crag) continue;
            int k = 0;
            foreach (var (at, faces) in new RiverRock(RiverWallLine.Of(wall)).Ferns())
            {
                int salted = 950001 + wall.seed * 211 + k++;
                if (river.WaterNear(new Vector2(at.x, at.z), 0f, 0.1f)) continue;
                float size = 0.75f + 0.6f * U(salted, 91);
                grown.stood.Add(new LivingStood { kind = IslandPlant.WallFern, shape = (byte)(U(salted, 92) * 1.99f), at = new Vector2(at.x, at.z), size = size, high = size, turn = Mathf.Atan2(faces.x, faces.y) * Mathf.Rad2Deg, sunk = 0.03f, old = true, footed = true, foot = at.y });
            }
        }
    }

    void FallSide(RiverFall fall, int k)
    {
        int salted = 800001 + fall.lip * 1009 + k;
        float turn = U(salted, 81), far = fall.half + 1.5f + 19f * Mathf.Sqrt(U(salted, 82));
        var p = fall.at + new Vector2(RiverNoise.Wave(turn + 0.25f), RiverNoise.Wave(turn)) * far;
        var here = river.At(p);
        float east = river.At(p + new Vector2(0.7f, 0f)).ground - river.At(p - new Vector2(0.7f, 0f)).ground, north = river.At(p + new Vector2(0f, 0.7f)).ground - river.At(p - new Vector2(0f, 0.7f)).ground, steep = Mathf.Sqrt(east * east + north * north) / 1.4f;
        if (steep < 1.05f || here.Deep > -0.3f || river.WaterNear(p, 0f, 1.6f)) return;
        float size = 0.7f + 0.6f * U(salted, 84);
        grown.stood.Add(new LivingStood { kind = U(salted, 86) < 0.7f ? IslandPlant.WallFern : IslandPlant.BankLedge, shape = (byte)(U(salted, 87) * 1.99f), at = p, size = size, high = size, turn = Mathf.Atan2(-east, -north) * Mathf.Rad2Deg, sunk = 0.08f, old = true, footed = true, foot = here.ground });
    }

    void Bank(Vector2 p, bool willow, int salted, float over)
    {
        var here = river.At(p);
        float up = here.ground - river.LevelBeside(p);
        if (RiverRock.By(river.walls, p, RiverGrowth.OffRock) || here.bare > 0.2f || here.sand > 0.25f || RiverMouth.SandBeside(river, p) > 0.25f || up < over || up > 3.4f || here.Deep > -0.2f) return;
        if (Mathf.Abs(river.At(p + Vector2.right).ground - river.At(p - Vector2.right).ground) > 1.3f || Mathf.Abs(river.At(p + Vector2.up).ground - river.At(p - Vector2.up).ground) > 1.3f) return;
        foreach (var t in grown.stood)
            if ((t.at - p).sqrMagnitude < (willow || t.kind != IslandPlant.Alder ? 42f : 7.8f)) return;
        if (willow) Stand(IslandPlant.Willow, p, Mathf.Lerp(0.7f, 1.05f, U(salted, 69)), 0.42f, 4.4f, salted, 0.12f);
        else Stand(IslandPlant.Alder, p, Mathf.Lerp(0.6f, 1.05f, U(salted, 69)), 0.24f, 2.6f, salted, 0.12f);
    }
}
