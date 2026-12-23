// The Evening Door's broken rock as the game reads it (#1660): rock.bin, made beforehand by core/Experiments/E1660Door. The ring's skin in cubes 48 m wide, each at four finenesses and the whole ring at a fifth for the far view; which cube shows which by how far it is from the eye, the columns finer for longer; a curtain along each cube's edge, turned into the stone, so no crack shows between two finenesses; the skin the feet stand on; the fallen stones, a few shapes laid many times; and the ground's own heights where the rock changes them. Points are kept to a hundred and twenty eighth of a metre, and each flat face's look in one byte: how fresh (0 to 3), its tone (0 to 7), a soft bed, a column, a heap; and at each point how open it lies to the sky and the light round it.
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using UnityEngine;

public sealed class DoorRockSkin
{
    public Vector3[] at;
    public int[] tris;
    public byte[] look, open;
    public int Faces => look.Length;
}

public sealed class DoorRockShell
{
    public Vector3[] vertices, normals;
    public Color32[] looks;
    public byte[] marks, open;
    public int[] triangles, curtain;
}

public sealed class DoorRockCube
{
    public Vector3 lo, hi;
    public DoorRockSkin[] levels;
    public DoorRockSkin feet;
    public bool columns;
}

public struct DoorRockStone
{
    public Vector3 at;
    public Quaternion turn;
    public float size;
    public int shape;
    public bool fresh;
}

public sealed class DoorRock
{
    public const string FileName = "rock.bin";
    public const int Levels = 4, Magic = 0x44524F4B;
    public const float Cube = 48f, Under = 24f, Unit = 1f / 128f, Crease = 0.86f, SameWay = 0.005f, CurtainPast = 0.35f, StonesShown = 190f, ColumnsFiner = 1.9f, ColumnsFinest = 90f;
    public static readonly float[] ShownTo = { 90f, 300f, 800f, 2000f };
    public static readonly float[] CurtainDeep = { 0.7f, 1.2f, 2.4f };
    public static readonly float[] Errors = { 0.05f, 0.3f, 1f, 2.4f, 4.6f };

    public readonly List<DoorRockCube> cubes = new();
    public DoorRockSkin far;
    public Vector3[][] shapes;
    public int[][] shapeFaces;
    public DoorRockStone[] stones;
    public ushort[] ground;
    public const int GroundSide = 641;

    public static float Off(DoorRockCube c, Vector3 eye)
    {
        var near = Vector3.Max(c.lo, Vector3.Min(c.hi, eye));
        return (near - eye).magnitude;
    }

    public static int LevelAt(DoorRockCube c, Vector3 eye)
    {
        float off = Off(c, eye);
        for (int k = 0; k < Levels - 1; k++)
            if (off < FinerWithin(c.columns, k)) return k;
        return Levels - 1;
    }

    public static float FinerWithin(bool columns, int level) => !columns ? ShownTo[level] : level == 0 ? ColumnsFinest : ShownTo[level] * ColumnsFiner;

    public static int LevelAt(float off)
    {
        for (int k = 0; k < Levels; k++)
            if (off < ShownTo[k]) return k;
        return Levels;
    }

    public static bool Shows(in DoorRockStone s, Vector3 eye) => (s.at - eye).sqrMagnitude < StonesShown * StonesShown * s.size * s.size;

    public bool FarOnly(Vector3 eye)
    {
        foreach (var c in cubes)
            if (Off(c, eye) < ShownTo[Levels - 1]) return false;
        return true;
    }

    public static DoorRock Read(string folder) => Of(File.ReadAllBytes(Path.Combine(folder, FileName)));

