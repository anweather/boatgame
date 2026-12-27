using System.Collections.Generic;
using UnityEngine;

// The gullies of an island's own ground (#1748): water is led down by the priority flood (Flood); where LeastDrains or more has drained together and the way down is steeper than Steep over LeastDrop metres a thin fall hangs after rain, one joining another where their gullies meet, the MostFalls that show the most kept; and where MouthDrains or more comes to the sea a stream ends. A river's stream is seen in its whole bed; one with no bed is seen on the beach alone (OnTheSand), a shallow rill that wanders from the edge of the wood to the water, and not at all where it comes to the sea over grass or rock. How late each patch's water is comes from the length and steepness of its way down.
public static class Gullies
{
    public const float LeastDrains = 500f, MouthDrains = 40000f, Steep = 0.8f, RimUnder = 0.45f, LeastDrop = 12f, Channel = 0.9f, Fastest = 3f, PointEvery = 7f, DropEvery = 14f;
    public const float SandFrom = 0.5f, LeastSand = 4f, MostSand = 70f, RillEvery = 1.5f, RillWanders = 1.5f, RillFrom = 0.6f, RillTo = 1.5f, RillUnder = 0.4f, MostPast = 15f;
    public const int Gap = 2, MostParts = 6, MostLate = 60;

    public static RunOffGround Of(float reach, System.Func<Vector2, float> height, IReadOnlyList<GorgePlan> rivers = null, System.Func<Vector2, float> sand = null)
    {
        var flood = new Flood(reach, height);
        int n = flood.ground.Length;
        var feeds = Feeds(flood, out var next);
        var takes = new float[n];
        for (int k = 0; k < n; k++)
        {
            int c = flood.order[k], to = flood.flow[c];
            if (to < 0 || flood.ground[c] <= 0f) continue;
            float far = (flood.At(c) - flood.At(to)).magnitude;
            takes[c] = takes[to] + far / Mathf.Clamp(Channel * Mathf.Sqrt(Mathf.Max(Slope(flood, c), 0.02f) / 0.05f), Channel * 0.6f, Fastest);
        }
        var ground = new RunOffGround();
        foreach (float h in flood.ground) ground.highest = Mathf.Max(ground.highest, h);
        Falls(ground, flood, height, takes, feeds, next);
        Streams(ground, flood, height, takes, feeds, next, rivers);
        foreach (var s in ground.streams)
            if (s.bedless) OnTheSand(s, height, sand ?? (p => LandLook.SandAt(p, height(p), 1f)));
        return ground;
    }

    static float Slope(Flood f, int c) => (f.filled[c] - Mathf.Max(f.filled[f.flow[c]], 0f)) / (f.At(c) - f.At(f.flow[c])).magnitude;

    static int[] Feeds(Flood f, out int[] next)
    {
        var first = new int[f.ground.Length];
        next = new int[f.ground.Length];
        System.Array.Fill(first, -1);
        for (int c = 0; c < first.Length; c++)
        {
            next[c] = -1;
            if (f.flow[c] < 0 || f.ground[c] <= 0f) continue;
            next[c] = first[f.flow[c]];
            first[f.flow[c]] = c;
        }
        return first;
    }

    static Catchment Drained(Flood f, int foot, float[] takes, int[] feeds, int[] next)
    {
        var late = new float[MostLate];
        var open = new Stack<int>();
        open.Push(foot);
        int count = 0, most = 0;
        var sum = Vector2.zero;
        while (open.Count > 0)
        {
            int c = open.Pop();
            int bin = Mathf.Min((int)((takes[c] - takes[foot]) / Catchment.Bin), MostLate - 1);
            late[bin]++;
            most = Mathf.Max(most, bin);
            count++;
            sum += f.At(c);
            for (int o = feeds[c]; o >= 0; o = next[o]) open.Push(o);
        }
        System.Array.Resize(ref late, most + 1);
        for (int k = 0; k <= most; k++) late[k] /= count;
        return new Catchment(count * f.step * f.step, late, sum / count);
    }

