using System.Collections.Generic;
using UnityEngine;

// What lies where a meteor lands, in play (IStrikeTargets, D41): every boat about (Every<Boat>): one with patches (the ship's, PatchesShown) as them (PatchedBoat: the strike tears and heats her real patches), any other as a grid of points over her deck a half metre apart, heated and torn in name only, each holding a point inside her length and beam; the ground an island's where it stands over the sea's level (the chemistry cells there, a cell 1.5 m, until the valley isle's cells are in play), the sea elsewhere. The boats are where they are now, which is the landing tick, as the strike is resolved when it lands.
public sealed class MeteorTargets : IStrikeTargets
{
    readonly ISea theSea = SeaInScene.Handed;

    public const float PatchSpacing = 0.5f;

    public sealed class StruckBoat : IStruckBoat
    {
        public readonly Boat Boat;
        readonly int columns, rows;

        public StruckBoat(Boat boat)
        {
            Boat = boat;
            columns = Mathf.Max(1, Mathf.RoundToInt(boat.design.length / PatchSpacing));
            rows = Mathf.Max(1, Mathf.RoundToInt(boat.design.beam / PatchSpacing));
        }

        public int Id => Boat.GetInstanceID();

        public bool Holds(double x, double z, long tick) => HoldsLocal(Boat, new Vector3((float)x, 0f, (float)z));

        public int PatchCount => columns * rows;

        public (double x, double y, double z) PatchAt(int patch, long tick)
        {
            int c = patch % columns, r = patch / columns;
            var local = new Vector3(-Boat.design.beam / 2f + (r + 0.5f) * Boat.design.beam / rows, Boat.design.depth, -Boat.design.length / 2f + (c + 0.5f) * Boat.design.length / columns);
            var p = Boat.transform.TransformPoint(local);
            return (p.x, p.y, p.z);
        }

        public double DeckAt(double x, double z, long tick) => Boat.transform.TransformPoint(new Vector3(0f, MastLightning.DeckOf(Boat.design), 0f)).y;

        public bool Sheltered(int patch) => false;

        public string MaterialOf(int patch) => "";
    }

    public static bool HoldsLocal(Boat boat, Vector3 world)
    {
        var local = boat.transform.InverseTransformPoint(new Vector3(world.x, boat.transform.position.y, world.z));
        return Mathf.Abs(local.z) <= boat.design.length / 2f && Mathf.Abs(local.x) <= boat.design.beam / 2f;
    }

    public static IStruckBoat Of(Boat boat)
    {
        var shown = boat.GetComponent<PatchesShown>();
        if (shown == null || shown.Set == null || shown.Weather == null) return new StruckBoat(boat);
        var t = boat.transform;
        return new Patched(boat, new PatchedBoat(boat.GetInstanceID(), shown.Set, shown.Weather, t.TransformPoint, t.InverseTransformPoint, p => HoldsLocal(boat, p), MastLightning.DeckOf(boat.design), skin => BoatPatches.RoleOf(skin).part == BoatPatches.Part.Other));
    }

    public sealed class Patched : IStruckBoat
    {
        public readonly Boat Boat;
        readonly PatchedBoat patches;

        public Patched(Boat boat, PatchedBoat patches)
        {
            Boat = boat;
            this.patches = patches;
        }

        public int Id => patches.Id;
        public bool Holds(double x, double z, long tick) => patches.Holds(x, z, tick);
        public int PatchCount => patches.PatchCount;
        public (double x, double y, double z) PatchAt(int patch, long tick) => patches.PatchAt(patch, tick);
        public double DeckAt(double x, double z, long tick) => patches.DeckAt(x, z, tick);
        public bool Sheltered(int patch) => patches.Sheltered(patch);
        public string MaterialOf(int patch) => patches.MaterialOf(patch);
    }

    public static Patches PatchesOf(int id)
    {
        foreach (var b in Every<Boat>.All)
        {
            if (b == null || b.GetInstanceID() != id) continue;
            var shown = b.GetComponent<PatchesShown>();
            return shown != null ? shown.Set : null;
        }
        return null;
    }

    readonly List<IStruckBoat> boats = new();

    public IReadOnlyList<IStruckBoat> Boats => boats;

    public static MeteorTargets Now()
    {
        var targets = new MeteorTargets();
        foreach (var b in Every<Boat>.All)
            if (b != null && b.isActiveAndEnabled && !b.Stowed) targets.boats.Add(Of(b));
        return targets;
    }

    public static MeteorTargets Near(IReadOnlyList<(double x, double z, double reach)> landings)
    {
        var targets = new MeteorTargets();
        foreach (var b in Every<Boat>.All)
            if (b != null && b.isActiveAndEnabled && !b.Stowed && Reached(b, landings)) targets.boats.Add(Of(b));
        return targets;
    }

    public static bool Reached(Boat boat, IReadOnlyList<(double x, double z, double reach)> landings)
    {
        var at = boat.transform.position;
        double size = 2.0 * Mathf.Max(boat.design.length, boat.design.beam) + NearMargin;
        foreach (var (x, z, reach) in landings)
        {
            double dx = at.x - x, dz = at.z - z, within = reach + size;
            if (dx * dx + dz * dz <= within * within) return true;
        }
        return false;
    }

    public const double NearMargin = 10.0;

    public Boat BoatOf(int id)
    {
        foreach (var b in boats)
            if (b.Id == id) return BoatOf(b);
        return null;
    }

    public int IdOfShared(ulong shared)
    {
        foreach (var b in boats)
        {
            var boat = BoatOf(b);
            if (boat.Sharing.Shared != null && boat.Sharing.Shared.Id == shared) return b.Id;
        }
        return -1;
    }

    static Boat BoatOf(IStruckBoat b) => b is Patched p ? p.Boat : ((StruckBoat)b).Boat;

    public double SurfaceAt(double x, double z) => OverLand(x, z, out float ground) ? ground : theSea.Here ? theSea.HeightAt(new Vector3((float)x, 0f, (float)z)) : 0f;

    public static bool OverLand(double x, double z, out float groundY)
    {
        var islands = Islands.Instance;
        groundY = islands != null ? islands.HeightAt(new Vector2((float)x, (float)z)) : -100f;
        if (islands != null && groundY < IslandPlan.ShipsOver && islands.PlanAt(new Vector2((float)x, (float)z)) is { } plan && plan.Taken(new Vector2((float)x, (float)z))) groundY = IslandPlan.ShipsOver;
        float level = SeaInScene.Handed.Level;
        return groundY > level;
    }

    public StrikeGround GroundAt(double x, double z) =>
        OverLand(x, z, out _) ? StrikeGround.Cells(Mathf.FloorToInt((float)x / 1.5f), Mathf.FloorToInt((float)z / 1.5f)) : StrikeGround.Sea;
}
