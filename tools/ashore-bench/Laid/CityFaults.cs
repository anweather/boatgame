// The five faults of a great city's streets counted (#1790, brief 503), and its feet: how many metres of street have ground through them or hang bare over a dip, how many metres of street wall stand, what of a street a broken cliff tore open, how many cut faces hold nothing, how high the first step of each flight is; and at 2,000 places on its streets and squares how far a foot stands in or over what is drawn. Asked by BENCH_CITY_FAULTS=1; the same sums for the city as it was and as it is.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public sealed class CityFaults
{
    const float Cell = 4f, Through = 0.01f, Hangs = 0.35f, Beside = 0.7f, FootMost = 0.02f, StepMost = 0.24f, Broken = 0.25f, Over = 2.5f;
    const int Places = 2000;

    sealed class Tops
    {
        readonly Dictionary<(int, int), List<(Vector3 a, Vector3 b, Vector3 c)>> cells = new();

        public void Add(Vector3 a, Vector3 b, Vector3 c)
        {
            if (Mathf.Abs(Vector3.Cross(b - a, c - a).y) < 1e-6f) return;
            float x0 = Mathf.Min(a.x, Mathf.Min(b.x, c.x)), x1 = Mathf.Max(a.x, Mathf.Max(b.x, c.x)), z0 = Mathf.Min(a.z, Mathf.Min(b.z, c.z)), z1 = Mathf.Max(a.z, Mathf.Max(b.z, c.z));
            for (int j = Mathf.FloorToInt(z0 / Cell); j <= Mathf.FloorToInt(z1 / Cell); j++)
                for (int i = Mathf.FloorToInt(x0 / Cell); i <= Mathf.FloorToInt(x1 / Cell); i++)
                {
                    if (!cells.TryGetValue((i, j), out var list)) cells[(i, j)] = list = new();
                    list.Add((a, b, c));
                }
        }

        public void Box(Vector3 corner, Quaternion turn, Vector3 centre, Vector3 size, Quaternion own)
        {
            Vector3 At(float x, float z) => corner + turn * (centre + own * new Vector3(x * size.x * 0.5f, size.y * 0.5f, z * size.z * 0.5f));
            Add(At(-1f, -1f), At(-1f, 1f), At(1f, 1f));
            Add(At(-1f, -1f), At(1f, 1f), At(1f, -1f));
        }

        public float At(Vector2 p)
        {
            float most = float.NegativeInfinity;
            if (!cells.TryGetValue((Mathf.FloorToInt(p.x / Cell), Mathf.FloorToInt(p.y / Cell)), out var list)) return most;
            foreach (var (a, b, c) in list)
            {
                float d = (b.z - c.z) * (a.x - c.x) + (c.x - b.x) * (a.z - c.z), u = ((b.z - c.z) * (p.x - c.x) + (c.x - b.x) * (p.y - c.z)) / d, v = ((c.z - a.z) * (p.x - c.x) + (a.x - c.x) * (p.y - c.z)) / d;
                if (u < -1e-4f || v < -1e-4f || u + v > 1.0001f) continue;
                most = Mathf.Max(most, u * a.y + v * b.y + (1f - u - v) * c.y);
            }
            return most;
        }
    }

    public static string Of(CityPlan plan, Scene.Subject of, CityBlocks blocks, CityPaving ribbons, bool ribbonsDrawn, PavedStreets paved, bool flagsSolid, EarthworksLaid works, StreetSteps steps, Func<Vector2, float?> boards, Func<Vector2, float> people)
    {
        var island = of.island;
        var rock = island.Of<BrokenCliffsStep.Made>().rock;
        float Bare(Vector2 p) => island.fine != null && island.fine.HeightAt(p, out float h) ? h : IslandRocks.GroundAt(island.heights, island.n, island.step, of.plan.half, p);
        float? Rock(Vector2 p) => rock != null && rock.InHole(p.x, p.y) ? rock.TopAt(p.x, p.y, Bare(p) + Over) : null;
        bool Skinned(Vector2 p) => island.fine != null && island.fine.HeightAt(p, out _);
        float Ground(Vector2 p) => Rock(p) is not { } top ? Bare(p) : Skinned(p) ? Mathf.Max(top, Bare(p)) : top;
        Tops laid = new(), flags = new(), stairs = new(), ramps = new();
        if (ribbonsDrawn)
            foreach (var skin in ribbons.skins.Values.Where(k => k.surface != CityPaving.Surface.Wall))
                for (int t = 0; t < skin.triangles.Count; t += 3) laid.Add(skin.vertices[skin.triangles[t]], skin.vertices[skin.triangles[t + 1]], skin.vertices[skin.triangles[t + 2]]);
        if (paved != null)
            foreach (var cut in paved.cuts)
                for (int t = 0; t < cut.triangles.Count; t += 3) flags.Add(cut.corners[cut.triangles[t]].at, cut.corners[cut.triangles[t + 1]].at, cut.corners[cut.triangles[t + 2]].at);
        foreach (var (at, size, turn) in steps.ramps) ramps.Box(Vector3.zero, Quaternion.identity, at, size, turn);
        var flights = blocks.kits.Select((k, i) => (k, i)).Where(f => f.k.recipe.type == StreetSteps.Name).ToList();
        foreach (var (k, i) in flights)
            foreach (var (centre, size, turn) in blocks.held[i]) stairs.Box(k.corner, k.turn, centre, size, turn);
        float through = 0f, hang = 0f, torn = 0f, all = 0f;
        var spots = new List<Vector2>();
        foreach (var s in plan.streets.Where(s => s.kind != CityStreetKind.Bridge && !(plan.theme.afloat && s.kind == CityStreetKind.Walkway)))
            for (int k = 1; k < s.way.points.Count; k++)
            {
                Vector2 a = new(s.way.points[k - 1].x, s.way.points[k - 1].z), b = new(s.way.points[k].x, s.way.points[k].z), way = (b - a).normalized, side = new(way.y, -way.x);
                int n = Mathf.Max(1, Mathf.RoundToInt((b - a).magnitude));
                for (int j = 0; j < n; j++)
                {
                    var mid = Vector2.Lerp(a, b, (j + 0.5f) / n);
                    float each = (b - a).magnitude / n, most = Mathf.Max(0.5f, s.way.halfWidth);
                    bool pokes = false, hangs = false, hole = false;
                    foreach (float x in new[] { -0.9f, -0.45f, 0f, 0.45f, 0.9f })
                    {
                        var p = mid + side * (most * x);
                        spots.Add(p);
                        float g = Ground(p), r = Mathf.Max(laid.At(p), flags.At(p));
                        if (r > float.NegativeInfinity) (pokes, hangs) = (pokes || g > r + Through, hangs || Mathf.Abs(x) > 0.8f && r - Ground(mid + side * (Mathf.Sign(x) * (most + Beside))) > Hangs);
                        hole |= Mathf.Abs(g - Bare(p)) > Broken;
                    }
                    all += each;
                    if (pokes) through += each;
                    if (hangs) hang += each;
                    if (hole) torn += each;
                }
            }
        foreach (var a in plan.areas.Where(a => a.radius > 0f && CityPlaces.IsPlace(a) || a.kind == "market"))
            for (float z = -a.radius; z < a.radius; z += 1.5f)
                for (float x = -a.radius; x < a.radius; x += 1.5f)
                    if (x * x + z * z < a.radius * a.radius * 0.8f) spots.Add(a.at + new Vector2(x, z));
        int off = 0, asked = 0, folkOff = 0;
        float inMost = 0f, overMost = 0f, folkMost = 0f;
        for (int k = 0; k < Places; k++)
        {
            var p = spots[Mathf.Min(spots.Count - 1, Mathf.FloorToInt(Seeded.Unit(503, k) * spots.Count))];
            float g = Ground(p), step = stairs.At(p);
            if (g < 0.1f && boards(p) == null) continue;
            float drawn = Mathf.Max(Mathf.Max(g, step), Mathf.Max(Mathf.Max(laid.At(p), flags.At(p)), boards(p) ?? float.NegativeInfinity)), foot = Mathf.Max(Mathf.Max(g, step), Mathf.Max(flagsSolid ? flags.At(p) : float.NegativeInfinity, Mathf.Max(ramps.At(p), boards(p) ?? float.NegativeInfinity)));
            asked++;
            if (Mathf.Abs(foot - drawn) > FootMost) off++;
            inMost = Mathf.Max(inMost, drawn - foot);
            overMost = Mathf.Max(overMost, foot - drawn);
            if (step > float.NegativeInfinity) continue;
            float folk = people(p) - drawn;
            if (Mathf.Abs(folk) > FootMost * 2f) folkOff++;
            folkMost = Mathf.Max(folkMost, Mathf.Abs(folk));
        }
        int high = 0;
        float highest = 0f;
        foreach (var (k, i) in flights)
        {
            var first = blocks.held[i][0];
            float under = float.NegativeInfinity, tread = k.corner.y + first.centre.y + first.size.y * 0.5f;
            foreach (float back in new[] { 0.12f, 0.25f, 0.4f })
                foreach (float x in new[] { 0.3f, 0.5f, 0.7f })
                {
                    var at = k.corner + k.turn * new Vector3(k.recipe.frontage * x, 0f, -back);
                    var p = new Vector2(at.x, at.z);
                    foreach (float y in new[] { Ground(p), stairs.At(p), laid.At(p), flags.At(p), boards(p) ?? float.NegativeInfinity })
                        if (y < tread + 0.05f) under = Mathf.Max(under, y);
                }
            if (under == float.NegativeInfinity) continue;
            float rise = tread - under;
            if (rise > StepMost) high++;
            highest = Mathf.Max(highest, rise);
        }
        return string.Format(CultureInfo.InvariantCulture, "FAULTS {0} {1}: {2:0} m of street; ground through it {3:0} m; hangs bare over a dip {4:0} m; street walls {5:0} m; torn by a cliff {6:0} m; cuts that hold nothing {7}; first steps over 24 cm {8} of {9}, the highest {10:0.00}; feet off the drawn {11} of {12}, {13:0.00} in, {14:0.00} over; people off {15}, the most {16:0.00}", plan.theme.id, plan.name, all, through, hang, ribbonsDrawn ? ribbons.walled : 0f, torn, works.pieces.Count(p => p.face && p.high < 0.45f), high, flights.Count, highest, off, asked, inMost, overMost, folkOff, folkMost);
    }
}
