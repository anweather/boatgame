// The two small islands a crew meets first, for the ashore bench (#1700): the made starting cay with what lies on it (cay) and the near isle with its village (near), raised by the game's own raising steps; their recipes in their looks' own colours, a painted look by its painting, its faces cut fine enough to show it.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class PlaceScene
{
    public static bool River, Worn;
    public static ValleyRock Rock;

    const float PaintedFine = 0.012f, PaintedReach = 14f, PaintedByAway = 0.004f;

    public static void Write(string folder, int seed, string place, string[] asked, View view, bool plants)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        IslandPlantsSwitch.On = plants;
        bool cay = place == "cay";
        IslandPlan plan;
        SettlementPlan village = null;
        if (cay) plan = new IslandWorld(new IslandOptions(cayMade: true)).Wreck(seed);
        else if (place == "valley") plan = Valley(seed);
        else
        {
            var laid = NearIsleHanded.HandInLaid(IslandWorld.Current);
            NearVillageMade.Hand(() => laid.Plan, null, null, null);
            village = NearVillageMade.Settlement(laid.Plan);
            plan = IslandPlan.NearIsle(seed);
        }
        var island = new RaisedIsland(plan, seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        MadeWhole.Fill(island);
        double made = clock.Elapsed.TotalSeconds;
        var stands = Stands.Today(island).Where(s => s.name != "Weed").ToList();
        var river = island.Of<RiverRaisingStep.Made>().land;
        Func<string, (Vector3, Vector3)> eyes = name => river != null && RiverLaid.Is(name) ? RiverLaid.Eye(name, river) : Eye(name, plan, island, cay ? plan.cay.Local : place == "valley" ? p => p : p => ((NearIsleLaid)plan.made).Plan.site.At(p.x, p.y));
        var looked = asked.Select(a => FarScene.Eye(a.Split('~')[0], plan, eyes).Item1).ToList();
        if (cay)
        {
            var g = island.Of<CayStep.Made>();
            foreach (var (name, mesh) in new[] { ("Wreck", g.wreck), ("Rag", g.rag), ("Camp", g.camp), ("Shore", g.shore), ("Strewn", g.strewn) }) stands.Add(Kit(name, mesh, looked, cay));
        }
        else if (village != null)
        {
            var mesh = KitMesh.Made();
            var on = ((NearIsleLaid)plan.made).Plan;
            foreach (var b in village.buildings)
            {
                var at = CottageDress.Corner(b);
                mesh.Add(NearVillageKit.Make(b, CottageDress.Below(b, (x, z) => on.Ground(new Vector2(x, z)))), new Vector3(at.x, b.floor, at.y), Quaternion.Euler(0f, b.Turn, 0f), b.mirrored);
            }
            foreach (var (recipe, corner, turn) in village.pieces) mesh.Add(recipe, corner, Quaternion.Euler(0f, turn, 0f));
            stands.Add(Kit("Village", mesh, looked, cay));
        }
        Scene.Written(folder, seed, new Scene.Subject { plan = plan, island = island, stands = stands, eyes = eyes, kind = place }, asked, view, clock, made);
    }

    public static IslandPlan Valley(int seed)
    {
        ValleyIsleDress.HandIn(IslandWorld.Current, "unity/Assets/StreamingAssets/ValleyIsle", River, Worn, Rock);
        return IslandWorld.Current.Valley(seed);
    }

    public static Stand Kit(string name, KitMesh mesh, List<Vector3> eyes, bool painted)
    {
        var s = new ForestShapes.Shape();
        void Corner(Vector3 p, Vector3 n, Color c)
        {
            c = c.linear;
            c.a = 0f;
            s.tris.Add(s.verts.Count);
            s.verts.Add(p);
            s.normals.Add(n);
            s.colors.Add(c);
            s.sway.Add(Vector4.zero);
        }
        foreach (var k in mesh.skins)
        {
            var painting = k.Painted ? KitPaintings.Of(k.look) : null;
            var plain = KitMesh.ColourOf(KitMesh.Outdoors(k.look));
            for (int t = 0; t < k.triangles.Count; t += 3)
            {
                int a = k.triangles[t], b = k.triangles[t + 1], c = k.triangles[t + 2];
                Vector3 pa = k.vertices[a], pb = k.vertices[b], pc = k.vertices[c];
                var middle = (pa + pb + pc) / 3f;
                float away = eyes.Min(e => (e - middle).magnitude), longest = Mathf.Max((pa - pb).magnitude, Mathf.Max((pb - pc).magnitude, (pc - pa).magnitude));
                int cut = !painted || painting == null || away > PaintedReach ? 1 : Mathf.Clamp(Mathf.CeilToInt(longest / Mathf.Max(PaintedFine, away * PaintedByAway)), 1, 160);
                void One(float u0, float v0, float u1, float v1, float u2, float v2)
                {
                    float um = (u0 + u1 + u2) / 3f, vm = (v0 + v1 + v2) / 3f;
                    var uv = k.UvOf(a) + (k.UvOf(b) - k.UvOf(a)) * um + (k.UvOf(c) - k.UvOf(a)) * vm;
                    var colour = !painted || painting == null ? plain : painting.At(uv.x, uv.y);
                    foreach (var (u, v) in new[] { (u0, v0), (u1, v1), (u2, v2) }) Corner(pa + (pb - pa) * u + (pc - pa) * v, (k.normals[a] * (1f - u - v) + k.normals[b] * u + k.normals[c] * v).normalized, colour);
                }
                float d = 1f / cut;
                for (int j = 0; j < cut; j++)
                    for (int i = 0; i + j < cut; i++)
                    {
                        One(i * d, j * d, (i + 1) * d, j * d, i * d, (j + 1) * d);
                        if (i + j + 1 < cut) One((i + 1) * d, j * d, (i + 1) * d, (j + 1) * d, i * d, (j + 1) * d);
                    }
            }
        }
        var stand = new Stand(name, (s, 1e9f)) { shadow = true, foot = 1f, tint = new Vector4(0f, 0f, 1f, 1f) };
        stand.places.Add(Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one));
        return stand;
    }

    static (Vector3, Vector3) Eye(string name, IslandPlan plan, RaisedIsland island, Func<Vector2, Vector2> local)
    {
        if (name[0] == '@')
        {
            var free = name.Substring(1).Split('>').Select(x => x.Split(':').Select(y => float.Parse(y, CultureInfo.InvariantCulture)).ToArray()).ToArray();
            return (new Vector3(free[0][0], free[0][1], free[0][2]), new Vector3(free[1][0], free[1][1], free[1][2]));
        }
        if (FeetEyes.Is(name)) return FeetEyes.Eye(name, island);
        if (name.StartsWith("rock", StringComparison.Ordinal))
        {
            var w = name.Substring(4).Split(':');
            var rock = island.Of<RocksStep.Made>().rocks.rocks.OrderByDescending(r => r.size.x * r.size.y).ElementAt(int.Parse(w[0], CultureInfo.InvariantCulture));
            float off = float.Parse(w[1], CultureInfo.InvariantCulture), bearing = float.Parse(w[2], CultureInfo.InvariantCulture) * Mathf.Deg2Rad;
            var stood = new Vector2(rock.at.x + Mathf.Sin(bearing) * off, rock.at.z + Mathf.Cos(bearing) * off);
            return (On(stood, Eyes.Up), new Vector3(rock.at.x, rock.at.y + rock.size.y * 0.4f, rock.at.z));
        }
        if (name.StartsWith("by", StringComparison.Ordinal))
        {
            var w = name.Substring(2).Split(':');
            var stand = Stands.Today(island).Where(x => x.name.StartsWith(w[0], StringComparison.Ordinal)).SelectMany(x => x.places).ToList();
            var m = stand[int.Parse(w[1], CultureInfo.InvariantCulture) % stand.Count];
            float off = float.Parse(w[2], CultureInfo.InvariantCulture), bearing = float.Parse(w[3], CultureInfo.InvariantCulture) * Mathf.Deg2Rad;
            return (On(new Vector2(m.m03 + Mathf.Sin(bearing) * off, m.m23 + Mathf.Cos(bearing) * off), Eyes.Up), new Vector3(m.m03, m.m13 + new Vector3(m.m01, m.m11, m.m21).magnitude * 0.45f, m.m23));
        }
        var v = name.Split('>').Select(x => x.Split(':').Select(y => float.Parse(y, CultureInfo.InvariantCulture)).ToArray()).ToArray();
        return (On(local(new Vector2(v[0][0], v[0][1])), v[0][2]), On(local(new Vector2(v[1][0], v[1][1])), v[1][2]));

        Vector3 On(Vector2 p, float up) => new(p.x, Mathf.Max(BeachPlants.GroundAt(island.heights, island.n, island.step, plan.half, p), 0f) + up, p.y);
    }
}
