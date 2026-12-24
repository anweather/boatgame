// The rock a place brings with it (PlaceRocks: the city above the clouds) as its isle raises it, for the bench to draw by the game's own rock shader (BrokenCliff.shader, _ROCK_GORGE): the chunks an eye would be shown, each at its own fineness, in one mesh whose corners are the game's (place, look, way), and the same faces once more as a plain shape that throws the shade. BENCH_ROCK_OVER=-60 leaves out what lies under that height, for a picture laid behind (--behind) that has it in its cloud.
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public sealed class RockLaid
{
    readonly PeakCliffs rock;
    public readonly List<(CliffPiece.Corner[] corners, int[] tris)> pieces = new();
    public readonly CliffLook look = CliffLook.Peak;

    static float Over => float.TryParse(System.Environment.GetEnvironmentVariable("BENCH_ROCK_OVER"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float over) ? over : float.MinValue;

    static int[] Kept(CliffPiece.Corner[] corners, int[] tris, float over)
    {
        var kept = new List<int>(tris.Length);
        for (int t = 0; t < tris.Length; t += 3)
            if (Mathf.Max(corners[tris[t]].at.y, Mathf.Max(corners[tris[t + 1]].at.y, corners[tris[t + 2]].at.y)) > over) kept.AddRange(new[] { tris[t], tris[t + 1], tris[t + 2] });
        return kept.ToArray();
    }

    public RockLaid(Vector3 eye)
    {
        float over = Over;
        rock = PeakRockTool.Raised(out _);
        var shown = Shown(rock.Chunks, eye - rock.Off);
        var made = new (CliffPiece.Corner[], int[])[shown.Count];
        LowWork.For(0, shown.Count, k =>
        {
            var piece = rock.Piece(shown[k], out _).rock;
            for (int i = 0; i < piece.corners.Length; i++) piece.corners[i].at += rock.Off;
            made[k] = (piece.corners, over > float.MinValue ? Kept(piece.corners, piece.tris, over) : piece.tris);
        });
        pieces.AddRange(made);
    }

    public static List<CliffKey> Shown(RockChunks chunks, Vector3 eye)
    {
        var shown = new List<CliffKey>();
        void Down(CliffKey key)
        {
            var under = chunks.Under(key);
            if (under.Length == 0 || chunks.Away(key, eye) >= chunks.Within(under[0])) shown.Add(key);
            else foreach (var u in under) Down(u);
        }
        foreach (var key in chunks.At(CliffKey.Coarsest)) Down(key);
        return shown;
    }

    public int Write(string folder)
    {
        using var corners = new BinaryWriter(new BufferedStream(File.Create(Path.Combine(folder, "rock.bin"))));
        using var tris = new BinaryWriter(new BufferedStream(File.Create(Path.Combine(folder, "rock-triangles.bin"))));
        int first = 0, count = 0;
        foreach (var (at, three) in pieces)
        {
            foreach (var c in at)
            {
                foreach (float f in new[] { c.at.x, c.at.y, c.at.z }) corners.Write(f);
                foreach (byte b in new[] { c.look.r, c.look.g, c.look.b, c.look.a, c.way.r, c.way.g, c.way.b, c.way.a }) corners.Write(b / 255f);
            }
            foreach (int t in three) tris.Write(first + t);
            first += at.Length;
            count += three.Length;
        }
        return count;
    }
}
