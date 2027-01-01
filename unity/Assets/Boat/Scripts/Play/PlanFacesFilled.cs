using System.Collections.Generic;
using UnityEngine;

// The game handing its islands' plan to the far view's, the sky's and the sea's faces (R40, beside Play/SeaFacesFilled, which calls it): the islands as IslandsSeen asks (IslandPlan's own finding, sums and fields, each island an IslandSeen on its plan), the weather's drift (WeatherSteering) and the home lane's ends (HomeLane) as SkyFaces asks; once the game's assemblies load, after each face's reset and before any scene (R31), and so in the core as it loads. Only this file crosses from those three to the islands' plan.
public static class PlanFacesFilled
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    public static void Fill()
    {
        IslandsSeen.Fill(new PlanSeen());
        SkyFaces.FillPlan(new SkyPlan());
        IslandPlan.SeenFromAfar = Reach.LooksTo;
        IslandPlan.AsksWhoSmokes |= FarSights.On;
    }

    static IslandPlan Of(IslandSeen island) => (IslandPlan)island.plan;

    static IslandSeen Seen(IslandPlan plan) => new(plan);

    sealed class PlanSeen : IIslandsSeen
    {
        [System.ThreadStatic] static List<IslandPlan> found;

        static void Into(List<IslandPlan> plans, List<IslandSeen> into)
        {
            into.Clear();
            foreach (var p in plans) into.Add(Seen(p));
        }

        public int FocusSeed => IslandPlan.FocusSeed;
        public int AnySeed => IslandPlan.AnySeed;
        public int Sources => IslandPlan.Sources;
        public int Changes => IslandPlan.Changes;

        public void Near(int worldSeed, Vector2 xz, float range, List<IslandSeen> into)
        {
            found ??= new List<IslandPlan>();
            IslandPlan.Near(worldSeed, xz, range, found);
            Into(found, into);
        }

        public void NearInWorld(int worldSeed, Vector2 xz, float range, List<IslandSeen> into)
        {
            found ??= new List<IslandPlan>();
            IslandPlan.NearInWorld(worldSeed, xz, range, found);
            Into(found, into);
        }

        public IslandSeen For(int worldSeed, int i, int j) => Seen(IslandPlan.For(worldSeed, i, j));
        public IslandSeen Home(int worldSeed) => Seen(IslandPlan.Home(worldSeed));
        public IslandSeen Forest(int worldSeed) => Seen(IslandPlan.Forest(worldSeed));
        public Vector2 ForestCentre(int worldSeed) => IslandPlan.ForestCentre(worldSeed);
        public Vector2 Compass(float bearing) => IslandPlan.Compass(bearing);
        public Vector2 Centre(IslandSeen island) => Of(island).centre;
        public float Half(IslandSeen island) => Of(island).half;
        public int Seed(IslandSeen island) => Of(island).seed;

        public IslandSeen.Kind KindOf(IslandSeen island) => Of(island).kind switch
        {
            IslandKind.High => IslandSeen.Kind.High,
            IslandKind.Atoll => IslandSeen.Kind.Atoll,
            IslandKind.Cay => IslandSeen.Kind.Cay,
            IslandKind.Islet => IslandSeen.Kind.Islet,
            IslandKind.Tall => IslandSeen.Kind.Tall,
            _ => throw new System.ArgumentOutOfRangeException(nameof(island), Of(island).kind, "an island's kind the far view, the sky and the sea do not know"),
        };

        public float Peak(IslandSeen island) => Of(island).peak;
        public float Radius(IslandSeen island) => Of(island).radius;
        public float Stretch(IslandSeen island) => Of(island).stretch;
        public float ReefAt(IslandSeen island) => Of(island).reefAt;
        public bool Outline(IslandSeen island) => Of(island).outline;
        public int Detail(IslandSeen island) => Of(island).Detail;
        public int FarPoints(IslandSeen island) => Of(island).farPoints;
        public int FarDetail(IslandSeen island) => Of(island).FarDetail;
        public const float HomeSmokeTop = 260f, HomeSmokeWide = 90f, HomeSmokeStorm = 0.45f;

        public FarSmoke Smoke(IslandSeen island)
        {
            var s = Of(island).smoke;
            if (SmokesFromItsHearth(island)) return new FarSmoke { at = Of(island).village - Of(island).centre, foot = Of(island).villageLevel + SmokeOrder.FireTips, atHearth = true, crown = CrownOf(Of(island)), top = HomeSmokeTop, wide = HomeSmokeWide, stormHides = HomeSmokeStorm };
            return new FarSmoke { at = s.at, foot = s.foot, top = s.top, wide = s.wide, stormHides = s.stormHides, burns = s.burns, atHearth = s.atHearth };
        }

        bool SmokesFromItsHearth(IslandSeen island) => !Of(island).smoke.Any && OwnGround(island);

        public float SmokeTop(IslandSeen island) => SmokesFromItsHearth(island) ? HomeSmokeTop : Of(island).smoke.top;

        static Vector4 CrownOf(IslandPlan plan) => plan.VillageGround?.crown is { z: > 0f } crown ? new Vector4(crown.x - plan.centre.x, crown.y - plan.centre.y, crown.z, crown.w) : default;

        public bool BirdsWheel(IslandSeen island) => Of(island).birdsWheel;
        public IslandSeen AsSeenFromAfar(IslandSeen island) => Seen(Of(island).AsSeenFromAfar);
        public float Landmark(IslandSeen island) => Of(island).Landmark;
        public void Landmarks(int worldSeed, List<IslandSeen> into)
        {
            foreach (var p in IslandWorld.Current.Spires(worldSeed))
                if (p.Landmark > 0f) into.Add(Seen(p));
        }

        public bool Made(IslandSeen island) => Of(island).made != null;
        public bool Tall(IslandSeen island) => Of(island).tall != null;
        public float TallHighest(IslandSeen island) => Of(island).tall.highest;
        public Vector2 TallTop(IslandSeen island) => Of(island).tall.top;
        public Vector2 TallWeather(IslandSeen island) => Of(island).tall.weather;
        public bool Grown(IslandSeen island) => Of(island).Grown != null;
        public Vector2 GrownHighestAt(IslandSeen island) => Of(island).Grown.HighestAt;
        public float GrownHighest(IslandSeen island) => Of(island).Grown.Highest;
        public bool WoodsGo(IslandSeen island) => PlantedCrowns.Stand(Of(island).own ?? Of(island));

        public Color WoodsFar(IslandSeen island, Vector2 local, Color ground) => PlantedCrowns.Over(Of(island), local, ground);

        public bool WoodsKnown(IslandSeen island) => HomePlanted.WoodsKnown(Of(island));
        public float CapBase(IslandSeen island) => GrownHome.CapBase;
        public Vector2 DockHead(IslandSeen island) => Of(island).DockHead;
        public Vector2 Anchor(IslandSeen island) => Of(island).Anchor;
        public Vector2 Village(IslandSeen island) => Of(island).village;
        public Vector2 VillageWay(IslandSeen island) => Of(island).villageWay;

        public IslandBounds Extent(IslandSeen island)
        {
            var e = Of(island).Extent;
            return new IslandBounds(e.centre, e.radius, e.stretch, e.turn, e.rough, e.reefAt, e.peak);
        }

        public IslandSeen Original(IslandSeen island) => Seen(Of(island).Original);
        public float Height(IslandSeen island, Vector2 xz) => Of(island).Height(xz);
        public float Shape(IslandSeen island, Vector2 xz, out float coral, out float rock, out float ashore)
        {
            var plan = Of(island);
            float ground = plan.Shape(xz, out coral, out rock, out ashore);
            return Rock(plan) is { } broken ? broken.Stands(xz - plan.centre, ground) : ground;
        }

        static IRockAfar Rock(IslandPlan plan) => plan.rockAfar?.Found;

        public float RockShare(IslandSeen island, Vector2 local) => Rock(Of(island))?.Share(local) ?? 0f;

        public int RockFiner(IslandSeen island) => Rock(Of(island))?.Finer ?? 1;

        public Color RockLedge(IslandSeen island) => Rock(Of(island))?.Ledge ?? default;

        public float RockEvened(IslandSeen island) => Rock(Of(island))?.Evened ?? 0f;

        public System.Func<Vector3, uint> RockMasses(IslandSeen island) => Rock(Of(island))?.Masses() ?? (_ => 0u);

        public Vector2 RockAside(IslandSeen island, Vector2 local) => Rock(Of(island))?.Aside(local) ?? Vector2.zero;

        public Color RockFar(IslandSeen island, Vector2 local, Color ground) => Rock(Of(island))?.Over(local, ground) ?? ground;
        public IslandSeen Moved(IslandSeen island, Vector2 by) => Seen(Of(island).Moved(by));
        public Color MadeFar(IslandSeen island, Vector2 local, float mottle) => MadeLooks.Far(Of(island).made, local, mottle, IslandFar.StepFor(island), Rock(Of(island)) != null);

        public bool OwnGround(IslandSeen island) => Of(island).planted?.home != null;

        public Color[] GroundColours(IslandSeen island, int worldSeed, float[] heights, float[] rock, float[] cover, int n, float step) => Of(island).tall != null ? GroundFar.Forest(Of(island), worldSeed, heights, rock, cover, n, step) : GroundFar.Home(Of(island), worldSeed, heights, rock, cover, n, step);

        public List<IslandSeen.Roof> Roofs(IslandSeen island)
        {
            var seen = new List<IslandSeen.Roof>();
            if (IslandPlan.VillageRoofsOf?.Invoke(Of(island)) is not { } roofs) return seen;
            foreach (var r in roofs) seen.Add(new IslandSeen.Roof { at = r.at - Of(island).centre, turn = r.turn, wide = r.wide, deep = r.deep, foot = r.foot, eaves = r.eaves, top = r.top, colour = r.colour });
            return seen;
        }

        public ForestFar.Shape Kept(IslandSeen island, int worldSeed, System.Func<ForestFar.Shape> worked)
        {
            if (!WorkKept.On || LowWork.InTheDark && !WoodsKnown(island)) return worked();
            var print = WorkKept.Print("home from afar", Of(island));
            print.Add(worldSeed);
            print.Add(HomeFall.On ? 1 : 0);
            string said = print.Said();
            ForestFar.Shape shape = null;
            if (WorkKept.Read(said, r => shape = Taken(r))) return shape;
            shape = worked();
            if (LowWork.InTheDark) WorkKept.Write(said, w => Put(w, shape));
            else LowWork.Run(() => RockKept.Write(said, w => Put(w, shape)));
            return shape;
        }

        static ForestFar.Shape Taken(System.IO.BinaryReader r)
        {
            var sizes = r.Take<int>();
            var sights = r.Take<FarSight>();
            return new ForestFar.Shape { n = sizes[0], standing = sizes[1], step = r.ReadSingle(), highest = r.ReadSingle(), smoke = sights[0], birds = sights[1], verts = r.Take<Vector3>(), normals = r.Take<Vector3>(), colors = r.Take<Color>(), tris = r.Take<int>(), things = r.Take<int>(), lets = r.Take<Vector2>() };
        }

        static void Put(System.IO.BinaryWriter w, ForestFar.Shape shape)
        {
            w.Put(new[] { shape.n, shape.standing });
            w.Put(new[] { shape.smoke, shape.birds });
            w.Write(shape.step);
            w.Write(shape.highest);
            w.Put(shape.verts);
            w.Put(shape.normals);
            w.Put(shape.colors);
            w.Put(shape.tris);
            w.Put(shape.things);
            w.Put(shape.lets);
        }

        public List<IslandSeen.Tree> Trees(IslandSeen island)
        {
            var trees = ForestTrees.Place(Of(island));
            var seen = new List<IslandSeen.Tree>(trees.Count);
            foreach (var t in trees) seen.Add(!ForestTrees.Standing(t.kind) ? new IslandSeen.Tree { tip = t.tip } : new IslandSeen.Tree { tip = t.tip, standing = true, height = t.tip.y - t.foot.y, round = ForestHeaps.Round(t.kind), leaf = ForestHeaps.Leaf(t.kind), bark = ForestHeaps.Bark(t.kind), heaps = System.Array.ConvertAll(ForestHeaps.On(t), h => new IslandSeen.Heap(h.top, h.half, h.deep, h.corners)) });
            return seen;
        }

        const float GreatStone = 2.1f;

        public List<IslandSeen.Palm> Palms(IslandSeen island, int worldSeed, bool woods = true)
        {
            if (LowWork.InTheDark && !WoodsKnown(island)) return new List<IslandSeen.Palm>();
            CliffsHanded.LookedAtFromAfar(Of(island), worldSeed);
            var palms = PalmGroves.Place(Of(island), worldSeed);
            HomePlanted.Thinned(Of(island), palms);
            var seen = new List<IslandSeen.Palm>(palms.Count);
            foreach (var p in palms) seen.Add(new IslandSeen.Palm { Crown = p.Crown, at = p.at, height = p.height, crown = p.crown });
            foreach (var t in HomePlanted.FarCrowns(Of(island))) seen.Add(new IslandSeen.Palm { Crown = t.at, at = new Vector3(t.at.x, t.foot, t.at.y), height = t.high, crown = t.crown, dip = t.crown * 0.7f, leaf = t.leaf });
            if (!woods) return seen;
            var crowns = PlantedCrowns.Of(Of(island));
            foreach (var s in BouldersAfar.Of(Of(island), crowns.ConvertAll(t => t.at))) seen.Add(new IslandSeen.Palm { Crown = new Vector2(s.heap.top.x, s.heap.top.z), at = new Vector3(s.heap.top.x, s.foot, s.heap.top.z), height = s.heap.top.y - s.foot, crown = s.heap.half, dip = s.heap.deep, leaf = s.colour, round = s.heap.half > GreatStone, stone = true, heaps = new[] { new IslandSeen.Heap(s.heap.top, s.heap.half, s.heap.deep) } });
            foreach (var t in crowns) seen.Add(new IslandSeen.Palm { Crown = t.at, at = new Vector3(t.at.x, t.foot, t.at.y), height = t.high, crown = t.half, dip = t.deep, leaf = t.leaf, bark = t.bark, round = t.round, heaps = t.heaps == null ? null : System.Array.ConvertAll(t.heaps, h => new IslandSeen.Heap(h.top, h.half, h.deep, h.corners)) });
            return seen;
        }
    }

    sealed class SkyPlan : ISkyPlan
    {
        public Vector2 Steering(int seed) => WeatherSteering.Of(seed);

        public Vector2 ToTheVillage(int seed) => -IslandPlan.Compass(IslandPlan.WreckBearing);

        public LaneEnds Lane(int seed)
        {
            var ends = HomeLane.Of(seed);
            return LaneEnds.AsFound(ends.home, ends.city, ends.any);
        }
    }
}
