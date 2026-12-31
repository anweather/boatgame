using System.Collections.Generic;
using UnityEngine;
using static CastleShape;

// The castle island's houses (#1823): the village's along its one street, a shop or a workroom open to it below a tiled or a thatched roof; the lord's men's nearer the castle, broader, behind their own walls and gates with a garden each; the mountain's shrine and the temple with its three-storeyed tower; the tea room over the pond. Every one is entered by a real door and has something in it. A house is drawn in its own frame, its door toward -z.
public sealed class CastleHouses
{
    readonly CastleIsleRaised land;
    readonly List<(Vector3 at, float reach)> lamps;
    static readonly Color dark = CastleColours.Dark, cedar = CastleColours.Cedar, white = CastleColours.White;

    public CastleHouses(CastleIsleRaised land, List<(Vector3, float)> lamps) => (this.land, this.lamps) = (land, lamps);

    static float U(int seed, int k) => Seeded.Unit(CastleIsleRock.Seed, seed * 31 + k, 201);

    public static bool Shop(int seed) => U(seed, 2) < 0.6f;

    static void Frame(CastleShape s, float a, float b, float floor, float top, Color wood, bool openFront, Hole[] front, Hole[] back, Hole[] sides, CastleIsleStuff wall, Color paint)
    {
        s.Box(-a - 0.1f, a + 0.1f, -0.8f, floor, -b - 0.1f, b + 0.1f, CastleIsleStuff.Rock, CastleColours.Granite, Sides.Round);
        s.Quad(V(-a, floor, -b), V(a, floor, -b), V(a, floor, b), V(-a, floor, b), CastleIsleStuff.Mat, CastleColours.Mat, Vector3.up);
        s.Room(-a + 0.05f, a - 0.05f, floor - 0.05f, top + 0.4f, -b + 0.05f, b - 0.05f, openFront ? 0.55f : 0.42f);
        s.Quad(V(-a, top, -b), V(a, top, -b), V(a, top, b), V(-a, top, b), CastleIsleStuff.Boards, cedar, Vector3.down);
        s.Wall(true, b - 0.08f, -a, a, floor, top, 0.16f, wall, paint, back);
        if (!openFront) s.Wall(true, -b + 0.08f, -a, a, floor, top, 0.16f, wall, paint, front);
        foreach (float x in new[] { -a + 0.08f, a - 0.08f }) s.Wall(false, x, -b + 0.16f, b - 0.16f, floor, top, 0.16f, wall, paint, sides);
        bool was = s.firm;
        s.firm = false;
        int n = Mathf.Max(2, Mathf.RoundToInt(a * 2f / 1.9f));
        for (int k = 0; k <= n; k++)
        {
            float x = Mathf.Lerp(-a, a, k / (float)n);
            bool Clear(Hole[] all) => !System.Array.Exists(all, h => Mathf.Abs(h.mid - x) < h.wide * 0.5f + 0.02f);
            if (k == 0 || k == n || openFront || Clear(front)) s.Box(x - 0.08f, x + 0.08f, floor - 0.05f, top, -b - 0.05f, -b + 0.12f, CastleIsleStuff.Wood, wood, Sides.Round);
            if (k == 0 || k == n || Clear(back)) s.Box(x - 0.08f, x + 0.08f, floor - 0.05f, top, b - 0.12f, b + 0.05f, CastleIsleStuff.Wood, wood, Sides.Round);
        }
        foreach (float z in new[] { -b - 0.04f, b - 0.1f }) s.Box(-a - 0.1f, a + 0.1f, top - 0.22f, top, z, z + 0.14f, CastleIsleStuff.Wood, wood, Sides.All);
        foreach (float x in new[] { -a - 0.04f, a - 0.1f })
        {
            s.Box(x, x + 0.14f, top - 0.22f, top, -b, b, CastleIsleStuff.Wood, wood, Sides.All);
            s.Box(x, x + 0.14f, floor + 0.02f, floor + 0.75f, -b + 0.1f, b - 0.1f, CastleIsleStuff.Boards, wood, Sides.East | Sides.West | Sides.Top);
        }
        s.firm = was;
    }

