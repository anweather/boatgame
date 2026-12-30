using System.Collections.Generic;
using UnityEngine;

// The day of each of the home village's animals (#99), laid from the people's day and the sky's signs by the hour: the ground they may go on, the dog's following and begging, the hens' yard and their chases, the cock's wrong hours, the pig's bowls, the cat's roofs by the sun and the goats' ropes.
public sealed partial class VillageBeasts
{
    const int Shares = 5;
    const float Knee = 0.55f, Trodden = 0.17f, PersonRoom = 0.45f, DockU = 0.36f, DockV = 43.4f, EndU = -1.5f, EndV = 54.35f, CatV = 0.5f, CrownWide = 13.5f, CrownHigh = 5.5f, Thatch = 0.12f;

    static readonly HomePieceKind[] walkedOver = { HomePieceKind.Dock, HomePieceKind.DockHead, HomePieceKind.Landing, HomePieceKind.WalkInHut, HomePieceKind.CanoeYard, HomePieceKind.CanoeLaunch, HomePieceKind.Shelter };

    static readonly HashSet<string> leaves = new() { "wall feet", "taro garden", "bananas", "flame tree" };

    void Grounds()
    {
        float Up(Vector2 p) => HomeVillageAlive.Ground(plan, p);
        bool Closed(Vector2 p, float bare, bool low)
        {
            var l = plan.site.Local(p);
            float v = l.y - plan.site.Local(plan.site.dockFrom).y, half = v > plan.site.dockLength ? HomeVillageSite.HeadHalfWide : HomeVillageSite.DockWide * 0.5f;
            bool dock = v > -0.4f && v < plan.site.dockLength + HomeVillageSite.HeadLong - 0.25f && Mathf.Abs(l.x) < half - 0.22f;
            if (!dock && (bare < 0.35f || v > -0.6f && v < plan.site.dockLength + HomeVillageSite.HeadLong + 0.3f && Mathf.Abs(l.x) < half + 0.35f && bare < HomeVillageSite.DeckUp - 0.12f)) return true;
            foreach (var h in plan.huts)
            {
                if (h.form == HomeForm.Shed && h.Outside(p) < 0.1f) return true;
                float off = h.Outside(p);
                if (off > 0.35f) continue;
                if (!low || h.raise != HomeRaise.Stilts) return true;
                if (off < 0.35f && h.UnderFloor(p, plan.Ground) < 0.62f) return true;
                foreach (var post in h.posts)
                    if ((post - p).magnitude < 0.36f) return true;
                if (HomeWay.Segment(p, h.Door, h.stepFoot) < 0.85f) return true;
            }
            foreach (var piece in plan.pieces)
                if (System.Array.IndexOf(walkedOver, piece.kind) < 0 && piece.Outside(p) < (piece.kind == HomePieceKind.Fire ? 0.55f : 0.16f)) return true;
            foreach (var s in plan.shore)
                if (s.Outside(p) < 0.25f) return true;
            return (l - HomeVillageWorks.Tree).magnitude < 1.7f || (l - HomeVillageWorks.Cook).magnitude < 1.05f || (l - HomeVillageWorks.SpringAt).magnitude < 1.45f;
        }
        float farOut = Mathf.Max(58f, plan.site.Local(plan.site.dockFrom).y + plan.site.dockLength + HomeVillageSite.HeadLong + 1f);
        Vector2 a = At(-34f, -34f), b = At(-34f, farOut), c = At(34f, -34f), d = At(34f, farOut);
        Vector2 lo = Vector2.Min(Vector2.Min(a, b), Vector2.Min(c, d)), hi = Vector2.Max(Vector2.Max(a, b), Vector2.Max(c, d));
        (big, small) = YardGround.OfOneGround(lo, hi, Up, plan.Ground, (p, bare) => HomeVillageAlive.Ground(plan, p, bare), Closed);
        foreach (var (recipe, corner, turn) in HomeVillageWorks.Of(plan))
        {
            if (leaves.Contains(recipe.type)) continue;
            var way = Quaternion.Euler(0f, turn, 0f);
            foreach (var s in recipe.near) Stands(corner + way * s.at, s.size, way * s.turn);
        }
        if (alive.wallAt is { } wall)
            foreach (var box in ShelfAtHome.Solids(wall))
                if (!box.overhead) Stands(box.middle, box.size, box.turn);
        foreach (var p in alive.life.people)
            foreach (var s in p.stays)
                if (!s.Walks && !s.post.Rings)
                {
                    big.Shut(new Vector2(s.post.at.x, s.post.at.z), PersonRoom);
                    small.Shut(new Vector2(s.post.at.x, s.post.at.z), PersonRoom - 0.1f);
                }
    }

    void Stands(Vector3 at, Vector3 size, Quaternion turn)
    {
        var flat = new Vector2(at.x, at.z);
        float reach = size.magnitude * 0.5f, ground = HomeVillageAlive.Ground(plan, flat);
        if (reach < 0.05f || reach > 12f || at.y - reach > ground + Knee + 1.2f || at.y + reach < ground - 1.5f) return;
        Vector3 a = turn * new Vector3(size.x, 0f, 0f), b = turn * new Vector3(0f, size.y, 0f), c = turn * new Vector3(0f, 0f, size.z);
        if (at.y + 0.5f * (Mathf.Abs(a.y) + Mathf.Abs(b.y) + Mathf.Abs(c.y)) < ground + Trodden) return;
        var back = Quaternion.Inverse(turn);
        int n = Mathf.CeilToInt(reach / YardGround.Cell);
        for (int j = -n; j <= n; j++)
            for (int i = -n; i <= n; i++)
            {
                var p = flat + new Vector2(i, j) * YardGround.Cell;
                float g = HomeVillageAlive.Ground(plan, p);
                foreach (float up in new[] { 0.12f, 0.3f, Knee })
                {
                    var l = back * (new Vector3(p.x, g + up, p.y) - at);
                    if (Mathf.Abs(l.x) > Mathf.Abs(size.x) * 0.5f + 0.14f || Mathf.Abs(l.y) > Mathf.Abs(size.y) * 0.5f + 0.04f || Mathf.Abs(l.z) > Mathf.Abs(size.z) * 0.5f + 0.14f) continue;
                    big.Shut(p, 0.12f);
                    if (up < Knee) small.Shut(p, 0.05f);
                }
            }
    }

