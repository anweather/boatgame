using System;
using System.Collections.Generic;
using UnityEngine;

// The fishing quarter's things as the building kit's plain parts (C145): each cottage rubble stone (or boards on a stone plinth) under a hipped thatch, a door and small windows, a chimney at one end, a step at its door; post-and-rail or wattle fences, each post on its own ground; boats of tarred planks drawn up, some turned over; net racks of poles with nets hung; a landing stage of planks on posts; woodpiles, barrels, crates, baskets, work tables, benches, pots, coils of rope and oars by the doors and the water; the green's swing and benches. All in the kit's plain looks (stone, planks, tarred planks, poles, logs, thatch, mat, rope), laid in one KitMesh in the ground's frame.
public static class QuarterPieces
{
    const string City = "plain";

    static float U(int i, int j, int salt) => 0.5f + 0.5f * TestGround.Hash(i, j, salt);

    public static KitMesh Built(QuarterPlan plan, Func<float, float, float> height)
    {
        var mesh = new KitMesh();
        foreach (var h in plan.houses) House(mesh, h);
        for (int i = 0; i < plan.fences.Count; i++) Fence(mesh, plan.fences[i], plan.wattle[i], height, i);
        int n = 0;
        foreach (var (at, heading, over) in plan.boats) Boat(mesh, at, heading, over, height, n++);
        foreach (var (from, to) in plan.racks) Rack(mesh, from, to, height, n++);
        foreach (var (kind, at, turn) in plan.things) Thing(mesh, kind, at, turn, height, n++);
        Landing(mesh, plan.landing.from, plan.landing.to, height);
        Green(mesh, plan.green, plan.greenTurn, height);
        return mesh;
    }

    public static IEnumerable<TestTree> Trees(QuarterPlan plan, Func<float, float, float> height)
    {
        var along = new Vector2(Mathf.Cos(plan.greenTurn * Mathf.Deg2Rad), -Mathf.Sin(plan.greenTurn * Mathf.Deg2Rad));
        var back = new Vector2(Mathf.Sin(plan.greenTurn * Mathf.Deg2Rad), Mathf.Cos(plan.greenTurn * Mathf.Deg2Rad));
        foreach (var p in new[] { plan.green + along * 8f + back * 5f, plan.green - along * 9f + back * 3f })
            yield return new TestTree(new Vector3(p.x, height(p.x, p.y), p.y), 9f, 3.4f, 0.32f, 0.04f, 37f * p.x, 0.5f, TestTreeKind.Broadleaf, TestSpecies.Alder, 2f);
    }

    static KitRecipe Recipe(string type, int seed) => new(City, type, BuildingRole.PoorHouse, false, 1f, 1f, seed);

    static void Put(KitMesh mesh, KitRecipe r, Vector2 at, float y, float turn) => mesh.Add(r, new Vector3(at.x, y, at.y), Quaternion.Euler(0f, turn, 0f));

