extern alias game;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;

// The game's ReefShape listened to: ReefGrowing grows its reef into this one, which hands every call on to the game's own and writes down what was asked for, where, how large, in what colour and from what scatter, so that the page can grow the very same reef by the same code.
public struct ReefTold
{
    public const int Bytes = 16;
    public int what;
    public Vector3 at;
    public float size, lumps;
    public Color colour;
    public uint scatter;

    public readonly void Write(MemoryStream[] into, Vector3 off)
    {
        int k = 0;
        void Of(int v, int many)
        {
            for (int b = 0; b < many; b++) into[k++].WriteByte((byte)(v >> (8 * b)));
        }
        static int C(float v) => Mathf.RoundToInt(Mathf.Clamp01(v / 1.2f) * 255f);
        Of(what | Mathf.RoundToInt(lumps * 40f) << 3, 1);
        Of(Mathf.RoundToInt(off.x * 1000f), 2);
        Of(Mathf.RoundToInt((off.y + 60f) * 1000f), 2);
        Of(Mathf.RoundToInt(off.z * 1000f), 2);
        Of(Mathf.RoundToInt(size * 1000f), 2);
        Of(C(colour.r), 1);
        Of(C(colour.g), 1);
        Of(C(colour.b), 1);
        Of((int)scatter, 4);
    }
}

public sealed class ReefShape
{
    static readonly FieldInfo Scatter = typeof(game::ReefShape).GetField("scatter", BindingFlags.NonPublic | BindingFlags.Instance);

    readonly game::ReefShape own;
    public readonly List<ReefTold> told = new();

    public ReefShape(int seed) => own = new game::ReefShape(seed);

    public List<Vector3> verts => own.verts;

    public void Again(int seed) => own.Again(seed);

    public float Next() => own.Next();

    void Tell(int what, Vector3 at, float size, Color colour, float lumps = 0f) => told.Add(new ReefTold { what = what, at = at, size = size, colour = colour, lumps = lumps, scatter = (uint)Scatter.GetValue(own) });

    public void Branching(Vector3 at, float size, Color c)
    {
        Tell(0, at, size, c);
        own.Branching(at, size, c);
    }

    public void Boulder(Vector3 at, float size, Color c, float lumps)
    {
        Tell(1, at, size, c, lumps);
        own.Boulder(at, size, c, lumps);
    }

    public void Table(Vector3 at, float size, Color c)
    {
        Tell(2, at, size, c);
        own.Table(at, size, c);
    }

    public void Plate(Vector3 at, float size, Color c)
    {
        Tell(3, at, size, c);
        own.Plate(at, size, c);
    }

    public void Fan(Vector3 at, float size, Color c)
    {
        Tell(4, at, size, c);
        own.Fan(at, size, c);
    }

    public void Grass(Vector3 at, float size, Color c)
    {
        Tell(5, at, size, c);
        own.Grass(at, size, c);
    }
}