    float Toward(Vector2 from, Vector2 to) => Mathf.Atan2(to.x - from.x, to.y - from.y);

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    public readonly List<(float from, float to)> docks = new();

    Beast Dog()
    {
        var house = plan.huts[HomeVillageData.FisherPair];
        var night = big.Nearest(house.Door + house.Front * 0.75f + house.Across * 1.35f);
        var b = Add(AshoreKind.Dog, "the old yellow dog", "Rar and Niloth, the two young fishers", big, big.On(night), Toward(night, night + house.Front));
        b.shy = 0.6f;
        float liesAt = HomePosts.AlongTheDock(plan.site, DockV);
        dogLies = big.On(At(DockU, liesAt));
        dogEnd = big.On(big.Nearest(At(EndU, HomePosts.AlongTheDock(plan.site, EndV))));
        var d = b.day;
        float across = (plan.site.Facing + 90f) * Mathf.Deg2Rad, rises = BeastMoves.Rises(b.kind);
        LiveStay goes = null;
        foreach (var s in Who(HomeCast.Rar).stays)
            if (goes == null && s.Walks && plan.site.Local(Flat(s.path[s.path.Length - 1])).y > liesAt && s.from < Clock(9f)) goes = s;
        float evening = Clock(17.15f);
        if (goes != null)
        {
            d.Until(goes.from + 1.2f, BeastDoes.Sleep, null, "asleep at the young fishers' door", AshoreShapes.Curled);
            var path = new List<Vector3>();
            foreach (var p in goes.path)
                if (plan.site.Local(Flat(p)).y < liesAt - 1.2f && (path.Count > 0 || (p - d.Place).magnitude > 1f)) path.Add(big.On(big.Nearest(Flat(p), 1.2f)));
            path.Add(dogLies);
            path = RoundWhatIsShut(d.Place, path);
            d.Along(path, Mathf.Clamp(goes.Pace, 0.9f, 1.45f), why: "down to the canoes behind Rar and Niloth");
            while (d.Clock < evening - 30f)
            {
                float wet = evening, shade = UnderTheWallFrom(d.Clock);
                for (float t = d.Clock; t < evening; t += 5f)
                    if (alive.WetAt(alive.HourAt(t)))
                    {
                        wet = t;
                        break;
                    }
                bool toTheWall = shade < wet;
                wet = Mathf.Min(wet, shade);
                if (wet > d.Clock + rises + BeastMoves.LiesDown(b.kind))
                {
                    docks.Add((d.Clock, wet));
                    OnTheBoards(d, wet, across);
                }
                if (wet >= evening) break;
                if (toTheWall && UnderTheWall(d)) continue;
                float dry = wet;
                while (dry < evening && alive.WetAt(alive.HourAt(dry))) dry += 5f;
                d.Go(night, 1.5f, why: "home out of the rain");
                d.Until(Mathf.Max(dry, d.Clock + 14f), BeastDoes.Sleep, Toward(night, night + house.Front), "at the door out of the rain", AshoreShapes.Curled);
                if (dry < evening - 60f) d.Go(Flat(dogLies), DogPace, why: "back to the dock");
                else break;
            }
        }
        Evening(d, night, Toward(night, night + house.Front), evening);
        return b;
    }

    public const float WallFrom = 11.4f, WallTo = 14.8f;
    bool atTheWall;

    float UnderTheWallFrom(float clock) => alive.wallAt != null && !atTheWall && alive.wallFrom is { } from && from < Clock(WallFrom) && clock < Clock(WallTo) - 60f ? Mathf.Max(clock, Clock(WallFrom)) : float.PositiveInfinity;

    bool UnderTheWall(BeastDay d)
    {
        atTheWall = true;
        var wall = alive.wallAt.Value;
        var lies = big.Nearest(ShelfAtHome.DogLies(wall), 0.6f);
        if ((lies - ShelfAtHome.DogLies(wall)).magnitude > 0.5f || !d.Go(lies, DogPace, why: "up to the crew's wall, for its shade")) return false;
        float to = Clock(WallTo);
        for (float t = d.Clock; t < to; t += 5f)
            if (alive.WetAt(alive.HourAt(t))) to = t;
        d.Until(Mathf.Max(to, d.Clock + 20f), BeastDoes.Sleep, (wall.turn + 90f) * Mathf.Deg2Rad, "under the crew's wall", AshoreShapes.FlatOut);
        d.Go(Flat(dogLies), DogPace, why: "back to the dock");
        return true;
    }

    const float Brushes = 0.2f;
    const int CutOff = 6;

    bool Shut(Vector2 from, Vector2 to)
    {
        int parts = Mathf.CeilToInt((to - from).magnitude / YardGround.Cell);
        for (int k = 1; k < parts; k++)
            if (Vector2.Lerp(from, to, k / (float)parts) is var p && (big.Nearest(p) - p).magnitude > Brushes) return true;
        return false;
    }

    List<Vector3> RoundWhatIsShut(Vector3 from, List<Vector3> path)
    {
        var round = new List<Vector3>();
        var last = from;
        foreach (var p in path)
        {
            bool shut = Shut(Flat(last), Flat(p));
            var way = shut ? big.Way(Flat(last), Flat(p)) : null;
            int kept = round.Count;
            while (shut && way == null && kept > 1 && round.Count - kept < CutOff) way = big.Way(Flat(round[--kept - 1]), Flat(p));
            if (way == null) round.Add(p);
            else
            {
                round.RemoveRange(kept, round.Count - kept);
                round.AddRange(BeastDay.Laid(big, way));
            }
            last = p;
        }
        return round;
    }

    public static int LiesBy(float skyHour) => skyHour switch
    {
        < 7.6f => AshoreShapes.Curled,
        < 11.4f => AshoreShapes.OnAHip,
        < 14.8f => AshoreShapes.FlatOut,
        < 16.2f => -AshoreShapes.OnAHip,
        _ => AshoreShapes.Sphinx,
    };

