// The rock round a net of passages: how far any place lies out in the air (above nothing) or inside rock (below), each kind of passage worn to its own shape, joined without an edge, its stones and dripstone standing in it; and what one asks of the place where one stands: the water's level, the way and strength of the air.
using System.Collections.Generic;
using UnityEngine;

public sealed class PassageRock : ICaveRock
{
    public const float Cell = 4f, Beyond = 2.2f, Blend = 0.3f, Dry = -999f, RoomTo = 1.95f, RoomFor = 0.53f;

    public readonly PassageNet net;
    public PassageNet Net => net;
    readonly float west, south;
    readonly int wide, deep;
    readonly int[][] steps, halls, stones;
    readonly int[] ofPassage, ofStep;

    public PassageRock(PassageNet net)
    {
        this.net = net;
        float loX = float.MaxValue, loZ = float.MaxValue, hiX = float.MinValue, hiZ = float.MinValue;
        int count = 0;
        foreach (var p in net.passages)
        {
            foreach (var q in p.points)
            {
                loX = Mathf.Min(loX, q.at.x - 8f);
                loZ = Mathf.Min(loZ, q.at.z - 8f);
                hiX = Mathf.Max(hiX, q.at.x + 8f);
                hiZ = Mathf.Max(hiZ, q.at.z + 8f);
            }
            count += p.points.Length - 1;
        }
        foreach (var h in net.halls)
        {
            loX = Mathf.Min(loX, h.at.x - h.acrossX - 4f);
            loZ = Mathf.Min(loZ, h.at.z - h.acrossZ - 4f);
            hiX = Mathf.Max(hiX, h.at.x + h.acrossX + 4f);
            hiZ = Mathf.Max(hiZ, h.at.z + h.acrossZ + 4f);
        }
        west = loX;
        south = loZ;
        wide = Mathf.CeilToInt((hiX - loX) / Cell) + 1;
        deep = Mathf.CeilToInt((hiZ - loZ) / Cell) + 1;
        var stepsIn = Lists();
        var hallsIn = Lists();
        var stonesIn = Lists();
        ofPassage = new int[count];
        ofStep = new int[count];
        int n = 0;
        for (int p = 0; p < net.passages.Count; p++)
        {
            var points = net.passages[p].points;
            for (int s = 0; s + 1 < points.Length; s++)
            {
                var a = points[s];
                var b = points[s + 1];
                float most = Mathf.Max(a.wide, b.wide) * 0.75f + Beyond;
                ofPassage[n] = p;
                ofStep[n] = s;
                Lay(stepsIn, n, Mathf.Min(a.at.x, b.at.x) - most, Mathf.Min(a.at.z, b.at.z) - most, Mathf.Max(a.at.x, b.at.x) + most, Mathf.Max(a.at.z, b.at.z) + most);
                n++;
            }
        }
        for (int h = 0; h < net.halls.Count; h++)
        {
            var hall = net.halls[h];
            Lay(hallsIn, h, hall.at.x - hall.acrossX - Beyond, hall.at.z - hall.acrossZ - Beyond, hall.at.x + hall.acrossX + Beyond, hall.at.z + hall.acrossZ + Beyond);
        }
        for (int s = 0; s < net.stones.Count; s++)
        {
            var stone = net.stones[s];
            float most = stone.half.x + stone.half.y + stone.half.z + 0.8f;
            if (stone.kind != CaveStoneKind.Block) most = stone.half.x * 1.6f + 1.2f;
            Lay(stonesIn, s, stone.at.x - most, stone.at.z - most, stone.at.x + most, stone.at.z + most);
        }
        steps = Kept(stepsIn);
        halls = Kept(hallsIn);
        stones = Kept(stonesIn);
    }

    List<int>[] Lists()
    {
        var all = new List<int>[wide * deep];
        for (int i = 0; i < all.Length; i++) all[i] = new List<int>();
        return all;
    }

    static int[][] Kept(List<int>[] lists)
    {
        var all = new int[lists.Length][];
        for (int i = 0; i < all.Length; i++) all[i] = lists[i].ToArray();
        return all;
    }

