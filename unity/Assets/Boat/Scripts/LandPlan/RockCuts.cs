// Shapes cut out of an island's broken rock by people's hands (703): a room, a niche, a stair hewn into a face. Whoever has one hands it in (IRockHewn) and it is asked for once the rock is worked out, so that a shape can be fitted to the very rock it is cut from; from then on every place inside a shape is air, in the skin that is drawn, in what one stands on and in what still holds. A Seen that is Unhewn is told the rock as it was before. Where nobody hands one in nothing is asked.
using System.Collections.Generic;
using UnityEngine;

public interface IRockHewn
{
    RockCuts Cut(BrokenCliffs of);
}

public interface IRockShape
{
    Vector3 Lo { get; }
    Vector3 Hi { get; }
    float Into(Vector3 p);
}

public sealed class RockCuts
{
    const float Beside = 0.02f;

    public readonly IRockShape[] shapes;

    public RockCuts(params IRockShape[] shapes) => this.shapes = shapes;

    static bool Within(IRockShape s, float x, float y, float z) => x >= s.Lo.x && x <= s.Hi.x && y >= s.Lo.y && y <= s.Hi.y && z >= s.Lo.z && z <= s.Hi.z;

    public bool Takes(float x, float y, float z)
    {
        foreach (var s in shapes)
            if (Within(s, x, y, z) && s.Into(new Vector3(x, y, z)) > 0f) return true;
        return false;
    }

    public uint TakesUp(float x, float y, float z, float every)
    {
        uint bits = 0u;
        foreach (var s in shapes)
        {
            if (x < s.Lo.x || x > s.Hi.x || z < s.Lo.z || z > s.Hi.z || y > s.Hi.y || y + 31f * every < s.Lo.y) continue;
            int from = Mathf.Max(0, Mathf.CeilToInt((s.Lo.y - y) / every)), to = Mathf.Min(31, Mathf.FloorToInt((s.Hi.y - y) / every));
            for (int k = from; k <= to; k++)
                if (s.Into(new Vector3(x, y + k * every, z)) > 0f) bits |= 1u << k;
        }
        return bits;
    }

    public bool Meets(Vector3 lo, Vector3 hi)
    {
        foreach (var s in shapes)
            if (s.Lo.x <= hi.x && s.Hi.x >= lo.x && s.Lo.y <= hi.y && s.Hi.y >= lo.y && s.Lo.z <= hi.z && s.Hi.z >= lo.z) return true;
        return false;
    }

    float Into(Vector3 p)
    {
        float most = float.MinValue;
        foreach (var s in shapes) most = Mathf.Max(most, s.Into(p));
        return most;
    }

    public Vector3 Slope(Vector3 p)
    {
        var way = new Vector3(Into(p + Vector3.right * Beside) - Into(p - Vector3.right * Beside), Into(p + Vector3.up * Beside) - Into(p - Vector3.up * Beside), Into(p + Vector3.forward * Beside) - Into(p - Vector3.forward * Beside));
        return way.sqrMagnitude > 1e-10f ? way.normalized : Vector3.up;
    }
}

public sealed partial class BrokenCliffs
{
    public RockCuts cuts { get; private set; }

    internal bool HewnWithin(Vector3 lo, float size) => cuts != null && cuts.Meets(lo, lo + Vector3.one * size);

    void CutAgain(IRockHewn hewn)
    {
        if (hewn == null) return;
        var filledLater = pockets;
        pockets = null;
        cuts = hewn.Cut(this);
        pockets = filledLater;
    }

    void Hew(IRockHewn hewn)
    {
        var made = hewn.Cut(this);
        if (made == null) return;
        cuts = made;
        int q = n - 1;
        foreach (var s in made.shapes)
        {
            int i0 = Mathf.Clamp(Mathf.FloorToInt((s.Lo.x + half) / step) - 1, 0, q - 1), i1 = Mathf.Clamp(Mathf.FloorToInt((s.Hi.x + half) / step) + 1, 0, q - 1);
            int j0 = Mathf.Clamp(Mathf.FloorToInt((s.Lo.z + half) / step) - 1, 0, q - 1), j1 = Mathf.Clamp(Mathf.FloorToInt((s.Hi.z + half) / step) + 1, 0, q - 1);
            for (int j = j0; j <= j1; j++)
                for (int i = i0; i <= i1; i++) Opens(j * q + i);
        }
        ForgetLowest();
    }
}