    void OnTheBoards(BeastDay d, float till, float faces)
    {
        const string why = "on the dock, where everybody must step over him";
        float turns = BeastMoves.Rises(AshoreKind.Dog) + BeastMoves.LiesDown(AshoreKind.Dog);
        foreach (float h in new[] { 7.6f, 11.4f, 14.8f, 16.2f })
        {
            float at = Clock(h);
            if (at < d.Clock + turns + 20f || at > till - turns - 26f) continue;
            d.Until(at, BeastDoes.Sleep, faces, why, LiesBy(h - 0.05f));
            d.For(6.5f, BeastDoes.Scratch, faces, why);
        }
        d.Until(till, BeastDoes.Sleep, faces, why, LiesBy(alive.HourAt(d.Clock) + 0.05f));
    }

    public bool InSun(Vector3 at, float skyHour)
    {
        var sun = Sky.SunDirection(skyHour, Sky.DefaultLatitude);
        if (sun.y < 0.03f || Shade(at, skyHour) < 1f) return false;
        for (float d = 0.4f; d < 34f; d += 0.35f)
        {
            var p = at + sun * d;
            foreach (var h in plan.huts)
            {
                float top = HomeVillageKit.WallTop(h) + 0.3f, half = h.deep * 0.5f, off = h.Outside(Flat(p));
                if (off < 0.6f && p.y > h.floor && p.y < h.floor + top + Mathf.Clamp(-off, 0f, half) * 0.9f) return false;
            }
        }
        return true;
    }

    Vector2 Gap(Vector2 wish, float t, float within)
    {
        var best = wish;
        float most = float.MinValue;
        for (int k = 0; k < 60; k++)
        {
            var p = wish + HomeVillageSite.Compass(k * 137.5f) * (within * Mathf.Sqrt(k / 60f));
            if (!big.Free(p)) continue;
            float room = 1.3f;
            foreach (var one in alive.life.people)
                if (one.StayAt(t) is { Walks: false } s) room = Mathf.Min(room, (Flat(s.post.at) - p).magnitude);
            float good = room * 2.5f - (p - wish).magnitude;
            if (good <= most) continue;
            most = good;
            best = p;
        }
        return best;
    }

    void Evening(BeastDay d, Vector2 night, float faces, float evening)
    {
        float from = Clock(18.25f), till = Clock(20f);
        d.Until(evening, BeastDoes.Sleep);
        var there = new List<int>();
        foreach (var p in alive.life.people)
            if (p.StayAt(from) is { Walks: false, post: { place: "fire", Rings: false } post } && p.StayAt(till - 5f) is { Walks: false } && post.posture is Posture.Seat or Posture.Floor) there.Add(p.index);
        if (there.Count >= 3)
        {
            d.Go(big.Nearest(At(-3.4f, 3f)), DogPace, why: "up to the fire");
            if (d.Clock < from) d.Until(from, BeastDoes.Sit, Toward(d.Flat, middle), "waiting for them to sit");
            int many = Mathf.Min(there.Count, 3 + (int)(U(0, 11) * 1.99f));
            for (int k = 0; k < many; k++)
            {
                int pick = k + (int)(U(k, 12) * (there.Count - k) * 0.999f);
                (there[k], there[pick]) = (there[pick], there[k]);
                var post = Who(there[k]).StayAt(from).post;
                var ahead = new Vector2(post.heading.x, post.heading.y).normalized;
                var spot = Gap(Flat(post.at) + ahead * 1.05f, d.Clock + 3f, 0.7f);
                d.Go(spot, 0.8f, why: "to " + Who(there[k]).name);
                float asks = d.Clock;
                d.For(k + 1 < many ? 8f + 5f * U(k, 13) : 10f, BeastDoes.Beg, Toward(d.Flat, Flat(post.at)), "asking " + Who(there[k]).name);
                begs.Add((asks, d.Clock + (k + 1 < many ? 0f : 6f), there[k]));
            }
            headGiven = d.Clock + 0.4f;
            d.For(9f, BeastDoes.Eat, null, "the fish's head");
            d.Go(Gap(big.Nearest(At(-5.2f, 5.3f)), d.Clock + 8f, 2.2f), 0.8f, why: "to lie by his own people");
            var his = Who(HomeCast.Rar);
            float home = d.Clock + 14f;
            foreach (var s in his.stays)
                if (s.Walks && s.from > d.Clock) { home = Mathf.Max(home, s.from + 1.5f); break; }
            d.Until(Mathf.Min(home, Clock(21.5f)), BeastDoes.Lie, Toward(d.Flat, middle), "by the fire", AshoreShapes.OnAHip);
        }
        d.Go(night, DogPace, why: "home behind them");
        d.Until(24f * hour, BeastDoes.Sleep, faces, "asleep at the young fishers' door", AshoreShapes.Curled);
    }

    sealed class Yard
    {
        public HomeHut house;
        public Vector2 about;
        public float round;
        public List<Vector2> spots, under;
        public int beneath;
        public Vector3[] pole;
        public Vector2 off;
    }

    Yard YardOf(int hut, Vector2 about, float round, int holds)
    {
        var h = plan.huts[hut];
        var (pole, off) = Pole(h, holds);
        var yard = new Yard
        {
            pole = pole, off = off,
            house = h, about = about, round = round,
            spots = small.Spots(about, round, 40, plan.site.seed + hut, p => h.Outside(p) > 0.5f && !plan.ways.Exists(w => w.Distance(p) < 0.25f)),
            under = small.Spots(h.at, Mathf.Max(h.wide, h.deep) * 0.5f, 14, plan.site.seed + hut + 50, p => h.Outside(p) < -0.35f),
        };
        yard.beneath = yard.under.Count;
        if (yard.beneath < holds)
        {
            var byTheWall = small.Spots(h.at, Mathf.Max(h.wide, h.deep) * 0.75f, 40, plan.site.seed + hut + 90, p => h.Outside(p) is > 0.2f and < UnderTheEaves);
            var nearest = new List<Vector2>(yard.spots);
            nearest.Sort((a, b) => h.Outside(a).CompareTo(h.Outside(b)));
            byTheWall.AddRange(nearest);
            foreach (var p in byTheWall)
                if (yard.under.Count < holds && !yard.under.Exists(o => (o - p).magnitude < HenWide)) yard.under.Add(p);
        }
        return yard;
    }

    public const int PoleHolds = 5;
    const float PoleUp = 0.42f, HenWide = 0.31f, UnderTheEaves = 0.9f;

    public readonly List<Vector3[]> poles = new();