    void Lay(List<int>[] into, int which, float x0, float z0, float x1, float z1)
    {
        int i0 = Mathf.Max(0, Mathf.FloorToInt((x0 - west) / Cell)), i1 = Mathf.Min(wide - 1, Mathf.FloorToInt((x1 - west) / Cell));
        int j0 = Mathf.Max(0, Mathf.FloorToInt((z0 - south) / Cell)), j1 = Mathf.Min(deep - 1, Mathf.FloorToInt((z1 - south) / Cell));
        for (int j = j0; j <= j1; j++)
            for (int i = i0; i <= i1; i++) into[j * wide + i].Add(which);
    }

    int CellOf(float x, float z)
    {
        int i = Mathf.FloorToInt((x - west) / Cell), j = Mathf.FloorToInt((z - south) / Cell);
        return i < 0 || j < 0 || i >= wide || j >= deep ? -1 : j * wide + i;
    }

    static float Least(float a, float b, float over)
    {
        float t = Mathf.Max(over - Mathf.Abs(a - b), 0f) / over;
        return Mathf.Min(a, b) - t * t * over * 0.25f;
    }

    static float Most(float a, float b, float over)
    {
        float t = Mathf.Max(over - Mathf.Abs(a - b), 0f) / over;
        return Mathf.Max(a, b) + t * t * over * 0.25f;
    }

    public float Air(float x, float y, float z)
    {
        int cell = CellOf(x, z);
        if (cell < 0) return -Beyond;
        float air = -Beyond;
        int passage = -1;
        float mine = -Beyond;
        foreach (int n in steps[cell])
        {
            if (ofPassage[n] != passage)
            {
                if (mine > -Beyond) air = Most(air, mine, Blend);
                mine = -Beyond;
                passage = ofPassage[n];
            }
            mine = Mathf.Max(mine, InStep(n, x, y, z));
        }
        if (mine > -Beyond) air = Most(air, mine, Blend);
        foreach (int h in halls[cell]) air = Most(air, InHall(net.halls[h], x, y, z), Blend * 2f);
        if (air < -0.6f) return air;
        foreach (int s in stones[cell]) air = Least(air, OffStone(net.stones[s], x, y, z), net.stones[s].kind == CaveStoneKind.Block ? 0.02f : 0.12f);
        return air;
    }

    float InStep(int n, float x, float y, float z)
    {
        var passage = net.passages[ofPassage[n]];
        int s = ofStep[n];
        var a = passage.points[s];
        var b = passage.points[s + 1];
        if (passage.kind == PassageKind.Shaft) return InShaft(a, b, s == 0, s + 2 == passage.points.Length, x, y, z);
        float dx = b.at.x - a.at.x, dz = b.at.z - a.at.z, px = x - a.at.x, pz = z - a.at.z;
        float long2 = Mathf.Max(dx * dx + dz * dz, 1e-5f), t = Mathf.Clamp01((px * dx + pz * dz) / long2);
        float w = Mathf.Lerp(a.wide, b.wide, t), high = Mathf.Lerp(a.high, b.high, t), h = y - Mathf.Lerp(a.at.y, b.at.y, t);
        if (h < -Beyond || h > high + Beyond) return -Beyond;
        float ox = px - dx * t, oz = pz - dz * t, off = Mathf.Sqrt(ox * ox + oz * oz), half = w * 0.5f;
        if (off > half * 1.5f + Beyond) return -Beyond;
        float side = ox * dz - oz * dx >= 0f ? off : -off;
        bool river = passage.flow > 0f;
        float rough = Mathf.Min(w * (river ? 0.085f : 0.06f), 0.3f), worn = rough * GorgeNoise.At(x / 1.9f, y / 1.5f, z / 1.9f, net.seed + 3) + rough * 0.45f * GorgeNoise.At(x / 0.62f, y / 0.5f, z / 0.62f, net.seed + 4);
        if (passage.flow > 0f && w < 13f) worn += Bed(y + 0.03f * x) * Mathf.Min(0.15f, w * 0.02f) * Mathf.Clamp01((h - passage.points[s].deep + 0.4f) * 2f);
        float under = 0.05f * GorgeNoise.At(x / 0.9f, 2f, z / 0.9f, net.seed + 5) + 0.02f * GorgeNoise.At(x / 0.3f, 5f, z / 0.3f, net.seed + 6);
        if (river) return Mathf.Max(-Beyond, Worn(passage.kind, river, side, h, half, high, x, y, z, worn, under));
        float beds = CaveBeds.Out(x, y, z, net.seed) * Mathf.Min(w * StandsOut(passage.kind), 0.3f);
        if (h < RoomTo) beds = Mathf.Min(beds, Mathf.Max(half - RoomFor, 0f));
        if (passage.kind == PassageKind.Tube && high < RoomTo + 0.2f) beds = Mathf.Min(beds * 0.6f, 0f);
        return Mathf.Max(-Beyond, Worn(passage.kind, river, side, h, half, high, x, y, z, worn - beds, under));
    }

