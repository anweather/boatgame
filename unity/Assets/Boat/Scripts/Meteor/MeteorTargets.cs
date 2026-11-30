using System.Collections.Generic;
using UnityEngine;

// What lies where a meteor lands, in play (IStrikeTargets, D41): every boat about (Every<Boat>) as a grid of points over her deck a half metre apart standing in for her patches until D38's come, holding a point inside her length and beam; the ground an island's where it stands over the sea's level (the chemistry cells there, a cell 1.5 m, until the valley isle's cells are in play), the sea elsewhere. The boats are where they are now, which is the landing tick, as the strike is resolved when it lands.
public sealed class MeteorTargets : IStrikeTargets
{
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

        public bool Holds(double x, double z, long tick)
        {
            var local = Boat.transform.InverseTransformPoint(new Vector3((float)x, Boat.transform.position.y, (float)z));
            return Mathf.Abs(local.z) <= Boat.design.length / 2f && Mathf.Abs(local.x) <= Boat.design.beam / 2f;
        }

        public int PatchCount => columns * rows;

        public (double x, double y, double z) PatchAt(int patch, long tick)
        {
            int c = patch % columns, r = patch / columns;
            var local = new Vector3(-Boat.design.beam / 2f + (r + 0.5f) * Boat.design.beam / rows, Boat.design.depth, -Boat.design.length / 2f + (c + 0.5f) * Boat.design.length / columns);
            var p = Boat.transform.TransformPoint(local);
            return (p.x, p.y, p.z);
        }
    }

    readonly List<IStruckBoat> boats = new();

    public IReadOnlyList<IStruckBoat> Boats => boats;

    public static MeteorTargets Now()
    {
        var targets = new MeteorTargets();
        foreach (var b in Every<Boat>.All)
            if (b != null && b.isActiveAndEnabled && !b.Stowed) targets.boats.Add(new StruckBoat(b));
        return targets;
    }

    public Boat BoatOf(int id)
    {
        foreach (var b in boats)
            if (b.Id == id) return ((StruckBoat)b).Boat;
        return null;
    }

    public int IdOfShared(ulong shared)
    {
        foreach (var b in boats)
        {
            var boat = ((StruckBoat)b).Boat;
            if (boat.Shared != null && boat.Shared.Id == shared) return b.Id;
        }
        return -1;
    }

    public static bool OverLand(double x, double z, out float groundY)
    {
        var islands = Islands.Instance;
        groundY = islands != null ? islands.HeightAt(new Vector2((float)x, (float)z)) : -100f;
        float level = Sea.Instance != null ? Sea.Instance.level : 0f;
        return groundY > level;
    }

    public StrikeGround GroundAt(double x, double z) =>
        OverLand(x, z, out _) ? StrikeGround.Cells(Mathf.FloorToInt((float)x / 1.5f), Mathf.FloorToInt((float)z / 1.5f)) : StrikeGround.Sea;
}
