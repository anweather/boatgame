using System.Collections.Generic;
using UnityEngine;

// Boats cut into patches (D38, X12; the user: the deck, the hull, the masts and the sails, about 25 cm on wood and coarser on sails, ropes left whole): a skin a part, linked to the parts it touches (PatchShapes.Touch). A boat from her design (BoatDesign): each side of the hull from the keel to the gunwale, the raft's deck of logs or a deck where she has one, her mast and its sail; the village canoe's sealed hull, its float and two booms; the ship from her plan (ShipPlan, ShipParts): every deck round her masts and hatch, each side of the hull up to the castles' tops, the walls across her (the stern room's, the cabin's, the lower deck's ends and the flat stern; the rooms' sides are the hull's), three masts with a course and a topsail each, set. Every cut the same every time (Patches.ShapeHash). Plain C#, built in the core.
public static class BoatPatches
{
    public const float SailOff = 0.15f;
    public const int SectionPoints = 48;
    public const string FloatName = "the float", MastName = ", the mast", SailName = ", the sail", PortSide = ", port side", StarboardSide = ", starboard side";

    public enum Part : byte { Other, Hull, Float, Mast, Sail }

    public static (Part part, int mast) RoleOf(Patches.Skin skin)
    {
        string n = skin.name;
        foreach (var m in ShipPlan.Masts)
        {
            if (n == m.name) return (Part.Mast, m.index);
            if (n.StartsWith(m.name + ", the ", System.StringComparison.Ordinal)) return (Part.Sail, m.index);
        }
        if (n.EndsWith(MastName, System.StringComparison.Ordinal)) return (Part.Mast, 0);
        if (n.EndsWith(SailName, System.StringComparison.Ordinal)) return (Part.Sail, 0);
        if (n.EndsWith(PortSide, System.StringComparison.Ordinal) || n.EndsWith(StarboardSide, System.StringComparison.Ordinal)) return (n.StartsWith(FloatName + ",", System.StringComparison.Ordinal) ? Part.Float : Part.Hull, -1);
        return (Part.Other, -1);
    }

    static Vector2[] Section(BoatDesign d, float z, float top)
    {
        float bottom = HullPlan.BottomAt(d, z), hullTop = HullPlan.TopAt(d, z), half = HullPlan.HalfWidth(d, z);
        var pts = new Vector2[SectionPoints + 1];
        pts[0] = new Vector2(0f, bottom);
        for (int i = 1; i <= SectionPoints; i++)
        {
            float s = i / (float)SectionPoints, y = bottom + (top - bottom) * (1f - (1f - s) * (1f - s));
            pts[i] = new Vector2(y >= hullTop ? half : HullPlan.HalfWidthAt(d, z, y), y);
        }
        return pts;
    }

    static float Girth(Vector2[] pts)
    {
        float g = 0f;
        for (int i = 1; i < pts.Length; i++) g += (pts[i] - pts[i - 1]).magnitude;
        return g;
    }

    static Vector2 Along(Vector2[] pts, float want)
    {
        float run = 0f;
        for (int i = 1; i < pts.Length; i++)
        {
            float step = (pts[i] - pts[i - 1]).magnitude;
            if (run + step >= want) return Vector2.Lerp(pts[i - 1], pts[i], (want - run) / Mathf.Max(step, 1e-6f));
            run += step;
        }
        return pts[pts.Length - 1];
    }

    public static (Patches.Skin port, Patches.Skin starboard) Hull(Patches set, string name, BoatDesign d, PatchMaterial m, Vector3 at, System.Func<float, float> top = null)
    {
        float size = PatchShapes.SizeOf(m), half = d.length * 0.5f;
        int cols = PatchShapes.Fit(d.length, size);
        var sections = new Vector2[cols][];
        var girths = new float[cols];
        float most = 0f;
        for (int c = 0; c < cols; c++)
        {
            float z = -half + (c + 0.5f) * d.length / cols;
            sections[c] = Section(d, z, top?.Invoke(z) ?? HullPlan.TopAt(d, z));
            most = Mathf.Max(most, girths[c] = Girth(sections[c]));
        }
        int rows = PatchShapes.Fit(most, size);
        Patches.Skin Side(float side) => set.AddSkin(name + (side < 0f ? PortSide : StarboardSide), m, cols, rows, size, (int c, int r, out Vector3 p) =>
        {
            float z = -half + (c + 0.5f) * d.length / cols;
            float want = (r + 0.5f) * size;
            p = default;
            if (want > girths[c] + size * 0.5f || girths[c] < size * 0.5f) return false;
            var q = Along(sections[c], Mathf.Min(want, girths[c]));
            p = at + new Vector3(side * Mathf.Max(q.x, 0.02f), q.y, z);
            return true;
        });
        var port = Side(-1f);
        var starboard = Side(1f);
        set.LinkSkins(port, starboard, size * 1.5f);
        return (port, starboard);
    }

