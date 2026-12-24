// Where an island's tallest face of broken cliff stands open to the sea (#1660): its foot, its top, the way it looks and how tall it is, for a picture or a test to go to.
using UnityEngine;

public static class CliffFaces
{
    public static (Vector3 foot, Vector3 face, Vector3 outward, float tall) Tallest(BrokenCliffsIsle isle, BrokenCliffs broken)
    {
        int n = isle.n;
        float most = 0f;
        (Vector3, Vector3, Vector3, float) best = default;
        float H(Vector2 p) => broken.Drawn(p.x, p.y);
        for (int j = 2; j < n - 2; j++)
            for (int i = 2; i < n - 2; i++)
            {
                if (!broken.hole[j * (n - 1) + i]) continue;
                var p = new Vector2(i * isle.step - isle.half, j * isle.step - isle.half);
                var g = new Vector2(H(p + new Vector2(4f, 0f)) - H(p - new Vector2(4f, 0f)), H(p + new Vector2(0f, 4f)) - H(p - new Vector2(0f, 4f)));
                if (g.magnitude < 10f) continue;
                var o = -g.normalized;
                var foot = p;
                for (int k = 0; k < 40 && H(foot) > 0.3f && H(foot + o * 2f) < H(foot) - 1.2f; k++) foot += o * 2f;
                var top = p;
                for (int k = 0; k < 60 && H(top - o * 2f) > H(top) + 1.2f; k++) top -= o * 2f;
                float tall = H(top) - Mathf.Max(0f, H(foot)), sea = 0f;
                for (int k = 1; k <= 30; k++) if (H(foot + o * (k * 5f)) < 1.5f) sea++;
                float worth = Mathf.Min(tall, 70f) * (0.3f + sea / 30f) * (H(foot) > -0.5f && H(foot) < 3f ? 1.3f : 1f);
                if (worth * 2f <= most) continue;
                bool open = true;
                for (int k = 3; k <= 20 && open; k++) open = H(foot + o * (k * 50f)) < 1.5f;
                if (open) worth *= 2f;
                if (worth <= most) continue;
                most = worth;
                best = (new Vector3(foot.x, Mathf.Max(0f, H(foot)), foot.y), new Vector3(top.x, H(top), top.y), new Vector3(o.x, 0f, o.y), tall);
            }
        return best;
    }
}