    static void Doorstep(CastleShape s, float x, float b, float floor, float half = 0.8f)
    {
        for (int k = 0; k < 4; k++) s.Box(x - half, x + half, -1.4f, floor - 0.24f * (k + 1), -b - 0.1f - 0.36f * (k + 1), -b - 0.1f - 0.36f * k, CastleIsleStuff.Rock, CastleColours.Granite, Sides.Lid);
    }

    static void Shutters(CastleShape s, Hole[] all, float line, float floor, bool paper)
    {
        foreach (var h in all)
        {
            if (h.Door)
            {
                s.Box(h.mid - h.wide * 1.45f, h.mid - h.wide * 0.52f, floor + h.sill, floor + h.sill + h.high, line - 0.17f, line - 0.12f, paper ? CastleIsleStuff.Paper : CastleIsleStuff.Boards, paper ? CastleColours.Paper : cedar, Sides.All, false);
                continue;
            }
            if (paper) s.Box(h.mid - h.wide * 0.5f, h.mid + h.wide * 0.5f, floor + h.sill, floor + h.sill + h.high, line - 0.03f, line + 0.03f, CastleIsleStuff.Paper, CastleColours.Paper);
            else s.Bars(true, line, h, floor, dark, 7, 0.05f);
        }
    }

    public void Town(CastleShape s, CastleIslePlan.Plot p)
    {
        int seed = p.seed;
        float a = p.halfX, b = p.halfZ, floor = 0.36f, top = floor + 2.55f;
        s.Frame(new Vector3(p.at.x, p.high, p.at.y), p.degrees);
        bool thatch = U(seed, 1) < 0.38f, shop = Shop(seed), board = U(seed, 3) < 0.45f;
        var front = new[] { new Hole(-a * 0.42f, 1.05f, 0f, 2.05f), new Hole(a * 0.42f, 1.5f, 0.55f, 1.35f) };
        var back = new[] { new Hole(a * 0.3f, 1.1f, 0.8f, 1f) };
        var sides = new[] { new Hole(b * 0.2f, 1f, 1f, 0.9f) };
        Frame(s, a, b, floor, top, U(seed, 4) < 0.5f ? cedar : dark, shop, front, back, sides, board ? CastleIsleStuff.Boards : CastleIsleStuff.Plaster, board ? cedar * 1.05f : U(seed, 5) < 0.5f ? white : CastleColours.Clay);
        float door = shop ? 0f : front[0].mid, open = shop ? a * 0.8f : 0.75f;
        Doorstep(s, door, b, floor, open);
        s.fitted = 1.8f;
        if (door - open > -a) s.Box(-a - 1.3f, door - open, -3f, 0.05f, -b - 1.5f, -b - 0.7f, CastleIsleStuff.Stone, CastleColours.Granite, Sides.Lid);
        if (door + open < a) s.Box(door + open, a + 1.3f, -3f, 0.05f, -b - 1.5f, -b - 0.7f, CastleIsleStuff.Stone, CastleColours.Granite, Sides.Lid);
        foreach (float x in new[] { -a - 1.3f, a + 0.8f }) s.Box(x, x + 0.5f, -3f, 0.05f, -b - 0.7f, b + 1f, CastleIsleStuff.Stone, CastleColours.Granite, Sides.Lid);
        s.fitted = 1f;
        if (!shop) Shutters(s, front, -b + 0.08f, floor, true);
        Shutters(s, back, b - 0.08f, floor, true);
        if (shop)
        {
            s.Box(-a + 0.3f, a * 0.2f, floor, floor + 0.5f, -b + 0.35f, -b + 1f, CastleIsleStuff.Boards, CastleColours.Pale);
            Wares(s, -a + 0.45f, a * 0.1f, floor + 0.5f, -b + 0.68f, seed);
            s.Wall(true, 0.35f, -a + 0.2f, a - 0.2f, floor, top, 0.06f, CastleIsleStuff.Paper, CastleColours.Paper, new Hole(a * 0.5f, 1f, 0f, 2f));
            var cloth = seed % 3 == 0 ? CastleColours.Banner : seed % 3 == 1 ? new Color(0.16f, 0.22f, 0.34f) : new Color(0.52f, 0.42f, 0.26f);
            for (int k = 0; k < 5; k++)
            {
                float x = Mathf.Lerp(-a + 0.15f, a - 0.15f, k / 5f), w = (a * 2f - 0.3f) / 5f - 0.03f;
                s.Hung(V(x, top - 0.95f, -b - 0.1f), V(x + w, top - 0.95f, -b - 0.1f), V(x + w, top - 0.2f, -b - 0.02f), V(x, top - 0.2f, -b - 0.02f), new CastleShape.Rect(x, 0f, w, 0.75f), CastleIsleStuff.Plaster, cloth);
            }
        }
        else
        {
            s.Box(-0.5f, 0.5f, floor, floor + 0.32f, 0.1f, 0.75f, CastleIsleStuff.Wood, cedar);
            s.Box(a - 1.1f, a - 0.2f, floor, floor + 1.1f, b - 0.75f, b - 0.2f, CastleIsleStuff.Wood, cedar * 0.8f);
        }
        var trim = cedar;
        if (thatch)
        {
            s.roofing = CastleIsleStuff.Thatch;
            s.Crown(0f, 0f, a, b, top - 0.28f, 0.95f, 3.3f, CastleColours.Roof, trim, 0.1f, false, false);
            s.roofing = CastleIsleStuff.Tile;
        }
        else s.Crown(0f, 0f, a, b, top - 0.2f, 0.95f, 2.1f, CastleColours.Slate, trim, 0.14f, false, false);
        if (U(seed, 6) < 0.62f) CastleSmall.Hanging(s, s.World(V(a * 0.82f, top - 0.35f, -b - 0.5f)), lamps, 0.2f);
        else if (shop) lamps.Add((s.World(V(0f, floor + 1.9f, 0f)), 5f));
    }

