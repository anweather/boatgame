using System.Collections.Generic;
using UnityEngine;

// An ordinary island's plants as they are drawn (#202), the half the core holds: every kind's shapes at their three levels made once and only for the kinds that stand, and the pieces put in squares, each piece's place worked out once; drawing them is IslandPlantStand.cs.
public sealed partial class IslandPlantStand
{
    public const float Square = 32f, FootLight = 0.75f;
    public const int Levels = 3;

    public static readonly Vector4 Tint = new Vector4(-7f, 7f, 0.86f, 1.14f);

    public sealed class Patch
    {
        public Vector3 low = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue), high = new Vector3(float.MinValue, float.MinValue, float.MinValue);
        public readonly Dictionary<int, List<Matrix4x4>> kinds = new();
    }

    public sealed class Laid
    {
        public readonly List<Patch> patches = new();
        public readonly SortedSet<int> slots = new();
    }

    const int MostShapes = 8;

    public static int Slot(IslandPlant kind, int shape) => (int)kind * MostShapes + shape;

    public static IslandPlant KindOf(int slot) => (IslandPlant)(slot / MostShapes);

    static readonly Dictionary<int, ForestShapes.Shape[]> made = new();

    public static ForestShapes.Shape[] ShapesOf(int slot)
    {
        lock (made)
        {
            if (made.TryGetValue(slot, out var known)) return known;
            var shapes = new ForestShapes.Shape[Levels];
            for (int l = 0; l < Levels; l++) shapes[l] = IslandPlantShapes.Make(KindOf(slot), slot % MostShapes, (IslandPlantShapes.Level)l);
            return made[slot] = shapes;
        }
    }

    public static void Prepare(List<PlantedPiece> pieces)
    {
        var slots = new HashSet<int>();
        foreach (var p in pieces)
            if (slots.Add(Slot(p.kind, p.shape))) ShapesOf(Slot(p.kind, p.shape));
    }

    public static Matrix4x4 Place(PlantedPiece p)
    {
        var turn = Quaternion.Euler(0f, p.turn, 0f);
        if (p.up.y < 0.9999f) turn = Quaternion.FromToRotation(Vector3.up, p.up) * turn;
        return Matrix4x4.TRS(p.at, turn, new Vector3(p.size, p.high, p.size));
    }

    public static Laid Lay(List<PlantedPiece> pieces, Vector3 centre = default)
    {
        var laid = new Laid();
        var bySquare = new Dictionary<long, Patch>();
        foreach (var p in pieces)
        {
            long key = ((long)Mathf.FloorToInt(p.at.x / Square) << 32) ^ (uint)Mathf.FloorToInt(p.at.z / Square);
            if (!bySquare.TryGetValue(key, out var patch))
            {
                bySquare[key] = patch = new Patch();
                laid.patches.Add(patch);
            }
            int slot = Slot(p.kind, p.shape);
            laid.slots.Add(slot);
            if (!patch.kinds.TryGetValue(slot, out var list)) patch.kinds[slot] = list = new List<Matrix4x4>();
            var place = Place(p);
            place.m03 += centre.x;
            place.m23 += centre.z;
            list.Add(place);
            float reach = IslandPlantShapes.ReachOf(p.kind) * p.size;
            patch.low = Vector3.Min(patch.low, p.at - new Vector3(reach, 1f, reach));
            patch.high = Vector3.Max(patch.high, p.at + new Vector3(reach, reach * 2f, reach));
        }
        foreach (var patch in laid.patches)
        {
            foreach (var places in patch.kinds.Values) places.TrimExcess();
            patch.low += centre;
            patch.high += centre;
        }
        return laid;
    }
}
