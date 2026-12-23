using System;
using System.Collections.Generic;
using UnityEngine;

// The household things drawn in the building kit (furniture-brief.md part 4): a thing's parts as the kit's solids in its looks, old and dark with use (an old plank, an old log, a mend in worn plank); every cottage's inside from the interior plan (its floor the ground's own bare earth, worn darker along its trodden ways from the door to the hearth and the beds and round where things are used (Ways, which the worked ground draws), its things drawn sheltered from the ground's stain and sooted near the hearth, the board partition between the hearth room and the chamber with its gap, the wall over the hearth smoked, darkest up under the roof, embers in its hearth) and every yard's things from the yard plan (a thing on a slope chocked level with a wedge under its low side, the washing on its line), each thing's variation fixed by the seed; the hearths' places kept for their light.
public static class ThingPieces
{
    const string City = "plain";
    public const int Salt = 14971, RaisedHearth = 3;
    public const float FloorHigh = 0.03f, HearthTop = 0.42f, EmberHigh = 0.09f;

    public static string Look(ThingPart p)
    {
        if (p.mend) return CityLooks.WornPlank;
        return p.Look switch
        {
            KitLook.WornPlank => CityLooks.OldPlank,
            KitLook.FreshPlank => CityLooks.WornPlank,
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

    public static SolidShape Shape(ThingShape s) => s == ThingShape.Box ? SolidShape.Box : SolidShape.Smooth;

    public static int Variation(ThingKind kind, int seed, int n)
    {
        if (kind == ThingKind.Hearth) return RaisedHearth;
        int many = ThingKit.Variations(kind);
        return Mathf.Min(many - 1, (int)((0.5f + 0.5f * TestGround.Hash(seed, n, Salt)) * many));
    }

    public static void Put(KitRecipe r, ThingRecipe t, Vector3 at, Quaternion turn, string kept = "")
    {
        r.Begin(KitPart.Floor, CityLooks.OldPlank + kept);
        r.Handled(Taken(t.kind), () =>
        {
            foreach (var p in t.parts)
            {
                string look = Look(p);
                r.Add(Shape(p.shape), look == CityLooks.Ember ? look : look + kept, at + turn * p.at, p.size, turn * p.turn);
            }
        });
        Rested(r, t, at, turn);
    }

    static string Taken(ThingKind kind) => kind switch
    {
        ThingKind.NetFloat => HandWords.Float,
        ThingKind.FishBasket or ThingKind.Basket => HandWords.Basket,
        ThingKind.CarvedBowl => HandWords.Cup,
        _ => null,
    };

    static void Rested(KitRecipe r, ThingRecipe t, Vector3 at, Quaternion turn)
    {
        float faces = KitRest.Bearing(turn);
        string piece = ThingKinds.Words(t.kind);
        if (t.kind == ThingKind.BoxBed) r.rests.Add(new KitRest(at + turn * (Vector3.up * BedHigh), faces + 90f, RestPose.Lying, 1, piece));
        else if (t.HasSeat) r.rests.Add(new KitRest(at + turn * (Vector3.up * t.seat), faces, RestPose.Seat, t.kind == ThingKind.Bench ? 2 : 1, piece));
    }

    public const float BedHigh = 0.5f;

    public const float SootReach = 1.5f, PartitionBoard = 0.24f;

    public static Quaternion Facing(float facing, float tipped) => Quaternion.Euler(0f, facing + 180f, 0f) * Quaternion.Euler(-tipped, 0f, 0f);

    public static void Inside(KitMesh mesh, InteriorLayout l, float eaves)
    {
        var c = l.cottage;
        var r = new KitRecipe(City, "inside", BuildingRole.PoorHouse, false, c.wide, c.deep, c.seed);
        if (l.twoRooms) Partition(r, l, eaves);
        var turn = Quaternion.Euler(0f, c.turn, 0f);
        var corner = new Vector3(c.corner.x, c.floor, c.corner.y);
        var fire = l.things.Find(t => t.kind == ThingKind.Hearth);
        if (fire != null) Sooted(r, l, fire, eaves);
        for (int n = 0; n < l.things.Count; n++)
        {
            var t = l.things[n];
            var recipe = ThingKit.Make(t.kind, Variation(t.kind, c.seed, n), t.wall);
            float y = FloorHigh + (t.on ? HearthTop : t.lift) - t.sunk;
            bool sooty = fire != null && (t == fire || Vector2.Distance(t.at, fire.at) < SootReach);
            Put(r, recipe, new Vector3(t.at.x, y, t.at.y), Facing(t.facing, t.tipped), sooty ? KitMesh.Sooted : KitMesh.Sheltered);
            if (t.kind != ThingKind.Hearth) continue;
            var ember = new Vector3(t.at.x, FloorHigh + HearthTop + EmberHigh * 0.5f, t.at.y);
            r.Add(SolidShape.Box, CityLooks.Ember, ember, new Vector3(0.5f, EmberHigh, 0.32f), Quaternion.Euler(0f, t.facing, 0f));
            mesh.hearths.Add(corner + turn * (ember + Vector3.up * 0.35f));
        }
        mesh.Add(r, corner, turn);
    }

    static float U(int a, int b, int salt) => 0.5f + 0.5f * TestGround.Hash(a, b, salt);

    public static IEnumerable<Vector2[]> Ways(InteriorLayout l)
    {
        var c = l.cottage;
        var fire = l.things.Find(t => t.kind == ThingKind.Hearth);
        var beds = l.things.FindAll(t => t.kind == ThingKind.BoxBed);
        float du = (l.door.from + l.door.to) * 0.5f;
        var door = new Vector2(c.hearthLeft ? c.thick + du : c.wide - c.thick - du, c.thick + 0.1f);
        var outside = new Vector2(door.x, -0.6f);
        yield return new[] { c.World(outside), c.World(door) };
        var before = fire != null ? fire.at + fire.Front * 0.75f : door;
        if (fire != null) yield return new[] { c.World(door), c.World(Vector2.Lerp(door, before, 0.5f) + new Vector2(0.25f, 0.2f)), c.World(before) };
        foreach (var b in beds) yield return new[] { c.World(before), c.World(b.at + b.Front * 0.55f) };
        if (l.twoRooms)
        {
            var (glo, ghi) = InteriorPlan.Gap(l);
            yield return new[] { c.World(door), c.World((glo + ghi) * 0.5f) };
        }
        foreach (var line in l.trodden) yield return new[] { c.World(line[0]), c.World(line[line.Length - 1]) };
        foreach (var (at, reach) in l.worn) yield return new[] { c.World(at - new Vector2(reach * 0.3f, 0f)), c.World(at + new Vector2(reach * 0.3f, 0f)) };
    }

    public static void Partition(KitRecipe r, InteriorLayout l, float eaves)
    {
        var c = l.cottage;
        var (lo, hi) = InteriorPlan.Partition(l);
        var (glo, ghi) = InteriorPlan.Gap(l);
        string look = CityLooks.OldPlank + KitMesh.Sheltered;
        r.Begin(KitPart.Plank, look);
        float x = (lo.x + hi.x) * 0.5f, top = eaves - 0.02f;
        int k = 0;
        for (float z = c.thick; z < c.deep - c.thick - 0.02f; k++)
        {
            float w = Mathf.Min(c.deep - c.thick - z, PartitionBoard * (0.8f + 0.4f * U(c.seed, k, 1421)));
            float mid = z + w * 0.5f;
            bool gap = mid > glo.y - 0.02f && mid < ghi.y + 0.02f;
            if (!gap)
            {
                float lean = 0.012f * (U(c.seed, k, 1423) - 0.5f);
                r.Box(look, new Vector3(x - 0.025f + lean, 0f, z + 0.004f), new Vector3(x + 0.025f + lean, top, z + w - 0.004f));
            }
            else r.Box(look, new Vector3(x - 0.05f, InteriorPlan.DoorHigh, z), new Vector3(x + 0.05f, top, z + w));
            z += w;
        }
        r.Box(look, new Vector3(x - 0.07f, InteriorPlan.DoorHigh + 0.05f, c.thick), new Vector3(x - 0.025f, InteriorPlan.DoorHigh + 0.17f, c.deep - c.thick));
        if (glo.y - c.thick > 0.2f) r.Box(look, new Vector3(x - 0.07f, 0.35f, c.thick), new Vector3(x - 0.025f, 0.47f, glo.y));
        if (c.deep - c.thick - ghi.y > 0.2f) r.Box(look, new Vector3(x - 0.07f, 0.35f, ghi.y), new Vector3(x - 0.025f, 0.47f, c.deep - c.thick));
    }

    public const int SmokedBands = 3;

    static void Sooted(KitRecipe r, InteriorLayout l, InteriorThing fire, float eaves)
    {
        var c = l.cottage;
        r.Begin(KitPart.Wall, CityLooks.Smoked + KitMesh.Sheltered);
        float wall = c.hearthLeft ? c.thick + QuarterPieces.LiningThick : c.wide - c.thick - QuarterPieces.LiningThick;
        float inward = c.hearthLeft ? 1f : -1f;
        float z = fire.at.y, from = FloorHigh + HearthTop + 0.9f;
        for (int i = 0; i < SmokedBands; i++)
        {
            string look = (i == SmokedBands - 1 ? CityLooks.Smoked + KitMesh.Sooted : CityLooks.Smoked + KitMesh.Sheltered);
            float y0 = from + (eaves - from) * (i * 0.3f) + 0.15f * TestGround.Hash(c.seed, i, 1435), y1 = eaves + 0.02f;
            float half = 0.55f + 0.25f * i + 0.15f * TestGround.Hash(c.seed, i, 1431);
            float shift = 0.18f * TestGround.Hash(c.seed, i, 1433);
            float x0 = wall + inward * (0.001f + 0.0015f * i), x1 = x0 + inward * 0.003f;
            r.Box(look, new Vector3(Mathf.Min(x0, x1), y0, z - half + shift), new Vector3(Mathf.Max(x0, x1), y1, z + half + shift));
        }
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
            if (t.kind == ThingKind.Washline)
            {
                Line(r, t.at, t.to, height, seed + n * 13);
                continue;
            }
            float y = height(t.at.x, t.at.y) - t.sink;
            if (t.chocked) y = Chocked(r, t, height, seed + n * 17);
            Put(r, recipe, new Vector3(t.at.x, y, t.at.y), turn);
        }
        mesh.Add(r, Vector3.zero, Quaternion.identity);
    }

    public const float Chock = 0.13f, ChockDeep = 0.17f, ChockLeast = 0.02f;

    static float Chocked(KitRecipe r, YardThing t, Func<float, float, float> height, int seed)
    {
        var half = YardSizes.Half(t.kind);
        var along = t.Along;
        var across = new Vector2(-along.y, along.x);
        var corners = new Vector2[4];
        float top = float.MinValue;
        for (int i = 0; i < 4; i++)
        {
            corners[i] = t.at + along * (half.x * (i < 2 ? -0.85f : 0.85f)) + across * (half.y * (i % 2 == 0 ? -0.85f : 0.85f));
            top = Mathf.Max(top, height(corners[i].x, corners[i].y));
        }
        float y = top - Mathf.Min(t.sink, 0.02f);
        r.Begin(KitPart.Floor, CityLooks.OldPlank);
        for (int i = 0; i < 4; i++)
        {
            var c = corners[i];
            float ground = height(c.x, c.y), gap = y - ground;
            if (gap < ChockLeast) continue;
            var inward = (t.at - c).normalized;
            float yaw = Mathf.Atan2(inward.x, inward.y) * Mathf.Rad2Deg + 12f * TestGround.Hash(seed, i, 1441);
            bool stone = TestGround.Hash(seed, i, 1443) > 0.2f;
            string look = stone ? CityLooks.Rubble : CityLooks.OldPlank;
            r.Add(SolidShape.Box, look, new Vector3(c.x, ground + gap * 0.5f - 0.02f, c.y), new Vector3(Chock, gap + 0.04f, ChockDeep), Quaternion.Euler(0f, yaw, 0f));
            if (!stone) r.Add(SolidShape.Prism, look, new Vector3(c.x, ground + gap - 0.01f, c.y) - new Vector3(inward.x, 0f, inward.y) * 0.05f, new Vector3(Chock, 0.04f, ChockDeep * 1.4f), Quaternion.Euler(0f, yaw + 90f, 0f));
        }
        return y;
    }

    public const float LineHigh = 1.75f, LinePost = 0.08f, LineSag = 0.12f, PegEvery = 0.34f;

    static readonly string[] Washing = { CityLooks.Linen, CityLooks.Cloth, CityLooks.Linen, CityLooks.Madder, CityLooks.Woad, CityLooks.Cloth };

    static void Line(KitRecipe r, Vector2 a, Vector2 b, Func<float, float, float> height, int seed)
    {
        r.Begin(KitPart.Post, CityLooks.Pole);
        float ya = height(a.x, a.y), yb = height(b.x, b.y);
        r.Add(SolidShape.Round, CityLooks.Pole, new Vector3(a.x, ya + LineHigh * 0.5f, a.y), new Vector3(LinePost, LineHigh + 0.1f, LinePost), Quaternion.Euler(3f * TestGround.Hash(seed, 1, 1451), 0f, 3f * TestGround.Hash(seed, 2, 1451)));
        r.Add(SolidShape.Round, CityLooks.Pole, new Vector3(b.x, yb + LineHigh * 0.5f, b.y), new Vector3(LinePost, LineHigh + 0.1f, LinePost), Quaternion.Euler(3f * TestGround.Hash(seed, 3, 1451), 0f, 3f * TestGround.Hash(seed, 4, 1451)));
        const int pieces = 10;
        var from = new Vector3(a.x, ya + LineHigh, a.y);
        var to = new Vector3(b.x, yb + LineHigh, b.y);
        Vector3 At(float s) => Vector3.Lerp(from, to, s) + Vector3.down * LineSag * 4f * s * (1f - s);
        for (int i = 0; i < pieces; i++)
        {
            var p0 = At((float)i / pieces);
            var p1 = At((i + 1f) / pieces);
            var d = p1 - p0;
            r.Add(SolidShape.Box, CityLooks.Rope, (p0 + p1) * 0.5f, new Vector3(0.015f, 0.015f, d.magnitude), Quaternion.LookRotation(d));
        }
        float length = Vector3.Distance(from, to);
        float s0 = 0.06f;
        int k = 0;
        while (s0 < 0.94f)
        {
            float u = 0.5f + 0.5f * TestGround.Hash(seed, k, 1453), v = 0.5f + 0.5f * TestGround.Hash(seed, k, 1455);
            bool sheet = u > 0.72f, small = u < 0.25f;
            float wide = sheet ? 0.9f + 0.4f * v : small ? 0.22f + 0.12f * v : 0.42f + 0.18f * v;
            float drop = sheet ? 0.85f + 0.3f * v : small ? 0.25f + 0.1f * v : 0.45f + 0.2f * v;
            float span = wide / Mathf.Max(length, 0.5f);
            if (s0 + span > 0.95f) break;
            var top = At(s0 + span * 0.5f);
            var d = to - from;
            var flat = new Vector3(d.x, 0f, d.z);
            string look = Washing[(int)(v * 997f) % Washing.Length];
            var turn = Quaternion.LookRotation(flat) * Quaternion.Euler(0f, 6f * TestGround.Hash(seed, k, 1457), 4f * TestGround.Hash(seed, k, 1459));
            if (TestGround.Hash(seed, k, 1461) > -0.75f) r.Add(SolidShape.Box, look, top + Vector3.down * (drop * 0.5f - 0.01f), new Vector3(0.012f, drop, wide), turn);
            s0 += span + (0.02f + 0.12f * u) / Mathf.Max(length, 0.5f);
            k++;
        }
    }
}