    static float StandsOut(PassageKind kind) => kind switch
    {
        PassageKind.Tube => 0.045f,
        PassageKind.Crawl => 0.06f,
        PassageKind.Squeeze => 0.07f,
        PassageKind.Rift => 0.17f,
        _ => 0.15f,
    };

    float Bed(float y)
    {
        float row = y / 0.58f;
        int id = Mathf.FloorToInt(row);
        float f = row - id, own = GorgeNoise.Hash(id, 5, 9, net.seed + 30) * 2f - 1f, next = GorgeNoise.Hash(id + 1, 5, 9, net.seed + 30) * 2f - 1f;
        return f < 0.78f ? own : Mathf.Lerp(own, next, (f - 0.78f) / 0.22f);
    }

    float Worn(PassageKind kind, bool river, float side, float h, float half, float high, float x, float y, float z, float worn, float under)
    {
        float floor = h - under;
        if (kind == PassageKind.Tube)
        {
            float up = high * 0.58f, q = (h - (high - up)) / up, r = side / half;
            float round = 1f - Mathf.Sqrt(q * q + r * r);
            return Least(round * Mathf.Min(half, up) + worn, floor, 0.35f);
        }
        if (kind == PassageKind.Crawl) return Least(Least(half - Mathf.Abs(side) + worn, floor, Mathf.Min(high, 0.3f)), high - h + worn * (river ? 0.3f : 0.2f), Mathf.Min(high, 0.3f));
        if (kind == PassageKind.Squeeze)
        {
            float lean = side - (h - 1f) * 0.07f;
            return Least(Least(half - Mathf.Abs(lean) + worn * 0.5f, floor, 0.12f), high - h, 0.3f);
        }
        if (kind == PassageKind.Rift)
        {
            float up = Mathf.Clamp01(h / high), narrows = half * (1.12f - 0.8f * up * up);
            float bent = side + 0.16f * GorgeNoise.At(x / 3.1f, y / 1.7f, z / 3.1f, net.seed + 7) * Mathf.Clamp01(half * 1.6f);
            return Least(Least(narrows - Mathf.Abs(bent) + worn, floor, 0.15f), high - h, 0.5f);
        }
        float ledge = 0.3f * half * GorgeNoise.At(x / 6f, y / 0.55f, z / 6f, net.seed + 8), sway = half * 0.5f * GorgeNoise.At(x / 4.2f, y / 1.9f, z / 4.2f, net.seed + 9) * Mathf.Clamp01((h - 1.4f) / 1.5f);
        float slot = half - Mathf.Abs(side + sway) + worn + ledge * (river ? 1f : 0.5f) * Mathf.Clamp01((h - 0.9f) * 0.8f);
        if (kind == PassageKind.Keyhole)
        {
            float radius = Mathf.Max(half * 1.7f, high * 0.2f), top = high - radius * 0.72f, flat = Mathf.Sqrt(side * side / (radius * radius) + (h - top) * (h - top) / (radius * radius * 0.52f));
            float bore = (1f - flat) * radius * 0.72f + worn;
            return Least(Most(Least(slot, top - h, 0.3f), bore, 0.35f), floor, 0.3f);
        }
        return Least(Least(slot, floor, 0.3f), high - h + worn, 0.7f);
    }

