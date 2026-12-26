using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A town's hands gathered from the very recipes it is drawn from (KitMesh.Gathered): a recipe's ladders, its flights steep enough to need hands, its door leaves as they hang, its rests, the lowest steps of its stairs out of doors as seats, and what was marked where it was drawn (KitRecipe.Handled, HandWords). Whose each is comes from the household of the building it is in, or of the nearest within a yard's reach; what a bell or a drum means comes from where it hangs.
public static class TownHandsMade
{
    public const float YardReach = 9f, Steepest = 1.5f, LeastClimb = 0.9f, LitWithin = 0.55f, SitsOnStep = 0.42f, SquaresDrum = 0.8f;

    public static TownHands Of(MadePlace place, IReadOnlyList<Vector3> lights)
    {
        var plan = place.Plan;
        var ground = place.Ground;
        var hands = new TownHands();
        var mesh = KitMesh.LaidAs(QuarterPieces.Near, () => KitMesh.Gathered(() => place.kit == null ? ground.Built(QuarterPieces.Near) ?? new KitMesh() : QuarterPieces.Village(plan, ground.Height, plan.key)));
        var seen = new HashSet<(KitRecipe, Vector3)>();
        var homes = plan.buildings.ToList();
        foreach (var (recipe, corner, turn, mirrored, part) in mesh.gathered ?? new())
        {
            if (!seen.Add((recipe, corner))) continue;
            var home = Home(homes, recipe, corner, turn);
            new Gathering(hands, recipe, corner, turn, mirrored, home, part, lights).All();
        }
        return hands;
    }

    static SettlementBuilding? Home(List<SettlementBuilding> homes, KitRecipe r, Vector3 corner, Quaternion turn)
    {
        SettlementBuilding? best = null;
        float least = YardReach;
        var mid = corner + turn * new Vector3(r.role == BuildingRole.Street ? 0f : r.frontage * 0.5f, 0f, r.role == BuildingRole.Street ? 0f : r.depth * 0.5f);
        foreach (var h in homes)
        {
            float off = Mathf.Max(0f, (new Vector2(mid.x, mid.z) - h.at).magnitude - 0.25f * (h.wide + h.deep));
            if (off >= least) continue;
            (best, least) = (h, off);
        }
        return best;
    }

    static readonly string[] Selling = { "seller", "monger", "shop", "trader", "bakery", "baker", "chandler", "smith", "tailor", "cooper", "merchant", "stall", "market" };
    static readonly string[] ForAll = { "temple", "church", "hall", "watch", "market house", "spring", "queen" };
    static readonly string[] Working = { "yard", "mill", "kiln", "works", "store", "shed", "barn", "loft", "tannery", "smokehouse", "forge", "vault", "boathouse", "byre", "lift", "tower" };

    static bool Says(string s, string[] any) => any.Any(s.Contains);

    public static TownDoorKind KindOf(SettlementBuilding? home, bool store)
    {
        if (store) return TownDoorKind.Store;
        if (home is not { } h) return TownDoorKind.Works;
        string s = $"{h.household.use} {h.household.name} {h.kit}".ToLowerInvariant();
        if (s.Split(' ').Any(w => w is "inn" or "innkeeper")) return TownDoorKind.Inn;
        if (h.household.people == 0 && Says(s, ForAll)) return TownDoorKind.Public;
        if (Says(s, Selling)) return TownDoorKind.Shop;
        return h.household.people == 0 && Says(s, Working) ? TownDoorKind.Works : TownDoorKind.Home;
    }

    public static string BarredBy(TownDoorKind kind, SettlementBuilding? home)
    {
        string who = home?.household.name ?? "the household";
        return kind switch
        {
            TownDoorKind.Inn or TownDoorKind.Public => "",
            TownDoorKind.Works or TownDoorKind.Store => home is { } h && h.household.people == 0 ? "whoever leaves it last" : who,
            _ => who,
        };
    }

