using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class IslandPlantsStep : RaisingStep
{
    public sealed partial class Made
    {
        public IslandPlantStand stand;
        public IEnumerator arriving;
        public readonly Dictionary<(int x, int z), object> trunkOwners = new();
    }

    public const string Stood = "IslandPlantsStep.Stand", Trunks = "IslandPlantsStep.Trunks";

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var g = island.Of<Made>();
        if (g.planting == null) yield break;
        var plan = island.plan;
        var material = island.owner.forestTree;
        if (material != null)
        {
            foreach (var _ in IslandPlantStand.MeshesInParts(g.laid, PlantsStep.MeshesMsAFrame)) yield return null;
            using (Cost.Of(Stood)) g.stand = new IslandPlantStand(plan, g.laid, material);
            yield return null;
        }
        using (Cost.Of(Trunks))
        {
            SolidTrunks.Drop(plan, SolidIslandTrees);
            if (g.trunksNear == null) Solid(island, plan, g.planting.pieces);
        }
        LetGo(island);
    }

    static void Solid(RaisedIsland island, object owner, List<PlantedPiece> pieces)
    {
        foreach (var p in pieces)
        {
            if (p.stem <= 0f || p.hedge) continue;
            var foot = island.Centre + p.at;
            SolidTrunks.Add(owner, SolidIslandTrees, foot, foot + Vector3.up * (SolidTrunks.High + 0.5f), p.stem, NameOf(p.kind));
        }
    }

    public static Vector3 PastHedges(Vector3 from, Vector3 to)
    {
        if (Islands.Instance is not { } islands) return to;
        foreach (var island in islands.Raised)
            if (island.Of<Made>().walkedRound?.hedges is { } hedges) to = hedges.Past(from - island.Centre, to - island.Centre, SolidTrunks.Room, SolidTrunks.Low, SolidTrunks.High) + island.Centre;
        return to;
    }

    static readonly Dictionary<IslandPlant, string> names = new();

    static string NameOf(IslandPlant kind) => names.TryGetValue(kind, out string name) ? name : names[kind] = kind.ToString();

    readonly List<Vector2> eyes = new();

    public override bool Busy(RaisedIsland island) => island.Of<Made>() is { lowNear: { } low, stand: not null } g && (low.Waiting || g.arriving != null);

    public override void EveryFrame(Islands islands)
    {
        using var cost = Cost.Of("IslandPlantsStep.EveryFrame");
        Islands.Eyes(eyes);
        bool atOnce = !Application.isPlaying || GameClock.Scripted;
        foreach (var island in islands.Raised)
        {
            var g = island.Of<Made>();
            if (g.lowNear == null || !island.Stands) continue;
            var eye = eyes[0] - island.plan.centre;
            TrunksRound(island, g, eye);
            if (g.stand == null) continue;
            g.lowNear.Look(eye, atOnce);
            while (g.lowNear.Left(out var at, out var gone))
            {
                g.stand.Take(gone.laid);
                g.wood.Beside(at.x, at.z, null);
            }
            if (!atOnce && (g.arriving == null && !g.lowNear.Ready || !FrameShare.Now.Begin("IslandPlantsStep.Arriving", GameClock.Frame, GameClock.WorkerSeconds))) continue;
            do
            {
                g.arriving ??= Arriving(g).GetEnumerator();
                if (!g.arriving.MoveNext()) g.arriving = null;
            }
            while (atOnce && g.arriving != null);
            if (!atOnce) FrameShare.Now.End(GameClock.WorkerSeconds);
        }
    }

    static void TrunksRound(RaisedIsland island, Made g, Vector2 eye)
    {
        g.trunksNear.Look(eye, true);
        while (g.trunksNear.Left(out var at, out _))
            if (g.trunkOwners.Remove(at, out var owner)) SolidTrunks.Drop(owner, SolidIslandTrees);
        while (g.trunksNear.Arrived(out var at, out var trunks))
            if (trunks != null) Solid(island, g.trunkOwners[at] = new object(), trunks);
    }

    static IEnumerable Arriving(Made g)
    {
        while (g.lowNear.Arrived(out var at, out var made))
        {
            if (g.lowNear.Why is { } why) Debug.LogException(why);
            if (made == null) continue;
            foreach (var _ in IslandPlantStand.MeshesInParts(made.laid, ArrivingMs)) yield return null;
            if (!g.lowNear.Holds(at)) continue;
            g.stand.Put(made.laid);
            g.wood.Beside(at.x, at.z, made.wood);
            yield return null;
        }
    }

    public const double ArrivingMs = 1.0;

    public static WoodVoices WoodNear(Islands islands, Vector2 xz, out RaisedIsland on)
    {
        on = null;
        WoodVoices nearest = null;
        float best = float.MaxValue;
        foreach (var b in islands.Raised)
        {
            if (b.owner == null) continue;
            var wood = b.Of<Made>().wood;
            float away = (xz - b.plan.centre).magnitude - b.plan.half * 1.5f;
            if (wood == null || away > WoodVoices.HeardWithin || away >= best) continue;
            best = away;
            nearest = wood;
            on = b;
        }
        return nearest;
    }

    public override void Draw(RaisedIsland island, Camera eye)
    {
        if (!island.shown) return;
        if (island.Of<Made>().stand is not { } stand) return;
        stand.hills = island.Of<LandShownStep.Made>().hills;
        stand.Draw(eye);
    }

    public override bool LeavesPainting(RaisedIsland island, float away) => Plants(island.plan) && IslandLeaves.Of(island.plan.planted.biome) is { } sheet && IslandLeavesDrawn.Painting(sheet, away);

    public override void Drop(RaisedIsland island)
    {
        SolidTrunks.Drop(island.plan, SolidIslandTrees);
        var g = island.Of<Made>();
        foreach (var owner in g.trunkOwners.Values) SolidTrunks.Drop(owner, SolidIslandTrees);
        g.trunkOwners.Clear();
        g.stand?.Release();
        g.stand = null;
        g.arriving = null;
        g.lowNear = null;
        g.trunksNear = null;
    }
}
