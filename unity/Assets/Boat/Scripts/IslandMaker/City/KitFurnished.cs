using System.Collections.Generic;
using UnityEngine;

// What a room is asked to hold (KitWant, by KitZone) and the room as it was furnished (KitRoomPlan.Furnish).
public enum KitZone { Middle, Back, Left, Right, BackLeft, BackRight, FrontLeft, FrontRight, ByDoor, ByHearth, ByTable, ByBench }

public readonly struct KitWant
{
    public readonly string piece;
    public readonly int form;
    public readonly KitZone zone;
    public readonly bool must;
    public readonly string instead;

    public KitWant(string piece, int form, KitZone zone, bool must = false, string instead = null)
    {
        this.piece = piece;
        this.form = form;
        this.zone = zone;
        this.must = must;
        this.instead = instead;
    }
}

public sealed class KitPlaced
{
    public string piece;
    public int form;
    public KitZone zone;
    public Vector3 at;
    public float turn;
    public Vector2 lo, hi;
    public KitRecipe recipe;
}

public sealed class KitFurnished
{
    public KitRecipe room;
    public string layout = "";
    public bool mirrored;
    public KitHousehold household;
    public readonly List<KitPlaced> placed = new();
    public readonly List<KitUse> uses = new();
    public readonly List<KitSolid> solids = new();
    public readonly List<string> left = new(), instead = new();
    public readonly List<int> dropped = new();
    public int walkCells, walkBare;

    public KitMesh Mesh(bool withRoom)
    {
        var m = new KitMesh();
        if (withRoom) AddRoom(m, Vector3.zero, Quaternion.identity);
        foreach (var s in solids) m.Add(s, Vector3.zero, Quaternion.identity);
        return m;
    }

    public void AddRoom(KitMesh m, Vector3 corner, Quaternion turn, bool mirroredLaid = false)
    {
        float mf = mirroredLaid ? room.frontage : float.NaN;
        foreach (var s in room.near) m.Add(s, corner, turn, mf);
        foreach (var s in room.within) m.Add(s.Looked(s.look + KitMesh.Indoors), corner, turn, mf);
        var gone = new HashSet<int>(dropped);
        for (int k = 0; k < room.inside.Count; k++)
            if (!gone.Contains(k)) m.Add(room.inside[k], corner, turn, mf);
    }

    public int Triangles
    {
        get
        {
            var m = new KitMesh();
            foreach (var s in solids) m.Add(s, Vector3.zero, Quaternion.identity);
            return m.Triangles;
        }
    }

    public string Fingerprint
    {
        get
        {
            var parts = new List<string> { layout, mirrored ? "m" : "r" };
            foreach (var p in placed) parts.Add($"{p.piece}/{p.form}@{Mathf.RoundToInt(p.at.x * 5f)},{Mathf.RoundToInt(p.at.z * 5f)},{Mathf.RoundToInt(p.turn)}");
            return string.Join(";", parts);
        }
    }

    public string Pieces
    {
        get
        {
            var counts = new SortedDictionary<string, int>();
            foreach (var p in placed)
            {
                string k = $"{p.piece} {(char)('a' + p.form)}";
                counts[k] = counts.TryGetValue(k, out int n) ? n + 1 : 1;
            }
            var said = new List<string>();
            foreach (var c in counts) said.Add(c.Value > 1 ? $"{c.Value} x {c.Key}" : c.Key);
            return string.Join(", ", said);
        }
    }
}