    static void House(KitMesh mesh, QuarterHouse h)
    {
        var r = new KitRecipe(City, "fisher's cottage", BuildingRole.PoorHouse, false, h.wide, h.deep, h.seed);
        float t = h.boards ? 0.12f : 0.5f;
        string wall = h.boards ? CityLooks.WornPlank : CityLooks.Rubble;
        float plinth = h.boards ? 0.45f : 0f;
        float window = 0.6f + 0.15f * U(h.seed, 1, 701);
        float other = h.doorAt > h.wide * 0.5f ? Mathf.Max(0.35f, h.doorAt - 1.3f) : Mathf.Min(h.wide - window - 0.35f, h.doorAt + 1.6f);
        var openings = new List<KitOpening> { new(h.doorAt, 0.9f, 1.85f) };
        if (h.wide > 4.4f) openings.Add(new KitOpening(other, window, 0.6f, 1f));
        KitParts.Wall(r, wall, null, CityLooks.Stone, Vector3.zero, true, h.wide, h.eaves, t, plinth, openings.ToArray());
        KitParts.Wall(r, wall, null, CityLooks.Stone, new Vector3(0f, 0f, h.deep - t), true, h.wide, h.eaves, t, plinth);
        KitParts.Wall(r, wall, null, CityLooks.Stone, new Vector3(0f, 0f, t), false, h.deep - 2f * t, h.eaves, t, plinth, new KitOpening((h.deep - 2f * t) * 0.5f - 0.3f, 0.55f, 0.5f, 1.1f));
        KitParts.Wall(r, wall, null, CityLooks.Stone, new Vector3(h.wide - t, 0f, t), false, h.deep - 2f * t, h.eaves, t, plinth);
        if (h.boards)
            for (float x = 0f; x <= h.wide + 0.01f; x += h.wide / Mathf.Max(1, Mathf.Round(h.wide / 1.6f)))
                KitParts.Post(r, CityLooks.Pole, new Vector3(Mathf.Clamp(x, 0.08f, h.wide - 0.08f), 0f, -0.05f), h.eaves, 0.14f);
        KitParts.Pitch(r, CityLooks.Thatch, new Vector3(h.wide * 0.5f, h.eaves - 0.05f, h.deep * 0.5f), h.wide + 0.7f, h.deep + 0.7f, h.rise, false);
        if (h.chimney)
        {
            float cx = U(h.seed, 2, 703) < 0.5f ? 0.15f : h.wide - 0.85f;
            r.Begin(KitPart.Wall, CityLooks.Stone);
            r.Box(CityLooks.Stone, new Vector3(cx, h.eaves - 0.3f, h.deep * 0.5f - 0.35f), new Vector3(cx + 0.7f, h.eaves + h.rise * 0.7f + 0.5f, h.deep * 0.5f + 0.35f));
        }
        r.Begin(KitPart.Floor, CityLooks.Stone);
        r.Box(CityLooks.Stone, new Vector3(h.doorAt - 0.1f, -0.2f, -0.55f), new Vector3(h.doorAt + 1f, 0.06f, 0f));
        var corner = h.pad.World(new Vector2(-h.wide * 0.5f, -h.pad.deep * 0.5f + FishingQuarter.Apron));
        mesh.Add(r, new Vector3(corner.x, h.pad.floor, corner.y), Quaternion.Euler(0f, h.pad.turn, 0f));
    }

    static void Fence(KitMesh mesh, Vector2[] line, bool wattle, Func<float, float, float> height, int seed)
    {
        var a = line[0];
        var b = line[line.Length - 1];
        float length = Vector2.Distance(a, b);
        if (length < 0.3f) return;
        var dir = (b - a) / length;
        float turn = FishingQuarter.Bearing(new Vector2(dir.y, -dir.x));
        float baseY = height(a.x, a.y);
        var r = Recipe("fence", seed);
        float every = wattle ? 0.6f : 1.3f + 0.3f * U(seed, 0, 711);
        int posts = Mathf.Max(1, Mathf.CeilToInt(length / every));
        float top = wattle ? 0.95f : 1.05f;
        float lastY = 0f;
        for (int i = 0; i <= posts; i++)
        {
            float x = length * i / posts;
            var p = a + dir * x;
            float y = height(p.x, p.y) - baseY;
            float lean = 0.05f * TestGround.Hash(i, seed, 713);
            float high = top + 0.12f * TestGround.Hash(i, seed, 715) + 0.25f;
            r.Begin(KitPart.Post, CityLooks.Pole);
            r.Add(SolidShape.Round, CityLooks.Pole, new Vector3(x + lean * high * 0.5f, y - 0.25f + high * 0.5f, 0f), new Vector3(0.09f, high, 0.09f), Quaternion.Euler(0f, 0f, -lean * 57f));
            if (i > 0)
            {
                float x0 = length * (i - 1) / posts;
                if (wattle)
                {
                    for (int k = 0; k < 6; k++)
                    {
                        float ry = 0.12f + k * (top - 0.2f) / 5f;
                        KitParts.Beam(r, CityLooks.Mat, new Vector3(x0, lastY + ry, 0.04f * (k % 2 == 0 ? 1f : -1f)), new Vector3(x, y + ry, 0.04f * (k % 2 == 0 ? -1f : 1f)), 0.05f);
                    }
                }
                else
                    for (int k = 0; k < 2; k++)
                    {
                        if (U(i, seed * 3 + k, 717) < 0.12f) continue;
                        float ry = k == 0 ? 0.45f : top - 0.1f;
                        KitParts.Beam(r, CityLooks.WornPlank, new Vector3(x0, lastY + ry, 0.06f), new Vector3(x, y + ry + 0.04f * TestGround.Hash(i, k, 719), 0.06f), 0.07f);
                    }
            }
            lastY = y;
        }
        Put(mesh, r, a, baseY, turn);
    }

