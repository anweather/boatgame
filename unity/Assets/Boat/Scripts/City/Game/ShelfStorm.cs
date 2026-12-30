using System.Collections.Generic;
using UnityEngine;

// What the great storm does to the crew's wall and to what is on it (-our-shelf, StormOverHome), plain sums and never a roll: the first push of the wind that takes the village's open things takes the wall (BreaksAt). Its wreck lies about the place it stood (Wreck: one post leaning, one snapped, a board still fast at one end, the roof carried off a little way in one piece). Where each thing lies then (Falls) is said by what it is: a stone and whatever is heavy in the wreck; of the wood some down the wind and some along the sea's highest line, whither the wind back after the eye carries; what is light down the wind; one of these on a limb that broke from the flame tree and leans against it, as high as a hand reaches (Limb); a hat far off, the farthest of all. Nothing is lost, nothing lies in a house, in the sea or under what else came down.
public sealed class ShelfStorm
{
    public enum Fell { InTheWreck, OnTheLimb, DownTheWind, AtTheSeasLine, FarOff }

    public readonly struct Lies
    {
        public readonly int id;
        public readonly Fell fell;
        public readonly Vector3 at;
        public readonly Quaternion turn;

        public Lies(int id, Fell fell, Vector3 at, Quaternion turn) => (this.id, this.fell, this.at, this.turn) = (id, fell, at, turn);
    }

    public const string Name = "the crew's wall, broken";
    public const float LimbHigh = 3.5f, LimbLong = 4.3f, CaughtAt = 0.42f, FarFrom = 58f, FarTo = 26f, BlownFrom = 9f, BlownTo = 32f, Rooms = 0.22f, DryAt = 0.35f;
    const int Salt = 6051;

    readonly HomeVillageAfter after;
    readonly HomeVillagePlan plan;
    public readonly ShelfAtHome.Place wall;
    public readonly Vector2 blows;
    public readonly Vector2 limbFoot, limbWay;
    readonly Vector3 own;

    public ShelfStorm(HomeVillagePlan plan, HomeVillageAfter after, ShelfAtHome.Place wall)
    {
        (this.plan, this.after, this.wall) = (plan, after, wall);
        blows = after.ruin.storm.way.normalized;
        own = Quaternion.Inverse(wall.Turn) * new Vector3(blows.x, 0f, blows.y);
        after.LiesToo(wall.Flat(-WallRests.Half, 0.2f), wall.Flat(WallRests.Half, 0.2f), 0.5f);
        var tree = plan.site.At(HomeVillageWorks.Tree.x, HomeVillageWorks.Tree.y);
        float toward = Mathf.Atan2(wall.foot.x - tree.x, wall.foot.z - tree.y) * Mathf.Rad2Deg;
        (limbFoot, limbWay) = (tree, HomeVillageSite.Compass(toward));
        for (int k = 0; k < 13; k++)
        {
            float turn = toward + (k % 2 == 0 ? 1f : -1f) * ((k + 1) / 2) * 25f;
            var way = HomeVillageSite.Compass(turn);
            if (after.Room(tree + way * 3.6f, turn, 0.8f, 0.3f, 0.5f, k) is not { } room) continue;
            limbWay = (room - tree).normalized;
            break;
        }
    }

    public static float BreaksAt(HomeVillageRuin ruin) => ruin.storm.shape.PushFrom(1);

    float U(int id, int k) => Seeded.Unit(plan.site.seed, id, k, Salt);

    float High(Vector2 p) => plan.Ground(p);

    public static bool Light(LooseKind kind) => WallRests.WayOf(kind) == ShelfWay.Hangs && kind != LooseKind.Hat || kind is LooseKind.Cloth or LooseKind.MarkedBark or LooseKind.Basket or LooseKind.Flax or LooseKind.RaftMat or LooseKind.BlueKite;

    public static bool Floats(LooseKind kind) => kind is LooseKind.CarvedTern or LooseKind.NameBoard or LooseKind.BrokenMast or LooseKind.Coconut or LooseKind.Bucket or LooseKind.Oar or LooseKind.Hook or LooseKind.MarkPole or LooseKind.Torch || HomeFinds.OfWood(kind);