    static void Wares(CastleShape s, float x0, float x1, float y, float z, int seed)
    {
        for (int k = 0; k < 6; k++)
        {
            float x = Mathf.Lerp(x0, x1, (k + 0.5f) / 6f), r = 0.09f + 0.06f * U(seed, 20 + k), h = 0.12f + 0.2f * U(seed, 30 + k);
            var c = Color.Lerp(new Color(0.60f, 0.36f, 0.22f), new Color(0.32f, 0.40f, 0.42f), U(seed, 40 + k));
            s.Tube(new[] { V(x, y, z), V(x, y + h * 0.5f, z), V(x, y + h, z) }, new[] { r * 0.6f, r, r * 0.7f }, 7, CastleIsleStuff.Bronze, c, true);
        }
    }

    public void Retainer(CastleShape s, CastleIslePlan.Plot p)
    {
        int seed = p.seed;
        float a = p.halfX, b = p.halfZ, ha = a - 2.6f, hb = 3.3f, floor = 0.5f, top = floor + 2.7f, back = b - hb - 1f;
        var foot = new Vector3(p.at.x, p.high, p.at.y);
        Vector3 At(float x, float z)
        {
            s.Frame(foot, p.degrees);
            return s.World(V(x, 0f, z));
        }
        CastleSmall.GardenWall(s, At(-a, -b), At(-1.5f, -b));
        CastleSmall.GardenWall(s, At(1.5f, -b), At(a, -b));
        CastleSmall.GardenWall(s, At(-a, b), At(-a, -b));
        CastleSmall.GardenWall(s, At(a, -b), At(a, b));
        CastleSmall.GardenWall(s, At(a, b), At(-a, b));
        s.Frame(foot, p.degrees);
        foreach (float x in new[] { -1.35f, 1.35f }) s.Box(x - 0.15f, x + 0.15f, -0.5f, 2.7f, -b - 0.15f, -b + 0.15f, CastleIsleStuff.Wood, dark);
        s.Crown(0f, -b, 1.7f, 0.5f, 2.6f, 0.55f, 0.95f, CastleColours.Slate, cedar, 0.12f, false, false);
        for (int k = 0; k < 7; k++) CastleSmall.Stepping(s, At(0.25f * Mathf.Sin(k * 1.9f + seed), Mathf.Lerp(-b + 0.9f, back - hb - 1.6f, k / 6f)) + V(0f, 0.045f, 0f), 0.36f, seed * 9 + k);
        CastleSmall.Lantern(s, At(-a + 2.2f, -b + 2.6f), p.degrees, lamps);
        CastleSmall.Boulder(s, At(a - 2.3f, -b + 2.4f), V(0.8f, 0.7f, 0.6f), seed * 5, CastleColours.Granite * 0.9f);
        CastleSmall.Boulder(s, At(a - 1.4f, -b + 3.2f), V(0.5f, 0.4f, 0.45f), seed * 5 + 1, CastleColours.Granite * 0.85f);
        var mid = At(0f, back);
        s.Frame(mid, p.degrees);
        var front = new[] { new Hole(-ha * 0.5f, 1.7f, 0f, 2.1f), new Hole(ha * 0.35f, 1.7f, 0f, 2.1f) };
        var rear = new[] { new Hole(0f, 1.6f, 0.7f, 1.2f) };
        Frame(s, ha, hb, floor, top, dark, false, front, rear, new[] { new Hole(0f, 1.2f, 0.9f, 1f) }, CastleIsleStuff.Plaster, white);
        Shutters(s, front, -hb + 0.08f, floor, true);
        Shutters(s, rear, hb - 0.08f, floor, true);
        s.Box(-ha - 0.1f, ha + 0.1f, floor - 0.16f, floor - 0.03f, -hb - 1.2f, -hb, CastleIsleStuff.Boards, CastleColours.Pale);
        s.Box(-1f, 1f, -0.5f, 0.2f, -hb - 1.75f, -hb - 1.2f, CastleIsleStuff.Rock, CastleColours.Granite, Sides.Lid);
        for (int k = 0; k < 4; k++) s.Box(Mathf.Lerp(-ha, ha, k / 3f) - 0.07f, Mathf.Lerp(-ha, ha, k / 3f) + 0.07f, -0.3f, top - 0.1f, -hb - 1.15f, -hb - 1.01f, CastleIsleStuff.Wood, dark, Sides.Round);
        s.Wall(false, 0.1f, -hb + 0.2f, hb - 0.2f, floor, top, 0.07f, CastleIsleStuff.Painted, Color.white, new Hole(-hb * 0.35f, 1.3f, 0f, 2f));
        CastleRooms.Alcove(s, ha - 0.2f, hb - 0.2f, floor, false);
        CastleRooms.Armour(s, V(-ha + 0.8f, floor, hb - 0.7f), 0f);
        s.Box(-ha * 0.55f - 0.55f, -ha * 0.55f + 0.55f, floor, floor + 0.3f, -0.35f, 0.35f, CastleIsleStuff.Wood, cedar);
        s.Crown(0f, -0.35f, ha, hb + 0.55f, top - 0.1f, 1.15f, 2.9f, CastleColours.Slate, cedar, 0.2f, false, true);
        lamps.Add((s.World(V(-ha * 0.5f, floor + 1.7f, 0f)), 5f));
    }

