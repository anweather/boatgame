using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

// A walk through a great city's first streets on the player's own feet (-city-walk-shots <folder>): from the quay to the square by the shore, up the main street to the market, up the steepest street within reach, a picture ahead and one down at the feet every dozen metres, and how high the feet stand over the flags as drawn, every half second.
public static class CityWalkPictured
{
    public const string Flag = "-city-walk-shots";
    const float ReadyWithin = 120f, Settles = 10f, Sample = 0.5f, PictureEvery = 12f, Looks = 0.7f, Floats = 0.06f;

    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    sealed class Laid
    {
        public Matrix4x4 to;
        public Bounds box;
        public Vector3[] at;
        public int[] triangles;
    }

    public static IEnumerator All(CityScene c)
    {
        string folder = SwitchValue.After(Flag);
        Directory.CreateDirectory(folder);
        CityStandMeasured.ToTheHour();
        CityAbove.HoldFair(SkyInScene.Handed.InScene);
        float until = GameClock.Time + ReadyWithin;
        while (GameClock.Time < until && (CityFaces.People == null || !CityFaces.People.Ready)) yield return null;
        var way = Way(c);
        var s = Sailor.Mine;
        s.Fly(false);
        s.Strand(way[0] + Vector3.up * 0.1f, 0f);
        for (var settle = MeasurerWait.Game(Settles); settle.MoveNext();) yield return settle.Current;
        var flags = Flags();
        var walk = CityWalk.Current;
        walk.way = way;
        int pictures = 0, on = 0, off = 0, over = 0, under = 0;
        float pictured = -PictureEvery, highest = float.MinValue, lowest = float.MaxValue;
        while (!walk.Done && !walk.Stuck)
        {
            var feet = s.transform.position;
            string said = "no flags under the feet";
            if (Top(flags, feet, out float top))
            {
                float gap = feet.y - top;
                on++;
                highest = Mathf.Max(highest, gap);
                lowest = Mathf.Min(lowest, gap);
                said = string.Format(Inv, "the feet {0:0.0} cm over the flags", gap * 100f);
                if (gap > Floats) over++;
                if (gap < -Floats) under++;
                if (Mathf.Abs(gap) > Floats) Debug.Log(string.Format(Inv, "CITY WALK FEET at {0:0.0},{1:0.0} after {2:0} m: {3}", feet.x - c.Centre.x, feet.z - c.Centre.y, walk.walked, said));
            }
            else off++;
            if (walk.walked - pictured >= PictureEvery)
            {
                pictured = walk.walked;
                pictures++;
                string name = "walk-" + pictures.ToString("00", Inv);
                ScreenCapture.CaptureScreenshot(Path.Combine(folder, name + ".png"));
                yield return null;
                yield return null;
                walk.enabled = false;
                s.TestMove(Vector2.zero);
                var down = s.transform.position + s.transform.forward * 0.7f;
                s.TestLook(() => down);
                for (var looks = MeasurerWait.Game(Looks); looks.MoveNext();) yield return looks.Current;
                ScreenCapture.CaptureScreenshot(Path.Combine(folder, name + "-feet.png"));
                yield return null;
                yield return null;
                walk.enabled = true;
                Debug.Log(string.Format(Inv, "CITY WALK SHOT {0} at {1:0.0},{2:0.0} after {3:0} m: {4}", name, feet.x - c.Centre.x, feet.z - c.Centre.y, walk.walked, said));
            }
            for (var wait = MeasurerWait.Game(Sample); wait.MoveNext();) yield return wait.Current;
        }
        if (walk.Stuck) Debug.Log("CITY WALK STUCK: before point " + walk.next + " of " + walk.way.Count + ": " + CityWalk.Ahead(s, walk.way[walk.next]));
        Debug.Log(string.Format(Inv, "CITY STAND walk: {0}, {1:0} m in {2:0} s, {3} half-seconds on flags, {4} off them; the feet from {5:0.0} to {6:0.0} cm over them, {7} times over {8:0} cm above, {9} times as far below; {10} in the water", walk.Done ? "reached the end" : "STUCK", walk.walked, walk.seconds, on, off, lowest * 100f, highest * 100f, over, Floats * 100f, under, walk.wet));
        Debug.Log("CITY STAND done");
    }

