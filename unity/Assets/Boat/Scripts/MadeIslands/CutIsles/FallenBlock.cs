using UnityEngine;

// A block that has fallen from a wall and lies at its foot (briefs 421 and 441): half its size each way, turned and leaning, its corners worn off; Solid is over nought inside it.
public readonly struct FallenBlock
{
    public const float Off = -9f;

    public readonly Vector3 at, size;
    public readonly float turn, tilt, reach;

    public FallenBlock(Vector3 at, Vector3 size, float turn, float tilt)
    {
        (this.at, this.size, this.turn, this.tilt) = (at, size, turn, tilt);
        reach = Mathf.Max(18f, 1.5f * (size.x + size.z) + 6f);
    }

    public float Solid(Vector3 p)
    {
        var q = p - at;
        if (Mathf.Abs(q.x) + Mathf.Abs(q.z) > reach) return Off;
        float c = Mathf.Cos(turn), s = Mathf.Sin(turn), x = q.x * c + q.z * s, z = q.z * c - q.x * s, y = q.y + tilt * x;
        float a = Mathf.Abs(x) - size.x, b = Mathf.Abs(y) - size.y, d = Mathf.Abs(z) - size.z, worn = 0.22f * size.y;
        float cut = Mathf.Max(a, Mathf.Max(b, d)), corner = (Mathf.Abs(x) / size.x + Mathf.Abs(y) / size.y + Mathf.Abs(z) / size.z - 2.25f) * worn * 1.6f;
        return -Mathf.Max(cut, corner);
    }
}