    public void Shrine(CastleShape s, Vector3 foot, float degrees)
    {
        s.Frame(foot, degrees);
        float a = 3.6f, b = 2.8f, floor = 0.95f, top = floor + 2.7f;
        s.Box(-a - 1.1f, a + 1.1f, -1f, 0.14f, -b - 1.1f, b + 1.1f, CastleIsleStuff.Stone, CastleColours.Granite, Sides.Lid);
        s.Box(-a - 0.6f, a + 0.6f, floor - 0.2f, floor, -b - 0.8f, b + 0.4f, CastleIsleStuff.Boards, CastleColours.Pale);
        foreach (float x in new[] { -a, -1.35f, 1.35f, a })
            foreach (float z in new[] { -b, b }) s.Tube(new[] { V(x, 0.1f, z), V(x, top + 0.1f, z) }, new[] { 0.16f, 0.15f }, 10, CastleIsleStuff.Lacquer, CastleColours.Red);
        foreach (float x in new[] { -a, a }) s.Solid(x - 0.15f, x + 0.15f, 0f, top, -b - 0.15f, -b + 0.15f);
        s.Room(-a + 0.1f, a - 0.1f, floor - 0.05f, top + 0.5f, -b + 0.1f, b - 0.1f, 0.5f);
        s.Wall(true, b - 0.1f, -a, a, floor, top, 0.14f, CastleIsleStuff.Plaster, white);
        foreach (float x in new[] { -a, a }) s.Wall(false, x, -b * 0.2f, b, floor, top, 0.14f, CastleIsleStuff.Plaster, white);
        s.Wall(true, 0.7f, -a, a, floor, top, 0.08f, CastleIsleStuff.Paper, CastleColours.Paper, new Hole(0f, 1.5f, 0f, 2.1f));
        foreach (float y in new[] { top - 0.35f, top - 0.95f }) s.Box(-a - 0.2f, a + 0.2f, y, y + 0.22f, -b - 0.1f, -b + 0.1f, CastleIsleStuff.Lacquer, CastleColours.Red, Sides.All, false);
        s.Doorsteps(0f, 1.3f, -b - 0.8f - 1.3f, -b - 0.8f, 0.14f, floor);
        Rope(s, -1.35f, 1.35f, top - 0.95f, -b - 0.2f);
        s.Tube(new[] { V(0f, top - 1.05f, -b - 0.12f), V(0f, floor + 0.9f, -b - 0.3f) }, new[] { 0.05f, 0.06f }, 6, CastleIsleStuff.Cloth, CastleColours.Red);
        s.Tube(new[] { V(0f, top - 0.98f, -b - 0.12f), V(0f, top - 1.08f, -b - 0.12f), V(0f, top - 1.24f, -b - 0.12f) }, new[] { 0.07f, 0.17f, 0.05f }, 9, CastleIsleStuff.Gold, CastleColours.Gold, true);
        s.Box(-0.65f, 0.65f, floor, floor + 0.62f, -b + 0.35f, -b + 0.95f, CastleIsleStuff.Wood, cedar);
        s.Box(-0.5f, 0.5f, floor, floor + 1f, b - 0.9f, b - 0.3f, CastleIsleStuff.Wood, dark);
        s.Tube(new[] { V(0f, floor + 1.1f, b - 0.6f), V(0f, floor + 1.55f, b - 0.6f) }, new[] { 0.22f, 0.22f }, 14, CastleIsleStuff.Gold, CastleColours.Gold, true);
        s.roofing = CastleIsleStuff.Thatch;
        s.Crown(0f, 0f, a + 0.2f, b + 0.2f, top - 0.05f, 1.35f, 3f, new Color(0.40f, 0.33f, 0.27f), CastleColours.Red, 0.42f);
        s.Gable(V(0f, top + 0.42f, -b - 1.2f), 270f, 1.7f, 0.8f, 2.2f, true, new Color(0.40f, 0.33f, 0.27f), CastleColours.Red);
        s.roofing = CastleIsleStuff.Tile;
        lamps.Add((s.World(V(0f, floor + 1.9f, -0.6f)), 6f));
        foreach (float x in new[] { -2.4f, 2.4f }) CastleSmall.Hanging(s, foot + Turned(V(x, top - 0.55f, -b - 0.55f), degrees), lamps, 0.2f);
    }