    (Vector3[], Vector2) Pole(HomeHut h, int holds)
    {
        foreach (var way in new[] { h.Front, h.Across, -h.Across, -h.Front })
            for (int k = 0; k < 24; k++)
            {
                var along = new Vector2(way.y, -way.x);
                var mid = h.at + way * (h.wide + h.deep) * 0.25f + along * (0.4f * ((k + 1) / 2) * (k % 2 == 0 ? 1f : -1f));
                for (int s = 0; s < 40 && h.Outside(mid) < 0.75f; s++) mid += way * 0.1f;
                var pole = new Vector3[holds];
                bool fits = true;
                for (int s = 0; s < holds && fits; s++)
                {
                    var p = mid + along * (HenWide * (s - (holds - 1) * 0.5f));
                    fits = small.Free(p) && small.Free(p + way * 0.45f) && h.Outside(p) is > 0.5f and < 1.5f && !plan.ways.Exists(w => w.Distance(p) < 0.7f) && (h.stepFoot - p).magnitude > 1f;
                    pole[s] = new Vector3(p.x, small.height(p) + PoleUp, p.y);
                }
                if (!fits || Mathf.Abs(pole[0].y - pole[holds - 1].y) > 0.35f) continue;
                for (int s = 0; s < holds; s++) pole[s].y = Mathf.Lerp(pole[0].y, pole[holds - 1].y, s / (holds - 1f));
                poles.Add(pole);
                return (pole, way * 0.45f);
            }
        return (null, default);
    }

    const string LongHouse = "Moralik and Sano, the fishers of the long house";

    void Flock()
    {
        var moved = HomePosts.MovedBy(plan, HomeVillageData.Boatwright);
        Yard lane = apart.Try("the fishers' hen yard", () => YardOf(HomeVillageData.FisherFamily, At(-18.6f, 6f), 4.6f, PoleHolds)), yard = apart.Try("the boatwrights' hen yard", () => YardOf(HomeVillageData.Boatwright, At(17f + moved.x, 22.8f + moved.y), 4.6f, 3));
        if (lane != null) Hens(lane, 4, LongHouse, HomeCast.Sugon);
        if (yard != null) Hens(yard, 3, "Sukir and Loth, the boatwrights", HomeCast.Kemu);
        if (lane != null) Alone("the cock", () => cock = Cock(lane));
        if (cock == null) crows.Clear();
    }

    Beast Cock(Yard lane)
    {
        var night = lane.under[lane.under.Count - 1];
        var b = Add(AshoreKind.Cock, "the cock", LongHouse, small, NightOf(lane, PoleHolds - 1, night), Outward(lane));
        b.shy = 1.5f;
        b.quick = 2.6f;
        foreach (float h in new[] { 2.6f, 3.5f, 4.3f, 9.3f, 11.2f, 14.4f, 16.3f, 20.8f }) crows.Add(Clock(h + 0.5f * U((int)(h * 10f), 21)));
        Pecked(b, lane, 74, Clock(6.9f), Clock(18.3f), night, crows, null, PoleHolds - 1);
        crows.RemoveAll(float.IsNaN);
        return b;
    }

    void Hens(Yard yard, int many, string whose, int child)
    {
        henYards.Add((yard, hens.Count, many));
        for (int k = 0; k < many; k++)
        {
            int perch = k;
            Alone($"hen {k + 1} of {whose}", () => Hen(yard, perch, many, whose, child));
        }
    }

    void Hen(Yard yard, int k, int many, string whose, int child)
    {
        var night = yard.under[k];
        int salt = child * 16 + k;
        var b = Add(AshoreKind.Hen, "a hen", whose, small, NightOf(yard, k, night), Outward(yard) + Turned(k));
        b.size = 0.9f + 0.18f * Kept(salt, 5);
        b.shy = 1.7f;
        b.quick = 2.8f;
        b.tint = (k + 0.5f + (many == 3 ? 1 : 0)) / 4f % 1f;
        hens.Add(b);
        var after = k == 0 ? Chased(child, yard) : null;
        Pecked(b, yard, salt, Clock(5.7f + 0.4f * U(salt, 22)), Clock(18.2f + 0.5f * U(salt, 23)), night, null, after, k, child);
    }

    Vector3 NightOf(Yard yard, int perch, Vector2 night) => yard.pole != null ? yard.pole[perch] : small.On(night);

    static float Turned(int perch) => perch == 1 ? Mathf.PI - 0.2f : 0.35f * Mathf.Sin(perch * 2.4f + 0.6f);

    static float Outward(Yard yard) => yard.pole != null ? Mathf.Atan2(yard.off.x, yard.off.y) : Mathf.Atan2(yard.house.Front.x, yard.house.Front.y);

    void Roost(BeastDay d, Yard yard, int perch, Vector2 night)
    {
        if (yard.pole == null)
        {
            d.Go(night, 0.8f, why: "in under the house for the night");
            return;
        }
        var foot = Flat(yard.pole[perch]) + yard.off;
        if (!d.Go(foot, 0.8f, why: "to her own place on the pole") || (d.Flat - foot).magnitude > 0.1f) return;
        d.For(1.5f + perch, BeastDoes.Stand, Outward(yard), "looking up at the pole");
        d.Along(new[] { yard.pole[perch] }, 0.9f, true, true, "up onto the pole");
    }

    List<float> Chased(int child, Yard yard)
    {
        var at = new List<float>();
        foreach (var s in Who(child).stays)
        {
            if (s.Walks || s.post.place == "fire" || s.to - s.from < 60f || s.from > Clock(17f)) continue;
            float when = s.from + (s.to - s.from) * (0.35f + 0.3f * U(child * 7 + at.Count, 24));
            if (!alive.WetAt(alive.HourAt(when)) && !RainSoon(when) && at.Count < 3) at.Add(when);
        }
        return at;
    }

