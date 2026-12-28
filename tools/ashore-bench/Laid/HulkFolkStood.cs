// The people of a city of hulks for the ashore bench (#1794): each of HulkFolk's as the game's own figure, in the hulks' clothes, on the deck as the swell lifts it.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class HulkFolkStood
{
    public const float Reach = 120f;

    static float U(int who, int salt) => Seeded.Unit(who, salt, 641);

    static PeopleShapes.Frame Frame(HulkDoes does) => does switch
    {
        HulkDoes.Walks => PeopleShapes.Frame.Walk,
        HulkDoes.Carries => PeopleShapes.Frame.Carry,
        HulkDoes.Works => PeopleShapes.Frame.Work,
        HulkDoes.Buys => PeopleShapes.Frame.Buy,
        HulkDoes.Sits => PeopleShapes.Frame.SitGround,
        _ => PeopleShapes.Frame.Stand,
    };

    public static Stand Stood(HulkCity city, List<HulkPerson> folk, HulkSwell swell, List<Vector3> eyes)
    {
        var s = new ForestShapes.Shape();
        var looks = KitBuildings.People(HulkKit.Id);
        foreach (var o in folk)
        {
            var at = city.World(o.at + Vector3.up * swell.At(o.at.z));
            if (eyes.All(e => (e - at).magnitude > Reach) || eyes.Any(e => (new Vector2(e.x - at.x, e.z - at.z)).magnitude < 1.6f)) continue;
            bool child = U(o.who, 1) < 0.14f, old = !child && U(o.who, 2) < 0.12f;
            float tall = child ? Mathf.Lerp(0.95f, 1.35f, U(o.who, 3)) : Mathf.Lerp(1.55f, 1.84f, U(o.who, 3)), broad = Mathf.Lerp(0.85f, 1.2f, U(o.who, 4));
            var mesh = PeopleShapes.Figure(Frame(o.does), U(o.who, 5), old, "person");
            var way = city.place.Way(o.heading.sqrMagnitude > 1e-6f ? o.heading : Vector2.up);
            var m = Matrix4x4.TRS(at + Vector3.up * 0.04f, Quaternion.LookRotation(new Vector3(way.x, 0f, way.y)), new Vector3(tall * broad, tall, tall * broad));
            var cloth = looks.clothes[looks.ClothOf(U(o.who, 6))];
            Color[] colours = { Swatches.Of(Substance.Skin).colour, cloth.dyed ?? KitMesh.ColourOf(cloth.look) * cloth.shade, Swatches.Of(Substance.Hair).colour, KitMesh.ColourOf(CityLooks.OldRope) };
            foreach (var part in mesh.triangles)
            {
                var c = colours[Mathf.Clamp(part.Key, 0, 3)].linear;
                c.a = 0f;
                foreach (int k in part.Value)
                {
                    s.tris.Add(s.verts.Count);
                    s.verts.Add(m.MultiplyPoint3x4(mesh.vertices[k]));
                    s.normals.Add(m.MultiplyVector(mesh.normals[k]).normalized);
                    s.colors.Add(c);
                    s.sway.Add(Vector4.zero);
                }
            }
        }
        if (s.verts.Count == 0) return null;
        var stand = new Stand("People", (s, 1e9f)) { foot = 1f, tint = new Vector4(0f, 0f, 1f, 1f), by = StandBy.Own, shadow = true };
        stand.places.Add(Matrix4x4.TRS(Vector3.zero, Quaternion.identity, Vector3.one));
        return stand;
    }
}