    static List<Vector3> Way(CityScene c)
    {
        var p = c.Plan;
        var net = new CityNetwork(p);
        var main = (p.Main ?? p.streets[0]).way.points;
        var middle = main[main.Count / 2];
        var (first, _) = CityPaving.QuayLine(p);
        var steep = Steepest(c, net);
        var stops = new[] { p.quay, CityStreetEyes.ShoreSquare(p).at, new Vector2(middle.x, middle.z), p.market, steep.low, steep.high };
        var way = new List<Vector2> { p.quayEnd - p.seaward * 2f, first };
        for (int k = 1; k < stops.Length; k++) way.AddRange(net.Route(net.Nearest(stops[k - 1]), net.Nearest(stops[k])));
        return way.ConvertAll(at => c.World(new Vector3(at.x, c.GroundLocal(at), at.y)));
    }

    static (Vector2 low, Vector2 high) Steepest(CityScene c, CityNetwork net)
    {
        (Vector2 low, Vector2 high) ends = (c.Plan.market, c.Plan.market);
        float most = 0f;
        foreach (var street in c.Plan.streets)
        {
            var points = street.way.points;
            Vector2 a = new(points[0].x, points[0].z), b = new(points[points.Count - 1].x, points[points.Count - 1].z);
            float up = c.GroundLocal(b) - c.GroundLocal(a), slope = Mathf.Abs(up) / Mathf.Max(1f, street.Length);
            if (street.Length < 25f || (a - c.Plan.market).magnitude > 260f || !net.Joined(net.Nearest(a)) || !net.Joined(net.Nearest(b)) || slope <= most) continue;
            most = slope;
            ends = up > 0f ? (a, b) : (b, a);
        }
        Debug.Log(string.Format(Inv, "CITY WALK: its steepest street within reach climbs {0:0.00} in 1", most));
        return ends;
    }

    static List<Laid> Flags()
    {
        var names = new SortedDictionary<string, int>();
        foreach (var f in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (f.name.Contains("round") || f.name.Contains("flags")) names[f.name + (f.sharedMesh == null ? " (no mesh)" : f.sharedMesh.isReadable ? "" : " (closed)")] = names.GetValueOrDefault(f.name + (f.sharedMesh == null ? " (no mesh)" : f.sharedMesh.isReadable ? "" : " (closed)")) + 1;
        foreach (var pair in names) Debug.Log("CITY WALK: " + pair.Value + " of " + pair.Key);
        var all = new List<Laid>();
        foreach (var f in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
            if (f.name == "City ground, flags" && f.sharedMesh != null && f.sharedMesh.isReadable)
                all.Add(new Laid { to = f.transform.worldToLocalMatrix, box = f.sharedMesh.bounds, at = f.sharedMesh.vertices, triangles = f.sharedMesh.triangles });
        Debug.Log("CITY WALK: " + all.Count + " tiles of flags to stand on");
        return all;
    }

    static bool Top(List<Laid> flags, Vector3 feet, out float top)
    {
        top = float.MinValue;
        foreach (var laid in flags)
        {
            var p = laid.to.MultiplyPoint3x4(feet);
            if (p.x < laid.box.min.x || p.x > laid.box.max.x || p.z < laid.box.min.z || p.z > laid.box.max.z) continue;
            for (int k = 0; k < laid.triangles.Length; k += 3)
            {
                Vector3 a = laid.at[laid.triangles[k]], b = laid.at[laid.triangles[k + 1]], d = laid.at[laid.triangles[k + 2]];
                float whole = (b.x - a.x) * (d.z - a.z) - (d.x - a.x) * (b.z - a.z);
                if (Mathf.Abs(whole) < 1e-7f) continue;
                float u = ((p.x - a.x) * (d.z - a.z) - (d.x - a.x) * (p.z - a.z)) / whole, v = ((b.x - a.x) * (p.z - a.z) - (p.x - a.x) * (b.z - a.z)) / whole;
                if (u < 0f || v < 0f || u + v > 1f) continue;
                float y = a.y + (b.y - a.y) * u + (d.y - a.y) * v + feet.y - p.y;
                if (y < feet.y + 0.6f && y > top) top = y;
            }
        }
        return top > feet.y - 1.5f;
    }
}
