// An island's palms drawn many at a time (F49, D53), the half the core holds: the stand's shader, how near its palms shade the ground and cast shadows, its levels and parts, and which side of each level's line a square of palms lies (the last line is each palm's own, TreeLevels.PalmFar, so no ring of them changes together); drawing them is PalmStand.cs.
public sealed partial class PalmStand
{
    public const string ShaderName = "Boat/Palm Stand";
    public const float ShadeNear = 120f, ShadowReach = 80f;
    public const int Levels = 3, Parts = 2;

    public const float ShadeSquare = 24f;

    public static int[] OneSided(int[] trunk, int[] fronds)
    {
        var tris = new int[trunk.Length + fronds.Length / 2];
        System.Array.Copy(trunk, tris, trunk.Length);
        int at = trunk.Length;
        for (int t = 0; t < fronds.Length; t += 6)
            for (int c = 0; c < 3; c++) tris[at++] = fronds[t + c];
        return tris;
    }

    public static bool Shades(float away) => away < ShadowReach;

    static readonly float[] Lines = { ShadowReach, TreeLevels.PalmWholeTo, TreeLevels.PalmPlainTo };

    public static int Side(float nearest, float farthest)
    {
        int side = 0;
        for (int k = 0; k < Lines.Length; k++)
        {
            if (farthest < (k == Lines.Length - 1 ? TreeLevels.PalmFar(1f) : Lines[k])) continue;
            if (nearest <= Lines[k]) return -1;
            side |= 1 << k;
        }
        return side;
    }
}
