// Today's people of the great cities laid as triangles (#562), as CityPeople draws one near: PeopleShapes in the kit's own plain colours, with the thing in the right hand.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class PegsPosed
{
    static readonly Color Undrawn = new(0.62f, 0.58f, 0.5f);

    static (PeopleShapes.Frame, PeopleShapes.Thing) Works(int who) => Seeded.Unit(who, 5047) switch
    {
        < 0.35f => (PeopleShapes.Frame.Sweep, PeopleShapes.Thing.Rake),
        < 0.6f => (PeopleShapes.Frame.Lean, PeopleShapes.Thing.Staff),
        < 0.85f => (PeopleShapes.Frame.Hold, PeopleShapes.Thing.Tub),
        _ => (PeopleShapes.Frame.Stand, PeopleShapes.Thing.None),
    };

    public static Color32[] Colours(int who, KitPeople looks)
    {
        var cloth = looks.clothes[looks.ClothOf(Seeded.Unit(who, 5021))];
        return new Color32[] { (Seeded.Unit(who, 903) < 0.5f ? Swatches.Of(Substance.Skin) : Swatches.Of(SubstanceKind.DarkSkin)).colour, cloth.dyed ?? (cloth.look == CityLooks.Missing ? Undrawn : KitMesh.ColourOf(cloth.look) * cloth.shade), Swatches.Of(Substance.Hair).colour, Swatches.Of(Substance.Bone).colour };
    }

    static (PeopleShapes.Frame frame, PeopleShapes.Thing held) Held(in FolkAsked p)
    {
        var held = PeopleShapes.Thing.None;
        var frame = PeopleShapes.Frame.Stand;
        switch (p.stance)
        {
            case CityStance.Walking: frame = PeopleShapes.Frame.Walk; break;
            case CityStance.Carrying: (frame, held) = (PeopleShapes.Frame.Carry, PeopleShapes.ThingOf(p.thing)); break;
            case CityStance.AtWork: (frame, held) = Works(p.who); break;
            case CityStance.Sitting: frame = p.bench ? PeopleShapes.Frame.SitBench : PeopleShapes.Frame.SitGround; break;
            case CityStance.Playing: frame = PeopleShapes.Frame.Play; break;
            case CityStance.Buying: frame = PeopleShapes.Frame.Buy; break;
            case CityStance.Keeping: frame = PeopleShapes.Frame.Keep; break;
            case CityStance.Standing when p.thing == CityActs.Cup: (frame, held) = (PeopleShapes.Frame.Buy, PeopleShapes.Thing.Cup); break;
        }
        return (frame, held);
    }

    static int Step(int who, int steps) => Mathf.FloorToInt(Seeded.Unit(who, 902) * steps) % steps;

    public static List<(string mesh, int cloth, bool dark, bool old, int part)> Draws(FolkAsked p, KitPeople looks, bool far)
    {
        var (frame, held) = Held(p);
        bool old = p.age == PersonAge.Old;
        string mesh = far ? "far" : $"{frame} {Step(p.who, PeopleShapes.StepsOf(frame))} {old}";
        var all = Enumerable.Range(0, far ? 2 : PeopleShapes.Parts).Select(part => (mesh, looks.ClothOf(Seeded.Unit(p.who, 5021)), Seeded.Unit(p.who, 903) < 0.5f, old, part)).ToList();
        if (!far && held != PeopleShapes.Thing.None) all.Add((held.ToString(), looks.ClothOf(Seeded.Unit(p.who, 5021)), false, old, 0));
        return all;
    }

    public static int Lay(in FolkAsked p, KitPeople looks, Action<Vector3, Vector3, Color32> corner, bool far = false)
    {
        bool old = p.age == PersonAge.Old;
        var (frame, held) = Held(p);
        float broad = Mathf.Lerp(0.85f, 1.2f, Seeded.Unit(p.who, 901));
        int steps = PeopleShapes.StepsOf(frame), step = Step(p.who, steps);
        var at = Matrix4x4.TRS(p.at + Vector3.up * 0.025f, Quaternion.LookRotation(new Vector3(p.heading.x, 0f, p.heading.y)), new Vector3(p.tall * broad, p.tall, p.tall * broad));
        var colours = Colours(p.who, looks);
        int count = Put(far ? PeopleShapes.Far("far") : PeopleShapes.Figure(frame, (float)step / steps, old, "peg"), at, Vector3.zero, colours, corner);
        if (!far && held != PeopleShapes.Thing.None) count += Put(PeopleShapes.ThingMesh(held), at, PeopleShapes.HandOf(frame, (float)step / steps, old), colours, corner);
        return count;
    }

    static int Put(Mesh mesh, Matrix4x4 at, Vector3 moved, Color32[] colours, Action<Vector3, Vector3, Color32> corner)
    {
        int count = 0;
        foreach (var part in mesh.triangles)
            foreach (int k in part.Value)
            {
                corner(at.MultiplyPoint3x4(mesh.vertices[k] + moved), at.MultiplyVector(mesh.normals[k]).normalized, colours[Mathf.Clamp(part.Key, 0, 3)]);
                count++;
            }
        return count / 3;
    }
}