    static Vector3 Turned(Vector3 p, float degrees)
    {
        float c = Mathf.Cos(degrees * Mathf.Deg2Rad), s = Mathf.Sin(degrees * Mathf.Deg2Rad);
        return V(p.x * c - p.z * s, p.y, p.x * s + p.z * c);
    }

    static void Rope(CastleShape s, float x0, float x1, float y, float z)
    {
        var line = new Vector3[11];
        var thick = new float[11];
        for (int k = 0; k <= 10; k++)
        {
            float t = k / 10f;
            line[k] = V(Mathf.Lerp(x0, x1, t), y - 0.3f * (1f - (2f * t - 1f) * (2f * t - 1f)), z);
            thick[k] = 0.05f + 0.06f * (1f - Mathf.Abs(2f * t - 1f));
        }
        s.Tube(line, thick, 7, CastleIsleStuff.Rope, CastleColours.Cord);
        for (int k = 2; k <= 8; k += 2)
            for (int j = 0; j < 3; j++)
            {
                float o = j % 2 == 0 ? 0f : 0.07f;
                s.Hung(line[k] + V(o - 0.05f, -0.28f - j * 0.12f, -0.02f), line[k] + V(o + 0.05f, -0.28f - j * 0.12f, -0.02f), line[k] + V(o + 0.05f, -0.15f - j * 0.12f, -0.02f), line[k] + V(o - 0.05f, -0.15f - j * 0.12f, -0.02f), new CastleShape.Rect(o, 0f, 0.1f, 0.13f), CastleIsleStuff.Plaster, white);
            }
    }