    static void Rig(Patches set, string name, BoatDesign d, float foot, Patches.Skin[] touch)
    {
        if (d.sailArea <= 0f) return;
        float tall = d.squareSail ? Mathf.Sqrt(d.sailArea / 1.2f) : Mathf.Sqrt(d.sailArea * 1.6f);
        float wide = d.sailArea / tall, bottom = d.sailHeight - tall * 0.5f, diameter = Mathf.Clamp(0.04f * Mathf.Sqrt(d.sailArea), 0.08f, 0.4f);
        var mastFoot = new Vector3(0f, foot, d.mastForward);
        var mast = PatchShapes.Mast(set, name + MastName, mastFoot, d.sailHeight + tall * 0.5f + 0.2f - foot, diameter);
        var sail = d.squareSail
            ? PatchShapes.Sail(set, name + SailName, new Vector3(0f, bottom, d.mastForward + diameter * 0.5f + SailOff), Vector3.right, tall, wide, wide)
            : PatchShapes.Sail(set, name + SailName, new Vector3(0f, bottom, d.mastForward - diameter * 0.5f - wide * 0.5f), Vector3.forward, tall, wide, wide * 0.4f);
        foreach (var s in touch) set.LinkSkins(mast, s, PatchShapes.Touch);
        set.LinkSkins(sail, mast, PatchShapes.ClothPatch + SailOff + diameter);
    }

    public static Patches Raft() => Boat(BoatDesign.Raft, "the raft", PatchMaterial.MastTimber);

    public static Patches Dugout() => Boat(BoatDesign.Canoe, "the dugout", PatchMaterial.Plank);

    public static Patches VillageCanoe()
    {
        var set = new Patches();
        var d = BoatDesign.Canoe;
        var (port, starboard) = Hull(set, "the village canoe", d, PatchMaterial.TarredPlank, Vector3.zero);
        Rig(set, "the village canoe", d, HullPlan.BottomAt(d, d.mastForward), new[] { port, starboard });
        var f = BoatDesign.Float;
        var floatAt = LashPlan.OutriggerAt(d);
        var (fPort, fStarboard) = Hull(set, FloatName, f, PatchMaterial.TarredPlank, floatAt);
        for (int b = 0; b < LashPlan.OutriggerBooms; b++)
        {
            float z = (b == 0 ? 1f : -1f) * f.length * 0.3f;
            var boom = PatchShapes.Strip(set, $"boom {b + 1}", PatchMaterial.MastTimber, new Vector3(floatAt.x, 0.1f, z), new Vector3(d.beam * 0.5f, 0.1f, z));
            set.LinkSkins(boom, port, PatchShapes.Touch);
            set.LinkSkins(boom, fStarboard, PatchShapes.Touch);
            set.LinkSkins(boom, fPort, PatchShapes.Touch);
        }
        set.Finish();
        return set;
    }

    public static Patches Boat(BoatDesign d, string name, PatchMaterial hull)
    {
        var set = new Patches();
        var (port, starboard) = Hull(set, name, d, hull, Vector3.zero);
        var touch = new List<Patches.Skin> { port, starboard };
        float foot = HullPlan.BottomAt(d, d.mastForward);
        bool flat = d.endSharpness <= 0f || d.deckBelow > 0f;
        if (flat)
        {
            float y = d.deckBelow > 0f ? -d.deckBelow : 0f, half = d.beam * 0.5f;
            var deck = PatchShapes.Flat(set, $"{name}, the deck", hull == PatchMaterial.MastTimber ? PatchMaterial.MastTimber : PatchMaterial.Plank, y, -d.length * 0.5f, d.length * 0.5f, half,
                (x, z) => Mathf.Abs(x) <= HullPlan.HalfWidthAt(d, z, y) + 1e-3f);
            set.LinkSkins(deck, port, PatchShapes.Touch);
            set.LinkSkins(deck, starboard, PatchShapes.Touch);
            touch.Add(deck);
            foot = y;
        }
        Rig(set, name, d, foot, touch.ToArray());
        set.Finish();
        return set;
    }

    static bool ClearOfMasts(float x, float z)
    {
        foreach (var m in ShipPlan.Masts)
            if (new Vector2(x, z - m.z).magnitude < m.diameter * 0.5f + 0.05f) return false;
        return true;
    }