    float InShaft(PassagePoint a, PassagePoint b, bool first, bool last, float x, float y, float z)
    {
        float t = Mathf.Clamp01((y - a.at.y) / (b.at.y - a.at.y)), dx = x - Mathf.Lerp(a.at.x, b.at.x, t), dz = z - Mathf.Lerp(a.at.z, b.at.z, t);
        float half = Mathf.Lerp(a.wide, b.wide, t) * 0.5f, off = Mathf.Sqrt(dx * dx + dz * dz);
        bool down = a.at.y > b.at.y;
        float low = Mathf.Min(a.at.y, b.at.y) - y, tall = y - Mathf.Max(a.at.y, b.at.y);
        if (!(down ? last : first)) low -= 1f;
        if (!(down ? first : last)) tall -= 1f;
        float past = Mathf.Max(low, tall);
        if (off > half + Beyond || past > Beyond) return -Beyond;
        float flutes = -CaveBeds.Out(x, y, z, net.seed) * half * 0.17f + half * 0.08f * GorgeNoise.At(x / 0.7f, y / 4f, z / 0.7f, net.seed + 10) + half * 0.1f * GorgeNoise.At(x / 1.6f, y / 1.1f, z / 1.6f, net.seed + 11);
        return Mathf.Max(-Beyond, Least(half - off + flutes - Ledges(x, y, z), -past, 0.3f));
    }

    float Ledges(float x, float y, float z)
    {
        const float apart = 0.36f, wide = 0.23f;
        foreach (var h in net.holds)
        {
            if (h.rope || y < h.from.y - 1f || y > h.to.y + 0.1f) continue;
            float t = (y - h.from.y) / (h.to.y - h.from.y), dx = x - Mathf.LerpUnclamped(h.from.x, h.to.x, t), dz = z - Mathf.LerpUnclamped(h.from.z, h.to.z, t), u = dx * h.outward.z - dz * h.outward.x, out_ = dx * h.outward.x + dz * h.outward.z;
            if (u < -0.62f || u > 0.62f || out_ < -0.6f || out_ > 0.6f) continue;
            int column = Mathf.FloorToInt(u / wide);
            float up = y / apart + 0.5f * (column & 1) + 0.24f * GorgeNoise.Hash(column, 2, 3, net.seed + 21);
            int row = Mathf.FloorToInt(up);
            float luck = GorgeNoise.Hash(column, row, 5, net.seed + 22), on = up - row, under = 0.35f + 0.35f * GorgeNoise.Hash(column, row, 6, net.seed + 22);
            if (luck < 0.16f || on < under) return 0f;
            return (0.08f + 0.1f * luck) * Mathf.Clamp01((on - under) / 0.22f) * Mathf.Clamp01((1f - on) / 0.08f);
        }
        return 0f;
    }

    float InHall(CaveHall hall, float x, float y, float z)
    {
        float dx = hall.skyFrom > 0f ? Mathf.Max(0f, x - hall.at.x) : x - hall.at.x, dz = z - hall.at.z, floorAt = hall.Floor(x, z), dy = y - floorAt - hall.high * 0.2f;
        float up = hall.high * 0.8f, ax = dx / hall.acrossX, ay = dy / up, az = dz / hall.acrossZ, k0 = Mathf.Sqrt(ax * ax + ay * ay + az * az);
        if (k0 > 1.6f && Mathf.Abs(dx) + Mathf.Abs(dz) > 8f) return -Beyond;
        float gx = ax / hall.acrossX, gy = ay / up, gz = az / hall.acrossZ, k1 = Mathf.Sqrt(gx * gx + gy * gy + gz * gz);
        float air = k1 < 1e-4f ? Mathf.Min(up, Mathf.Min(hall.acrossX, hall.acrossZ)) : k0 * (1f - k0) / k1;
        if (k0 < 0.4f) air = Mathf.Max(air, Mathf.Min(up, Mathf.Min(hall.acrossX, hall.acrossZ)) * 0.6f);
        float big = Mathf.Min(hall.high * 0.09f, 1.7f), floor = y - floorAt;
        if (air < big * 2.5f)
        {
            air += big * GorgeNoise.At(x / 5.5f, y / 4f, z / 5.5f, net.seed + 12) + big * 0.5f * GorgeNoise.At(x / 2.1f, y / 1.3f, z / 2.1f, net.seed + 13) + 0.05f * GorgeNoise.At(x / 0.5f, y / 0.4f, z / 0.5f, net.seed + 14);
            if (hall.river) air += big * 0.35f * GorgeNoise.Block(x + z * 0.7f, y, 3.4f, 1.2f, 0.25f, net.seed + 15);
            else air -= Mathf.Min(big * 0.42f, 0.55f) * ByRope(x, z) * CaveBeds.Out(x, y, z, net.seed);
        }
        if (floor < 1.6f) floor -= hall.rough * (0.6f * GorgeNoise.At(x / 3.7f, 1f, z / 3.7f, net.seed + 16) + 0.18f * GorgeNoise.At(x / 1.1f, 1f, z / 1.1f, net.seed + 17)) + 0.02f * GorgeNoise.At(x / 0.3f, 1f, z / 0.3f, net.seed + 18);
        if (hall.skyFrom > 0f)
        {
            float top = hall.skyFrom + 0.3f * dx + 3.2f * GorgeNoise.At(x / 11f, 3f, z / 11f, net.seed + 21) + 0.9f * GorgeNoise.At(x / 2.7f, 3f, z / 2.7f, net.seed + 22);
            air = Mathf.Max(air, (y - top) * 0.7f);
        }
        return Mathf.Max(-Beyond, Least(air, floor, 0.8f));
    }

