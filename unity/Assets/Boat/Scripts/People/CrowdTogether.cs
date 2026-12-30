using System.Collections.Generic;
using UnityEngine;

// Everybody of a crowd in one mesh (#607): each place in it (a slot) is one figure's corners, taken by whoever wears that figure this frame, and a slot's row says who they are: where they stand, what they do, whose colours (CrowdRow). So one draw shows people of any outfit, any figure and any look, and a figure's triangles are drawn for those alone who are seen. Which triangles go into which draw is a list a set (CrowdSet): the picture, those who fade, and the sun's shade of who stands near and of who stands farther. A frame that shows as many of each as the last hands the card nothing but the rows. Whoever stands to the side of the picture or behind it is left out of it, and whose shade falls where no shade is drawn is left out of that (Sees). Plain sums; CrowdTogetherDrawn hands them over.
public enum CrowdSet { Picture, Fading, ShadeNear, ShadeFar }

public sealed class CrowdShape
{
    public Vector3[] points, normals;
    public Vector2[] squares;
    public Vector4[] bones, seated;
    public Vector4[][] faces;
    public int[][] parts;

    public static CrowdShape Of(CrowdMesh mesh, Vector2[] squares, Vector4[] bones, Vector4[] seated, Vector4[][] faces = null, params int[][] more)
    {
        var parts = new int[1 + more.Length][];
        parts[0] = mesh.triangles;
        more.CopyTo(parts, 1);
        return new CrowdShape { points = mesh.points, normals = mesh.normals, squares = squares, bones = bones, seated = seated, faces = faces, parts = parts };
    }

    public static CrowdShape Of(CloakSheet sheet)
    {
        int count = sheet.corners.Length;
        var f = new CrowdShape { points = new Vector3[count], normals = new Vector3[count], squares = sheet.square, bones = sheet.corners, seated = new Vector4[count], parts = new[] { new int[count] } };
        for (int i = 0; i < count; i++) (f.points[i], f.normals[i], f.parts[0][i]) = (Vector3.up, Vector3.up, i);
        return f;
    }
}

public struct CrowdRow
{
    public const int Texels = 7;

    public Vector3 at;
    public float size;
    public Quaternion turn;
    public Vector4 now, was, who, neck, face;

    public static CrowdRow Of(in CrowdOne one, in LiveNow n, float size, float colours, int band, int bake, Vector3 neck, Vector3 face = default) => new()
    {
        at = n.at, size = size, turn = n.Turned,
        now = new Vector4(one.now.from, one.now.to, one.now.share, one.share), was = new Vector4(one.was.from, one.was.to, one.was.share, one.seatUp),
        who = new Vector4(colours, one.headTurn, one.hat ? 1f : 0f, band), neck = new Vector4(neck.x, neck.y, neck.z, bake), face = face,
    };

    public static CrowdRow Of(in CloakOne one, in LiveNow n, float size, float colours, int band, int bake) => new()
    {
        at = n.at, size = size, turn = n.Turned,
        now = new Vector4(one.now.from, one.now.to, one.now.share, one.share), was = new Vector4(one.was.from, one.was.to, one.was.share, one.seatUp),
        who = new Vector4(colours, one.headTurn, one.hood ? 1f : 0f, band), neck = new Vector4(0f, 0f, 0f, bake), face = new Vector4(one.neck.x, one.neck.y, one.neck.z, one.clock),
    };

    public readonly void To(Vector4[] rows, int slot)
    {
        int k = slot * Texels;
        rows[k] = new Vector4(at.x, at.y, at.z, size);
        rows[k + 1] = new Vector4(turn.x, turn.y, turn.z, turn.w);
        rows[k + 2] = now;
        rows[k + 3] = was;
        rows[k + 4] = who;
        rows[k + 5] = neck;
        rows[k + 6] = face;
    }
}

public sealed class CrowdTogether
{
    public const int Sets = 4, LeastSlots = 64, LeastCorners = 16384;
    const float Round = 1.5f;

    readonly List<CrowdShape> figures = new();
    readonly List<List<int>> slotsOf = new();
    readonly List<int> taken = new(), starts = new(), figureOf = new();
    readonly List<int> fresh = new();
    readonly List<(int slot, int part)>[] now = Lists(), was = Lists();
    readonly Vector3[] lo = new Vector3[Sets], hi = new Vector3[Sets];
    readonly int[] from = new int[Sets], count = new int[Sets];
    int used;

    public Vector4[] rows = new Vector4[LeastSlots * CrowdRow.Texels];
    public int[] triangles = new int[0];
    public int Corners { get; private set; }
    public int Room { get; private set; } = LeastCorners;
    public int Slots => starts.Count;
    public int Rows => rows.Length / CrowdRow.Texels;
    public int Indices { get; private set; }
    public bool Changed { get; private set; }
    public bool Anew { get; private set; } = true;
    public IReadOnlyList<int> Fresh => fresh;

