using System.Collections.Generic;
using UnityEngine;

// Everything firm on the castle island joined into one shape a square of ground (#1823): thousands of boxes and wedges, each an object of its own, took the game many seconds to lay; as some hundred and fifty shapes they are cooked beside the game and laid in a few frames. A thing belongs to the square its middle stands in, whole.
public sealed class CastleFirmLaid
{
    public const float Square = 48f;

    public sealed class Cell
    {
        public readonly List<Vector3> at = new();
        public readonly List<int> tris = new();
        public int things;
    }

    public readonly List<Cell> cells = new();

    public CastleFirmLaid(List<CastleFirm> all)
    {
        var by = new Dictionary<(int, int), Cell>();
        foreach (var f in all)
        {
            var key = (Mathf.FloorToInt(f.middle.x / Square), Mathf.FloorToInt(f.middle.z / Square));
            if (!by.TryGetValue(key, out var cell)) cells.Add(by[key] = cell = new Cell());
            int first = cell.at.Count;
            var turn = Quaternion.Euler(0f, f.yaw, 0f);
            foreach (var c in f.Corners()) cell.at.Add(f.middle + turn * c);
            foreach (int t in CastleFirm.Faces) cell.tris.Add(first + t);
            cell.things++;
        }
    }
}
