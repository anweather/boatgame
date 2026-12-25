using System;
using System.Collections.Generic;
using UnityEngine;

// What a body cannot walk through in the near village, and what it stands on over the ground (#1571), as boxes, no wall's top higher than the feet look down from (SeenOver, WallHigh): each home's walls and floor as the kit's own shell has them (KitShell), open at the door; the decks of the house on stilts and of the hammock house; a ramp up to every floor (a body climbs a slope and no step); and of what stands between, each post, log, table and stone thick enough to stop someone (Stops), the well's ring and the canoes. Curtains, nets, cloth, plants, cord and what hangs overhead stop nobody.
public static class NearSolids
{
    public readonly struct Box
    {
        public readonly Vector3 middle, size;
        public readonly Quaternion turn;
        public readonly string what;

        public Box(string what, Vector3 middle, Vector3 size, Quaternion turn)
        {
            this.what = what;
            this.middle = middle;
            this.size = size;
            this.turn = turn;
        }

        public float Low => middle.y - Half.y;

        public float High => middle.y + Half.y;

        Vector3 Half
        {
            get
            {
                Vector3 x = turn * new Vector3(size.x * 0.5f, 0f, 0f), y = turn * new Vector3(0f, size.y * 0.5f, 0f), z = turn * new Vector3(0f, 0f, size.z * 0.5f);
                return new Vector3(Mathf.Abs(x.x) + Mathf.Abs(y.x) + Mathf.Abs(z.x), Mathf.Abs(x.y) + Mathf.Abs(y.y) + Mathf.Abs(z.y), Mathf.Abs(x.z) + Mathf.Abs(y.z) + Mathf.Abs(z.z));
            }
        }

        public bool Holds(Vector3 p, float round = 0f)
        {
            var l = Quaternion.Inverse(turn) * (p - middle);
            return Mathf.Abs(l.x) <= size.x * 0.5f + round && Mathf.Abs(l.y) <= size.y * 0.5f && Mathf.Abs(l.z) <= size.z * 0.5f + round;
        }

        public float? TopAt(Vector2 p)
        {
            var up = Quaternion.Inverse(turn) * Vector3.up;
            var from = Quaternion.Inverse(turn) * (new Vector3(p.x, 0f, p.y) - middle);
            float near = float.MinValue, far = float.MaxValue;
            for (int k = 0; k < 3; k++)
            {
                float o = k == 0 ? from.x : k == 1 ? from.y : from.z, d = k == 0 ? up.x : k == 1 ? up.y : up.z, half = (k == 0 ? size.x : k == 1 ? size.y : size.z) * 0.5f;
                if (Mathf.Abs(d) < 1e-5f)
                {
                    if (Mathf.Abs(o) > half) return null;
                    continue;
                }
                float a = (-half - o) / d, b = (half - o) / d;
                near = Mathf.Max(near, Mathf.Min(a, b));
                far = Mathf.Min(far, Mathf.Max(a, b));
            }
            return near <= far ? far : null;
        }
    }

    public const float Knee = 0.35f, Head = 1.8f, Thin = 0.09f, Least = 0.012f, RampSlope = 0.5f, RampLeast = 0.7f, RampThick = 0.12f, RampSunk = 0.06f, DeckThick = 0.3f, WellRound = 1f, WellHigh = 0.75f, StepOver = 0.05f, SeenOver = 2.7f, WallHigh = 1.75f, Straight = 0.94f, RingThick = 0.3f;
    public const int RingOf = 20;

    static readonly HashSet<string> soft = new()
    {
        "the households' things", "what lies in the houses", "wall feet", "bananas and taro", "a bed of flax", "the stooks", "the wind's shells", "the sea pans", "a row of pans", "rope to sell", "the hill path's rope", "the hammock no one speaks of", "the well", TrailPieces.Beside,
    };

    public static List<Box> Of(HomeVillagePlan plan, SettlementPlan made)
    {
        var all = new List<Box>();
        foreach (var b in made.buildings)
        {
            if (b.seed >= 0) Home(all, plan, b);
            else Hammocks(all, plan, b);
        }
        foreach (var (recipe, corner, turn) in made.pieces)
            if (!soft.Contains(recipe.type)) Stops(all, plan, recipe, corner, Quaternion.Euler(0f, turn, 0f));
        Round(all, "the well", plan.site.At(NearVillageMade.Well.x, NearVillageMade.Well.y), plan.Ground, WellRound, WellHigh);
        foreach (var s in plan.shore)
            if (s.kind == HomeShoreKind.Canoe) all.Add(new Box(s.name, new Vector3(s.at.x, plan.Ground(s.at) + 0.3f, s.at.y), new Vector3(0.62f + 0.04f * s.lng, 0.6f, s.lng), Quaternion.Euler(0f, s.turn, 0f)));
        return all;
    }