    float ByRope(float x, float z)
    {
        float all = 1f;
        foreach (var h in net.holds) if (h.rope) all = Mathf.Min(all, Mathf.Clamp01(Mathf.Sqrt((x - h.from.x) * (x - h.from.x) + (z - h.from.z) * (z - h.from.z)) - 0.9f));
        return all;
    }

    float OffStone(CaveStone stone, float x, float y, float z)
    {
        float dx = x - stone.at.x, dy = y - stone.at.y, dz = z - stone.at.z;
        if (stone.kind != CaveStoneKind.Block)
        {
            float t = dy / stone.half.y;
            if (stone.kind == CaveStoneKind.Hanging) t = -t;
            float off = Mathf.Sqrt(dx * dx + dz * dz), round = stone.half.x;
            if (stone.kind == CaveStoneKind.Column) round *= 0.62f + 1.5f * (t - 0.5f) * (t - 0.5f) + 0.1f * GorgeNoise.At(x / 0.8f, y / 0.45f, z / 0.8f, net.seed + 19);
            else if (t > 1f) return Mathf.Sqrt(off * off + (t - 1f) * (t - 1f) * stone.half.y * stone.half.y);
            else round *= Mathf.Sqrt(Mathf.Clamp01(1f - t)) * (0.55f + 0.45f * (1f - t)) * (1f + 0.16f * GorgeNoise.At(x / 0.7f, y / 0.35f, z / 0.7f, net.seed + 19));
            return t < -0.3f ? 9f : off - round;
        }
        float c = Cos(stone.turn), s = Sin(stone.turn), lx = dx * c - dz * s, lz = dx * s + dz * c, ct = Cos(stone.tilt), st = Sin(stone.tilt), ly = dy * ct - lx * st;
        lx = lx * ct + dy * st;
        float qx = Mathf.Abs(lx) - stone.half.x, qy = Mathf.Abs(ly) - stone.half.y, qz = Mathf.Abs(lz) - stone.half.z;
        float ox = Mathf.Max(qx, 0f), oy = Mathf.Max(qy, 0f), oz = Mathf.Max(qz, 0f);
        float box = Mathf.Sqrt(ox * ox + oy * oy + oz * oz) + Mathf.Min(Mathf.Max(qx, Mathf.Max(qy, qz)), 0f);
        if (box > 0.6f) return box;
        int salt = Mathf.FloorToInt(stone.at.x * 7f) + Mathf.FloorToInt(stone.at.z * 13f) * 31;
        float least = Mathf.Min(stone.half.x, Mathf.Min(stone.half.y, stone.half.z));
        for (int cut = 0; cut < 5; cut++)
        {
            float nx = GorgeNoise.Hash(salt, cut, 1, 77) * 2f - 1f, ny = GorgeNoise.Hash(salt, cut, 2, 77) * 1.4f - 0.4f, nz = GorgeNoise.Hash(salt, cut, 3, 77) * 2f - 1f, m = Mathf.Sqrt(nx * nx + ny * ny + nz * nz) + 1e-4f;
            float reach = (Mathf.Abs(nx) * stone.half.x + Mathf.Abs(ny) * stone.half.y + Mathf.Abs(nz) * stone.half.z) / m;
            box = Mathf.Max(box, (lx * nx + ly * ny + lz * nz) / m - reach * (0.62f + 0.22f * GorgeNoise.Hash(salt, cut, 4, 77)));
        }
        return box + Mathf.Min(0.05f, least * 0.12f) * GorgeNoise.At(x / 0.5f, y / 0.3f, z / 0.5f, net.seed + 20);
    }