    public List<Lies> Falls(IReadOnlyList<(int id, LooseKind kind)> things)
    {
        var all = new List<Lies>();
        var wreck = new List<Vector2>();
        int caught = Caught(things);
        foreach (var (id, kind) in things)
        {
            if (id == caught) all.Add(OnTheLimb(id, kind));
            else if (kind == LooseKind.Hat && Far(id, kind) is { } far) all.Add(far);
            else if (Floats(kind) && U(id, 1) > 0.45f && AtTheLine(id, kind) is { } line) all.Add(line);
            else if ((Light(kind) || Floats(kind) && U(id, 1) > 0.2f) && Blown(id, kind) is { } blown) all.Add(blown);
            else all.Add(InTheWreck(id, kind, wreck));
        }
        return all;
    }

    static int Caught(IReadOnlyList<(int id, LooseKind kind)> things)
    {
        int best = -1, least = int.MaxValue;
        foreach (var (id, kind) in things)
        {
            int worth = kind == LooseKind.Hat ? int.MaxValue : WallRests.WayOf(kind) == ShelfWay.Hangs ? 0 : Light(kind) ? 1 : kind == LooseKind.CarvedTern ? 2 : int.MaxValue;
            if (worth < least) (best, least) = (id, worth);
        }
        return best;
    }

    Lies On(int id, LooseKind kind, Fell fell, Vector2 p, float turn)
    {
        var size = WallRests.SizeOf(kind);
        var way = HomeVillageSite.Compass(turn) * (size.z * 0.5f);
        float a = High(p - way), b = High(p + way), slope = Mathf.Atan2(b - a, size.z) * Mathf.Rad2Deg;
        float tips = kind == LooseKind.Hat ? 11f : 0f;
        return new Lies(id, fell, new Vector3(p.x, Mathf.Max((a + b) * 0.5f, High(p)) + size.y * 0.5f + (kind == LooseKind.Hat ? 0.025f : 0f), p.y), Quaternion.Euler(-slope, turn, 0f) * Quaternion.Euler(0f, 0f, tips));
    }

    Vector2? Room(Vector2 p, float turn, LooseKind kind, float within, int id)
    {
        var size = WallRests.SizeOf(kind);
        return after.Room(p, turn, Mathf.Max(size.z, Rooms * 2f), Mathf.Max(size.x * 0.5f, Rooms), within, id) is { } at && High(at) > DryAt ? at : null;
    }

    Lies? Blown(int id, LooseKind kind)
    {
        var across = new Vector2(blows.y, -blows.x);
        float turn = 360f * U(id, 2);
        var from = wall.Flat(0f, 0.3f);
        for (int k = 0; k < 5; k++)
            if (Room(from + blows * (Mathf.Lerp(BlownFrom, BlownTo, U(id, 3 + k))) + across * (18f * (U(id, 9 + k) - 0.5f)), turn, kind, 3f, id) is { } at) return On(id, kind, Fell.DownTheWind, at, turn);
        return null;
    }

    Lies? Far(int id, LooseKind kind)
    {
        var across = new Vector2(blows.y, -blows.x);
        var from = wall.Flat(0f, 0.3f);
        for (float far = FarFrom; far > FarTo; far -= 3f)
            foreach (float aside in new[] { 0f, 9f, -9f, 20f, -20f })
                if (Room(from + blows * far + across * (aside * (U(id, 21) < 0.5f ? 1f : -1f)), 40f, kind, 2f, id) is { } at && High(at) > HomeVillageRuin.SeaReach) return On(id, kind, Fell.FarOff, at, 360f * U(id, 22));
        return Blown(id, kind);
    }

    Lies? AtTheLine(int id, LooseKind kind)
    {
        var line = after.SeasLine;
        var here = new List<(Vector2 at, float turn)>();
        foreach (var l in line)
            if ((l.at - wall.Flat(0f, 0f)).magnitude < 34f) here.Add(l);
        if (here.Count == 0) return null;
        for (int k = 0; k < 6; k++)
        {
            var (p, along) = here[(int)(U(id, 31 + k) * here.Count * 0.999f)];
            float turn = along + 40f * (U(id, 41 + k) - 0.5f);
            if (Room(p, turn, kind, 2.5f, id) is { } at) return On(id, kind, Fell.AtTheSeasLine, at, turn);
        }
        return null;
    }