    public static List<Vector3> Treads(ILookup<int, KitSolid> solids, int part)
    {
        var treads = new List<Vector3>();
        foreach (var o in solids[part])
        {
            var axes = new[] { (o.turn * Vector3.right, o.size.x), (o.turn * Vector3.up, o.size.y), (o.turn * Vector3.forward, o.size.z) };
            int up = Enumerable.Range(0, 3).OrderByDescending(i => Mathf.Abs(axes[i].Item1.y)).First();
            float a = Mathf.Abs(axes[(up + 1) % 3].Item2), b = Mathf.Abs(axes[(up + 2) % 3].Item2);
            if (Mathf.Abs(axes[up].Item1.y) < 0.985f || Mathf.Max(a, b) < 0.25f || Mathf.Min(a, b) < 0.025f || a * b < 0.01f) continue;
            treads.Add(o.at + Vector3.up * (Mathf.Abs(axes[up].Item2) * 0.5f));
        }
        return treads.GroupBy(t => Mathf.RoundToInt(t.y * 20f)).OrderBy(g => g.Key).Select(g => g.Aggregate(Vector3.zero, (x, y) => x + y) / g.Count()).ToList();
    }

    public static Vector3 ShelfHead(IReadOnlyList<Vector3> treads) => treads[0] + (treads[^2] - treads[0]) * ((treads[^1].y - treads[0].y) / (treads[^2].y - treads[0].y));

    public static bool ByHand(IReadOnlyList<Vector3> treads)
    {
        float run = 0f;
        for (int i = 1; i < treads.Count; i++) run += new Vector2(treads[i].x - treads[i - 1].x, treads[i].z - treads[i - 1].z).magnitude;
        return treads[^1].y - treads[0].y > Steepest * run;
    }

    sealed class Gathering
    {
        readonly TownHands into;
        readonly KitRecipe r;
        readonly Vector3 corner;
        readonly Quaternion turn;
        readonly bool mirrored;
        readonly SettlementBuilding? home;
        readonly string part, who;
        readonly IReadOnlyList<Vector3> lights;

        public Gathering(TownHands into, KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored, SettlementBuilding? home, string part, IReadOnlyList<Vector3> lights)
        {
            (this.into, this.r, this.corner, this.turn, this.mirrored, this.home, this.part, this.lights) = (into, r, corner, turn, mirrored, home, part, lights);
            who = home?.household.name ?? (home != null ? home.Value.household.use ?? home.Value.kit ?? "a cottage" : r.type);
        }

        Vector3 World(Vector3 p) => corner + turn * (mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p);

        float Bearing(float facing) => KitRest.Bearing(turn, mirrored ? -facing : facing);

        public void All()
        {
            into.doorways += r.doors.Count;
            var solids = r.near.Concat(r.within).Concat(r.inside).Where(o => o.part >= 0).ToLookup(o => o.part);
            foreach (var (foot, head, wide) in r.ladders) Ladder(foot, head, wide);
            var flights = Enumerable.Range(0, r.parts.Count).Where(p => r.parts[p] == KitPart.Stair).Select(p => Treads(solids, p)).Concat(r.climbs.Select(c => c.treads)).Where(t => t.Count > 1).ToList();
            foreach (var t in flights)
                if (ByHand(t))
                {
                    if (r.ladders.Count > 0 || t[^1].y - t[0].y <= LeastClimb) continue;
                    Ladder(t[0], t[^1], 0.5f);
                    if (r.climbs.Exists(c => c.crawled && c.treads == t)) into.ladders[^1].shelf = World(ShelfHead(t));
                }
                else if (t.Count > 3 && r.role == BuildingRole.Street) Step(t);
            foreach (var l in r.Leaves) if (l != null) Door(l);
            foreach (var s in r.rests) Seat(s);
            foreach (var m in r.marks) Marked(m);
        }

        void Ladder(Vector3 foot, Vector3 head, float wide)
        {
            Vector3 a = World(foot), b = World(head), way = b - a;
            way.y = 0f;
            if (way.magnitude < 0.03f) way = turn * Vector3.forward;
            into.ladders.Add(new TownLadder { who = who, foot = a, head = b, faces = way.normalized, wide = wide, before = a, past = b });
        }