    void Pecked(Beast b, Yard yard, int salt, float from, float till, Vector2 night, List<float> crow, List<float> chased, int perch, int child = -1)
    {
        var d = b.day;
        var hers = yard.spots[(int)(Kept(salt, 4) * yard.spots.Count * 0.999f)];
        int step = 0, crowed = 0, ran = 0;
        void Until(float t, BeastDoes does, string why)
        {
            while (crow != null && crowed < crow.Count && crow[crowed] < t)
            {
                if (crow[crowed] > d.Clock + 0.5f) d.Until(crow[crowed], does, null, why);
                if (crow[crowed] > d.Clock - 6f)
                {
                    crow[crowed] = d.Clock;
                    d.For(2.7f, BeastDoes.Crow, null, "wrong about the dawn");
                }
                else crow[crowed] = float.NaN;
                crowed++;
            }
            d.Until(t, does, null, why);
        }
        Until(from, BeastDoes.Settle, yard.pole != null ? "on the pole under the eaves" : "under the house");
        if (yard.pole != null) d.Along(new[] { small.On(Flat(yard.pole[perch]) + yard.off) }, 0.9f, true, true, "down off the pole");
        while (d.Clock < till)
        {
            step++;
            if (chased != null && ran < chased.Count && d.Clock > chased[ran] - 12f)
            {
                bool ran_ = false;
                for (int tried = 0; tried < 8 && !ran_; tried++) ran_ = Chase(b, yard, chased[ran], child, salt * 31 + ran * 8 + tried);
                if (!ran_) Until(d.Clock + 4f, BeastDoes.Feed, null);
                ran++;
                continue;
            }
            if (RainSoon(d.Clock))
            {
                if (yard.house.Outside(d.Flat) > -0.3f) d.Go(night, 1.1f, why: "under the house before the rain");
                Until(d.Clock + 7f + 4f * U(salt * 400 + step, 25), BeastDoes.Settle, "under the house before the rain");
                continue;
            }
            int own = salt % Shares, share = (yard.spots.Count - own + Shares - 1) / Shares;
            var to = yard.spots[own + Shares * (int)(U(salt * 400 + step, 26) * share * 0.999f)];
            float now = alive.HourAt(d.Clock);
            bool dust = now is > 11.6f and < 13.4f && U(salt * 400 + step, 28) < 0.55f;
            if (dust || U(salt * 400 + step, 30) < 0.12f) to = hers;
            if (!d.Go(to, 0.5f + 0.25f * U(salt * 400 + step, 27))) to = d.Flat;
            Until(d.Clock + (dust ? 14f : 3f) + 6f * U(salt * 400 + step, 29), dust ? BeastDoes.Settle : BeastDoes.Feed, dust ? "in the dust, in her own hollow" : "in the yard");
        }
        Roost(d, yard, perch, night);
        if (yard.pole != null) d.For(1f, BeastDoes.Settle, Outward(yard) + Turned(perch), "on the pole under the eaves");
        Until(24f * hour, BeastDoes.Settle, yard.pole != null ? "on the pole under the eaves" : "under the house");
    }

    bool Chase(Beast hen, Yard yard, float when, int child, int salt)
    {
        var kid = Who(child);
        var stay = kid.StayAt(when);
        if (stay == null || stay.Walks) return false;
        var d = hen.day;
        when = Mathf.Max(when, d.Clock + 6f);
        if (when > stay.to - 25f) return false;
        var post = Flat(stay.post.Approach);
        var at = d.Flat;
        var comes = big.Way(big.Nearest(post), big.Nearest(at));
        if (comes == null) return false;
        var runs = new List<Vector2>();
        var last = at;
        var from = post;
        for (int k = 0; k < 2; k++)
        {
            Vector2 best = default;
            float most = float.MinValue;
            foreach (var s in yard.spots)
            {
                if (!big.Free(s) || (s - last).magnitude < 2f) continue;
                float good = (s - from).magnitude - 0.4f * (s - last).magnitude + U(salt + k * 40 + yard.spots.IndexOf(s), 31);
                if (good <= most) continue;
                most = good;
                best = s;
            }
            if (most == float.MinValue) return false;
            runs.Add(best);
            from = last;
            last = best;
        }
        if (yard.beneath == 0) return false;
        var under = yard.under[salt % yard.beneath];
        var hers = new List<Vector2> { at };
        foreach (var to in new[] { runs[0], runs[1], under })
        {
            var leg = small.Way(hers[hers.Count - 1], to);
            if (leg == null) return false;
            leg.RemoveAt(0);
            hers.AddRange(leg);
        }
        var his = new List<Vector2>(comes);
        var stops = big.Nearest(under, 6f);
        foreach (var to in new[] { runs[0], runs[1], stops })
        {
            var leg = big.Way(his[his.Count - 1], to);
            if (leg == null) return false;
            leg.RemoveAt(0);
            his.AddRange(leg);
        }
        float toHer = 0f;
        for (int k = 1; k < comes.Count; k++) toHer += (comes[k] - comes[k - 1]).magnitude;
        const float pace = 2.15f;
        float leaves = when - Mathf.Max(0f, toHer - 2f) / pace;
        if (leaves < stay.from + 4f) return false;
        var chase = OnFoot(his, leaves, pace, "chasing");
        var back = big.Way(his[his.Count - 1], big.Nearest(post));
        if (back == null) return false;
        back.Add(post);
        var beat = new LivePost { at = Ground(his[his.Count - 1]), heading = (under - his[his.Count - 1]).normalized, posture = Posture.Stand, place = $"beaten by the hens {child} {salt}", acts = new[] { "getting the breath back", "hands on the hips" }, steady = 1f };
        var stands = new LiveStay { from = chase.to, to = chase.to + 7f, post = beat };
        var returns = OnFoot(back, stands.to, 1.1f, "walking");
        if (returns.to > stay.to - 4f) return false;
        var tried = new BeastDay(small, d.Place, d.Facing, when);
        tried.Along(BeastDay.Laid(small, hers), 2.75f, true);
        for (float t = leaves; t < stands.to; t += 0.1f)
        {
            float gone = Mathf.Min((t - chase.from) * chase.Pace, chase.Metres);
            int k = 1;
            while (k < chase.along.Length - 1 && chase.along[k] < gone) k++;
            var his_ = Vector3.Lerp(chase.path[k - 1], chase.path[k], (gone - chase.along[k - 1]) / Mathf.Max(1e-4f, chase.along[k] - chase.along[k - 1]));
            var hers_ = t < when ? d.Place : t < tried.Clock ? tried.At(t).at : tried.Place;
            if ((Flat(his_) - Flat(hers_)).magnitude < 0.6f) return false;
        }
        d.Until(when, BeastDoes.Feed, null, "in the yard");
        d.Along(BeastDay.Laid(small, hers), 2.75f, true, why: "chased, and winning");
        d.For(9f, BeastDoes.Settle, null, "under the house, where he cannot come");
        var days = new List<LiveStay>();
        foreach (var s in kid.stays)
        {
            if (s != stay)
            {
                days.Add(s);
                continue;
            }
            days.Add(new LiveStay { from = stay.from, to = leaves, post = stay.post });
            days.Add(chase);
            days.Add(stands);
            days.Add(returns);
            days.Add(new LiveStay { from = returns.to, to = stay.to, post = stay.post });
        }
        alive.life.Instead(kid, days);
        chases.Add((leaves, stands.to, child, hen));
        return true;
    }