    Lies InTheWreck(int id, LooseKind kind, List<Vector2> there)
    {
        var size = WallRests.SizeOf(kind);
        float best = -1f;
        Vector2 at = wall.Flat(0f, 1f);
        for (int k = 0; k < 40; k++)
        {
            var p = wall.Flat(Mathf.Lerp(-1.75f, 1.75f, U(id, 51 + k)), Mathf.Lerp(0.72f, 1.75f, U(id, 101 + k)));
            float least = 9f;
            foreach (var o in there) least = Mathf.Min(least, (o - p).magnitude);
            if (least > best) (best, at) = (least, p);
            if (least > Mathf.Max(size.x, size.z) + 0.2f) break;
        }
        there.Add(at);
        return On(id, kind, Fell.InTheWreck, at, 360f * U(id, 49));
    }

    Vector3 LimbAt(float t)
    {
        Vector2 near = limbFoot + limbWay * 0.85f, far = limbFoot + limbWay * LimbLong;
        var from = new Vector3(near.x, High(near) + LimbHigh, near.y);
        var to = new Vector3(far.x, High(far) + 0.08f, far.y);
        return Vector3.Lerp(from, to, t) + Vector3.up * (0.3f * t * (1f - t));
    }

    const int Twigs = 9, Holds = 2;

    (Vector3 from, Vector3 to) Twig(int k)
    {
        var from = LimbAt(k == Holds ? CaughtAt : 0.16f + 0.095f * k);
        var side = new Vector3(limbWay.y, 0f, -limbWay.x);
        float s = k % 2 == 0 ? 1f : -1f;
        return (from, from + side * (s * (k == Holds ? 0.75f : 0.45f + 0.4f * U(k, 61))) + new Vector3(limbWay.x, 0f, limbWay.y) * (k == Holds ? 0.3f : 0.4f) + Vector3.up * (k == Holds ? 0.3f : 0.12f - 0.05f * k));
    }

    Lies OnTheLimb(int id, LooseKind kind)
    {
        var (from, to) = Twig(Holds);
        var fork = Vector3.Lerp(from, to, 0.62f);
        var size = WallRests.SizeOf(kind);
        bool hangs = WallRests.WayOf(kind) == ShelfWay.Hangs;
        var turn = Quaternion.Euler(0f, Mathf.Atan2(limbWay.x, limbWay.y) * Mathf.Rad2Deg, 0f);
        return hangs ? new Lies(id, Fell.OnTheLimb, fork + turn * new Vector3(0f, 0.05f - size.z * 0.5f, 0.05f), turn * Quaternion.Euler(0f, 0f, 11f) * Quaternion.LookRotation(Vector3.up, Vector3.forward))
            : new Lies(id, Fell.OnTheLimb, fork + Vector3.up * (0.05f + size.y * 0.5f), turn * Quaternion.Euler(0f, 0f, 8f));
    }

    public (KitRecipe recipe, Vector3 corner, float turn) Limb()
    {
        var r = KitRecipe.Made("plain", "a limb of the flame tree, broken down", 0f, 0f);
        r.Begin(KitPart.Post, CityLooks.TreeBark);
        var foot = new Vector3(limbFoot.x, High(limbFoot), limbFoot.y);
        const int parts = 7;
        for (int k = 0; k < parts; k++) HomeParts.Bar(r, CityLooks.TreeBark, LimbAt((float)k / parts) - foot, LimbAt((k + 1f) / parts) - foot, Mathf.Lerp(0.24f, 0.1f, (float)k / parts));
        var g = new Grown(r);
        for (int k = 0; k < Twigs; k++)
        {
            var (from, to) = Twig(k);
            (from, to) = (from - foot, to - foot);
            HomeParts.Bar(r, CityLooks.TreeBark, from, to, 0.065f);
            if (k == Holds) continue;
            for (int i = 0; i < 26; i++)
            {
                float a = 360f * U(k * 40 + i, 62), down = U(k * 40 + i, 63);
                var way = (Quaternion.Euler(0f, a, 0f) * Vector3.forward + Vector3.down * (0.15f + 0.9f * down)).normalized;
                HomeParts.Blade(g, i % 4 == 0 ? CityLooks.LeafLight : i % 3 == 0 ? CityLooks.LeafDeep : CityLooks.Leaf, Vector3.Lerp(from, to, 0.45f + 0.55f * U(k * 40 + i, 64)), way, 0.22f + 0.2f * U(k * 40 + i, 65), 0.05f, 0.06f);
            }
            for (int i = 0; i < 5; i++) r.Add(SolidShape.Dome, i % 2 == 0 ? CityLooks.FlameDeep : CityLooks.FlameGold, Vector3.Lerp(from, to, 0.7f + 0.3f * U(k * 9 + i, 66)) + new Vector3(0.14f * (U(k * 9 + i, 67) - 0.5f), 0.02f - 0.1f * U(k * 9 + i, 68), 0.14f * (U(k * 9 + i, 69) - 0.5f)), Vector3.one * 0.07f, Quaternion.Euler(70f * i, 40f * k, 0f));
        }
        return (r, foot, 0f);
    }