    static void Boat(KitMesh mesh, Vector2 at, float heading, bool over, Func<float, float, float> height, int seed)
    {
        float length = 4.2f + 1.2f * U(seed, 0, 721), beam = 1.35f + 0.25f * U(seed, 1, 721), deep = 0.55f;
        var r = Recipe("boat", seed);
        float flip = over ? -1f : 1f, lift = over ? deep + 0.05f : 0.12f;
        Vector3 P(float x, float y, float z) => new(z, lift + flip * y, x);
        void Plank(float x0, float x1, float z0, float z1, float y, float tilt)
        {
            var c = (P(x0, y, z0) + P(x1, y, z1)) * 0.5f;
            float len = Vector2.Distance(new Vector2(x0, z0), new Vector2(x1, z1));
            float yaw = Mathf.Atan2(z1 - z0, x1 - x0) * Mathf.Rad2Deg;
            r.Begin(KitPart.Plank, CityLooks.Tarred);
            r.Add(SolidShape.Box, CityLooks.Tarred, c, new Vector3(0.045f, deep * 0.55f, len), Quaternion.Euler(0f, yaw, flip * tilt));
        }
        float half = beam * 0.5f, mid = length * 0.18f, bow = length * 0.5f, stern = -length * 0.5f;
        for (int side = -1; side <= 1; side += 2)
            for (int k = 0; k < 2; k++)
            {
                float y = 0.15f + k * deep * 0.42f, w = half * (0.82f + 0.18f * k);
                Plank(stern, mid, side * w * 0.9f, side * w, y, side * 18f);
                Plank(mid, bow, side * w, side * 0.06f, y, side * 18f);
            }
        r.Begin(KitPart.Plank, CityLooks.Tarred);
        r.Add(SolidShape.Box, CityLooks.Tarred, P((stern + bow) * 0.5f - 0.2f, 0.05f, 0f), new Vector3(half * 1.2f, 0.06f, length * 0.82f), Quaternion.identity);
        r.Box(CityLooks.Tarred, P(stern, 0.08f, -half * 0.85f) - new Vector3(0f, 0f, 0.03f), P(stern, deep, half * 0.85f) + new Vector3(0f, 0f, 0.03f));
        r.Begin(KitPart.Post, CityLooks.WornPlank);
        r.Add(SolidShape.Box, CityLooks.WornPlank, P(bow - 0.05f, deep * 0.5f, 0f), new Vector3(0.08f, deep + 0.15f, 0.1f), Quaternion.Euler(0f, 0f, 0f));
        if (!over)
            foreach (float x in new[] { -0.6f, 0.5f })
            {
                r.Begin(KitPart.Plank, CityLooks.WornPlank);
                r.Box(CityLooks.WornPlank, P(x - 0.11f, deep * 0.62f, -half * 0.82f), P(x + 0.11f, deep * 0.68f, half * 0.82f));
            }
        float y0 = height(at.x, at.y);
        var dir = new Vector2(Mathf.Sin(heading * Mathf.Deg2Rad), Mathf.Cos(heading * Mathf.Deg2Rad));
        var fore = at + dir * length * 0.4f;
        var aft = at - dir * length * 0.4f;
        float pitch = Mathf.Atan2(height(fore.x, fore.y) - height(aft.x, aft.y), length * 0.8f) * Mathf.Rad2Deg;
        mesh.Add(r, new Vector3(at.x, y0 - 0.05f, at.y), Quaternion.Euler(0f, heading, 0f) * Quaternion.Euler(-pitch, 0f, 4f * TestGround.Hash(seed, 2, 723)));
    }

