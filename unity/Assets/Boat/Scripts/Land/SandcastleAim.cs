using UnityEngine;

// Which sandcastle mound a mould let go would stamp (B99, R47, from Sandcastles): of the mounds tall enough, the one nearest the middle of the look within reach and 22 degrees, and where the mould is laid beside it, to the right of the look.
public static class SandcastleAim
{
    public const float Within = 22f;

    public static int Picked(SandcastleBook book, Vector3 eye, Vector3 forward, float reach)
    {
        int picked = -1;
        float angle = Within;
        for (int i = 0; i < book.heaps.Count; i++)
        {
            var h = book.heaps[i];
            if (!book.Stamps(h.id)) continue;
            var to = h.at + Vector3.up * h.height - eye;
            float a = Vector3.Angle(forward, to);
            if (to.magnitude > reach || a >= angle) continue;
            angle = a;
            picked = i;
        }
        return picked;
    }

    public static Vector3 Beside(Vector3 at, Vector3 forward, float height)
    {
        var right = Vector3.Cross(Vector3.up, new Vector3(forward.x, 0f, forward.z)).normalized;
        return at + right * (SandcastleBook.Radius(height) + 0.2f);
    }

    public static bool Looks(Vector3 top, Vector3 eye, Vector3 forward, float reach)
    {
        var to = top - eye;
        return !(to.magnitude > reach || Vector3.Angle(forward, to) >= Within);
    }
}