    Vector3 Ground(Vector2 p) => new(p.x, HomeVillageAlive.Ground(plan, p) + HomeVillageAlive.Lifted, p.y);

    LiveStay OnFoot(IReadOnlyList<Vector2> way, float from, float pace, string going)
    {
        var path = new List<Vector3> { Ground(way[0]) };
        for (int k = 1; k < way.Count; k++)
        {
            int parts = Mathf.Max(1, Mathf.CeilToInt((way[k] - way[k - 1]).magnitude / 0.6f));
            for (int p = 1; p <= parts; p++) path.Add(Ground(Vector2.Lerp(way[k - 1], way[k], p / (float)parts)));
        }
        var along = new float[path.Count];
        for (int k = 1; k < along.Length; k++) along[k] = along[k - 1] + (Flat(path[k]) - Flat(path[k - 1])).magnitude;
        return new LiveStay { from = from, to = from + Mathf.Max(0.5f, along[along.Length - 1] / pace), path = path.ToArray(), along = along, going = going };
    }

    Beast Pig()
    {
        var hut = plan.huts[HomeVillageData.Kept];
        var side = (-hut.Front + hut.Across * 0.55f).normalized;
        var lies = big.Nearest(hut.at + side * (hut.Radius + 0.62f));
        var along = new Vector2(side.y, -side.x);
        var b = Add(AshoreKind.Pig, "the pig", "Nel and Kas, the growers", big, big.On(lies), Toward(lies, lies + along));
        float faces = b.day.Facing;
        b.shy = 0.7f;
        var d = b.day;
        d.sleeps = -AshoreShapes.FlatOut;
        var door = big.Nearest(hut.Door + hut.Front * 0.9f - hut.Across * 1.1f);
        var bowlsAt = new List<(float t, Vector2 at)> { (Clock(6.55f), door) };
        foreach (var s in Who(HomeCast.Nel).stays)
            if (!s.Walks && s.post.place == "fire") bowlsAt.Add((s.from + 5f, big.Nearest(Flat(s.post.at) - s.post.heading.normalized * 1.35f)));
        foreach (var (t, at) in bowlsAt)
        {
            if (t < d.Clock + 5f || alive.WetAt(alive.HourAt(t))) continue;
            bowls.Add(t);
            d.Until(t + BeastMoves.Rises(b.kind) + 0.3f, BeastDoes.Sleep, null, "under the growers' eaves");
            if (!d.Go(at, 1.5f, why: "somebody set down a bowl")) continue;
            d.For(13f, BeastDoes.Beg, Toward(at, t < Clock(8f) ? hut.Door : middle), "waiting by the bowl");
            d.For(9f, BeastDoes.Eat, null, "what was left");
            d.Go(lies, 0.8f, why: "home");
            d.For(BeastMoves.LiesDown(b.kind) + 3f, BeastDoes.Sleep, faces, "under the growers' eaves");
        }
        return b;
    }

    public sealed class Perch
    {
        public HomeHut hut;
        public Vector3 at, eave, foot, up;
        public float faces, warm;
    }

    readonly List<Perch> perches = new();
    readonly List<(float from, float to, Perch at)> catsRoofs = new();

    public IReadOnlyList<(float from, float to, Perch at)> CatsRoofs => catsRoofs;

    void Perches()
    {
        foreach (var h in plan.huts)
        {
            if (h.form == HomeForm.Shed) continue;
            var roof = HomeVillageKit.RoofOf(h);
            for (int k = 0; k < 12; k++)
            {
                float run = roof.rim.length * k / 12f;
                Vector3 In(float r, float v)
                {
                    var l = roof.At(r, v, Thatch);
                    var w = h.World(new Vector2(l.x, l.z));
                    return new Vector3(w.x, h.floor + l.y, w.y);
                }
                Vector3 at = In(run, CatV), eave = In(run, 0.02f), side = In(run + 0.2f, CatV) - In(run - 0.2f, CatV), rise = In(run, CatV + 0.05f) - In(run, CatV - 0.05f);
                var up = Vector3.Cross(side, rise).normalized;
                if (up.y < 0f) up = -up;
                var out_ = (Flat(eave) - Flat(at)).normalized;
                var foot = small.Nearest(Flat(eave) + out_ * 0.45f, 1.1f);
                if (!small.Free(foot) || (foot - Flat(eave)).magnitude > 1.3f || eave.y - small.height(foot) > 2.35f) continue;
                perches.Add(new Perch { hut = h, at = at, eave = eave, foot = small.On(foot), up = up, faces = Mathf.Atan2(side.x, side.z) });
            }
        }
    }

    public static float Warmth(Vector3 up, float skyHour, bool hearth)
    {
        var sun = Sky.SunDirection(skyHour, Sky.DefaultLatitude);
        bool day = skyHour is > 6.3f and < 17.7f;
        return day ? Mathf.Max(0f, Vector3.Dot(up, sun)) : hearth ? 0.5f : 0f;
    }

    float Shade(Vector3 at, float skyHour)
    {
        var sun = Sky.SunDirection(skyHour, Sky.DefaultLatitude);
        var tree = At(HomeVillageWorks.Tree.x, HomeVillageWorks.Tree.y);
        Vector3 crown = new(tree.x, plan.Ground(tree) + 14f, tree.y), from = at - crown, way = sun;
        from.y *= CrownWide / CrownHigh;
        way.y *= CrownWide / CrownHigh;
        float b = Vector3.Dot(from, way), a = way.sqrMagnitude, c = from.sqrMagnitude - CrownWide * CrownWide;
        return c > 0f && b > 0f || b * b < a * c ? 1f : 0.4f;
    }