    static void Rack(KitMesh mesh, Vector2 from, Vector2 to, Func<float, float, float> height, int seed)
    {
        float length = Vector2.Distance(from, to);
        var dir = (to - from) / length;
        var r = Recipe("net rack", seed);
        float y0 = height(from.x, from.y);
        int posts = length > 3.5f ? 3 : 2;
        float top = 2f + 0.2f * U(seed, 0, 731);
        for (int i = 0; i < posts; i++)
        {
            float x = length * i / (posts - 1);
            var p = from + dir * x;
            KitParts.Post(r, CityLooks.Pole, new Vector3(x, height(p.x, p.y) - y0 - 0.3f, 0f), top + 0.3f, 0.12f);
        }
        float yEnd = height(to.x, to.y) - y0;
        KitParts.Beam(r, CityLooks.Pole, new Vector3(-0.2f, top - 0.05f, 0f), new Vector3(length + 0.2f, yEnd + top - 0.05f, 0f), 0.08f);
        int nets = 2 + (int)(2f * U(seed, 1, 733));
        for (int k = 0; k < nets; k++)
        {
            float x0 = length * k / nets + 0.1f, x1 = length * (k + 1) / nets - 0.1f;
            float drop = 1.1f + 0.5f * U(seed, k, 735);
            float y = Mathf.Lerp(0f, yEnd, (x0 + x1) * 0.5f / length) + top - 0.08f;
            r.Begin(KitPart.Panel, CityLooks.Net);
            for (float x = x0; x < x1 - 0.05f; x += 0.16f)
            {
                float hang = drop * (0.8f + 0.25f * Mathf.Sin((x - x0) / (x1 - x0) * Mathf.PI)) * (0.9f + 0.1f * TestGround.Hash((int)(x * 50f), k, 739));
                r.Add(SolidShape.Box, CityLooks.Net, new Vector3(x + 0.05f, y - hang * 0.5f, 0.04f * TestGround.Hash((int)(x * 50f), seed, 737)), new Vector3(0.09f, hang, 0.02f), Quaternion.Euler(4f * TestGround.Hash(k, (int)(x * 50f), 741), 0f, 0f));
            }
            r.Add(SolidShape.Box, CityLooks.Net, new Vector3((x0 + x1) * 0.5f, y - 0.05f, -0.06f), new Vector3(x1 - x0, 0.12f, 0.1f), Quaternion.identity);
        }
        Put(mesh, r, from, y0, FishingQuarter.Bearing(new Vector2(dir.y, -dir.x)));
    }