    public static DoorRock Of(byte[] packed)
    {
        using var open = new DeflateStream(new MemoryStream(packed), CompressionMode.Decompress);
        using var all = new MemoryStream();
        open.CopyTo(all);
        all.Position = 0;
        using var r = new BinaryReader(all);
        if (r.ReadInt32() != Magic) throw new FormatException("this is not the Evening Door's rock");
        var rock = new DoorRock();
        for (int n = r.ReadInt32(); n > 0; n--)
        {
            var c = new DoorRockCube { levels = new DoorRockSkin[Levels], lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue };
            for (int k = 0; k < Levels; k++) c.levels[k] = Skin(r);
            c.feet = Skin(r);
            foreach (var p in c.levels[0].at)
            {
                c.lo = Vector3.Min(c.lo, p);
                c.hi = Vector3.Max(c.hi, p);
            }
            int drums = 0;
            foreach (byte l in c.levels[1].look)
                if ((l & 64) != 0) drums++;
            c.columns = 2 * drums > c.levels[1].Faces;
            rock.cubes.Add(c);
        }
        rock.far = Skin(r);
        int shapes = r.ReadInt32();
        rock.shapes = new Vector3[shapes][];
        rock.shapeFaces = new int[shapes][];
        for (int s = 0; s < shapes; s++)
        {
            rock.shapes[s] = new Vector3[r.ReadInt32()];
            for (int k = 0; k < rock.shapes[s].Length; k++) rock.shapes[s][k] = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
            rock.shapeFaces[s] = new int[r.ReadInt32()];
            for (int k = 0; k < rock.shapeFaces[s].Length; k++) rock.shapeFaces[s][k] = r.ReadByte();
        }
        rock.stones = new DoorRockStone[r.ReadInt32()];
        for (int k = 0; k < rock.stones.Length; k++)
        {
            var at = new Vector3(r.ReadInt16(), r.ReadInt16(), r.ReadInt16()) / 32f;
            var turn = new Quaternion(r.ReadSByte(), r.ReadSByte(), r.ReadSByte(), r.ReadSByte());
            float long1 = Mathf.Sqrt(turn.x * turn.x + turn.y * turn.y + turn.z * turn.z + turn.w * turn.w);
            byte shape = r.ReadByte();
            rock.stones[k] = new DoorRockStone { at = at, turn = new Quaternion(turn.x / long1, turn.y / long1, turn.z / long1, turn.w / long1), shape = shape & 127, fresh = shape > 127, size = r.ReadUInt16() / 1024f };
        }
        rock.ground = new ushort[GroundSide * GroundSide];
        for (int k = 0; k < rock.ground.Length; k++) rock.ground[k] = r.ReadUInt16();
        return rock;
    }

    static uint Whole(BinaryReader r)
    {
        uint v = 0;
        for (int s = 0; ; s += 7)
        {
            byte b = r.ReadByte();
            v |= (uint)(b & 127) << s;
            if (b < 128) return v;
        }
    }

    static DoorRockSkin Skin(BinaryReader r)
    {
        int n = (int)Whole(r), t = (int)Whole(r);
        var s = new DoorRockSkin { at = new Vector3[n], tris = new int[3 * t] };
        var axes = new int[3][];
        for (int a = 0; a < 3; a++)
        {
            axes[a] = new int[n];
            int v = 0;
            for (int k = 0; k < n; k++)
            {
                uint z = Whole(r);
                v += (int)(z >> 1) ^ -(int)(z & 1);
                axes[a][k] = v;
            }
        }
        for (int k = 0; k < n; k++) s.at[k] = new Vector3(axes[0][k], axes[1][k], axes[2][k]) * Unit;
        int fresh = 0;
        for (int k = 0; k < s.tris.Length; k++)
        {
            int back = (int)Whole(r);
            s.tris[k] = fresh - back;
            if (back == 0) fresh++;
        }
        s.look = r.ReadBytes(t);
        s.open = r.ReadBytes(n);
        return s;
    }

    public IEnumerable<(Vector3 at, float room)> Ledges()
    {
        foreach (var c in cubes)
        {
            var s = c.levels[1];
            for (int t = 0; t < s.Faces; t++)
            {
                Vector3 a = s.at[s.tris[3 * t]], b = s.at[s.tris[3 * t + 1]], d = s.at[s.tris[3 * t + 2]], n = Vector3.Cross(b - a, d - a), m = (a + b + d) / 3f;
                float area = 0.5f * n.magnitude;
                if (m.y < 9f || area < 1.2f || n.y < 0.8f * 2f * area || (s.look[t] & 3) == 3) continue;
                yield return (m, area);
            }
        }
    }

    public bool Ground(Vector2 p, out float height, out bool rocky)
    {
        float u = Mathf.Clamp((p.x + 640f) / 2f, 0f, GroundSide - 1.01f), v = Mathf.Clamp((p.y + 640f) / 2f, 0f, GroundSide - 1.01f);
        int i = (int)u, j = (int)v, k = j * GroundSide + i;
        height = 0f;
        bool all = Heights(ground[k], out float a, out bool ra) & Heights(ground[k + 1], out float b, out bool rb) & Heights(ground[k + GroundSide], out float c, out bool rc) & Heights(ground[k + GroundSide + 1], out float d, out bool rd);
        rocky = ra && rb && rc && rd;
        if (all) height = Mathf.Lerp(Mathf.Lerp(a, b, u - i), Mathf.Lerp(c, d, u - i), v - j);
        return all;
    }

    static bool Heights(ushort v, out float height, out bool rocky)
    {
        rocky = (v & 1) != 0;
        height = (v >> 1) / 64f - 60f;
        return v != 0;
    }

