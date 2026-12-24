// What becomes of a tree on the edge of a broken cliff (#1660): most stand on a ledge of their own and lean out over the drop; one that stood alone on the edge has gone down with its block, now and then, and lies head downhill on the stones below. One whose ground broke away under it stands on the ledge that is left, if that is flat enough, or is gone. For whoever draws the trees: where a tree's foot is now and which way it points.
using UnityEngine;

public enum TreeNow { Stands, Leans, Fell, Gone }

public static class CliffTrees
{
    const int Salt = 16690;
    public const float Edge = 4f, EdgeDrop = 5f, MostLean = 0.3f, Ledge = 0.6f, LedgeRough = 0.9f;

    public static float DropBeside(BrokenCliffs of, float x, float z, float away, out Vector3 outward)
    {
        float here = of.Drawn(x, z), most = 0f;
        outward = Vector3.zero;
        for (int k = 0; k < 8; k++)
        {
            var way = new Vector3(k % 4 == 0 ? 0f : k < 4 ? 1f : -1f, 0f, k is 2 or 6 ? 0f : k is 0 or 1 or 7 ? 1f : -1f).normalized;
            float falls = here - of.Drawn(x + way.x * away, z + way.z * away);
            if (falls <= 0f) continue;
            outward += way * falls;
            most = Mathf.Max(most, falls);
        }
        outward = outward.sqrMagnitude > 0f ? outward.normalized : Vector3.right;
        return most;
    }

    public static TreeNow Now(BrokenCliffs of, Vector3 foot, BrokenCliffs.Seen seen, out Vector3 at, out Vector3 up)
    {
        at = foot;
        up = Vector3.up;
        if (!of.InHole(foot.x, foot.z)) return TreeNow.Stands;
        float drop = DropBeside(of, foot.x, foot.z, Edge, out var outward);
        if (of.Fell(foot.x, foot.z))
        {
            float x = foot.x, z = foot.z;
            for (int k = 0; k < 40; k++)
            {
                if (DropBeside(of, x, z, 2f, out var down) < 1.5f && k > 4) break;
                if (k <= 4) down = outward;
                x += down.x * 2f;
                z += down.z * 2f;
            }
            float y = of.Top(x, z, seen), below = of.Top(x + outward.x * 4f, z + outward.z * 4f, seen);
            at = new Vector3(x, y + 0.3f, z);
            up = new Vector3(outward.x * 4f, Mathf.Clamp(below - y, -3f, 1f), outward.z * 4f).normalized;
            return TreeNow.Fell;
        }
        if (of.Slender(foot.x, foot.z)) return TreeNow.Gone;
        float top = of.Top(foot.x, foot.z, seen);
        bool lower = Mathf.Abs(top - foot.y) > BrokenCliffs.ChangedBy * 2f && Mathf.Abs(top - of.Drawn(foot.x, foot.z)) > BrokenCliffs.ChangedBy * 2f;
        if (lower)
        {
            for (int k = 0; k < 4; k++)
                if (Mathf.Abs(of.Top(foot.x + (k == 0 ? Ledge : k == 1 ? -Ledge : 0f), foot.z + (k == 2 ? Ledge : k == 3 ? -Ledge : 0f), seen) - top) > LedgeRough) return TreeNow.Gone;
            at.y = top;
        }
        if (!of.Bears(foot.x, at.y, foot.z, seen)) return TreeNow.Gone;
        if (drop < EdgeDrop) return lower ? TreeNow.Leans : TreeNow.Stands;
        float lean = MostLean * Seeded.Unit(Salt, Mathf.RoundToInt(foot.x * 4f), Mathf.RoundToInt(foot.z * 4f));
        up = (Vector3.up + outward * lean).normalized;
        return lower || lean > 0.06f ? TreeNow.Leans : TreeNow.Stands;
    }
}