    static void Falls(RunOffGround into, Flood f, System.Func<Vector2, float> height, float[] takes, int[] feeds, int[] next)
    {
        var heads = new List<int>();
        for (int c = 0; c < f.ground.Length; c++)
            if (f.ground[c] > LeastDrop && f.flow[c] >= 0 && f.drains[c] >= LeastDrains && Slope(f, c) >= Steep) heads.Add(c);
        heads.Sort((a, b) => f.ground[a] != f.ground[b] ? f.ground[b].CompareTo(f.ground[a]) : a.CompareTo(b));
        var found = Ways(f, heads, feeds, next);
        var best = new List<int>();
        for (int k = 0; k < found.Count; k++) best.Add(k);
        float Shows(int k) => (f.ground[found[k].way[0]] - Mathf.Max(f.ground[found[k].way[^1]], 0f)) * Mathf.Sqrt(f.drains[found[k].way[Mathf.Max(0, found[k].way.Count - 2)]]);
        best.Sort((a, b) => Shows(a) != Shows(b) ? Shows(b).CompareTo(Shows(a)) : a.CompareTo(b));
        if (best.Count > RunOffGround.MostFalls) best.RemoveRange(RunOffGround.MostFalls, best.Count - RunOffGround.MostFalls);
        var at = new Dictionary<int, int>();
        for (int k = 0; k < best.Count; k++) at[best[k]] = k;
        foreach (int k in best)
        {
            var (way, joins) = found[k];
            var fall = new GullyFall { drains = Drained(f, way[Mathf.Max(0, way.Count - 2)], takes, feeds, next), joins = joins >= 0 && at.TryGetValue(joins, out int j) ? j : -1 };
            Laid(fall.at, way.ConvertAll(f.At), height);
            into.falls.Add(fall);
        }
    }

    static List<(List<int> way, int joins)> Ways(Flood f, List<int> heads, int[] feeds, int[] next)
    {
        var held = new Dictionary<int, int>();
        var found = new List<(List<int> way, int joins)>();
        foreach (int head in heads)
        {
            if (held.ContainsKey(head)) continue;
            var way = Down(f, head, held, out int joins);
            FromTheRim(f, way, held, feeds, next);
            if (way.Count < 2 || f.ground[way[0]] - f.ground[way[^1]] < (joins >= 0 ? LeastDrop * 0.6f : LeastDrop)) continue;
            foreach (int c in way) held.TryAdd(c, found.Count);
            found.Add((way, joins));
        }
        return found;
    }

    static void FromTheRim(Flood f, List<int> way, Dictionary<int, int> held, int[] feeds, int[] next)
    {
        for (int up = Fullest(f, feeds[way[0]], next); up >= 0 && !held.ContainsKey(up); up = Fullest(f, feeds[up], next))
        {
            way.Insert(0, up);
            if (Slope(f, up) < RimUnder) return;
        }
    }

    static List<int> Down(Flood f, int head, Dictionary<int, int> held, out int joins)
    {
        var way = new List<int> { head };
        int kept = 1, gentle = 0;
        joins = -1;
        for (int c = head; f.flow[c] >= 0 && f.ground[c] > 0f && gentle <= Gap; c = f.flow[c])
        {
            way.Add(f.flow[c]);
            if (held.TryGetValue(f.flow[c], out int met))
            {
                joins = met;
                return way;
            }
            gentle = Slope(f, c) >= Steep ? 0 : gentle + 1;
            if (gentle == 0) kept = way.Count;
        }
        way.RemoveRange(kept, way.Count - kept);
        return way;
    }

    static void Laid(List<Vector3> into, List<Vector2> way, System.Func<Vector2, float> height)
    {
        for (int k = 1; k < way.Count - 1; k++) way[k] = (way[k - 1] + way[k] * 2f + way[k + 1]) * 0.25f;
        Vector3 On(Vector2 p) => new(p.x, Mathf.Max(height(p), 0f), p.y);
        var last = On(way[0]);
        into.Add(last);
        for (int k = 1; k < way.Count; k++)
        {
            var next = On(way[k]);
            var from = new Vector2(last.x, last.z);
            if (k < way.Count - 1 && (way[k] - from).magnitude < PointEvery && last.y - next.y < DropEvery) continue;
            int parts = Mathf.Clamp(Mathf.CeilToInt((last.y - next.y) / DropEvery), 1, MostParts);
            for (int p = 1; p <= parts; p++) into.Add(On(Vector2.Lerp(from, way[k], p / (float)parts)));
            last = next;
        }
    }