    public static DoorRockShell Shell(DoorRockSkin s, int level = Levels)
    {
        var face = new Vector3[s.Faces];
        var around = new List<int>[s.at.Length];
        for (int t = 0; t < face.Length; t++)
        {
            Vector3 a = s.at[s.tris[3 * t]], b = s.at[s.tris[3 * t + 1]], c = s.at[s.tris[3 * t + 2]];
            face[t] = Vector3.Cross(b - a, c - a);
            for (int k = 0; k < 3; k++) (around[s.tris[3 * t + k]] ??= new List<int>(6)).Add(t);
        }
        var shell = new DoorRockShell { triangles = new int[s.tris.Length] };
        var vertices = new List<Vector3>(s.at.Length * 2);
        var normals = new List<Vector3>(s.at.Length * 2);
        var looks = new List<byte>(s.at.Length * 2);
        var open = new List<byte>(s.at.Length * 2);
        var made = new List<(int from, int to)>[s.at.Length];
        for (int t = 0; t < face.Length; t++)
        {
            var own = face[t].normalized;
            for (int k = 0; k < 3; k++)
            {
                int v = s.tris[3 * t + k];
                var sum = Vector3.zero;
                foreach (int o in around[v])
                    if (Vector3.Dot(face[o].normalized, own) > Crease) sum += face[o];
                sum = sum.sqrMagnitude > 1e-12f ? sum.normalized : Vector3.up;
                int at = -1;
                if (made[v] != null)
                    foreach (var (from, to) in made[v])
                        if (from == s.look[t] && (normals[to] - sum).sqrMagnitude < SameWay) at = to;
                if (at < 0)
                {
                    at = vertices.Count;
                    vertices.Add(s.at[v]);
                    normals.Add(sum);
                    looks.Add(s.look[t]);
                    open.Add(s.open == null ? (byte)255 : s.open[v]);
                    (made[v] ??= new List<(int, int)>(3)).Add((s.look[t], at));
                }
                shell.triangles[3 * t + k] = at;
            }
        }
        shell.curtain = Curtain(s, shell.triangles, vertices, normals, looks, open, CurtainDeep[Mathf.Min(level, CurtainDeep.Length - 1)]);
        shell.open = open.ToArray();
        shell.vertices = vertices.ToArray();
        shell.normals = normals.ToArray();
        shell.marks = looks.ToArray();
        shell.looks = System.Array.ConvertAll(shell.marks, Look);
        return shell;
    }

    public static Color32 Look(byte l) => new((byte)((l & 3) * 85), (byte)((l >> 2 & 7) * 36), (byte)((l & 32) != 0 ? 255 : 0), (byte)((l & 128) != 0 ? 255 : (l & 64) != 0 ? 128 : 0));

    static int[] Curtain(DoorRockSkin s, int[] drawn, List<Vector3> vertices, List<Vector3> normals, List<byte> looks, List<byte> open, float deep)
    {
        var edges = new Dictionary<(int, int), int>();
        for (int c = 0; c < s.tris.Length; c++)
        {
            int a = s.tris[c], b = s.tris[c - c % 3 + (c + 1) % 3];
            if (!edges.Remove((b, a))) edges[(a, b)] = c;
        }
        var hem = new List<int>();
        var into = new Dictionary<int, Vector3>();
        var faced = new Dictionary<int, Vector3>();
        foreach (var ((a, b), c) in edges)
        {
            var way = Vector3.Cross(s.at[b] - s.at[a], normals[drawn[c]]) + normals[drawn[c]] * -0.001f;
            foreach (var (v, d) in new[] { (a, drawn[c]), (b, drawn[c - c % 3 + (c + 1) % 3]) }) faced[v] = faced.TryGetValue(v, out var sum) ? sum + normals[d] : normals[d];
            into[a] = into.TryGetValue(a, out var had) ? had + way : way;
            into[b] = into.TryGetValue(b, out had) ? had + way : way;
        }
        foreach (var ((from, to), c) in edges)
        {
            int a = drawn[c], b = drawn[c - c % 3 + (c + 1) % 3], first = vertices.Count;
            foreach (var (v, own) in new[] { (a, from), (b, to) })
            {
                vertices.Add(vertices[v] - faced[own].normalized * deep + into[own].normalized * CurtainPast);
                normals.Add(normals[v]);
                looks.Add(looks[v]);
                open.Add(open[v]);
            }
            hem.AddRange(new[] { b, a, first, b, first, first + 1 });
        }
        return hem.ToArray();
    }
}