    Perch Warmest(float skyHour, Vector3 from)
    {
        Perch best = null;
        foreach (var p in perches)
        {
            p.warm = Warmth(p.up, skyHour, p.hut.HasHearth && p.hut.household is { People: > 0 }) * Shade(p.at, skyHour) + 0.12f * p.hut.age - 0.003f * (p.at - from).magnitude;
            if (best == null || p.warm > best.warm) best = p;
        }
        return best;
    }

    static void DownFrom(BeastDay d, Perch p)
    {
        d.Along(new[] { Vector3.Lerp(p.at, p.eave, 0.5f), p.eave }, 0.5f, why: "down off the roof");
        d.Along(new[] { p.foot }, 9f, false, true);
    }

    static void UpTo(BeastDay d, Perch p)
    {
        d.Along(new[] { p.eave }, 9f, false, true);
        d.Along(new[] { Vector3.Lerp(p.eave, p.at, 0.5f), p.at }, 0.45f, why: "up onto the roof");
    }

    Beast Cat()
    {
        Perches();
        var hut = plan.huts[HomeVillageData.Kept];
        Perch night = perches[0];
        foreach (var p in perches)
            if (p.hut == hut && (night.hut != hut || Vector2.Dot(Flat(p.at) - hut.at, hut.Front) < Vector2.Dot(Flat(night.at) - hut.at, hut.Front))) night = p;
        var b = Add(AshoreKind.Cat, "the cat", "nobody", small, night.at, night.faces);
        b.shy = 0f;
        var d = b.day;
        d.sleeps = AshoreShapes.Curled;
        var now = night;
        float since = 0f, rises = BeastMoves.Rises(b.kind);
        bool awake = false;
        var dry = small.Nearest(At(-1.9f, -7.3f));
        void Move(float when, Perch to, bool wet)
        {
            if (when < d.Clock + 6f) when = d.Clock + 6f;
            if (to == now) return;
            d.Until(when + rises, awake && now != null ? BeastDoes.Lie : BeastDoes.Sleep, null, now != null ? "on the roof of " + now.hut.name : "under the sail house out of the rain");
            if (now != null)
            {
                catsRoofs.Add((since, d.Clock, now));
                DownFrom(d, now);
            }
            var foot = to != null ? Flat(to.foot) : dry;
            if (!d.Go(foot, 0.7f, why: "to a warmer roof")) return;
            now = to;
            if (to != null) UpTo(d, to);
            since = d.Clock;
            awake = to != null && when is var w && w > Clock(12f) && w < Clock(17f);
            d.For(BeastMoves.LiesDown(b.kind) + 2f, awake ? BeastDoes.Lie : BeastDoes.Sleep, to != null ? to.faces : null, to != null ? "on the roof of " + to.hut.name : "under the sail house out of the rain");
        }
        foreach (float h in new[] { 7.2f, 9.7f, 12.3f, 14.6f, 16.4f })
        {
            bool wet = Wet(h) || Wet(h + 1f);
            Move(Clock(h), wet ? null : Warmest(h + 1.2f, d.Place), wet);
        }
        Move(Clock(18.6f), night, false);
        catsRoofs.Add((since, 24f * hour, night));
        d.Until(24f * hour, BeastDoes.Sleep, null, "on the roof of " + night.hut.name + ", over the hearth");
        return b;
    }

    Vector2 Flowers(out Vector2 stake)
    {
        Vector2 best = At(4f, 14f);
        stake = At(0f, 16f);
        float most = float.MinValue;
        foreach (var t in HomeVillageGround.Tucked(plan))
        {
            if (t.kind != HomeVillageGround.TuckKind.Flowering) continue;
            for (int k = 0; k < 24; k++)
            {
                var way = HomeVillageSite.Compass(k * 15f);
                var at = t.at + way * (RopeOf + 0.75f);
                if (plan.huts[t.hut].Outside(at) < 1.5f || !big.Free(at) || !big.Clear(at, t.at + way * 1f)) continue;
                int free = 0;
                for (int s = 0; s < 40; s++)
                    if (big.Clear(at, at + HomeVillageSite.Compass(s * 9f) * (RopeOf * (0.4f + 0.6f * (s % 3) / 2f)))) free++;
                float off = 9f;
                foreach (var w in plan.ways) off = Mathf.Min(off, w.Distance(at));
                float good = free * 0.1f + Mathf.Min(off, 3f) + (t.hut == HomeVillageData.Weaver ? 3f : 0f);
                if (good <= most) continue;
                most = good;
                best = t.at;
                stake = at;
            }
        }
        return best;
    }