    static void Streams(RunOffGround into, Flood f, System.Func<Vector2, float> height, float[] takes, int[] feeds, int[] next, IReadOnlyList<GorgePlan> rivers)
    {
        var mouths = new List<int>();
        for (int c = 0; c < f.ground.Length; c++)
            if (f.ground[c] > 0f && f.flow[c] >= 0 && f.ground[f.flow[c]] <= 0f && f.drains[c] >= MouthDrains) mouths.Add(c);
        mouths.Sort((a, b) => f.drains[a] != f.drains[b] ? f.drains[b].CompareTo(f.drains[a]) : a.CompareTo(b));
        if (mouths.Count > RunOffGround.MostStreams) mouths.RemoveRange(RunOffGround.MostStreams, mouths.Count - RunOffGround.MostStreams);
        foreach (int mouth in mouths)
        {
            var s = new GullyStream { drains = Drained(f, mouth, takes, feeds, next), mouth = f.At(f.flow[mouth]) };
            Course(s, f, height, feeds, next, Bed(rivers, s.mouth), mouth);
            if (s.at.Count < 2) continue;
            var back = s.at[Mathf.Max(0, s.at.Count - 6)];
            s.seaward = (new Vector2(s.at[^1].x, s.at[^1].z) - new Vector2(back.x, back.z)).normalized;
            float run = 0f;
            for (int k = 1; k < s.at.Count; k++) run += (s.at[k] - s.at[k - 1]).magnitude;
            s.slope = Mathf.Max(RunOff.LeastSlope, (s.at[0].y - s.at[^1].y) / Mathf.Max(run, 1f) * 0.35f);
            into.streams.Add(s);
        }
    }

    static void Course(GullyStream s, Flood f, System.Func<Vector2, float> height, int[] feeds, int[] next, GorgePlan bed, int mouth)
    {
        if (bed != null)
        {
            foreach (var r in bed.river)
            {
                s.at.Add(new Vector3(r.at.x, Mathf.Max(height(r.at), 0f), r.at.y));
                s.half.Add(r.halfWidth);
            }
            return;
        }
        s.bedless = true;
        var way = new List<Vector2> { s.mouth };
        for (int c = mouth; c >= 0 && f.drains[c] >= MouthDrains * 0.35f; c = Fullest(f, feeds[c], next)) way.Add(f.At(c));
        way.Reverse();
        Laid(s.at, way, height);
        for (int k = 0; k < s.at.Count; k++) s.half.Add(IslandValleys.StreamLeastHalf * 0.6f);
    }

    static void OnTheSand(GullyStream s, System.Func<Vector2, float> height, System.Func<Vector2, float> sand)
    {
        var way = s.at.ConvertAll(p => new Vector2(p.x, p.z));
        var back = new List<Vector2>();
        for (float on = RillEvery; on <= MostPast && height(s.mouth + s.seaward * (on - RillEvery)) > -RillUnder; on += RillEvery) back.Insert(0, s.mouth + s.seaward * on);
        float into = 0f;
        int from = way.Count - 1, dry = 0;
        for (; from > 0 && dry * RillEvery < MostSand; from--)
        {
            float part = (way[from - 1] - way[from]).magnitude;
            bool ended = false;
            for (; into <= part && !ended; into += RillEvery)
            {
                var p = Vector2.Lerp(way[from], way[from - 1], into / Mathf.Max(part, 0.01f));
                ended = height(p) > LandLook.NeverGreenUnder && sand(p) < SandFrom;
                if (ended || height(p) <= -RillUnder) continue;
                back.Add(p);
                if (height(p) > LandLook.NeverGreenUnder) dry++;
            }
            if (ended) break;
            into -= part;
        }
        if (dry * RillEvery < LeastSand)
        {
            s.seenFrom = s.at.Count;
            return;
        }
        back.Reverse();
        int kept = Mathf.Max(from, 0);
        s.at.RemoveRange(kept, s.at.Count - kept);
        s.half.RemoveRange(kept, s.half.Count - kept);
        s.seenFrom = kept;
        for (int k = 0; k < back.Count; k++)
        {
            Vector2 ahead = back[Mathf.Min(k + 2, back.Count - 1)] - back[Mathf.Max(k - 2, 0)];
            float along = k * RillEvery, share = k / (back.Count - 1f);
            var p = back[k] + new Vector2(-ahead.y, ahead.x).normalized * (RillWanders * Mathf.Min(1f, along / 6f) * Wandering(back[0], along));
            s.at.Add(new Vector3(p.x, height(p), p.y));
            s.half.Add(Mathf.Lerp(RillFrom, RillTo, share));
        }
    }

    static float Wandering(Vector2 of, float along) => Mathf.Sin(along / 3.7f + 0.13f * of.x) * 0.6f + Mathf.Sin(along / 1.9f + 0.17f * of.y) * 0.4f;

    static int Fullest(Flood f, int first, int[] next)
    {
        int most = -1;
        for (int o = first; o >= 0; o = next[o])
            if (most < 0 || f.drains[o] > f.drains[most]) most = o;
        return most;
    }

    static GorgePlan Bed(IReadOnlyList<GorgePlan> rivers, Vector2 mouth)
    {
        GorgePlan best = null;
        float near = 60f;
        if (rivers == null) return null;
        foreach (var r in rivers)
        {
            if (r.river.Count < 2) continue;
            float off = (r.river[^1].at - mouth).magnitude;
            if (off >= near) continue;
            near = off;
            best = r;
        }
        return best;
    }
}
