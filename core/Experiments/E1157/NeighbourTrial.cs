// The trial rules (ABZU's way): each fish finds its true nearest neighbours through a grid sorted in space, keeps apart from them, matches their heading and steers toward them, with a weak pull to the shoal's middle; under a strike the fish near a hunter flee, the fear passes to their neighbours, and the rest close into a ball and rise.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class NeighbourRules
{
    public string name = "neighbours";
    public int neighbours = 6;
    public float apart = 1f, apartPush = 2.5f, align = 1.5f, toward = 0.5f, middle = 0.25f, keepPace = 1f;
    public float alarmWithin = 12f, alarmRise = 0.5f, alarmFall = 4f;
    public float ballToward = 3f, ballApart = 0.4f, ballCentre = 0.6f, rise = 0f, under = 0.7f;
    public float relay = 0f, fleeWithin = 5.5f, ballAlign = 0f, ballPace = 0f;
    public int refresh = 1;
}

public sealed class NeighbourGrid
{
    int[] cellOf = Array.Empty<int>(), order = Array.Empty<int>(), start = Array.Empty<int>();
    int ox, oy, oz, w, h, d, count;
    float cell;
    readonly int[] best;
    readonly float[] bestD;
    public int found, rings;

    public NeighbourGrid(int most)
    {
        best = new int[most];
        bestD = new float[most];
    }

    public int this[int k] => best[k];

    public void Sort(Vector3[] at, float cellSize)
    {
        count = at.Length;
        cell = cellSize;
        if (cellOf.Length < count)
        {
            cellOf = new int[count];
            order = new int[count];
        }
        int x0 = int.MaxValue, y0 = int.MaxValue, z0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue, z1 = int.MinValue;
        for (int i = 0; i < count; i++)
        {
            int cx = Mathf.FloorToInt(at[i].x / cell), cy = Mathf.FloorToInt(at[i].y / cell), cz = Mathf.FloorToInt(at[i].z / cell);
            x0 = Math.Min(x0, cx); y0 = Math.Min(y0, cy); z0 = Math.Min(z0, cz);
            x1 = Math.Max(x1, cx); y1 = Math.Max(y1, cy); z1 = Math.Max(z1, cz);
        }
        if ((long)(x1 - x0 + 1) * (y1 - y0 + 1) * (z1 - z0 + 1) > 8192)
        {
            Sort(at, cellSize * 2f);
            return;
        }
        ox = x0; oy = y0; oz = z0;
        w = x1 - x0 + 1; h = y1 - y0 + 1; d = z1 - z0 + 1;
        int cells = w * h * d;
        if (start.Length < cells + 1) start = new int[Math.Max(cells + 1, start.Length * 2)];
        Array.Clear(start, 0, cells + 1);
        for (int i = 0; i < count; i++)
        {
            cellOf[i] = (Mathf.FloorToInt(at[i].x / cell) - ox) + (Mathf.FloorToInt(at[i].y / cell) - oy) * w + (Mathf.FloorToInt(at[i].z / cell) - oz) * w * h;
            start[cellOf[i] + 1]++;
        }
        for (int c = 0; c < cells; c++) start[c + 1] += start[c];
        for (int i = 0; i < count; i++) order[start[cellOf[i]]++] = i;
        for (int c = cells; c > 0; c--) start[c] = start[c - 1];
        start[0] = 0;
    }

    public void Nearest(Vector3[] at, int self, int k)
    {
        var p = at[self];
        int cx = Mathf.FloorToInt(p.x / cell) - ox, cy = Mathf.FloorToInt(p.y / cell) - oy, cz = Mathf.FloorToInt(p.z / cell) - oz;
        found = 0;
        for (int ring = 1; ; ring++)
        {
            found = 0;
            rings++;
            for (int z = Math.Max(cz - ring, 0); z <= Math.Min(cz + ring, d - 1); z++)
                for (int y = Math.Max(cy - ring, 0); y <= Math.Min(cy + ring, h - 1); y++)
                {
                    int row = y * w + z * w * h;
                    int from = start[row + Math.Max(cx - ring, 0)], to = start[row + Math.Min(cx + ring, w - 1) + 1];
                    for (int j = from; j < to; j++)
                    {
                        int o = order[j];
                        if (o == self) continue;
                        float dd = (at[o] - p).sqrMagnitude;
                        if (found == k && dd >= bestD[k - 1]) continue;
                        int m = found < k ? found++ : k - 1;
                        while (m > 0 && bestD[m - 1] > dd)
                        {
                            best[m] = best[m - 1];
                            bestD[m] = bestD[m - 1];
                            m--;
                        }
                        best[m] = o;
                        bestD[m] = dd;
                    }
                }
            bool all = cx - ring <= 0 && cy - ring <= 0 && cz - ring <= 0 && cx + ring >= w - 1 && cy + ring >= h - 1 && cz + ring >= d - 1;
            if (all || (found == k && bestD[k - 1] <= ring * ring * cell * cell)) return;
        }
    }
}

