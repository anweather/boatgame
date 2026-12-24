using UnityEngine;

// From where the hollow's lake is seen (-hollow), a bit for each cell of the hall's box of light, worked out once by lines of sight when the hollow is kept: its still water shows the hall a second time, upside down under it, and that second hall is drawn only where somebody could see it.
public sealed class LakeSeen
{
    public const float Every = 14f, Lifted = 0.05f;

    public readonly int[] bits;
    readonly DarkBox box;

    public LakeSeen(DarkBox box, int[] bits)
    {
        this.box = box;
        this.bits = bits;
    }

    public static LakeSeen Of(DarkBox box, RayTree tree, System.Func<Vector3, bool> water, System.Func<Vector3, bool> rock)
    {
        var on = new System.Collections.Generic.List<Vector3>();
        for (float x = -150f; x < 130f; x += Every)
            for (float z = -112f; z < 60f; z += Every)
                if (water(new Vector3(x, 0f, z))) on.Add(new Vector3(x, Lifted, z));
        var seen = new bool[box.Count];
        LowWork.For(0, seen.Length, i =>
        {
            var from = box.Middle(i);
            if (from.y < 0f || rock(from)) return;
            var stack = new int[RayTree.Deepest];
            foreach (var p in on)
            {
                var to = p - from;
                float far = to.magnitude;
                if (far > 1f && !tree.Free(from, to / far, far - 0.2f, stack)) continue;
                seen[i] = true;
                return;
            }
        });
        var bits = new int[(seen.Length + 31) / 32];
        for (int i = 0; i < seen.Length; i++)
            if (seen[i]) bits[i >> 5] |= 1 << (i & 31);
        return new LakeSeen(box, bits);
    }

    bool Bit(int x, int y, int z)
    {
        if (x < 0 || y < 0 || z < 0 || x >= box.across || y >= box.up || z >= box.deep) return false;
        int i = (z * box.up + y) * box.across + x;
        return (bits[i >> 5] >> (i & 31) & 1) != 0;
    }

    public bool From(Vector3 eye)
    {
        if (!box.Holds(eye)) return true;
        var at = eye - box.low;
        int x = Mathf.FloorToInt(at.x / box.size.x * box.across), y = Mathf.FloorToInt(at.y / box.size.y * box.up), z = Mathf.FloorToInt(at.z / box.size.z * box.deep);
        for (int dx = -1; dx <= 1; dx++)
            for (int dy = -1; dy <= 1; dy++)
                for (int dz = -1; dz <= 1; dz++)
                    if (Bit(x + dx, y + dy, z + dz)) return true;
        return false;
    }
}