    public KitRecipe Wreck()
    {
        var r = KitRecipe.Made("plain", Name, 0f, 0f);
        r.Begin(KitPart.Post, CityLooks.Drift);
        float half = WallRests.Half + 0.06f, front = WallRests.PostsOut, back = -0.09f;
        Vector3 On(float x, float z, float up = 0f) => new(x, High(wall.Flat(x, z)) - wall.foot.y + up, z);
        var b = own;
        HomeParts.Bar(r, CityLooks.TreeBark, On(-half, back, -0.35f), On(-half, back) + b * 0.75f + Vector3.up * 2.15f, ShelfAtHome.PostThick);
        HomeParts.Bar(r, CityLooks.TreeBark, On(0f, back, -0.35f), On(0f, back) + b * 0.22f + Vector3.up * 1.05f, ShelfAtHome.PostThick * 0.9f);
        for (int k = 0; k < 3; k++) HomeParts.Bar(r, CityLooks.FreshPlank, On(0f, back) + b * 0.2f + Vector3.up, On(0.03f * (k - 1), back) + b * 0.27f + Vector3.up * (1.16f + 0.07f * k), 0.04f, SolidShape.Cone);
        HomeParts.Bar(r, CityLooks.TreeBark, On(half, back, -0.3f), On(half, back) + b * 0.1f + Vector3.up * 0.45f, ShelfAtHome.PostThick);
        HomeParts.Bar(r, CityLooks.TreeBark, On(-half, front, -0.35f), On(-half, front) + b * 0.5f + Vector3.up * 1.75f, ShelfAtHome.PostThick);
        HomeParts.Bar(r, CityLooks.TreeBark, On(half + b.x * 0.4f, front + b.z * 0.4f, 0.07f), On(half + b.x * 2.4f - 0.3f, front + b.z * 2.4f, 0.07f), ShelfAtHome.PostThick);
        foreach (float z in new[] { 0.095f, 0.275f }) HomeParts.Slat(r, CityLooks.Drift, On(-half, z) + Vector3.up * (WallRests.Boards[1] - 0.05f) + b * 0.25f, On(WallRests.Half - 0.5f, z + 0.35f, 0.05f), 0.172f, WallRests.Thick, Vector3.up);
        void Lying(string look, int k, float length, float wide, float thick, float from, float to)
        {
            float far = Mathf.Lerp(from, to, U(k, 71)), a = 360f * U(k, 72), x = Mathf.Lerp(-1.5f, 1.5f, U(k, 73)) + b.x * far, z = 0.4f + b.z * far + 0.6f * (U(k, 74) - 0.5f);
            var way = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad)) * (length * 0.5f);
            HomeParts.Slat(r, look, On(x - way.x, z - way.y, thick * 0.5f + 0.015f * (k % 4)), On(x + way.x, z + way.y, thick * 0.5f + 0.02f + 0.015f * (k % 3)), wide, thick, Vector3.up);
        }
        for (int k = 0; k < 3; k++) Lying(k == 1 ? CityLooks.HullBleached : CityLooks.Drift, k, 3.4f - 0.9f * (k % 2), 0.172f, WallRests.Thick, 0.6f, 2.6f);
        for (int k = 3; k < 8; k++) Lying(k == 5 ? CityLooks.Drift : CityLooks.HullBleached, k, 1.3f + 1.6f * U(k, 75), 0.235f, 0.03f, 0.2f, 4.2f);
        for (int k = 0; k < 2; k++)
        {
            float up = 0.45f + 0.27f * k;
            HomeParts.Slat(r, CityLooks.HullBleached, On(-half - 0.05f, -0.03f) + b * (0.35f * up) + Vector3.up * up, On(-0.05f - 0.5f * k, -0.03f) + b * (0.2f * up) + Vector3.up * (up - 0.08f * k), 0.235f, 0.03f, Vector3.back);
        }
        Vector3 pegA = On(-1.5f, 1.45f, 0.05f), pegB = On(0.55f, 1.95f, 0.05f), pegWay = (pegB - pegA).normalized;
        HomeParts.Slat(r, CityLooks.DarkWood, pegA, pegB, 0.09f, 0.03f, Vector3.up);
        for (int k = 0; k < 7; k++) HomeParts.Bar(r, CityLooks.HullBleached, Vector3.Lerp(pegA, pegB, (k + 0.5f) / 7f), Vector3.Lerp(pegA, pegB, (k + 0.5f) / 7f) + Vector3.up * 0.12f + pegWay * 0.03f, 0.026f);
        Roof(r, b, On);
        return r;
    }

    void Roof(KitRecipe r, Vector3 b, System.Func<float, float, float, Vector3> on)
    {
        var middle = b * 4.6f + new Vector3(0.5f, 0f, 0.4f);
        float turn = 24f + 30f * U(1, 81);
        var across = Quaternion.Euler(0f, turn, 0f) * Vector3.right;
        var along = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
        const int bundles = 31;
        for (int c = 0; c < 3; c++)
            for (int k = 0; k < bundles; k++)
            {
                int own_ = c * 40 + k;
                float x = (k - bundles * 0.5f + 0.5f * (U(own_, 81) - 0.5f)) * 0.095f, from = -0.95f + 0.55f * c - 0.12f * U(own_, 82), to = from + 0.78f + 0.2f * U(own_, 83), lift = 0.1f + 0.05f * Mathf.Sin(k * 0.35f + c);
                if (U(own_, 91) < 0.1f) continue;
                Vector3 a = middle + across * x + along * from, d = middle + across * (x + 0.36f * (U(own_, 92) - 0.5f)) + along * to;
                HomeParts.Bar(r, U(own_, 84) < 0.35f ? CityLooks.HomeThatch : CityLooks.HomeStraw, on(a.x, a.z, 0.05f + lift + 0.1f * c), on(d.x, d.z, 0.02f + lift + 0.1f * c + 0.16f * (to + 0.9f)), 0.075f + 0.045f * U(own_, 85));
            }
        foreach (float z in new[] { -0.4f, 0.35f })
        {
            Vector3 a = middle - across * 1.5f + along * z, c = middle + across * 1.55f + along * z;
            HomeParts.Bar(r, CityLooks.Drift, on(a.x, a.z, 0.12f + 0.2f * (z + 0.4f)), on(c.x, c.z, 0.13f + 0.2f * (z + 0.4f)), 0.07f);
        }
        for (int k = 0; k < 26; k++)
        {
            float far = Mathf.Lerp(0.5f, 7f, U(k, 86)), a = 360f * U(k, 88);
            var p = b * far + new Vector3(3.4f * (U(k, 87) - 0.5f), 0f, 0.4f + 2.6f * (U(k, 89) - 0.5f));
            var way = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * (0.22f + 0.2f * U(k, 90));
            HomeParts.Bar(r, k % 3 == 0 ? CityLooks.HomeThatch : CityLooks.HomeStraw, on(p.x - way.x, p.z - way.z, 0.03f), on(p.x + way.x, p.z + way.z, 0.045f), 0.05f);
        }
    }

    public List<PlaceSolids.Box> Solids()
    {
        var all = new List<PlaceSolids.Box>();
        foreach (float z in new[] { -0.09f, WallRests.PostsOut }) all.Add(new PlaceSolids.Box("The crew's wall, a post that stands, solid", wall.World(new Vector3(-WallRests.Half - 0.06f, 0.8f, z) + own * 0.25f), new Vector3(0.2f, 1.7f, 0.2f), wall.Turn));
        all.Add(new PlaceSolids.Box("The crew's wall, a post snapped, solid", wall.World(new Vector3(0f, 0.5f, -0.09f) + own * 0.1f), new Vector3(0.18f, 1.1f, 0.18f), wall.Turn));
        return all;
    }
}