    public void Temple(CastleShape s, Vector3 foot, float degrees)
    {
        s.Frame(foot, degrees);
        float a = 4.6f, b = 3.7f, floor = 0.8f, top = floor + 3f;
        s.Box(-a - 1.3f, a + 1.3f, -1.5f, 0.2f, -b - 1.3f, b + 1.3f, CastleIsleStuff.Stone, CastleColours.Granite, Sides.Lid);
        var front = new[] { new Hole(-3f, 1.5f, 0.6f, 1.6f), new Hole(0f, 2.2f, 0f, 2.4f), new Hole(3f, 1.5f, 0.6f, 1.6f) };
        Frame(s, a, b, floor, top, dark, false, front, new Hole[0], new[] { new Hole(0f, 1.4f, 0.8f, 1.3f) }, CastleIsleStuff.Plaster, white);
        Shutters(s, new[] { front[0], front[2] }, -b + 0.08f, floor, true);
        s.Doorsteps(0f, 1.6f, -b - 1.25f, -b - 0.1f, 0.2f, floor);
        s.Box(-1.1f, 1.1f, floor, floor + 0.9f, b - 1.6f, b - 0.6f, CastleIsleStuff.Lacquer, CastleColours.RedDeep);
        s.Tube(new[] { V(0f, floor + 0.9f, b - 1.1f), V(0f, floor + 1.05f, b - 1.1f), V(0f, floor + 1.3f, b - 1.1f), V(0f, floor + 1.75f, b - 1.1f), V(0f, floor + 1.95f, b - 1.1f), V(0f, floor + 2.25f, b - 1.1f), V(0f, floor + 2.4f, b - 1.1f) }, new[] { 0.45f, 0.5f, 0.44f, 0.28f, 0.12f, 0.17f, 0.03f }, 12, CastleIsleStuff.Gold, CastleColours.Gold);
        foreach (float x in new[] { -1.6f, 1.6f }) s.Tube(new[] { V(x, floor, b - 1f), V(x, floor + 0.3f, b - 1f), V(x, floor + 0.55f, b - 1f) }, new[] { 0.12f, 0.17f, 0.1f }, 8, CastleIsleStuff.Bronze, CastleColours.Bronze, true);
        s.Crown(0f, 0f, a, b, top - 0.15f, 1.75f, 4.1f, CastleColours.Slate, cedar, 0.5f);
        lamps.Add((s.World(V(0f, floor + 2.1f, 0.6f)), 7f));
    }

    public void Tower(CastleShape s, Vector3 foot, float degrees)
    {
        s.Frame(foot, degrees);
        s.Box(-3.1f, 3.1f, -1.6f, 0.7f, -3.1f, 3.1f, CastleIsleStuff.Stone, CastleColours.Granite, Sides.Lid);
        float y = 0.7f, a = 2.2f;
        for (int l = 0; l < 3; l++)
        {
            float high = l == 0 ? 2.7f : 1.9f, over = 1.55f - 0.12f * l, next = a - 0.32f;
            foreach (int e in new[] { -1, 1 })
            {
                s.Quad(V(-a, y, e * a), V(a, y, e * a), V(a, y + high, e * a), V(-a, y + high, e * a), CastleIsleStuff.Plaster, white, V(0f, 0f, e));
                s.Quad(V(e * a, y, -a), V(e * a, y, a), V(e * a, y + high, a), V(e * a, y + high, -a), CastleIsleStuff.Plaster, white, V(e, 0f, 0f));
                foreach (int f in new[] { -1, 1 }) s.Box(e * a - 0.13f, e * a + 0.13f, y, y + high, f * a - 0.13f, f * a + 0.13f, CastleIsleStuff.Lacquer, CastleColours.RedDeep, Sides.Round, false);
                s.Box(-0.6f, 0.6f, y + 0.1f, y + 1.8f, e * (a + 0.02f) - 0.03f, e * (a + 0.02f) + 0.03f, CastleIsleStuff.Boards, dark, Sides.All, false);
                s.Box(e * (a + 0.02f) - 0.03f, e * (a + 0.02f) + 0.03f, y + 0.1f, y + 1.8f, -0.6f, 0.6f, CastleIsleStuff.Boards, dark, Sides.All, false);
                s.Box(-a - 0.15f, a + 0.15f, y + high - 0.35f, y + high - 0.12f, e * a - 0.12f, e * a + 0.12f, CastleIsleStuff.Lacquer, CastleColours.RedDeep, Sides.All, false);
                s.Box(e * a - 0.12f, e * a + 0.12f, y + high - 0.35f, y + high - 0.12f, -a, a, CastleIsleStuff.Lacquer, CastleColours.RedDeep, Sides.All, false);
            }
            bool last = l == 2;
            s.Eaves(0f, 0f, a + over, a + over, y + high - 0.35f, last ? 0.14f : next + 0.1f, last ? 0.14f : next + 0.1f, y + high + (last ? 1.75f : 0.62f), 0.42f, CastleColours.Slate, cedar);
            y += high + 0.62f;
            a = next;
        }
        y += 1f;
        s.Tube(new[] { V(0f, y, 0f), V(0f, y + 3.2f, 0f) }, new[] { 0.07f, 0.03f }, 6, CastleIsleStuff.Bronze, CastleColours.Bronze);
        for (int k = 0; k < 6; k++) s.Tube(new[] { V(0f, y + 0.5f + k * 0.34f, 0f), V(0f, y + 0.58f + k * 0.34f, 0f) }, new[] { 0.32f - 0.03f * k, 0.32f - 0.03f * k }, 10, CastleIsleStuff.Bronze, CastleColours.Gold * 0.8f, true);
        s.Solid(-2.2f, 2.2f, 0f, 6f, -2.2f, 2.2f);
    }