    public static Patches Ship()
    {
        var set = new Patches();
        var d = ShipPlan.Lines;
        var (port, starboard) = Hull(set, "the ship", d, PatchMaterial.TarredPlank, Vector3.zero, ShipParts.SideTop);
        var decks = new List<Patches.Skin>();
        foreach (var f in ShipParts.Floors)
        {
            float most = 0f;
            for (float z = f.aft; z <= f.fore; z += 0.1f) most = Mathf.Max(most, f.HalfAt(z));
            var deck = PatchShapes.Flat(set, f.name, PatchMaterial.Plank, f.y, f.aft, f.fore, most, (x, z) => f.Holds(x, z) && ClearOfMasts(x, z));
            set.LinkSkins(deck, port, PatchShapes.Touch);
            set.LinkSkins(deck, starboard, PatchShapes.Touch);
            decks.Add(deck);
        }
        var walls = new List<Patches.Skin>();
        int w = 0;
        foreach (var wall in ShipParts.Walls)
        {
            if (wall.rail || wall.name.EndsWith("'s side")) continue;
            var along = wall.b - wall.a;
            float length = along.magnitude, high = wall.top - wall.bottom;
            if (length < PatchShapes.WoodPatch * 0.5f || high < PatchShapes.WoodPatch * 0.5f) continue;
            int cols = PatchShapes.Fit(length, PatchShapes.WoodPatch), rows = PatchShapes.Fit(high, PatchShapes.WoodPatch);
            var a = wall.a;
            var skin = set.AddSkin($"{wall.name} ({++w})", PatchMaterial.Plank, cols, rows, PatchShapes.WoodPatch, (int c, int r, out Vector3 p) =>
            {
                var flat = a + along * ((c + 0.5f) / cols);
                p = new Vector3(flat.x, wall.bottom + (r + 0.5f) * high / rows, flat.y);
                return true;
            });
            walls.Add(skin);
        }
        foreach (var skin in walls)
        {
            foreach (var deck in decks) set.LinkSkins(skin, deck, PatchShapes.Touch);
            foreach (var other in walls) if (other.index > skin.index) set.LinkSkins(skin, other, PatchShapes.Touch);
            set.LinkSkins(skin, port, PatchShapes.Touch);
            set.LinkSkins(skin, starboard, PatchShapes.Touch);
        }
        foreach (var m in ShipPlan.Masts)
        {
            var mast = PatchShapes.Mast(set, m.name, new Vector3(0f, m.Foot, m.z), m.truck - m.Foot, m.diameter);
            foreach (var deck in decks) set.LinkSkins(mast, deck, PatchShapes.Touch);
            var (courseHigh, course) = m.yards[0];
            var (topHigh, top) = m.yards[1];
            float face = m.z + m.diameter * 0.5f + SailOff, foot = ShipPlan.MainDeck + ShipPlan.SailFoot;
            var low = PatchShapes.Sail(set, $"{m.name}, the course", new Vector3(0f, foot, face), Vector3.right, courseHigh - foot, course, course);
            var high = PatchShapes.Sail(set, $"{m.name}, the topsail", new Vector3(0f, courseHigh, face), Vector3.right, topHigh - courseHigh, course, top);
            float reach = PatchShapes.ClothPatch + SailOff + m.diameter * 0.5f;
            set.LinkSkins(low, mast, reach);
            set.LinkSkins(high, mast, reach);
            set.LinkSkins(low, high, PatchShapes.ClothPatch * 1.5f);
        }
        set.Finish();
        return set;
    }

    public static int BrokenBy(float litres)
    {
        float one = Bilge.HoledBy(BoatFire.HoleIsABlowOf);
        return one <= 0f || litres < one * 0.5f ? 0 : Mathf.RoundToInt(litres / one);
    }

    public static int BreakNearest(Patches set, Vector3 local, int count)
    {
        if (set == null || count <= 0) return 0;
        var near = new List<(float d, int i)>();
        foreach (var skin in set.Skins)
        {
            if (RoleOf(skin).part != Part.Hull) continue;
            for (int i = skin.first; i < skin.End; i++)
                if (!set.Broken(i)) near.Add(((set.PlaceOf(i) - local).sqrMagnitude, i));
        }
        near.Sort((a, b) => a.d.CompareTo(b.d));
        int n = 0;
        for (int k = 0; k < near.Count && n < count; k++)
            if (set.Break(near[k].i)) n++;
        return n;
    }

    public static int Holed(Patches set, Vector3 local, float litres) => BreakNearest(set, local, BrokenBy(litres));
}
