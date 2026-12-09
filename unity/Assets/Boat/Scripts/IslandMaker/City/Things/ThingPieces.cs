using System;
using System.Collections.Generic;
using UnityEngine;

// The household things drawn in the building kit (furniture-brief.md part 4): a thing's parts as the kit's solids in its looks, every cottage's inside from the interior plan (an earth floor, its things, embers in its hearth) and every yard's things from the yard plan, each thing's variation fixed by the seed; the hearths' places kept for their light.
public static class ThingPieces
{
    const string City = "plain";
    public const int Salt = 14971, RaisedHearth = 3;
    public const float FloorHigh = 0.03f, HearthTop = 0.42f, EmberHigh = 0.09f;

    public static string Look(ThingPart p)
    {
        if (p.mend) return CityLooks.FreshPlank;
        return p.Look switch
        {
            KitLook.WornPlank => CityLooks.WornPlank,
            KitLook.FreshPlank => CityLooks.FreshPlank,
            KitLook.Log => CityLooks.OldLog,
            KitLook.Pole => CityLooks.Pole,
            KitLook.Mat => CityLooks.Mat,
            KitLook.Rope => CityLooks.Rope,
            KitLook.Cloth => CityLooks.Cloth,
            KitLook.Thatch => CityLooks.OldThatch,
            KitLook.Stone => CityLooks.Rubble,
            KitLook.Earth => CityLooks.Cob,
            _ => CityLooks.Tarred,
        };
    }

    public static SolidShape Shape(ThingShape s) => s == ThingShape.Box ? SolidShape.Box : SolidShape.Round;

    public static int Variation(ThingKind kind, int seed, int n)
    {
        if (kind == ThingKind.Hearth) return RaisedHearth;
        int many = ThingKit.Variations(kind);
        return Mathf.Min(many - 1, (int)((0.5f + 0.5f * TestGround.Hash(seed, n, Salt)) * many));
    }

    public static void Put(KitRecipe r, ThingRecipe t, Vector3 at, Quaternion turn)
    {
        r.Begin(KitPart.Floor, CityLooks.WornPlank);
        foreach (var p in t.parts)
            r.Add(Shape(p.shape), Look(p), at + turn * p.at, p.size, turn * p.turn);
    }

    public static Quaternion Facing(float facing, float tipped) => Quaternion.Euler(0f, facing + 180f, 0f) * Quaternion.Euler(-tipped, 0f, 0f);

    public static void Inside(KitMesh mesh, InteriorLayout l)
    {
        var c = l.cottage;
        var r = new KitRecipe(City, "inside", BuildingRole.PoorHouse, false, c.wide, c.deep, c.seed);
        r.Begin(KitPart.Floor, CityLooks.EarthFloor);
        r.Box(CityLooks.EarthFloor, new Vector3(c.thick, 0f, c.thick), new Vector3(c.wide - c.thick, FloorHigh, c.deep - c.thick));
        var turn = Quaternion.Euler(0f, c.turn, 0f);
        var corner = new Vector3(c.corner.x, c.floor, c.corner.y);
        for (int n = 0; n < l.things.Count; n++)
        {
            var t = l.things[n];
            var recipe = ThingKit.Make(t.kind, Variation(t.kind, c.seed, n), t.wall);
            float y = FloorHigh + (t.on ? HearthTop : t.lift) - t.sunk;
            Put(r, recipe, new Vector3(t.at.x, y, t.at.y), Facing(t.facing, t.tipped));
            if (t.kind != ThingKind.Hearth) continue;
            var ember = new Vector3(t.at.x, FloorHigh + HearthTop + EmberHigh * 0.5f, t.at.y);
            r.Add(SolidShape.Box, CityLooks.Ember, ember, new Vector3(0.5f, EmberHigh, 0.32f), Quaternion.Euler(0f, t.facing, 0f));
            mesh.hearths.Add(corner + turn * (ember + Vector3.up * 0.35f));
        }
        mesh.Add(r, corner, turn);
    }

    public static void Yard(KitMesh mesh, IEnumerable<YardThing> things, Func<float, float, float> height, int seed)
    {
        var r = new KitRecipe(City, "yard", BuildingRole.PoorHouse, false, 1f, 1f, seed);
        int n = 0;
        foreach (var t in things)
        {
            var recipe = ThingKit.Make(t.kind, Variation(t.kind, seed + t.home, n++), t.onWall);
            float tip = t.use is YardUse.Tipped or YardUse.Dropped ? 90f : t.lean;
            var turn = Quaternion.Euler(0f, t.turn, 0f) * Quaternion.Euler(0f, 0f, tip);
            var at = new Vector3(t.at.x, height(t.at.x, t.at.y) - t.sink, t.at.y);
            if (t.kind == ThingKind.Washline)
            {
                Line(r, t.at, t.to, height);
                continue;
            }
            Put(r, recipe, at, turn);
        }
        mesh.Add(r, Vector3.zero, Quaternion.identity);
    }

    public const float LineHigh = 1.75f, LinePost = 0.08f, LineSag = 0.12f;

    static void Line(KitRecipe r, Vector2 a, Vector2 b, Func<float, float, float> height)
    {
        r.Begin(KitPart.Post, CityLooks.Pole);
        float ya = height(a.x, a.y), yb = height(b.x, b.y);
        r.Add(SolidShape.Round, CityLooks.Pole, new Vector3(a.x, ya + LineHigh * 0.5f, a.y), new Vector3(LinePost, LineHigh + 0.1f, LinePost), Quaternion.identity);
        r.Add(SolidShape.Round, CityLooks.Pole, new Vector3(b.x, yb + LineHigh * 0.5f, b.y), new Vector3(LinePost, LineHigh + 0.1f, LinePost), Quaternion.identity);
        const int pieces = 6;
        var from = new Vector3(a.x, ya + LineHigh, a.y);
        var to = new Vector3(b.x, yb + LineHigh, b.y);
        for (int i = 0; i < pieces; i++)
        {
            float s0 = (float)i / pieces, s1 = (float)(i + 1) / pieces;
            var p0 = Vector3.Lerp(from, to, s0) + Vector3.down * LineSag * 4f * s0 * (1f - s0);
            var p1 = Vector3.Lerp(from, to, s1) + Vector3.down * LineSag * 4f * s1 * (1f - s1);
            var d = p1 - p0;
            r.Add(SolidShape.Box, CityLooks.Rope, (p0 + p1) * 0.5f, new Vector3(0.015f, 0.015f, d.magnitude), Quaternion.LookRotation(d));
            if (i % 2 == 1) r.Add(SolidShape.Box, CityLooks.Cloth, (p0 + p1) * 0.5f + Vector3.down * 0.3f, new Vector3(0.02f, 0.55f, d.magnitude * 0.7f), Quaternion.LookRotation(new Vector3(d.x, 0f, d.z)));
        }
    }
}