    static void Home(List<Box> all, HomeVillagePlan plan, SettlementBuilding b)
    {
        var h = plan.huts[b.seed];
        var recipe = NearVillageKit.Make(b, plan, CottageDress.Below(b, plan.Ground));
        var at = CottageDress.Corner(b);
        var corner = new Vector3(at.x, b.floor, at.y);
        var way = Quaternion.Euler(0f, b.Turn, 0f);
        if (h.Round) Ring(all, h);
        else foreach (var s in KitShell.Of(recipe)) all.Add(Laid(h.name, s, corner, way));
        if (h.raise == HomeRaise.Stilts)
        {
            const float past = 0.42f;
            all.Add(Decking(h.name + ", deck", h.at, h.floor, h.groundLow, h.wide + 2f * past, h.deep + 2f * past, h.doorTo));
            Ramp(all, h.name + ", steps", h.at + h.Front * (h.deep * 0.5f + past - 0.05f), h.floor, h.stepFoot + h.Front * 0.5f, plan.Ground, 1.2f);
        }
        else Threshold(all, h.name + ", doorstep", h.Door, h.Front, h.floor, plan.Ground, 1.1f);
    }

    static Box Laid(string name, KitShell.Box s, Vector3 corner, Quaternion way)
    {
        var hi = s.floor ? s.hi : new Vector3(s.hi.x, Mathf.Min(s.hi.y, WallHigh), s.hi.z);
        return new Box(name + (s.floor ? ", floor" : ", wall"), corner + way * ((s.lo + hi) * 0.5f), hi - s.lo, way);
    }

    public static void Ring(List<Box> all, HomeHut h)
    {
        float half = Mathf.PI / RingOf, r = h.Radius, wide = 2f * r * Mathf.Tan(half) + 0.02f;
        for (int k = 0; k < RingOf; k++)
        {
            float a = 360f * (k + 0.5f) / RingOf, off = Mathf.Abs(Mathf.DeltaAngle(a, 0f)) * Mathf.Deg2Rad;
            if (off - half < Mathf.Asin(HomeVillageKit.DoorWide * 0.5f / r) - 0.02f) continue;
            var way = HomeVillageSite.Compass(h.doorTo + a);
            all.Add(new Box(h.name + ", wall", new Vector3(h.at.x + way.x * (r - RingThick * 0.5f), h.floor + WallHigh * 0.5f, h.at.y + way.y * (r - RingThick * 0.5f)), new Vector3(wide, WallHigh, RingThick), Quaternion.Euler(0f, h.doorTo + a, 0f)));
        }
        for (int k = 0; k < 4; k++) all.Add(new Box(h.name + ", floor", new Vector3(h.at.x, h.floor - DeckThick * 0.5f, h.at.y), new Vector3(2f * r * 0.98f, DeckThick, r * 0.82f), Quaternion.Euler(0f, h.doorTo + 45f * k, 0f)));
    }

    static void Hammocks(List<Box> all, HomeVillagePlan plan, SettlementBuilding b)
    {
        const string name = "the hammock house";
        float w = b.wide * 0.5f, d = b.deep * 0.5f, turn = Mathf.Atan2(b.front.x, b.front.y) * Mathf.Rad2Deg;
        var side = new Vector2(b.front.y, -b.front.x);
        all.Add(Decking(name + ", deck", b.at, b.floor, plan.Ground(b.at + b.front * -d), b.wide + 0.56f, b.deep + 0.7f, turn));
        for (int i = 0; i <= NearVillageKit.Berths; i++)
            foreach (float z in new[] { -d + 0.12f, d - 0.12f })
            {
                if (z > 0f && i == NearVillageKit.Berths / 2) continue;
                var p = b.at + side * (-w + 0.15f + (2f * w - 0.3f) * i / NearVillageKit.Berths) + b.front * z;
                all.Add(new Box(name + ", post", new Vector3(p.x, b.floor + b.eaves * 0.5f, p.y), new Vector3(0.19f, b.eaves, 0.19f), Quaternion.Euler(0f, turn, 0f)));
            }
        Threshold(all, name + ", step", b.at + b.front * (d + 0.33f), b.front, b.floor, plan.Ground, 1.7f);
    }

