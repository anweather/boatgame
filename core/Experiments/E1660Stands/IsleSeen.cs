// A place on an island's broken cliffs drawn as the game would lay it out (#1660): the pieces of each fineness by how far they lie from the eye, with their stones, under the experiment's own light, sea and plain paint.
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public sealed class IsleSeen
{
    readonly Rays rays;
    readonly List<Color32> looks = new();
    const int Ground = -1;

    public IsleSeen(IslandCliffs rock, Vector3 eye, float reach)
    {
        var keys = new List<CliffKey>();
        void Down(CliffKey key)
        {
            if (key.Away(eye) > reach) return;
            var under = rock.Chunks.Under(key);
            if (key.level < CliffKey.Finest && under.Length > 0 && key.Away(eye) < rock.Chunks.Within(under[0]))
                foreach (var k in under) Down(k);
            else keys.Add(key);
        }
        foreach (var key in rock.Chunks.At(0)) Down(key);
        var pieces = new CliffPiece[keys.Count];
        Parallel.For(0, keys.Count, k => pieces[k] = rock.Piece(keys[k], out _));
        var at = new List<Vector3>();
        var tris = new List<int>();
        var marks = new List<int>();
        foreach (var p in pieces)
            foreach (var part in new[] { p.rock, p.ground })
            {
                int from = at.Count;
                at.AddRange(part.corners.Select(c => c.at));
                for (int t = 0; t < part.tris.Length; t += 3)
                {
                    for (int c = 0; c < 3; c++) tris.Add(from + part.tris[t + c]);
                    marks.Add(part == p.ground ? Ground : looks.Count);
                    looks.Add(part.corners[part.tris[t]].look);
                }
            }
        var of = rock.cliffs;
        int first = at.Count, n = of.n;
        for (int k = 0; k < n * n; k++) at.Add(of.Point(k % n, k / n));
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                if (of.hole[j * (n - 1) + i] || (of.Point(i, j) - eye).magnitude > reach * 1.4f) continue;
                int a = first + j * n + i;
                tris.AddRange(new[] { a, a + n, a + 1, a + 1, a + n, a + n + 1 });
                marks.Add(Ground);
                marks.Add(Ground);
            }
        rays = new Rays(at, tris, marks);
    }

    Glow Paint(int mark, Vector3 at, Vector3 n, float far)
    {
        float grain = far < 120f ? 0.6f * Shaping.Noise((at.x + at.y) / 0.25f, (at.z - at.y) / 0.25f, 71) : 0f, broad = Shaping.Noise((at.x + 0.6f * at.z) / 14f, (at.y + 0.5f * at.z) / 11f, 73);
        if (mark == Ground) return (at.y < 2f ? new Glow(0.45f, 0.38f, 0.27f) : new Glow(0.08f, 0.11f, 0.035f)) * (0.9f + 0.2f * grain);
        var look = looks[mark];
        var rock = new Glow(0.34f, 0.32f, 0.27f) * (0.75f + 0.4f * look.g / 255f + 0.15f * broad + 0.15f * grain);
        rock = Glow.Lerp(rock, new Glow(0.5f, 0.47f, 0.4f), look.r / 255f * 0.6f);
        return at.y < 1.2f ? rock * 0.45f : rock;
    }

    public void Draw(Vector3 eye, Vector3 look, float lens, int wide, string path) => new Picture { eye = eye, look = look, lens = lens, wide = wide, high = wide * 9 / 16, each = 2, skies = 2, sea = 0f, sunHigh = 48f, sunFrom = 215f, paint = Paint }.Draw(rays, path);
}