    public void TeaRoom(CastleShape s, Vector3 foot, float degrees)
    {
        s.Frame(foot, degrees);
        float a = 2.3f, b = 2.1f, floor = 0.5f, top = floor + 2.25f;
        var front = new[] { new Hole(0f, 2.9f, 0f, 1.95f) };
        Frame(s, a, b, floor, top, cedar, false, front, new[] { new Hole(-0.8f, 0.9f, 0f, 1.85f) }, new[] { new Hole(0.3f, 1.1f, 0.75f, 0.9f) }, CastleIsleStuff.Plaster, CastleColours.Clay);
        s.Box(-a - 0.1f, a + 0.1f, floor - 0.14f, floor - 0.02f, -b - 1.15f, -b, CastleIsleStuff.Boards, CastleColours.Pale);
        s.Box(-0.8f, 0.8f, -0.6f, 0.24f, -b - 1.65f, -b - 1.15f, CastleIsleStuff.Rock, CastleColours.Granite, Sides.Lid);
        s.Box(-1.4f, -0.2f, -0.6f, 0.24f, b + 0.1f, b + 0.6f, CastleIsleStuff.Rock, CastleColours.Granite, Sides.Lid);
        s.Box(0.3f, 0.9f, floor - 0.02f, floor + 0.015f, 0.2f, 0.8f, CastleIsleStuff.Wood, dark, Sides.Top, false);
        s.Tube(new[] { V(0.6f, floor + 0.02f, 0.5f), V(0.6f, floor + 0.13f, 0.5f), V(0.6f, floor + 0.28f, 0.5f), V(0.6f, floor + 0.33f, 0.5f) }, new[] { 0.14f, 0.2f, 0.16f, 0.06f }, 10, CastleIsleStuff.Bronze, new Color(0.22f, 0.21f, 0.20f), true);
        foreach (var (x, z) in new[] { (-0.5f, -0.2f), (0.1f, -0.7f) }) s.Tube(new[] { V(x, floor, z), V(x, floor + 0.04f, z), V(x, floor + 0.1f, z) }, new[] { 0.035f, 0.06f, 0.07f }, 8, CastleIsleStuff.Bronze, new Color(0.30f, 0.24f, 0.20f));
        CastleRooms.Scroll(s, V(a - 0.18f, floor + 0.7f, 1.2f), true);
        s.roofing = CastleIsleStuff.Thatch;
        s.Crown(0f, -0.3f, a, b + 0.55f, top - 0.2f, 0.85f, 2.7f, CastleColours.Roof, cedar, 0.08f, false, false);
        s.roofing = CastleIsleStuff.Tile;
        lamps.Add((s.World(V(0f, floor + 1.7f, 0f)), 5f));
    }
}