    static float Sin(float a) => a - a * a * a / 6f + a * a * a * a * a / 120f - a * a * a * a * a * a * a / 5040f;

    static float Cos(float a) => 1f - a * a / 2f + a * a * a * a / 24f - a * a * a * a * a * a / 720f + a * a * a * a * a * a * a * a / 40320f;

    public Vector3 Out(float x, float y, float z, float e)
    {
        var way = new Vector3(Air(x + e, y, z) - Air(x - e, y, z), Air(x, y + e, z) - Air(x, y - e, z), Air(x, y, z + e) - Air(x, y, z - e));
        float m = way.magnitude;
        return m > 1e-6f ? way / m : Vector3.up;
    }

    public float WaterAt(float x, float y, float z)
    {
        foreach (var pool in net.pools) if (pool.Over(x, y, z)) return pool.level;
        int n = StepAt(x, y, z);
        if (n < 0) return Dry;
        var passage = net.passages[ofPassage[n]];
        if (passage.rill <= 0f && passage.flow <= 0f) return Dry;
        Along(n, x, z, out var on, out _);
        if (passage.flow > 0f)
        {
            float level = on.y + passage.points[ofStep[n]].deep;
            return y < level + 0.4f ? level : Dry;
        }
        return y < on.y + 1.5f ? on.y + passage.rill : Dry;
    }

    public int StepAt(float x, float y, float z)
    {
        int cell = CellOf(x, z), best = -1;
        if (cell < 0) return -1;
        float most = -0.5f;
        foreach (int n in steps[cell])
        {
            float air = InStep(n, x, y, z);
            if (air <= most) continue;
            most = air;
            best = n;
        }
        return best;
    }

    public WornPassage PassageOf(int step) => net.passages[ofPassage[step]];

    public PassagePoint PointOf(int step) => net.passages[ofPassage[step]].points[ofStep[step]];

    public void Along(int n, float x, float z, out Vector3 on, out Vector3 way)
    {
        var points = net.passages[ofPassage[n]].points;
        var a = points[ofStep[n]].at;
        way = points[ofStep[n] + 1].at - a;
        float t = Mathf.Clamp01(((x - a.x) * way.x + (z - a.z) * way.z) / Mathf.Max(way.x * way.x + way.z * way.z, 1e-5f));
        on = a + way * t;
        way = way / Mathf.Max(way.magnitude, 1e-5f);
    }

    public string PlaceAt(float x, float y, float z)
    {
        int n = StepAt(x, y, z);
        if (n >= 0) return net.passages[ofPassage[n]].name;
        foreach (var hall in net.halls) if (InHall(hall, x, y, z) > -0.3f) return hall.name;
        return "";
    }

    public Vector3 Draught(float x, float y, float z)
    {
        int n = StepAt(x, y, z);
        if (n < 0) return Vector3.zero;
        var passage = net.passages[ofPassage[n]];
        if (passage.draught == 0f) return Vector3.zero;
        Along(n, x, z, out _, out var way);
        var p = passage.points[ofStep[n]];
        float open = passage.kind == PassageKind.Shaft ? p.wide * p.wide * 0.8f : p.wide * p.high * 0.85f;
        return way * Mathf.Min(passage.draught / Mathf.Max(open, 0.3f), 2.5f);
    }
}