    static void Thing(KitMesh mesh, QuarterThing kind, Vector2 at, float turn, Func<float, float, float> height, int seed)
    {
        var r = Recipe(kind.ToString(), seed);
        float u = U(seed, 0, 741);
        switch (kind)
        {
            case QuarterThing.Woodpile:
                for (int row = 0; row < 4; row++)
                    for (int k = 0; k < 6 - row; k++)
                    {
                        float thick = 0.14f + 0.06f * U(row, k + seed, 743);
                        r.Begin(KitPart.Beam, CityLooks.Log);
                        r.Add(SolidShape.Round, CityLooks.Log, new Vector3(-0.55f + (k + row * 0.5f) * 0.2f, 0.09f + row * 0.17f, 0.04f * TestGround.Hash(row, k, 745)), new Vector3(thick, 0.55f + 0.2f * U(row, k, 747), thick), Quaternion.Euler(90f, 0f, 0f));
                    }
                break;
            case QuarterThing.Barrel:
                r.Begin(KitPart.Tub, CityLooks.WornPlank);
                r.Add(SolidShape.Round, CityLooks.WornPlank, new Vector3(0f, 0.42f, 0f), new Vector3(0.55f, 0.84f, 0.55f), Quaternion.identity);
                r.Add(SolidShape.Round, CityLooks.Tarred, new Vector3(0f, 0.2f, 0f), new Vector3(0.58f, 0.06f, 0.58f), Quaternion.identity);
                r.Add(SolidShape.Round, CityLooks.Tarred, new Vector3(0f, 0.66f, 0f), new Vector3(0.58f, 0.06f, 0.58f), Quaternion.identity);
                break;
            case QuarterThing.Crate:
                r.Begin(KitPart.Plank, CityLooks.FreshPlank);
                r.Box(CityLooks.FreshPlank, new Vector3(-0.32f, 0f, -0.25f), new Vector3(0.32f, 0.42f + 0.1f * u, 0.25f));
                if (u > 0.5f) r.Box(CityLooks.WornPlank, new Vector3(-0.25f, 0.52f, -0.2f), new Vector3(0.28f, 0.88f, 0.22f));
                break;
            case QuarterThing.Basket:
                r.Begin(KitPart.Tub, CityLooks.Mat);
                r.Add(SolidShape.Round, CityLooks.Mat, new Vector3(0f, 0.17f, 0f), new Vector3(0.5f, 0.34f, 0.5f), Quaternion.identity);
                if (u > 0.4f) r.Add(SolidShape.Round, CityLooks.Mat, new Vector3(0.55f, 0.15f, 0.1f), new Vector3(0.44f, 0.3f, 0.44f), Quaternion.identity);
                break;
            case QuarterThing.Table:
                r.Begin(KitPart.Plank, CityLooks.WornPlank);
                r.Box(CityLooks.WornPlank, new Vector3(-0.8f, 0.8f, -0.35f), new Vector3(0.8f, 0.86f, 0.35f));
                foreach (var (x, z) in new[] { (-0.7f, -0.28f), (0.7f, -0.28f), (-0.7f, 0.28f), (0.7f, 0.28f) }) KitParts.Post(r, CityLooks.Pole, new Vector3(x, -0.1f, z), 0.9f, 0.08f);
                r.Begin(KitPart.Tub, CityLooks.Mat);
                r.Add(SolidShape.Round, CityLooks.Mat, new Vector3(0.3f, 0.96f, 0f), new Vector3(0.4f, 0.2f, 0.4f), Quaternion.identity);
                break;
            case QuarterThing.Bench:
                r.Begin(KitPart.Plank, CityLooks.WornPlank);
                r.Box(CityLooks.WornPlank, new Vector3(-0.75f, 0.42f, -0.16f), new Vector3(0.75f, 0.47f, 0.16f));
                r.Begin(KitPart.Footing, CityLooks.Stone);
                r.Box(CityLooks.Stone, new Vector3(-0.7f, -0.1f, -0.15f), new Vector3(-0.45f, 0.42f, 0.15f));
                r.Box(CityLooks.Stone, new Vector3(0.45f, -0.1f, -0.15f), new Vector3(0.7f, 0.42f, 0.15f));
                break;
            case QuarterThing.Pot:
                for (int k = 0; k < 3; k++)
                {
                    r.Begin(KitPart.Tub, CityLooks.Mat);
                    r.Add(SolidShape.Dome, CityLooks.Mat, new Vector3(k * 0.65f - 0.65f, 0f, 0.1f * TestGround.Hash(k, seed, 749)), new Vector3(0.55f, 0.45f, 0.55f), Quaternion.identity);
                }
                break;
            case QuarterThing.Coil:
                r.Begin(KitPart.Lashing, CityLooks.Rope);
                r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(0f, 0.07f, 0f), new Vector3(0.6f, 0.14f, 0.6f), Quaternion.identity);
                r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(0.05f, 0.18f, 0f), new Vector3(0.45f, 0.1f, 0.45f), Quaternion.identity);
                break;
            case QuarterThing.Oars:
                for (int k = 0; k < 2; k++) KitParts.Beam(r, CityLooks.WornPlank, new Vector3(-1.3f, 0.06f + k * 0.07f, k * 0.25f), new Vector3(1.3f, 0.06f + k * 0.07f, k * 0.25f - 0.1f), 0.06f);
                break;
        }
        Put(mesh, r, at, height(at.x, at.y), turn);
    }

    static void Landing(KitMesh mesh, Vector2 from, Vector2 to, Func<float, float, float> height)
    {
        float length = Vector2.Distance(from, to);
        if (length < 1f) return;
        var dir = (to - from) / length;
        var r = Recipe("landing stage", 0);
        float deck = height(from.x, from.y) + 0.25f, y0 = deck;
        for (float x = 0.6f; x < length; x += 2f)
            for (int side = -1; side <= 1; side += 2)
            {
                var p = from + dir * x;
                float g = Mathf.Min(height(p.x, p.y), deck) - 0.8f;
                KitParts.Post(r, CityLooks.Pole, new Vector3(side * 0.75f, g - y0, x), deck - g + 0.15f, 0.16f);
            }
        for (float x = 0f; x < length; x += 0.28f)
        {
            r.Begin(KitPart.Plank, CityLooks.WornPlank);
            float ragged = 0.08f * TestGround.Hash((int)(x * 10f), 3, 751);
            r.Box(CityLooks.WornPlank, new Vector3(-0.85f + ragged, -0.06f, x), new Vector3(0.85f + ragged, 0f, x + 0.24f));
        }
        KitParts.Beam(r, CityLooks.WornPlank, new Vector3(-0.75f, -0.12f, 0f), new Vector3(-0.75f, -0.12f, length), 0.1f, false);
        KitParts.Beam(r, CityLooks.WornPlank, new Vector3(0.75f, -0.12f, 0f), new Vector3(0.75f, -0.12f, length), 0.1f, false);
        mesh.Add(r, new Vector3(from.x, y0, from.y), Quaternion.Euler(0f, FishingQuarter.Bearing(dir), 0f));
    }

    static void Green(KitMesh mesh, Vector2 at, float turn, Func<float, float, float> height)
    {
        var r = Recipe("swing", 0);
        float y0 = height(at.x, at.y);
        foreach (float x in new[] { -1.4f, 1.4f })
            foreach (float z in new[] { -0.7f, 0.7f })
                KitParts.Beam(r, CityLooks.Pole, new Vector3(x, -0.2f, z), new Vector3(x * 0.98f, 2.6f, 0f), 0.12f);
        KitParts.Beam(r, CityLooks.Pole, new Vector3(-1.6f, 2.55f, 0f), new Vector3(1.6f, 2.55f, 0f), 0.13f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(-0.3f, 2.5f, 0f), new Vector3(-0.3f, 0.6f, 0.05f), 0.025f);
        KitParts.Beam(r, CityLooks.Rope, new Vector3(0.3f, 2.5f, 0f), new Vector3(0.3f, 0.6f, 0.05f), 0.025f);
        r.Begin(KitPart.Plank, CityLooks.WornPlank);
        r.Box(CityLooks.WornPlank, new Vector3(-0.35f, 0.55f, -0.1f), new Vector3(0.35f, 0.6f, 0.2f));
        Put(mesh, r, at, y0, turn + 90f);
        var along = new Vector2(Mathf.Cos(turn * Mathf.Deg2Rad), -Mathf.Sin(turn * Mathf.Deg2Rad));
        var back = new Vector2(Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad));
        Thing(mesh, QuarterThing.Bench, at + along * 6f - back * 3f, turn + 20f, height, 901);
        Thing(mesh, QuarterThing.Bench, at - along * 6f + back * 1f, turn - 15f, height, 903);
    }
}