        void Step(List<Vector3> treads)
        {
            int k = 1;
            while (k < treads.Count - 1 && treads[k].y - treads[0].y < SitsOnStep - 0.1f) k++;
            Vector3 a = World(treads[k - 1]), b = World(treads[k]), down = a - b;
            into.seats.Add(new TownSeat { who = who, piece = "a step", at = b, facing = Mathf.Atan2(down.x, down.z) * Mathf.Rad2Deg, pose = RestPose.Edge, takes = 1 });
        }

        void Door(KitLeaf l)
        {
            Vector3 hinge = World(l.hinge), shut = World(l.Place(new Vector3(l.wide, 0f, 0f), 0f)) - hinge, ajar = World(l.Place(new Vector3(l.wide, 0f, 0f), 10f)) - hinge;
            static float Yaw(Vector3 v) => Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;
            float opens = l.store ? 0f : Mathf.Max(0f, l.opens), way = Mathf.Sign(Mathf.DeltaAngle(Yaw(shut), Yaw(ajar)));
            var kind = KindOf(home, l.store);
            var d = new TownDoor { who = who, by = BarredBy(kind, home), kind = kind, hinge = hinge, wide = l.wide, high = l.high, shut = Yaw(shut), turns = way * opens, doorway = l.doorway };
            Vector3 along = shut.normalized, off = Vector3.Cross(Vector3.up, along);
            (d.near, d.far) = (float.MaxValue, float.MinValue);
            foreach (var s in l.At(0f))
            {
                s.Bounds(out var lo, out var hi);
                foreach (var p in new[] { lo, hi, new Vector3(lo.x, lo.y, hi.z), new Vector3(hi.x, lo.y, lo.z) })
                {
                    float o = Vector3.Dot(World(p) - hinge, off);
                    (d.near, d.far) = (Mathf.Min(d.near, o), Mathf.Max(d.far, o));
                }
            }
            if (l.store) d.stopped = "a store's, never opened";
            else if (opens < TownDoor.LeastOpens) d.stopped = FormattableString.Invariant($"opens {opens:0} degrees only, stopped by {l.FirstHit(l.Near(r), opens + KitLeaf.Step) ?? "what grows beside it"}");
            into.doors.Add(d);
        }

        void Seat(KitRest s) => into.seats.Add(new TownSeat { who = who, piece = s.piece ?? r.type, at = World(s.at), facing = Bearing(s.facing), pose = s.pose, takes = Mathf.Max(1, s.takes) });

        TownMeans Means(string what, Vector3 big)
        {
            string t = r.type;
            if (what == HandWords.Gong) return TownMeans.Storm;
            if (what == HandWords.Rattle) return TownMeans.Edge;
            if (t == "dock") return TownMeans.Raft;
            if (t is "mooring post" or "ferry post") return TownMeans.Ferry;
            if (t is "halfway rest" or "the watch" or "watch" or "the lookout" or "the back's watch" || home?.kit == "watch") return TownMeans.Watch;
            if (what == HandWords.Drum && Mathf.Max(big.x, big.y) > SquaresDrum) return TownMeans.Watch;
            return what == HandWords.ShellBell ? TownMeans.Door : TownMeans.Keepsake;
        }

        void Marked(KitMark m)
        {
            var at = World(m.at);
            if (Array.IndexOf(HandWords.Sounds, m.what) >= 0)
            {
                into.sounds.Add(new TownSounder { who = who, what = m.what, means = Means(m.what, m.size), at = at, size = m.size });
                return;
            }
            float most = Mathf.Max(m.size.x, m.size.z);
            if (most > HandWords.CarriedMost + 0.2f || m.size.y > 1.1f) return;
            bool lit = false;
            foreach (var l in lights) lit |= (l - at).sqrMagnitude < LitWithin * LitWithin;
            into.goods.Add(new TownGood { who = who, good = m.what, at = at, size = m.size, turn = KitRest.Bearing(turn * m.turn), lit = lit && m.what == HandWords.Lamp, sold = r.type.Contains("stall") || home != null && KindOf(home, false) == TownDoorKind.Shop });
        }
    }
}
