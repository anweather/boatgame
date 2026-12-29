// The people of a great city at one hour for the ashore bench (#1790): the city's own town and crowd (TalkTowns, CityCrowd), told of its squares as play tells them, each person within Reach of an eye drawn as play draws one near (PeopleShapes) in the kit's own plain colours (a city whose clothes are not drawn yet, magenta in play, in a dun stand-in). Somebody at work stands with their arms down: in play they swing them, and one moment of the swing held still is a person holding both arms out (508).
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class CityFolkStood
{
    public const float Reach = 120f;
    static readonly Color Undrawn = new(0.62f, 0.58f, 0.5f);

    public static CityCrowd Crowd(int seed, int key, CityPlan plan, IslandShape shape, SquaresLaid squares, CityBlocks blocks)
    {
        var town = TalkTowns.From(seed, key, plan, Vector2.zero);
        TalkTowns.Land(town, shape);
        SquaresTold.To(town, squares?.known);
        return new CityCrowd(new Folk(town));
    }

    public static float Feet(CityPlan plan, Vector2 at, float foot)
    {
        var (from, to) = CityPaving.QuayLine(plan);
        var along = to - from;
        float t = Mathf.Clamp01(Vector2.Dot(at - from, along) / Mathf.Max(1e-4f, along.sqrMagnitude));
        return (from + along * t - at).magnitude > CityPaving.QuayWide * 0.5f ? foot : Mathf.Max(foot, CityPaving.QuayDeck(0f));
    }

    public static string Counted(CityCrowd crowd, SquaresLaid squares, int day, float hour)
    {
        var said = new List<string>();
        var all = crowd.Everyone(day, hour).Where(f => f.Shown).ToList();
        foreach (var q in squares.squares)
        {
            var here = all.Where(f => (f.at - q.laid.site.at).magnitude < q.laid.site.radius + 3f).ToList();
            if (here.Count > 0) said.Add($"{q.laid.site.name}: {string.Join(", ", here.GroupBy(f => f.pose).Select(g => g.Count() + " " + g.Key))}");
        }
        return $"people out at {hour:0.0}: {all.Count}; {string.Join("; ", said)}";
    }

    public static Stand StoodAbove(CityPlan plan, float hour, List<Vector3> eyes, KitPeople looks)
    {
        if (plan.above == null) return null;
        var s = new ForestShapes.Shape();
        var all = new AboveFolk(plan.above).At(hour, 400.0);
        foreach (var f in all)
        {
            if (eyes.All(e => (e - f.at).magnitude > Reach)) continue;
            float u = Seeded.Unit(1861, f.who, 20);
            var mesh = PeopleShapes.Figure(f.pace <= 0f ? PeopleShapes.Frame.Stand : f.carries ? PeopleShapes.Frame.Carry : PeopleShapes.Frame.Walk, u, false, "person above");
            var at = Matrix4x4.TRS(f.at + Vector3.up * 0.02f, Quaternion.LookRotation(new Vector3(f.heading.x, 0f, f.heading.y)), Vector3.one * Mathf.Lerp(1.55f, 1.84f, u));
            var cloth = looks.clothes[looks.ClothOf(Seeded.Unit(1861, f.who, 21))];
            Color[] colours = { Swatches.Of(Substance.Skin).colour, cloth.dyed ?? (cloth.look == CityLooks.Missing ? Undrawn : KitMesh.ColourOf(cloth.look) * cloth.shade), Swatches.Of(Substance.Hair).colour, Swatches.Of(Substance.Bone).colour };
            foreach (var part in mesh.triangles) Drawn(s, mesh, part.Value, at, colours[Mathf.Clamp(part.Key, 0, 3)].linear, Vector3.zero);
        }
        return AsAStand(s, "People above");
    }

    public static Stand Stood(CityCrowd crowd, int day, float hour, List<Vector3> eyes, Func<Vector2, float> ground, KitPeople looks, List<Vector3> lamps)
    {
        var s = new ForestShapes.Shape();
        foreach (var f in crowd.Everyone(day, hour))
        {
            if (!f.Shown || eyes.All(e => (new Vector2(e.x, e.z) - f.at).magnitude > Reach)) continue;
            var p = f.who;
            float u = p.U(900), tall = p.age == AgeBand.Child ? Mathf.Lerp(0.95f, 1.35f, u) : p.age == AgeBand.Old ? Mathf.Lerp(1.5f, 1.72f, u) : Mathf.Lerp(1.55f, 1.84f, u), broad = Mathf.Lerp(0.85f, 1.2f, p.U(901));
            bool old = p.age == AgeBand.Old, bench = crowd.town.ground.benches.Any(b => (b.at - f.at).magnitude < 1.2f);
            var frame = f.pose switch
            {
                CrowdPose.Walking => PeopleShapes.Frame.Walk, CrowdPose.Carrying => PeopleShapes.Frame.Carry, CrowdPose.Crafting => PeopleShapes.Frame.Work, CrowdPose.Buying => PeopleShapes.Frame.Buy,
                CrowdPose.Keeping => PeopleShapes.Frame.Keep, CrowdPose.Playing => PeopleShapes.Frame.Play, CrowdPose.Sitting => bench ? PeopleShapes.Frame.SitBench : PeopleShapes.Frame.SitGround, _ => PeopleShapes.Frame.Stand,
            };
            var mesh = PeopleShapes.Figure(frame, p.U(902), old, "person");
            var heading = f.heading.sqrMagnitude > 1e-6f ? f.heading : Vector2.up;
            var at = Matrix4x4.TRS(new Vector3(f.at.x, ground(f.at) + 0.04f, f.at.y), Quaternion.LookRotation(new Vector3(heading.x, 0f, heading.y)), new Vector3(tall * broad, tall, tall * broad));
            var cloth = looks.clothes[looks.ClothOf(p.U(904))];
            Color[] colours = { Swatches.Of(p.U(903) < 0.5f ? Substance.Skin : Substance.Skin).colour, cloth.dyed ?? (cloth.look == CityLooks.Missing ? Undrawn : KitMesh.ColourOf(cloth.look) * cloth.shade), Swatches.Of(Substance.Hair).colour, Swatches.Of(Substance.Bone).colour };
            var held = f.pose == CrowdPose.Carrying && f.thing == TownCalls.CarriedLamp ? PeopleShapes.HandOf(frame, p.U(902), old) : (Vector3?)null;
            if (held is { } hand) lamps.Add(at.MultiplyPoint3x4(hand + PeopleShapes.LampFlame));
            foreach (var (shape, moved) in held is { } h ? new[] { (mesh, Vector3.zero), (PeopleShapes.ThingMesh(PeopleShapes.Thing.Lamp), h) } : new[] { (mesh, Vector3.zero) })
            foreach (var part in shape.triangles)
            {
                var c = colours[Mathf.Clamp(part.Key, 0, 3)].linear;
                Drawn(s, shape, part.Value, at, c, moved);
            }
        }
        return AsAStand(s, "People");
    }

    static void Drawn(ForestShapes.Shape s, Mesh shape, List<int> triangles, Matrix4x4 at, Color c, Vector3 moved)
    {
        c.a = 0f;
        foreach (int k in triangles)
        {
            s.tris.Add(s.verts.Count);
            s.verts.Add(at.MultiplyPoint3x4(shape.vertices[k] + moved));
            s.normals.Add(at.MultiplyVector(shape.normals[k]).normalized);
            s.colors.Add(c);
            s.sway.Add(Vector4.zero);
        }
    }

    static Stand AsAStand(ForestShapes.Shape s, string name)
    {
        if (s.verts.Count == 0) return null;
        var stand = new Stand(name, (s, 1e9f)) { foot = 1f, tint = new Vector4(0f, 0f, 1f, 1f), by = StandBy.Own, shadow = true };
        stand.places.Add(Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one));
        return stand;
    }
}
