using System;
using System.Collections.Generic;
using UnityEngine;

// A small place on an island as the game wants it, whoever laid it (the ordinary islands' homes; any settlement plan with a ground under it): all of it that touches no Unity object, made on a worker as a boat comes near. It is laid light level by level (TownLight) with one far block; what stops a body and what it stands on (PlaceSolids); its lamps, told apart as the landing's own, the one light seen from far off at night, those at the doors and yards, and those within the rooms; where each hearth's smoke leaves its home, for the thin smokes seen by day; and its fires. Everything is in the settlement plan's frame; whoever draws it stands that frame on the island.
public sealed class SmallPlace
{
    public const float LampsApart = 0.7f, FireSize = 0.9f, SmokeOver = 0.35f, SmokeInside = 1.5f;
    public const string LandingLamp = "the landing's lamp", CommonFire = "the common fire";

    public readonly struct Lamp
    {
        public readonly Vector3 at;
        public readonly float wide;

        public Lamp(Vector3 at, float wide)
        {
            this.at = at;
            this.wide = wide;
        }
    }

    public readonly string name;
    public readonly SettlementPlan plan;
    public readonly TownLight town;
    public readonly List<PlaceSolids.Box> solids;
    public readonly (List<Vector3> at, List<int> triangles) walls;
    public readonly List<Lamp> landing = new(), doors = new(), rooms = new();
    public readonly List<Vector3> smokes = new(), fires = new();
    public readonly List<LaidSeat> rests = new();
    public readonly List<Vector3> vertices = new(), normals = new();
    public readonly List<Color> colours = new();
    public readonly List<int> triangles = new();
    public readonly float highest;

    static readonly HashSet<string> burns = new() { CityLooks.Glow, CityLooks.OiledLamp };

    public SmallPlace(string name, SettlementPlan plan, Func<float, float, float> ground, int sightMost)
    {
        this.name = name;
        this.plan = plan;
        foreach (var (recipe, corner, turn, mirrored, _) in KitMesh.Gathered(() => QuarterPieces.Village(plan, ground)).gathered)
        {
            Burning(recipe, corner, turn, mirrored);
            VillageSeats.Add(rests, recipe, corner, turn, mirrored);
        }
        solids = PlaceSolids.Of(plan, ground);
        walls = PlaceSolids.Walls(plan, ground);
        town = new TownLight(plan, ground, sightMost);
        town.LetMakingGo();
        foreach (var k in town.block)
        {
            int first = vertices.Count;
            var colour = KitMesh.ColourOf(KitMesh.Outdoors(k.look));
            vertices.AddRange(k.vertices);
            normals.AddRange(k.normals);
            for (int i = 0; i < k.vertices.Count; i++) colours.Add(colour);
            foreach (int t in k.triangles) triangles.Add(first + t);
            foreach (var v in k.vertices) highest = Mathf.Max(highest, v.y);
        }
    }

    void Burning(KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored)
    {
        Vector3 At(Vector3 p) => corner + turn * (mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p);
        bool home = r.rooms.Count > 0, smoked = false;
        foreach (var g in r.glows)
        {
            if (burns.Contains(g.look) || r.type == LandingLamp && g.look != CityLooks.SmokeHole)
            {
                bool inside = home && r.rooms.Exists(q => q.Holds(g.at.x, g.at.z));
                if (r.type == LandingLamp && landing.Count > 0) continue;
                Hang(r.type == LandingLamp ? landing : inside ? rooms : doors, At(g.at), g.size.x);
            }
            if (g.look != CityLooks.SmokeHole || smoked) continue;
            smoked = true;
            if (home) smokes.Add(At(new Vector3(g.at.x, Mathf.Max(g.at.y, Top(r, g.at)), g.at.z)) + Vector3.up * SmokeOver);
        }
        if (home && !smoked && r.storeys.Exists(s => s.fire != null)) smokes.Add(At(Highest(r)) + Vector3.up * SmokeOver);
        if (r.type == LandingLamp && landing.Count == 0) Hang(landing, At(Highest(r)), 0.4f);
        if (r.type == CommonFire) fires.Add(At(new Vector3(0f, 0.25f, 0f)));
    }

    static void Hang(List<Lamp> into, Vector3 at, float wide)
    {
        if (!into.Exists(l => (l.at - at).sqrMagnitude < LampsApart * LampsApart)) into.Add(new Lamp(at, wide));
    }

    static float Top(KitRecipe r, Vector3 at)
    {
        float top = float.MinValue;
        foreach (var s in r.near)
        {
            s.Bounds(out var lo, out var hi);
            if (at.x >= lo.x - SmokeInside * 0.2f && at.x <= hi.x + SmokeInside * 0.2f && at.z >= lo.z - SmokeInside * 0.2f && at.z <= hi.z + SmokeInside * 0.2f) top = Mathf.Max(top, hi.y);
        }
        foreach (var g in r.grown)
            foreach (var v in g.vertices)
                if (Mathf.Abs(v.x - at.x) < SmokeInside * 0.4f && Mathf.Abs(v.z - at.z) < SmokeInside * 0.4f) top = Mathf.Max(top, v.y);
        return top > float.MinValue ? top : Highest(r).y;
    }

    static Vector3 Highest(KitRecipe r)
    {
        var best = Vector3.up * float.MinValue;
        foreach (var s in r.near)
        {
            s.Bounds(out var lo, out var hi);
            if (hi.y > best.y) best = new Vector3((lo.x + hi.x) * 0.5f, hi.y, (lo.z + hi.z) * 0.5f);
        }
        foreach (var g in r.grown)
            foreach (var v in g.vertices)
                if (v.y > best.y) best = v;
        return best;
    }
}