public sealed class NeighbourTrial
{
    public readonly NeighbourRules rules;
    readonly NeighbourGrid grid;
    float[] fear = Array.Empty<float>(), wasFear = Array.Empty<float>();
    int[] mates = Array.Empty<int>(), mateCount = Array.Empty<int>();
    int frame;
    public float alarm;

    public NeighbourTrial(NeighbourRules rules)
    {
        this.rules = rules;
        grid = new NeighbourGrid(rules.neighbours);
    }

    public void Swim(SchoolBodies s, FishKind kind, float top, float bottom, List<Vector3> threats, float dt)
    {
        int n = s.at.Length;
        if (fear.Length != n)
        {
            fear = new float[n];
            wasFear = new float[n];
            mates = new int[n * rules.neighbours];
            mateCount = new int[n];
            frame = 0;
        }
        (fear, wasFear) = (wasFear, fear);
        var centre = Vector3.zero;
        for (int i = 0; i < n; i++) centre += s.at[i];
        centre /= n;
        bool near = false;
        foreach (var t in threats) near |= (t - centre).magnitude < rules.alarmWithin;
        alarm = Mathf.MoveTowards(alarm, near ? 1f : 0f, dt / (near ? rules.alarmRise : rules.alarmFall));
        float a = alarm;
        float keep = kind.apart * rules.apart * (1f - rules.ballApart * a);
        float hold = kind.apart * Mathf.Sqrt(n) * 0.75f;
        int kn = rules.neighbours;
        grid.Sort(s.at, kind.apart * 2f);
        for (int i = 0; i < n; i++)
        {
            if (frame < rules.refresh || (i + frame) % rules.refresh == 0)
            {
                grid.Nearest(s.at, i, kn);
                mateCount[i] = grid.found;
                for (int k = 0; k < grid.found; k++) mates[i * kn + k] = grid[k];
            }
        }
        frame++;
        for (int i = 0; i < n; i++)
        {
            var p = s.at[i];
            var v = s.going[i];
            var sumP = Vector3.zero;
            var sumV = Vector3.zero;
            var want = Vector3.zero;
            float heard = 0f;
            for (int k = 0; k < mateCount[i]; k++)
            {
                int o = mates[i * kn + k];
                sumP += s.at[o];
                sumV += s.going[o];
                heard = Mathf.Max(heard, wasFear[o]);
                var away = p - s.at[o];
                float d = away.magnitude;
                if (d < keep && d > 1e-4f) want += away / d * ((keep - d) / keep * rules.apartPush);
            }
            if (mateCount[i] > 0)
            {
                want += (sumV / mateCount[i] - v) * (rules.align * (1f - rules.ballAlign * a));
                want += (sumP / mateCount[i] - p) * (rules.toward * (1f + rules.ballToward * a));
            }
            var toMiddle = s.middle - p;
            want += toMiddle * (rules.middle * Mathf.Max(toMiddle.magnitude / Mathf.Max(hold, 0.1f) - 0.5f, 0f));
            want += (centre - p) * (rules.ballCentre * a);
            float goal = top - rules.under;
            if (a > 0f && p.y < goal) want.y += (goal - p.y) * rules.rise * a;
            float speed = v.magnitude;
            if (speed > 1e-3f) want += v / speed * ((kind.cruise * (1f + rules.ballPace * a) - speed) * rules.keepPace);
            float own = 0f;
            foreach (var t in threats) OursTrial.Flee(p, t, rules.fleeWithin, ref want, ref own);
            float f = Mathf.Max(own, heard * rules.relay);
            fear[i] = f;
            if (f > own && speed > 1e-3f) want += v / speed * (f * 4f);
            float fastest = Mathf.Lerp(kind.cruise * 1.6f, kind.burst, f);
            v += want * (dt * Mathf.Lerp(1.6f, 6f, f));
            if (p.y > top) v.y -= (p.y - top) * 8f * dt + 0.5f * dt;
            if (p.y < bottom) v.y += (bottom - p.y) * 8f * dt + 0.5f * dt;
            v.y *= 1f - 1.5f * dt;
            speed = v.magnitude;
            if (speed > fastest) v *= Mathf.Lerp(1f, fastest / speed, 1f - Mathf.Exp(-dt / 0.3f));
            if (speed < kind.cruise * 0.5f) v += (speed > 1e-3f ? v / speed : Vector3.forward) * (kind.cruise * dt);
            var next = p + v * dt;
            if (next.y > top + 0.2f)
            {
                next.y = top + 0.2f;
                v.y = Mathf.Min(v.y, 0f);
            }
            s.going[i] = v;
            s.at[i] = next;
        }
    }

    public static void TrueNearest(Vector3[] at, int self, int k, List<int> into)
    {
        into.Clear();
        var d = new List<(float, int)>();
        for (int j = 0; j < at.Length; j++)
            if (j != self) d.Add(((at[j] - at[self]).sqrMagnitude, j));
        d.Sort();
        for (int j = 0; j < k && j < d.Count; j++) into.Add(d[j].Item2);
    }
}