    static List<(int, int)>[] Lists()
    {
        var all = new List<(int, int)>[Sets];
        for (int k = 0; k < Sets; k++) all[k] = new List<(int, int)>();
        return all;
    }

    public int Add(CrowdShape figure)
    {
        figures.Add(figure);
        slotsOf.Add(new List<int>());
        taken.Add(0);
        return figures.Count - 1;
    }

    public void Begin()
    {
        if (Corners > LeastCorners && used * 2 < Corners) Forget();
        for (int k = 0; k < taken.Count; k++) taken[k] = 0;
        for (int k = 0; k < Sets; k++)
        {
            now[k].Clear();
            lo[k] = Vector3.one * float.MaxValue;
            hi[k] = Vector3.one * float.MinValue;
        }
        used = 0;
    }

    void Forget()
    {
        foreach (var s in slotsOf) s.Clear();
        starts.Clear();
        figureOf.Clear();
        fresh.Clear();
        foreach (var w in was) w.Clear();
        Corners = 0;
        Anew = true;
    }

    public int Stand(int figure, in CrowdRow row)
    {
        var own = slotsOf[figure];
        int size = figures[figure].points.Length, nth = taken[figure]++;
        used += size;
        if (nth == own.Count)
        {
            own.Add(starts.Count);
            fresh.Add(starts.Count);
            starts.Add(Corners);
            figureOf.Add(figure);
            Corners += size;
            while (Corners > Room) (Room, Anew) = (Room * 2, true);
            while (starts.Count > Rows) System.Array.Resize(ref rows, rows.Length * 2);
        }
        row.To(rows, own[nth]);
        return own[nth];
    }

    public void Show(int slot, CrowdSet set, in CrowdRow row, int part = 0)
    {
        int k = (int)set;
        now[k].Add((slot, part));
        var (a, b) = Box(row.at, row.size);
        lo[k] = Vector3.Min(lo[k], a);
        hi[k] = Vector3.Max(hi[k], b);
    }

    public static (Vector3 lo, Vector3 hi) Box(Vector3 at, float size)
    {
        float round = Round * Mathf.Max(1f, size);
        return (at + Vector3.up * size - Vector3.one * round, at + Vector3.up * size + Vector3.one * round);
    }

    public void End()
    {
        Changed = Anew || fresh.Count > 0;
        for (int k = 0; k < Sets && !Changed; k++) Changed = !Same(now[k], was[k]);
        if (!Changed) return;
        Indices = 0;
        for (int k = 0; k < Sets; k++)
        {
            from[k] = Indices;
            foreach (var (slot, part) in now[k]) Indices += figures[figureOf[slot]].parts[part].Length;
            count[k] = Indices - from[k];
            was[k].Clear();
            was[k].AddRange(now[k]);
        }
        if (triangles.Length < Indices) triangles = new int[Mathf.Max(Indices, triangles.Length * 2)];
        int at = 0;
        for (int k = 0; k < Sets; k++)
            foreach (var (slot, part) in now[k])
            {
                int start = starts[slot];
                foreach (int i in figures[figureOf[slot]].parts[part]) triangles[at++] = start + i;
            }
    }

    static bool Same(List<(int slot, int part)> a, List<(int slot, int part)> b)
    {
        if (a.Count != b.Count) return false;
        for (int i = 0; i < a.Count; i++)
            if (a[i] != b[i]) return false;
        return true;
    }

    public void Handed()
    {
        fresh.Clear();
        Anew = false;
    }

    public (int from, int count) Drawn(CrowdSet set) => now[(int)set].Count == 0 ? (0, 0) : (from[(int)set], count[(int)set]);

    public (Vector3 lo, Vector3 hi) Bounds(CrowdSet set) => (lo[(int)set], hi[(int)set]);

    public (int start, int count) Laid(int slot) => (starts[slot], figures[figureOf[slot]].points.Length);

    public void Corner(int slot, CrowdCorner[] into)
    {
        var f = figures[figureOf[slot]];
        for (int v = 0; v < f.points.Length; v++) into[v] = new CrowdCorner { at = f.points[v], way = f.normals[v], square = f.squares[v], bones = new Vector4(f.bones[v].x, f.bones[v].y, f.bones[v].z, slot), seated = f.seated[v] };
    }

    public void Face(int slot, CrowdFaceCorner[] into)
    {
        var f = figures[figureOf[slot]];
        for (int v = 0; v < f.points.Length; v++) into[v] = new CrowdFaceCorner { lids = f.faces[0][v], opens = f.faces[1][v], rounds = f.faces[2][v] };
    }
}