    public static Box Decking(string what, Vector2 at, float floor, float low, float wide, float deep, float turn)
    {
        float high = floor - low + DeckThick;
        return new Box(what, new Vector3(at.x, floor - high * 0.5f, at.y), new Vector3(wide, high, deep), Quaternion.Euler(0f, turn, 0f));
    }

    public static void Threshold(List<Box> all, string what, Vector2 from, Vector2 way, float floor, Func<Vector2, float> ground, float wide)
    {
        float run = RampLeast;
        for (int k = 0; k < 6; k++) run = Mathf.Max(RampLeast, (floor - ground(from + way * run)) / RampSlope);
        if (floor - ground(from + way * run) < StepOver) return;
        Ramp(all, what, from - way * 0.05f, floor, from + way * run, ground, wide);
    }

    public static void Ramp(List<Box> all, string what, Vector2 from, float floor, Vector2 to, Func<Vector2, float> ground, float wide)
    {
        Vector3 a = new(from.x, floor, from.y), b = new(to.x, ground(to) - RampSunk, to.y);
        var way = b - a;
        var turn = Quaternion.LookRotation(way.normalized, Vector3.up);
        all.Add(new Box(what, (a + b) * 0.5f - turn * Vector3.up * (RampThick * 0.5f), new Vector3(wide, RampThick, way.magnitude), turn));
    }

    static void Round(List<Box> all, string what, Vector2 at, Func<Vector2, float> ground, float round, float high)
    {
        for (int k = 0; k < 4; k++) all.Add(new Box(what, new Vector3(at.x, ground(at) + high * 0.5f, at.y), new Vector3(round * 2f * 0.98f, high + 0.4f, round * 0.82f), Quaternion.Euler(0f, 45f * k, 0f)));
    }

    static bool Loose(string look) => look is CityLooks.Rope or CityLooks.Linen or CityLooks.Cloth or CityLooks.Net or CityLooks.HomeStraw or CityLooks.HomeThatch or CityLooks.HomeGrey or CityLooks.HomeDark or CityLooks.Glow or CityLooks.HomeFlameLow or CityLooks.HomeFlameHigh or CityLooks.Leaf or CityLooks.LeafLight or CityLooks.LeafDeep or CityLooks.FlaxBlue or CityLooks.WhiteFeather;

    static void Stops(List<Box> all, HomeVillagePlan plan, KitRecipe recipe, Vector3 corner, Quaternion way)
    {
        foreach (var s in recipe.near)
        {
            if (Loose(s.look) || s.shape is SolidShape.Cone or SolidShape.Pyramid or SolidShape.Thatch or SolidShape.RoundThatch) continue;
            float a = Mathf.Abs(s.size.x), b = Mathf.Abs(s.size.y), c = Mathf.Abs(s.size.z);
            if (a * b * c < Least || (a < Thin ? 1 : 0) + (b < Thin ? 1 : 0) + (c < Thin ? 1 : 0) > 1) continue;
            var box = new Box(recipe.type, corner + way * s.at, new Vector3(a, b, c), way * s.turn);
            float ground = plan.Ground(new Vector2(box.middle.x, box.middle.z));
            if (box.High < ground + Knee || box.Low > ground + Head) continue;
            if (Mathf.Abs((box.turn * Vector3.up).y) >= Straight && box.High > ground + SeenOver) box = Cut(box, ground + SeenOver);
            if (box.High - box.Low > Head * 1.5f && Mathf.Abs((box.turn * Vector3.up).y) < Straight) Leaning(all, plan, box);
            else all.Add(box);
        }
    }

    static Box Cut(Box box, float top)
    {
        float low = box.Low, high = top - low;
        var up = box.turn * Vector3.up;
        var middle = box.middle + up * ((low + high * 0.5f - box.middle.y) / up.y);
        return new Box(box.what, middle, new Vector3(box.size.x, high, box.size.z), box.turn);
    }

    static void Leaning(List<Box> all, HomeVillagePlan plan, Box box)
    {
        int n = Mathf.CeilToInt(box.size.y / Head);
        for (int k = 0; k < n; k++)
        {
            var piece = new Box(box.what, box.middle + box.turn * new Vector3(0f, box.size.y * ((k + 0.5f) / n - 0.5f), 0f), new Vector3(box.size.x, box.size.y / n, box.size.z), box.turn);
            float ground = plan.Ground(new Vector2(piece.middle.x, piece.middle.z));
            if (piece.High >= ground + Knee && piece.Low <= ground + Head) all.Add(piece);
        }
    }
}