    void Goats(Vector2 by)
    {
        const string whose = "Neth and Zer, the old couple";
        Vector2 green = At(18.5f, -18f), bench = At(HomeLived.Bench(plan).x, HomeLived.Bench(plan).y), by_ = big.Nearest(bench + (At(5f, -24f) - bench).normalized * 0.9f, 1.4f);
        float most = float.MinValue;
        for (int k = 0; k < 300; k++)
        {
            var p = At(Mathf.Lerp(4f, 27f, Kept(k, 41)), Mathf.Lerp(-30f, -8f, Kept(k, 42)));
            if (!big.Free(p)) continue;
            int free = 0;
            for (int s = 0; s < 24; s++)
                if (big.Clear(p, p + HomeVillageSite.Compass(s * 15f) * RopeOf)) free++;
            float off = 9f;
            foreach (var w in plan.ways) off = Mathf.Min(off, w.Distance(p));
            float toBench = (p - bench).magnitude, good = free * 0.2f + Mathf.Min(off, 4f) - 0.12f * (p - plan.huts[HomeVillageData.Elders].at).magnitude + (toBench is > 1.8f and < RopeOf - 0.8f && big.Clear(p, by_) ? 6f : 0f);
            if (good <= most) continue;
            most = good;
            green = p;
        }
        for (int g = 0; g < 2; g++)
        {
            bool leans = g == 1;
            var stake = leans ? by : green;
            float reach = RopeOf - 0.5f;
            var toFlowers = (flowers - stake).normalized;
            var spots = new List<Vector2>();
            for (int k = 0; k < 160 && spots.Count < 16; k++)
            {
                var way = leans ? HomeVillageSite.Compass(Mathf.Atan2(toFlowers.x, toFlowers.y) * Mathf.Rad2Deg + 50f * (Kept(k, 43) - 0.5f)) : HomeVillageSite.Compass(360f * Kept(k, 43));
                var p = stake + way * (leans ? reach : reach * Mathf.Sqrt(0.08f + 0.92f * Kept(k, 44)));
                if (big.Free(p) && big.Clear(stake + way * 0.3f, p) && (p - bench).magnitude > 1.9f) spots.Add(p);
            }
            if (spots.Count == 0) spots.Add(big.Nearest(stake + toFlowers * 2f));
            var night = spots[0];
            var b = Add(AshoreKind.Goat, leans ? "the goat at the end of her rope" : "the goat behind the old couple's", whose, big, big.On(night), Kept(g, 45) * 6f);
            b.stake = big.On(stake);
            b.ropeLong = RopeOf;
            b.shy = 0.95f;
            b.tint = leans ? 0.01f : 0.56f;
            b.size = leans ? 0.92f : 1f;
            goats.Add(b);
            var d = b.day;
            d.hops = GoatHops;
            d.Until(Clock(5.7f + 0.3f * g), BeastDoes.Lie, Level(night, d.Facing), "on her rope");
            var shaded = Shaded(stake, spots, bench);
            float climbs = leans ? float.NaN : OffTheBench(bench);
            int step = 0;
            while (d.Clock < Clock(18.9f))
            {
                step++;
                if (WindSoon(d.Clock))
                {
                    if ((d.Flat - bench).magnitude < 1.9f) d.Go(night, 0.8f, why: "to lie down");
                    float to = d.Clock + BeastMoves.LiesDown(b.kind) + BeastMoves.Rises(b.kind) + 2f;
                    while (to < Clock(18.9f) && WindSoon(to)) to += 3f;
                    d.Until(to, BeastDoes.Lie, Level(d.Flat, d.Facing), "down before the wind");
                    continue;
                }
                if (d.Clock > climbs)
                {
                    climbs = float.NaN;
                    Onto(d, bench, by_);
                    continue;
                }
                if (shaded.Count > 0 && alive.HourAt(d.Clock) is > NoonFrom and < NoonTo)
                {
                    d.Go(shaded[(int)(U(g * 900 + step, 49) * shaded.Count * 0.999f)], 0.5f, why: "out of the sun");
                    d.For(20f + 14f * U(g * 900 + step, 47), BeastDoes.Stand, null, "in the shade at noon");
                    continue;
                }
                var to_ = spots[(int)(U(g * 900 + step, 46) * spots.Count * 0.999f)];
                d.Go(to_, 0.55f, why: leans ? "along the end of her rope" : "on her rope");
                if (leans && step % 3 == 1)
                {
                    d.For(9f, BeastDoes.Rear, Toward(d.Flat, flowers), "on her hind legs at the weaver's flowers");
                }
                d.For(leans ? 14f + 16f * U(g * 900 + step, 47) : 8f + 14f * U(g * 900 + step, 47), leans ? BeastDoes.Lean : BeastDoes.Feed, leans ? Toward(d.Flat, flowers) : d.Facing + 1.2f * (U(g * 900 + step, 48) - 0.5f), leans ? "in the weaver's flowers, at the end of her rope" : "on her rope");
            }
            d.Go(night, 0.6f);
            d.Until(24f * hour, BeastDoes.Lie, Level(night, d.Facing), "on her rope");
        }
    }

    public const float GoatHops = 0.95f;
    const float NoonFrom = 11.2f, NoonTo = 13.6f, BenchUp = 0.46f;

    float Level(Vector2 p, float faces)
    {
        const float d = 0.4f;
        var up = new Vector2(big.height(p + new Vector2(d, 0f)) - big.height(p - new Vector2(d, 0f)), big.height(p + new Vector2(0f, d)) - big.height(p - new Vector2(0f, d)));
        if (up.magnitude < 0.02f) return faces;
        float along = Mathf.Atan2(up.y, -up.x);
        return Mathf.Cos(along - faces) >= 0f ? along : along + Mathf.PI;
    }

    List<Vector2> Shaded(Vector2 stake, List<Vector2> spots, Vector2 bench)
    {
        var shaded = new List<Vector2>();
        bool Dark(Vector2 p) => !InSun(big.On(p) + Vector3.up * 0.5f, NoonFrom + 0.4f) && !InSun(big.On(p) + Vector3.up * 0.5f, 12.4f) && !InSun(big.On(p) + Vector3.up * 0.5f, NoonTo - 0.4f);
        foreach (var p in spots)
            if (Dark(p)) shaded.Add(p);
        for (int k = 0; k < 120 && shaded.Count < 4; k++)
        {
            var p = stake + HomeVillageSite.Compass(k * 137.5f) * ((RopeOf - 0.5f) * Mathf.Sqrt(k / 120f));
            if (big.Free(p) && big.Clear(stake, p) && (p - bench).magnitude > 1.9f && Dark(p)) shaded.Add(p);
        }
        return shaded;
    }

    float OffTheBench(Vector2 bench)
    {
        float from = Clock(8f);
        for (float t = Clock(8f); t < Clock(17f); t += 2f)
        {
            bool sat = false;
            foreach (int who in new[] { HomeCast.Neth, HomeCast.Zer })
                sat |= Who(who).StayAt(t) is { } s && (s.Walks || (Flat(s.post.at) - bench).magnitude < 3f);
            if (sat || alive.WetAt(alive.HourAt(t))) from = t + 2f;
            else if (t - from > 30f) return from + 5f;
        }
        return float.NaN;
    }

    void Onto(BeastDay d, Vector2 bench, Vector2 by)
    {
        if ((by - bench).magnitude > 1.6f || !d.Go(by, 0.6f, why: "to where the old man sits")) return;
        d.For(1.6f, BeastDoes.Stand, Toward(d.Flat, bench), "nobody is looking");
        var top = new Vector3(bench.x, big.height(bench) + BenchUp, bench.y);
        d.Along(new[] { top }, 0.95f, false, true, "up onto the old man's bench");
        d.For(24f, BeastDoes.Stand, Mathf.Atan2(plan.site.Side.x, plan.site.Side.y), "on the old man's bench, where she should not be");
        d.Along(new[] { big.On(by) }, 0.95f, false, true, "down off the bench");
    }
}
